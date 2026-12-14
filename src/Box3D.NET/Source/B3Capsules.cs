// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Blobs;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3Spheres;

namespace Box3D.NET
{
    public static class B3Capsules
    {
        /// <summary>
        /// Compute mass properties of a capsule
        /// </summary>
        public static B3MassData b3ComputeCapsuleMass(in B3Capsule shape, float density)
        {
            Vector3 c1 = shape.center1;
            Vector3 c2 = shape.center2;
            float r = shape.radius;

            // Cylinder
            float cylinderHeight = b3Distance(c1, c2);
            float cylinderVolume = B3_PI * r * r * cylinderHeight;
            float cylinderMass = cylinderVolume * density;

            // Sphere
            float sphereVolume = (4.0f / 3.0f) * B3_PI * r * r * r;
            float sphereMass = sphereVolume * density;

            // Local accumulated inertia
            B3Matrix3 inertia = b3AddMM(b3CylinderInertia(cylinderMass, r, cylinderHeight), b3SphereInertia(sphereMass, r));

            float steiner = 0.125f * sphereMass * (3.0f * r + 2.0f * cylinderHeight) * cylinderHeight;
            inertia.cx.X += steiner;
            inertia.cz.Z += steiner;

            // Align capsule axis with chosen up-axis
            B3Matrix3 rotation = b3Mat3_identity;
            if (cylinderHeight * cylinderHeight > 1000.0f * FLT_MIN)
            {
                Vector3 direction = b3Normalize(b3Sub(c2, c1));
                B3Quat q = b3ComputeQuatBetweenUnitVectors(b3Vec3_axisY, direction);
                rotation = b3MakeMatrixFromQuat(q);
            }

            float mass = sphereMass + cylinderMass;
            Vector3 center = b3MulSV(0.5f, b3Add(c1, c2));

            B3MassData @out = default;
            @out.mass = mass;
            @out.center = center;

            // Rotate the central inertia into the shape frame
            @out.inertia = b3MulMM(rotation, b3MulMM(inertia, b3Transpose(rotation)));

            return @out;
        }

        /// <summary>
        /// Compute the bounding box of a transformed capsule
        /// </summary>
        public static B3AABB b3ComputeCapsuleAABB(in B3Capsule shape, B3Transform transform)
        {
            float r = shape.radius;

            Vector3 center1 = b3TransformPoint(transform, shape.center1);
            Vector3 center2 = b3TransformPoint(transform, shape.center2);
            Vector3 extent = new Vector3(r, r, r);

            B3AABB aabb = default;
            aabb.lowerBound = b3Sub(b3Min(center1, center2), extent);
            aabb.upperBound = b3Add(b3Max(center1, center2), extent);
            return aabb;
        }

        public static B3AABB b3ComputeSweptCapsuleAABB(in B3Capsule shape, B3Transform xf1, B3Transform xf2)
        {
            Vector3 r = new Vector3(shape.radius, shape.radius, shape.radius);
            Vector3 a = b3TransformPoint(xf1, shape.center1);
            Vector3 b = b3TransformPoint(xf1, shape.center2);
            Vector3 c = b3TransformPoint(xf2, shape.center1);
            Vector3 d = b3TransformPoint(xf2, shape.center2);

            B3AABB aabb = new B3AABB
            {
                lowerBound = b3Sub(b3Min(b3Min(a, b), b3Min(c, d)), r),
                upperBound = b3Add(b3Max(b3Max(a, b), b3Max(c, d)), r),
            };
            return aabb;
        }

        /// <summary>
        /// Overlap shape versus capsule
        /// </summary>
        public static bool b3OverlapCapsule(in B3Capsule shape, B3Transform shapeTransform, in B3ShapeProxy proxy)
        {
            B3DistanceInput input = default;
            input.proxyA = new B3ShapeProxy(b3GetCapsulePoints(shape), 2, shape.radius);
            input.proxyB = proxy;
            input.transform = b3InvMulTransforms(shapeTransform, b3Transform_identity);
            input.useRadii = true;

            B3SimplexCache cache = default;
            B3DistanceOutput output = b3ShapeDistance(input, ref cache, default, 0);
            return output.distance < B3_OVERLAP_SLOP;
        }

