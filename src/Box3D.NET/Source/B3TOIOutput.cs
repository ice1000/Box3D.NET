// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    /// <summary>
    /// Time of impact output.
    /// </summary>
    public struct B3TOIOutput
    {
        /// <summary>
        /// The type of result.
        /// </summary>
        public B3TOIState state;

        /// <summary>
        /// The hit point. A shared point if overlapped.
        /// </summary>
        public Vector3 point;

        /// <summary>
        /// The hit normal. Zero if overlapped.
        /// </summary>
        public Vector3 normal;

        /// <summary>
        /// The sweep time of the collision. 0 if overlapped.
        /// </summary>
        public float fraction;

        /// <summary>
        /// The final distance. 0 if overlapped.
        /// </summary>
        public float distance;

        /// <summary>
        /// Number of outer iterations.
        /// </summary>
        public int distanceIterations;

        /// <summary>
        /// Total number of push back iterations.
        /// </summary>
        public int pushBackIterations;

        /// <summary>
        /// Total number of root iterations.
        /// </summary>
        public int rootIterations;

        /// <summary>
        /// Indicates that the time of impact detected initial
        /// overlap and used a fallback sphere as a last ditch effort
        /// to prevent tunneling.
        /// </summary>
        public bool usedFallback;
    }
}
