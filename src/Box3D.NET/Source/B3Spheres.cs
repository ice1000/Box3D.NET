// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3Spheres
    {
        /// <summary>
        /// Compute mass properties of a sphere
        /// </summary>
        public static B3MassData b3ComputeSphereMass(in B3Sphere shape, float density)
        {
            Vector3 center = shape.center;
            float radius = shape.radius;

            float volume = 4.0f / 3.0f * B3_PI * radius * radius * radius;
            float mass = volume * density;
            float ixx = 0.4f * mass * radius * radius;

            B3MassData @out = default;
            @out.mass = mass;
            @out.center = center;

            // Inertia about the center of mass
            @out.inertia = b3MakeDiagonalMatrix(ixx, ixx, ixx);
            return @out;
        }

        /// <summary>
        /// Compute the bounding box of a transformed sphere
        /// </summary>
        public static B3AABB b3ComputeSphereAABB(in B3Sphere shape, B3Transform transform)
        {
            Vector3 center = b3TransformPoint(transform, shape.center);
            float radius = shape.radius;
            Vector3 extent = new Vector3(radius, radius, radius);
            return new B3AABB { lowerBound = b3Sub(center, extent), upperBound = b3Add(center, extent) };
        }

        public static B3AABB b3ComputeSweptSphereAABB(in B3Sphere shape, B3Transform xf1, B3Transform xf2)
        {
            Vector3 r = new Vector3(shape.radius, shape.radius, shape.radius);
            Vector3 center1 = b3TransformPoint(xf1, shape.center);
            Vector3 center2 = b3TransformPoint(xf2, shape.center);
            return new B3AABB
            {
                lowerBound = b3Sub(b3Min(center1, center2), r),
                upperBound = b3Add(b3Max(center1, center2), r),
            };
        }

        /// <summary>
        /// Overlap shape versus sphere
        /// </summary>
        public static bool b3OverlapSphere(in B3Sphere shape, B3Transform shapeTransform, in B3ShapeProxy proxy)
        {
            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in shape.center), 1, shape.radius);
            input.proxyB = proxy;
            input.transform = b3InvMulTransforms(shapeTransform, b3Transform_identity);
            input.useRadii = true;

            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
            return output.distance < B3_OVERLAP_SLOP;
        }

        /// <summary>
        /// Ray cast versus sphere in local space. A zero length ray is a point query. Initial overlap
        /// reports a hit at the ray origin with zero fraction and zero normal.
        /// </summary>
        public static B3CastOutput b3RayCastSphere(in B3Sphere shape, in B3RayCastInput input)
        {
            B3_ASSERT(b3IsValidRay(input));
            B3CastOutput output = default;

            Vector3 p = shape.center;

            // Shift ray so sphere center is the origin
            Vector3 s = b3Sub(input.origin, p);

            float r = shape.radius;
            float rr = r * r;

            float length = 0.0f;
            Vector3 d = b3GetLengthAndNormalize(ref length, input.translation);
            if (length == 0.0f)
            {
                // zero length ray

                if (b3LengthSquared(s) < rr)
                {
                    // initial overlap
                    output.point = input.origin;
                    output.hit = true;
                }

                return output;
            }

            // Find closest point on ray to origin

            // solve: dot(s + t * d, d) = 0
            float t = -b3Dot(s, d);

            // c is the closest point on the line to the origin
            Vector3 c = b3MulAdd(s, t, d);

            float cc = b3Dot(c, c);

            if (cc > rr)
            {
                // closest point is outside the sphere
                return output;
            }

            // Pythagoras
            float h = MathF.Sqrt(rr - cc);

            float fraction = t - h;

            if (fraction < 0.0f || input.maxFraction * length < fraction)
            {
                // intersection is point outside the range of the ray segment

                if (b3LengthSquared(s) < rr)
                {
                    // initial overlap
                    output.point = input.origin;
                    output.hit = true;
                }

                return output;
            }

            Vector3 hitPoint = b3MulAdd(s, fraction, d);

            output.fraction = fraction / length;

            if (output.fraction > input.maxFraction)
            {
                b3Log($"sphere input fraction = {input.maxFraction:G6}, output fraction = {output.fraction:G6}");
                output.fraction = input.maxFraction;
            }

            output.normal = b3Normalize(hitPoint);
            output.point = b3MulAdd(p, shape.radius, output.normal);
            output.hit = true;

            return output;
        }

        /// <summary>
        /// Ray cast versus a hollow sphere shell in local space. Unlike the solid sphere a ray starting
        /// inside is not an overlap: it passes through and hits the far wall.
        /// </summary>
        public static B3CastOutput b3RayCastHollowSphere(in B3Sphere sphere, in B3RayCastInput input)
        {
            Vector3 p = sphere.center;

            B3CastOutput output = default;

            // Shift ray so sphere center is the origin
            Vector3 s = b3Sub(input.origin, p);
            Vector3 d = b3Normalize(input.translation);

            // Find closest point on ray to origin

            // solve: dot(s + t * d, d) = 0
            float t = -b3Dot(s, d);

            // c is the closest point on the line to the origin
            Vector3 c = b3MulAdd(s, t, d);

            float cc = b3Dot(c, c);
            float r = sphere.radius;
            float rr = r * r;

            if (cc > rr)
            {
                // closest point is outside the sphere
                return output;
            }

            // Pythagoras
            float h = MathF.Sqrt(rr - cc);

            float fraction = t - h;

            if (fraction < 0.0f)
            {
                fraction = t + h;
            }

            if (fraction < 0.0f)
            {
                // behind the ray
                return output;
            }

            if (fraction > input.maxFraction)
            {
                return output;
            }

            Vector3 hitPoint = b3MulAdd(s, fraction, d);

            output.fraction = fraction;
            output.normal = b3Normalize(hitPoint);
            output.point = b3MulAdd(p, sphere.radius, output.normal);
            output.hit = true;

            return output;
        }

        /// <summary>
        /// Shape cast versus a sphere. Initial overlap is treated as a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCastSphere(in B3Sphere sphere, in B3ShapeCastInput input)
        {
            B3ShapeCastPairInput pairInput = default;
            pairInput.proxyA = new B3ShapeProxy(new ReadOnlySpan<Vector3>(in sphere.center), 1, sphere.radius);
            pairInput.proxyB = input.proxy;
            pairInput.transform = b3Transform_identity;
            pairInput.translationB = input.translation;
            pairInput.maxFraction = input.maxFraction;
            pairInput.canEncroach = input.canEncroach;

            B3CastOutput output = b3ShapeCast(pairInput);
            return output;
        }

        public static int b3CollideMoverAndSphere(ref B3PlaneResult result, in B3Sphere shape, in B3Capsule mover)
        {
            float totalRadius = mover.radius + shape.radius;
            Vector3 closest = b3PointToSegmentDistance(mover.center1, mover.center2, shape.center);

            // The normal points from the sphere toward the mover.
            float distance = 0.0f;
            Vector3 normal = b3GetLengthAndNormalize(ref distance, b3Sub(closest, shape.center));

            if (distance > totalRadius)
            {
                return 0;
            }

            float linearSlop = B3_LINEAR_SLOP;
            if (distance < linearSlop)
            {
                // Deep overlap: the mover axis passes through the sphere center, so no
                // direction is preferred. Push perpendicular to the mover axis.
                float length = 0.0f;
                Vector3 axis = b3GetLengthAndNormalize(ref length, b3Sub(mover.center2, mover.center1));
                normal = length > linearSlop ? b3Perp(axis) : b3Vec3_axisY;
                distance = 0.0f;
            }

            B3Plane plane = new B3Plane { normal = normal, offset = totalRadius - distance };
            result = new B3PlaneResult { plane = plane, point = shape.center };
            return 1;
        }
    }
}