        /// <summary>
        /// Ray cast versus capsule in local space. A zero length ray is a point query. Initial overlap
        /// reports a hit at the ray origin with zero fraction and zero normal.
        /// </summary>
        public static B3CastOutput b3RayCastCapsule(in B3Capsule shape, in B3RayCastInput input)
        {
            B3_ASSERT(b3IsValidRay(input));

            Vector3 c1 = shape.center1;
            Vector3 c2 = shape.center2;
            float r = shape.radius;

            // Initialize result structure
            B3CastOutput output = default;

            Vector3 d = b3Sub(c2, c1);

            // Fall back to sphere if the capsule is short
            float tol = 0.01f * B3_LINEAR_SLOP;
            float lengthSquared = b3LengthSquared(d);
            if (lengthSquared < tol * tol)
            {
                Vector3 sphereCenter = b3MulSV(0.5f, b3Add(shape.center1, shape.center2));
                B3Sphere sphere = new B3Sphere { center = sphereCenter, radius = shape.radius };
                return b3RayCastSphere(sphere, input);
            }

            // Vector from first center to ray origin.
            Vector3 s = b3Sub(input.origin, c1);

            // Capsule axis
            float length = MathF.Sqrt(lengthSquared);
            Vector3 axis = b3MulSV(1.0f / length, d);

            // Project ray origin onto capsule axis.
            float u = b3Dot(s, axis);

            // Closest point on infinite capsule axis, relative to c1.
            Vector3 c = b3MulSV(u, axis);

            // Vector from closest point to ray origin
            Vector3 sc = b3Sub(s, c);

            // Squared distance from ray origin to capsule axis
            float sc2 = b3LengthSquared(sc);

            // Is the ray origin within the infinite cylinder along the capsule axis?
            if (sc2 < r * r)
            {
                // Clamped barycentric coordinate of ray origin projected onto capsule axis.
                float uClamped = b3ClampFloat(u, 0.0f, length);

                // The closest point on the bounded capsule segment, relative to c1.
                Vector3 cp = b3MulSV(uClamped, axis);

                // Vector from ray origin to closest point on segment.
                Vector3 scp = b3Sub(s, cp);

                // Squared distance of ray origin from capsule segment.
                float scp2 = b3LengthSquared(scp);

                // Is the ray origin within the capsule?
                if (scp2 < r * r)
                {
                    output.hit = true;
                    output.point = input.origin;
                    return output;
                }

                // The ray can hit an endcap.
                B3Sphere sphere = new B3Sphere { center = b3Add(c1, cp), radius = r };

                return b3RayCastSphere(sphere, input);
            }

            // Ray axis. A zero length ray reaching here starts outside the capsule, so it misses.
            // Same zero length convention as b3RayCastSphere.
            Vector3 dr = input.translation;
            float rayLength = 0.0f;
            Vector3 rayAxis = b3GetLengthAndNormalize(ref rayLength, dr);
            if (rayLength == 0.0f)
            {
                return output;
            }

            // Barycentric coordinate of ray end point.
            float v = u + input.maxFraction * b3Dot(dr, axis);

            // Early out: does the projected ray fall outside the capsule?
            if ((u < -r && v < -r) || (length + r < u && length + r < v))
            {
                return output;
            }

            // Compute the closest point between the ray segment and the capsule segment.
            // See Real-Time Collision Detection, section 5.1.9

            // Closest point on capsule : a1 = segment unit axis, t1 = unknown fraction
            // p1 = t1 * a1

            // Closet point on ray : a2 = ray unit axis, t2 = unknown fraction
            // p2 = s + t2 * a2

            // Closest point perpendicularity conditions.
            // dot(p2 - p1, a1) = 0
            // dot(p2 - p1, a2) = 0

            // Expand
            // dot(t1 * a1 - s - t2 * a2, a1) = 0
            // dot(t1 * a1 - s - t2 * a2, a2) = 0

            // Expand
            // t1 - dot(s, a1) - t2 * dot(a1, a2) = 0
            // t1 * dot(a1, a2) - dot(s, a2) - t2 = 0

            // Group : a12 = dot(a1, a2), sa1 = dot(s, a1), sa2 = dot(s, a2)
            // t1       - a12 * t2 = sa1
            // a12 * t1 -       t2 = sa2

            // Solve
            // https://en.wikipedia.org/wiki/Cramer%27s_rule
            // I've flipped the signs of the numerator and denominator to give a positive determinant.
            // det = 1 - a12 * a12
            // t1 = (sa1 - a12 * sa2) / det
            // t2 = (a12 * sa1 - sa2) / det

            Vector3 a1 = axis;
            Vector3 a2 = rayAxis;
            float a12 = b3Dot(a1, a2);

            // Ray distance to the near intersection with the infinite cylinder. Length units.
            float tr = 0.0f;

            float det = 1.0f - a12 * a12;
            if (det < FLT_EPSILON)
            {
                // Solve the 2D problem of ray versus circle starting at the ray origin, where the circle is
                // the axial view of the infinite capsule cylinder. This works well when the ray origin is
                // not too far from the capsule axis.

                // Instead of a cross product, subtract the parallel part to get a perpendicular vector. Non-dimensional.
                Vector3 perp = b3MulSub(a2, a12, a1);
                float perp2 = b3LengthSquared(perp);

                // Project to origin to infinite capsule axis vector onto the perpendicular vector. beta has length units.
                float beta = b3Dot(sc, perp);

                // Setup quadratic root finder.
                float gamma = sc2 - r * r;

                // Discriminant
                float disc = beta * beta - perp2 * gamma;

                // Casting away from the axis, or the perpendicular gap never closes to the radius.
                if (beta >= 0.0f || disc < 0.0f)
                {
                    return output;
                }

                // Quadratic near root. Expressed in an alternate form to avoid the (-beta - sqrt) cancellation as
                // the ray nears parallel.
                tr = gamma / (-beta + MathF.Sqrt(disc));
            }
            else
            {
                // Ray and capsules axes are not parallel.

                // Closest points between the infinite ray and the infinite capsule axis.
                float invDet = 1.0f / det;
                float sa1 = u;
                float sa2 = b3Dot(s, a2);

                float t1 = (sa1 - a12 * sa2) * invDet;
                float t2 = (a12 * sa1 - sa2) * invDet;

                // Closest points
                Vector3 p1 = b3MulSV(t1, a1);
                Vector3 p2 = b3MulAdd(s, t2, a2);

                // Vector from closest point on infinite capsule to infinite ray.
                Vector3 g = b3Sub(p2, p1);

                float g2 = b3LengthSquared(g);
                if (g2 > r * r)
                {
                    // Early out: closest point on infinite ray is outside infinite cylinder.
                    return output;
                }

                // Intersect the infinite ray with the infinite cylinder. Like ray versus sphere this is done
                // relative to the closest point to avoid round-off errors. Length units, not a fraction.
                // https://en.wikipedia.org/wiki/Line-cylinder_intersection
                float h = MathF.Sqrt((r * r - g2) * invDet);

                tr = t2 - h;
            }

            // Outside ray?
            if (tr < 0.0f || input.maxFraction * rayLength < tr)
            {
                return output;
            }

            // The corresponding distance on the capsule axis. Length units.
            float tc = u + tr * a12;

            // Outside c1 end?
            if (tc < 0.0f)
            {
                // Ray cast sphere 1.
                B3Sphere sphere = new B3Sphere { center = c1, radius = r };

                return b3RayCastSphere(sphere, input);
            }

            // Outside c2 end?
            if (length < tc)
            {
                // Ray cast sphere 2.
                B3Sphere sphere = new B3Sphere { center = c2, radius = r };

                return b3RayCastSphere(sphere, input);
            }

            // Hit point on capsule side, relative to c1.
            Vector3 p = b3MulAdd(s, tr, rayAxis);

            // Hit normal.
            Vector3 normal = b3MulSub(p, tc, axis);
            normal = b3Normalize(normal);

            output.point = b3Add(c1, p);
            output.normal = normal;
            output.fraction = b3ClampFloat(tr / rayLength, 0.0f, input.maxFraction);
            output.hit = true;
            return output;
        }

