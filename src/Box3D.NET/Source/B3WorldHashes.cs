// SPDX-FileCopyrightText: 2026 Erin Catto
// SPDX-License-Identifier: MIT

using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Bodies;

namespace Box3D.NET
{
    /// <summary>
    /// The state hash from recording.c. It has the same value as the C version if the simulation is identical.
    /// </summary>
    public static class B3WorldHashes
    {
        private const ulong B3_SNAP_FNV_INIT = 14695981039346656037ul;
        private const ulong B3_SNAP_FNV_PRIME = 1099511628211ul;

        private static ulong Mix(ulong hash, float value)
        {
            return (hash ^ System.BitConverter.SingleToUInt32Bits(value)) * B3_SNAP_FNV_PRIME;
        }

        private static ulong Mix(ulong hash, System.Numerics.Vector3 v)
        {
            return Mix(Mix(Mix(hash, v.X), v.Y), v.Z);
        }

        public static ulong b3HashWorldState(B3World world)
        {
            ulong hash = B3_SNAP_FNV_INIT;
            for (int i = 0; i < world.bodies.count; ++i)
            {
                B3Body body = world.bodies.data[i];
                if (body.id != i)
                {
                    // Free or never-used slot
                    continue;
                }

                ref B3BodySim sim = ref b3GetBodySim(world, body);
                hash = Mix(hash, sim.transform.p);
                hash = Mix(hash, sim.transform.q.v);
                hash = Mix(hash, sim.transform.q.s);

                ref B3BodyState state = ref b3GetBodyState(world, body);
                if (System.Runtime.CompilerServices.Unsafe.IsNullRef(ref state) == false)
                {
                    hash = Mix(hash, state.linearVelocity);
                    hash = Mix(hash, state.angularVelocity);
                }
            }

            return hash;
        }
    }
}
