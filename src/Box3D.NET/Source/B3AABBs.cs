// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3AABBs
    {
        /// <summary>
        /// Get the surface area (perimeter)
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Perimeter(B3AABB a)
        {
            float wx = a.upperBound.X - a.lowerBound.X;
            float wy = a.upperBound.Y - a.lowerBound.Y;
            float wz = a.upperBound.Z - a.lowerBound.Z;
            return 2.0f * (wx * wz + wy * wx + wz * wy);
        }

        /// <summary>
        /// Enlarge a to contain b
        /// @return true if the AABB grew
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3EnlargeAABB(ref B3AABB a, B3AABB b)
        {
            bool changed = false;
            if (b.lowerBound.X < a.lowerBound.X)
            {
                a.lowerBound.X = b.lowerBound.X;
                changed = true;
            }

            if (b.lowerBound.Y < a.lowerBound.Y)
            {
                a.lowerBound.Y = b.lowerBound.Y;
                changed = true;
            }

            if (b.lowerBound.Z < a.lowerBound.Z)
            {
                a.lowerBound.Z = b.lowerBound.Z;
                changed = true;
            }

            if (a.upperBound.X < b.upperBound.X)
            {
                a.upperBound.X = b.upperBound.X;
                changed = true;
            }

            if (a.upperBound.Y < b.upperBound.Y)
            {
                a.upperBound.Y = b.upperBound.Y;
                changed = true;
            }

            if (a.upperBound.Z < b.upperBound.Z)
            {
                a.upperBound.Z = b.upperBound.Z;
                changed = true;
            }

            return changed;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3FarthestPointOnAABB(B3AABB b, Vector3 p)
        {
            return new Vector3((p.X - b.lowerBound.X) > (b.upperBound.X - p.X) ? b.lowerBound.X : b.upperBound.X, (p.Y - b.lowerBound.Y) > (b.upperBound.Y - p.Y) ? b.lowerBound.Y : b.upperBound.Y, (p.Z - b.lowerBound.Z) > (b.upperBound.Z - p.Z) ? b.lowerBound.Z : b.upperBound.Z);
        }

        /// <summary>
        /// Similar to Real-time Collision Detection, p179.
        /// todo try
        /// https://www.scratchapixel.com/lessons/3d-basic-rendering/minimal-ray-tracer-rendering-simple-shapes/ray-box-intersection.html
        /// </summary>
        public static bool b3RayCastAABB(B3AABB a, Vector3 p1, Vector3 p2, ref float minFraction, ref float maxFraction)
        {
            // Ray direction and length
            Vector3 d = b3Sub(p2, p1);
            float rayLength = b3Length(d);

            // Handle degenerate ray
            if (rayLength < FLT_EPSILON)
            {
                // Check if point is inside AABB
                if (p1.X >= a.lowerBound.X && p1.X <= a.upperBound.X && p1.Y >= a.lowerBound.Y && p1.Y <= a.upperBound.Y && p1.Z >= a.lowerBound.Z && p1.Z <= a.upperBound.Z)
                {
                    minFraction = 0.0f;
                    maxFraction = 0.0f;
                    return true;
                }

                return false;
            }

            Vector3 rayDir = b3MulSV(1.0f / rayLength, d);

            // Slab method for ray-AABB intersection
            float tMin = 0.0f;
            float tMax = rayLength;

            // x-axis
            {
                float rayComponent = rayDir.X;
                float rayStart = p1.X;
                float boxMin = a.lowerBound.X;
                float boxMax = a.upperBound.X;

                if (b3AbsFloat(rayComponent) < FLT_EPSILON)
                {
                    // Ray is parallel to slab, check if ray origin is within slab
                    if (rayStart < boxMin || rayStart > boxMax)
                    {
                        return false;
                    }
                }
                else
                {
                    // Compute intersection distances
                    float t1 = (boxMin - rayStart) / rayComponent;
                    float t2 = (boxMax - rayStart) / rayComponent;

                    // Ensure t1 <= t2
                    if (t1 > t2)
                    {
                        float temp = t1;
                        t1 = t2;
                        t2 = temp;
                    }

                    // Update intersection interval
                    tMin = b3MaxFloat(tMin, t1);
                    tMax = b3MinFloat(tMax, t2);

                    // Check for no intersection
                    if (tMin > tMax)
                    {
                        return false;
                    }
                }
            }

            // y-axis
            {
                float rayComponent = rayDir.Y;
                float rayStart = p1.Y;
                float boxMin = a.lowerBound.Y;
                float boxMax = a.upperBound.Y;

                if (b3AbsFloat(rayComponent) < FLT_EPSILON)
                {
                    // Ray is parallel to slab, check if ray origin is within slab
                    if (rayStart < boxMin || rayStart > boxMax)
                    {
                        return false;
                    }
                }
                else
                {
                    // Compute intersection distances
                    float t1 = (boxMin - rayStart) / rayComponent;
                    float t2 = (boxMax - rayStart) / rayComponent;

                    // Ensure t1 <= t2
                    if (t1 > t2)
                    {
                        float temp = t1;
                        t1 = t2;
                        t2 = temp;
                    }

                    // Update intersection interval
                    tMin = b3MaxFloat(tMin, t1);
                    tMax = b3MinFloat(tMax, t2);

                    // Check for no intersection
                    if (tMin > tMax)
                    {
                        return false;
                    }
                }
            }

            // z-axis
            {
                float rayComponent = rayDir.Z;
                float rayStart = p1.Z;
                float boxMin = a.lowerBound.Z;
                float boxMax = a.upperBound.Z;

                if (b3AbsFloat(rayComponent) < FLT_EPSILON)
                {
                    // Ray is parallel to slab, check if ray origin is within slab
                    if (rayStart < boxMin || rayStart > boxMax)
                    {
                        return false;
                    }
                }
                else
                {
                    // Compute intersection distances
                    float t1 = (boxMin - rayStart) / rayComponent;
                    float t2 = (boxMax - rayStart) / rayComponent;

                    // Ensure t1 <= t2
                    if (t1 > t2)
                    {
                        float temp = t1;
                        t1 = t2;
                        t2 = temp;
                    }

                    // Update intersection interval
                    tMin = b3MaxFloat(tMin, t1);
                    tMax = b3MinFloat(tMax, t2);

                    // Check for no intersection
                    if (tMin > tMax)
                    {
                        return false;
                    }
                }
            }

            // Check if intersection is behind ray start
            if (tMax < 0.0f)
            {
                return false;
            }

            // Convert distances to fractions
            minFraction = b3ClampFloat(tMin / rayLength, 0.0f, 1.0f);
            maxFraction = b3ClampFloat(tMax / rayLength, 0.0f, 1.0f);

            return true;
        }
    }
}