        /// <summary>
        /// Shape cast versus a capsule. Initial overlap is treated as a miss.
        /// </summary>
        public static B3CastOutput b3ShapeCastCapsule(in B3Capsule capsule, in B3ShapeCastInput input)
        {
            B3ShapeCastPairInput pairInput = default;
            pairInput.proxyA = new B3ShapeProxy(b3GetCapsulePoints(capsule), 2, capsule.radius);
            pairInput.proxyB = input.proxy;
            pairInput.transform = b3Transform_identity;
            pairInput.translationB = input.translation;
            pairInput.maxFraction = input.maxFraction;
            pairInput.canEncroach = input.canEncroach;

            B3CastOutput output = b3ShapeCast(pairInput);
            return output;
        }

        public static int b3CollideMoverAndCapsule(ref B3PlaneResult result, in B3Capsule shape, in B3Capsule mover)
        {
            float totalRadius = mover.radius + shape.radius;

            B3SegmentDistanceResult approach = b3SegmentDistance(shape.center1, shape.center2, mover.center1, mover.center2);

            // The normal points from the shape toward the mover.
            float distance = 0.0f;
            Vector3 normal = b3GetLengthAndNormalize(ref distance, b3Sub(approach.point2, approach.point1));

            if (distance > totalRadius)
            {
                return 0;
            }

            float linearSlop = B3_LINEAR_SLOP;
            if (distance < linearSlop)
            {
                // Deep overlap: the core segments intersect. Pick an arbitrary direction perpendicular
                // the to capsule axis.
                float moverLength = 0.0f;
                Vector3 moverAxis = b3GetLengthAndNormalize(ref moverLength, b3Sub(mover.center2, mover.center1));
                normal = moverLength > linearSlop ? b3Perp(moverAxis) : b3Vec3_axisY;
                distance = 0.0f;
            }

            B3Plane plane = new B3Plane { normal = normal, offset = totalRadius - distance };
            result = new B3PlaneResult { plane = plane, point = approach.point1 };
            return 1;
        }
    }
}
