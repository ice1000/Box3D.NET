// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Cores;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3Distances;

namespace Box3D.NET
{
    public static class B3MathFunction
    {
        public static readonly Vector3 b3Vec3_zero = Vector3.Zero;
        public static readonly Vector3 b3Vec3_one = new Vector3(1.0f, 1.0f, 1.0f);
        public static readonly Vector3 b3Vec3_axisX = new Vector3(1.0f, 0.0f, 0.0f);
        public static readonly Vector3 b3Vec3_axisY = new Vector3(0.0f, 1.0f, 0.0f);
        public static readonly Vector3 b3Vec3_axisZ = new Vector3(0.0f, 0.0f, 1.0f);
        public static readonly B3Quat b3Quat_identity = new B3Quat { v = Vector3.Zero, s = 1.0f };
        public static readonly B3Transform b3Transform_identity = new B3Transform { p = Vector3.Zero, q = new B3Quat { v = Vector3.Zero, s = 1.0f } };
        public static readonly B3Matrix3 b3Mat3_zero = new B3Matrix3 { cx = Vector3.Zero, cy = Vector3.Zero, cz = Vector3.Zero };

        public static readonly B3Matrix3 b3Mat3_identity = new B3Matrix3
        {
            cx = new Vector3(1.0f, 0.0f, 0.0f),
            cy = new Vector3(0.0f, 1.0f, 0.0f),
            cz = new Vector3(0.0f, 0.0f, 1.0f),
        };

        /// <summary>
        /// Valid in both modes: 0.0f promotes to double, the identity rotation stays float
        /// </summary>
        public static readonly B3Pos b3Pos_zero = Vector3.Zero;
        public static readonly B3WorldTransform b3WorldTransform_identity = new B3WorldTransform { p = Vector3.Zero, q = new B3Quat { v = Vector3.Zero, s = 1.0f } };

        /// <summary>
        /// todo eliminate this
        /// </summary>
        public static readonly B3AABB B3_BOUNDS3_EMPTY = new B3AABB
        {
            lowerBound = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue),
            upperBound = new Vector3(-float.MaxValue, -float.MaxValue, -float.MaxValue),
        };

        /// <summary>
        /// @return the minimum of two integers.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MinInt(int a, int b)
        {
            return a < b ? a : b;
        }

        /// <summary>
        /// @return the maximum of two integers.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MaxInt(int a, int b)
        {
            return a > b ? a : b;
        }

        /// <summary>
        /// @return an integer clamped between a lower and upper bound.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3ClampInt(int a, int lower, int upper)
        {
            return a < lower ? lower : (upper < a ? upper : a);
        }

        /// <summary>
        /// @return the absolute value of a float.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3AbsFloat(float a)
        {
            return a < 0.0f ? -a : a;
        }

        /// <summary>
        /// @return the minimum of two floats.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3MinFloat(float a, float b)
        {
            return a < b ? a : b;
        }

        /// <summary>
        /// @return the maximum of two floats.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3MaxFloat(float a, float b)
        {
            return a > b ? a : b;
        }

        /// <summary>
        /// @return a float clamped between a lower and upper bound.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3ClampFloat(float a, float lower, float upper)
        {
            return a < lower ? lower : (upper < a ? upper : a);
        }

        /// <summary>
        /// Interpolate a scalar.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3LerpFloat(float a, float b, float alpha)
        {
            return (1.0f - alpha) * a + alpha * b;
        }

        /// <summary>
        /// Compute an approximate arctangent in the range [-pi, pi]
        /// This is hand coded for cross-platform determinism. The atan2f
        /// function in the standard library is not cross-platform deterministic.
        /// Accurate to around 0.0023 degrees.
        /// https://stackoverflow.com/questions/46210708/atan2-approximation-with-11bits-in-mantissa-on-x86with-sse2-and-armwith-vfpv4
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Atan2(float y, float x)
        {
            // Added check for (0,0) to match atan2f and avoid NaN
            if (x == 0.0f && y == 0.0f)
            {
                return 0.0f;
            }

            float ax = b3AbsFloat(x);
            float ay = b3AbsFloat(y);
            float mx = b3MaxFloat(ay, ax);
            float mn = b3MinFloat(ay, ax);
            float a = mn / mx;

            // Minimax polynomial approximation to atan(a) on [0,1]
            float s = a * a;
            float c = s * a;
            float q = s * s;
            float r = 0.024840285f * q + 0.18681418f;
            float t = -0.094097948f * q - 0.33213072f;
            r = r * s + t;
            r = r * c + a;

            // Map to full circle
            if (ay > ax)
            {
                r = 1.57079637f - r;
            }

            if (x < 0.0f)
            {
                r = 3.14159274f - r;
            }

            if (y < 0.0f)
            {
                r = -r;
            }

            return r;
        }

        /// <summary>
        /// @deprecated
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Sin(float radians)
        {
            B3CosSin cs = b3ComputeCosSin(radians);
            return cs.sine;
        }

        /// <summary>
        /// @deprecated
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Cos(float radians)
        {
            B3CosSin cs = b3ComputeCosSin(radians);
            return cs.cosine;
        }

        /// <summary>
        /// Convert any angle into the range [-pi, pi].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3UnwindAngle(float radians)
        {
            // Assuming this is deterministic
            return MathF.IEEERemainder(radians, 2.0f * B3_PI);
        }

        /// <summary>
        /// Vector addition.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Add(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        /// <summary>
        /// Vector subtraction.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Sub(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        /// <summary>
        /// Vector component-wise multiplication.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Mul(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        }

        /// <summary>
        /// Vector negation.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Neg(Vector3 a)
        {
            return new Vector3(-a.X, -a.Y, -a.Z);
        }

        /// <summary>
        /// Vector dot product.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Dot(Vector3 a, Vector3 b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        /// <summary>
        /// Vector length.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Length(Vector3 v)
        {
            return MathF.Sqrt(b3Dot(v, v));
        }

        /// <summary>
        /// Vector length squared.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3LengthSquared(Vector3 a)
        {
            return a.X * a.X + a.Y * a.Y + a.Z * a.Z;
        }

        /// <summary>
        /// Distance between two points.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Distance(Vector3 a, Vector3 b)
        {
            Vector3 dv = new Vector3(b.X - a.X, b.Y - a.Y, b.Z - a.Z);
            return b3Length(dv);
        }

        /// <summary>
        /// Squared distance between two points.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3DistanceSquared(Vector3 a, Vector3 b)
        {
            Vector3 dv = new Vector3(b.X - a.X, b.Y - a.Y, b.Z - a.Z);
            return dv.X * dv.X + dv.Y * dv.Y + dv.Z * dv.Z;
        }

        /// <summary>
        /// Normalize a vector. Returns a zero vector if the input vector is very small.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Normalize(Vector3 a)
        {
            float lengthSquared = a.X * a.X + a.Y * a.Y + a.Z * a.Z;
            if (lengthSquared > 1000.0f * FLT_MIN)
            {
                float s = 1.0f / MathF.Sqrt(lengthSquared);
                Vector3 u = new Vector3(s * a.X, s * a.Y, s * a.Z);
                return u;
            }
            return Vector3.Zero;
        }

        /// <summary>
        /// Normalize a vector and return the length. Returns a zero vector
        /// if the input is very small.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3GetLengthAndNormalize(ref float length, Vector3 a)
        {
            float lengthSquared = a.X * a.X + a.Y * a.Y + a.Z * a.Z;
            if (lengthSquared > 1000.0f * FLT_MIN)
            {
                length = MathF.Sqrt(lengthSquared);
                float s = 1.0f / length;
                Vector3 u = new Vector3(s * a.X, s * a.Y, s * a.Z);
                return u;
            }

            length = 0.0f;
            return Vector3.Zero;
        }

        /// <summary>
        /// Get a unit vector that is perpendicular to the supplied vector.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Perp(Vector3 a)
        {
            // Suppose vector a has all equal components and is a unit vector: a = (s, s, s)
            // Then 3*s*s = 1, s = sqrt(1/3) = 0.57735. This means that at least one component
            // of a unit vector must be greater or equal to 0.57735.
            Vector3 p = default;
            if (a.X < -0.5f || 0.5f < a.X)
            {
                p = new Vector3(a.Y, -a.X, 0.0f);
            }
            else
            {
                p = new Vector3(0.0f, a.Z, -a.Y);
            }

            return b3Normalize(p);
        }

        /// <summary>
        /// Is a vector normalized? In other words, does it have unit length?
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsNormalized(Vector3 a)
        {
            float aa = b3Dot(a, a);
            return b3AbsFloat(1.0f - aa) < 100.0f * FLT_EPSILON;
        }

        /// <summary>
        /// a + s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3MulAdd(Vector3 a, float s, Vector3 b)
        {
            return new Vector3(a.X + s * b.X, a.Y + s * b.Y, a.Z + s * b.Z);
        }

        /// <summary>
        /// a - s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3MulSub(Vector3 a, float s, Vector3 b)
        {
            return new Vector3(a.X - s * b.X, a.Y - s * b.Y, a.Z - s * b.Z);
        }

        /// <summary>
        /// s * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3MulSV(float s, Vector3 a)
        {
            return new Vector3(s * a.X, s * a.Y, s * a.Z);
        }

        /// <summary>
        /// https://en.wikipedia.org/wiki/Cross_product
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Cross(Vector3 a, Vector3 b)
        {
            Vector3 c = default;
            c.X = a.Y * b.Z - a.Z * b.Y;
            c.Y = a.Z * b.X - a.X * b.Z;
            c.Z = a.X * b.Y - a.Y * b.X;
            return c;
        }

        /// <summary>
        /// Linearly interpolate between two vectors.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Lerp(Vector3 a, Vector3 b, float alpha)
        {
            B3_ASSERT(0.0f <= alpha && alpha <= 1.0f);

            Vector3 c = new Vector3((1.0f - alpha) * a.X + alpha * b.X, (1.0f - alpha) * a.Y + alpha * b.Y, (1.0f - alpha) * a.Z + alpha * b.Z);
            return c;
        }

        /// <summary>
        /// Blend two vectors: s * a + t * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Blend2(float s, Vector3 a, float t, Vector3 b)
        {
            Vector3 d = new Vector3(s * a.X + t * b.X, s * a.Y + t * b.Y, s * a.Z + t * b.Z);
            return d;
        }

        /// <summary>
        /// Component-wise absolute value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Abs(Vector3 a)
        {
            return new Vector3(b3AbsFloat(a.X), b3AbsFloat(a.Y), b3AbsFloat(a.Z));
        }

        /// <summary>
        /// Component-wise -1 or 1 (1 if zero).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Sign(Vector3 a)
        {
            return new Vector3(a.X >= 0.0f ? 1.0f : -1.0f, a.Y >= 0.0f ? 1.0f : -1.0f, a.Z >= 0.0f ? 1.0f : -1.0f);
        }

        /// <summary>
        /// Component-wise minimum value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Min(Vector3 a, Vector3 b)
        {
            return new Vector3(b3MinFloat(a.X, b.X), b3MinFloat(a.Y, b.Y), b3MinFloat(a.Z, b.Z));
        }

        /// <summary>
        /// Component-wise maximum value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Max(Vector3 a, Vector3 b)
        {
            return new Vector3(b3MaxFloat(a.X, b.X), b3MaxFloat(a.Y, b.Y), b3MaxFloat(a.Z, b.Z));
        }

        /// <summary>
        /// Component-wise clamped value.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Clamp(Vector3 a, Vector3 lower, Vector3 upper)
        {
            Vector3 b = default;
            b.X = b3ClampFloat(a.X, lower.X, upper.X);
            b.Y = b3ClampFloat(a.Y, lower.Y, upper.Y);
            b.Z = b3ClampFloat(a.Z, lower.Z, upper.Z);
            return b;
        }

        /// <summary>
        /// Create a safe scaling value for scaling collision. This allows
        /// negative scale, but keeps scale sufficiently far from zero.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3SafeScale(Vector3 a)
        {
            Vector3 absScale = b3Abs(a);
            Vector3 minScale = new Vector3(B3_MIN_SCALE, B3_MIN_SCALE, B3_MIN_SCALE);
            Vector3 safeScale = b3Mul(b3Sign(a), b3Max(absScale, minScale));
            return safeScale;
        }

        /// <summary>
        /// Does the supplied quaternion have unit length?
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsNormalizedQuat(B3Quat q)
        {
            float qq = q.v.X * q.v.X + q.v.Y * q.v.Y + q.v.Z * q.v.Z + q.s * q.s;
            return 1.0f - 20.0f * FLT_EPSILON < qq && qq < 1.0f + 20.0f * FLT_EPSILON;
        }

        /// <summary>
        /// Rotate a vector.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3RotateVector(B3Quat q, Vector3 v)
        {
            // v + 2 * cross(q.v, cross(q.v, v) + q.s * v)
            // B3_ASSERT( b3IsNormalizedQuat( q ) );
            Vector3 t1 = b3Cross(q.v, v);
            Vector3 t2 = b3MulAdd(t1, q.s, v);
            Vector3 t3 = b3Cross(q.v, t2);
            return b3MulAdd(v, 2.0f, t3);
        }

        /// <summary>
        /// Inverse rotate a vector.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3InvRotateVector(B3Quat q, Vector3 v)
        {
            // v + 2 * cross(q.v, cross(q.v, v) - q.s * v)
            // B3_ASSERT( b3IsNormalizedQuat( q ) );
            Vector3 t1 = b3Cross(q.v, v);
            Vector3 t2 = b3MulSub(t1, q.s, v);
            Vector3 t3 = b3Cross(q.v, t2);
            return b3MulAdd(v, 2.0f, t3);
        }

        /// <summary>
        /// Compute dot product of two quaternions. Useful for polarity tests.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3DotQuat(B3Quat a, B3Quat b)
        {
            return a.v.X * b.v.X + a.v.Y * b.v.Y + a.v.Z * b.v.Z + a.s * b.s;
        }

        /// <summary>
        /// Multiply two quaternions.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3MulQuat(B3Quat q1, B3Quat q2)
        {
            Vector3 t1 = b3Cross(q1.v, q2.v);
            Vector3 t2 = b3MulAdd(t1, q1.s, q2.v);
            Vector3 t3 = b3MulAdd(t2, q2.s, q1.v);
            B3Quat q = new B3Quat { v = t3, s = q1.s * q2.s - b3Dot(q1.v, q2.v) };
            return q;
        }

        /// <summary>
        /// Compute a relative quaternion.
        /// inv(q1) * q2
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3InvMulQuat(B3Quat q1, B3Quat q2)
        {
            Vector3 t1 = b3Cross(q2.v, q1.v);
            Vector3 t2 = b3MulAdd(t1, q1.s, q2.v);
            Vector3 t3 = b3MulSub(t2, q2.s, q1.v);
            B3Quat q = new B3Quat { v = t3, s = q1.s * q2.s + b3Dot(q1.v, q2.v) };
            return q;
        }

        /// <summary>
        /// Quaternion conjugate (cheap inverse).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3Conjugate(B3Quat q)
        {
            return new B3Quat { v = new Vector3(-q.v.X, -q.v.Y, -q.v.Z), s = q.s };
        }

        /// <summary>
        /// Component-wise quaternion negation.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3NegateQuat(B3Quat q)
        {
            return new B3Quat { v = new Vector3(-q.v.X, -q.v.Y, -q.v.Z), s = -q.s };
        }

        /// <summary>
        /// Normalize a quaternion.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3NormalizeQuat(B3Quat q)
        {
            float lengthSq = b3DotQuat(q, q);
            if (lengthSq > 1000.0f * FLT_MIN)
            {
                float s = 1.0f / MathF.Sqrt(lengthSq);
                B3Quat qn = new B3Quat { v = new Vector3(s * q.v.X, s * q.v.Y, s * q.v.Z), s = s * q.s };
                return qn;
            }

            return b3Quat_identity;
        }

        /// <summary>
        /// Make a quaternion that is equivalent to rotating around an axis by a specified angle.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3MakeQuatFromAxisAngle(Vector3 axis, float radians)
        {
            B3_ASSERT(b3IsNormalized(axis));
            B3CosSin cs = b3ComputeCosSin(0.5f * radians);
            B3Quat q = new B3Quat { v = new Vector3(cs.sine * axis.X, cs.sine * axis.Y, cs.sine * axis.Z), s = cs.cosine };
            return q;
        }

        /// <summary>
        /// Get the axis and angle from a quaternion. Assumes the quaternion is normalized.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3GetAxisAngle(ref float radians, B3Quat q)
        {
            float length = MathF.Sqrt(q.v.X * q.v.X + q.v.Y * q.v.Y + q.v.Z * q.v.Z);
            radians = 2.0f * b3Atan2(length, q.s);
            if (length > 0.0f)
            {
                float invLength = 1.0f / length;
                Vector3 axis = new Vector3(invLength * q.v.X, invLength * q.v.Y, invLength * q.v.Z);
                return axis;
            }

            return b3Vec3_zero;
        }

        /// <summary>
        /// Get the angle for a quaternion in radians
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetQuatAngle(B3Quat q)
        {
            float length = MathF.Sqrt(q.v.X * q.v.X + q.v.Y * q.v.Y + q.v.Z * q.v.Z);
            return 2.0f * b3Atan2(length, q.s);
        }

        /// <summary>
        /// Twist angle around the z-axis, used for twist limit and revolute angle limit
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetTwistAngle(B3Quat q)
        {
            // Account for polarity to keep the twist angle in range.
            // This is simpler than asking the user to check polarity or unwinding.
            float twist = q.s < 0.0f ? b3Atan2(-q.v.Z, -q.s) : b3Atan2(q.v.Z, q.s);
            twist *= 2.0f;
            B3_ASSERT(-B3_PI <= twist && twist <= B3_PI);
            return twist;
        }

        /// <summary>
        /// Swing angle used for cone limit
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetSwingAngle(B3Quat q)
        {
            // Polarity should not matter because all terms are squared.
            float x = MathF.Sqrt(q.v.Z * q.v.Z + q.s * q.s);
            float y = MathF.Sqrt(q.v.X * q.v.X + q.v.Y * q.v.Y);
            float swing = 2.0f * b3Atan2(y, x);
            B3_ASSERT(0.0f <= swing && swing <= B3_PI);
            return swing;
        }

        /// <summary>
        /// Linearly interpolate and normalize between two quaternions
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3NLerp(B3Quat q1, B3Quat q2, float alpha)
        {
            B3_VALIDATE(0.0f <= alpha && alpha <= 1.0f);
            if (b3DotQuat(q1, q2) < 0.0f)
            {
                q1 = new B3Quat { v = new Vector3(-q1.v.X, -q1.v.Y, -q1.v.Z), s = -q1.s };
            }

            B3Quat q = default;
            q.v = b3Lerp(q1.v, q2.v, alpha);
            q.s = (1.0f - alpha) * q1.s + alpha * q2.s;

            return b3NormalizeQuat(q);
        }

        /// <summary>
        /// Multiply two transforms. If the result is applied to a point p local to frame B,
        /// the transform would first convert p to a point local to frame A, then into a point
        /// in the world frame. This is useful if frame B is a child of frame A.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Transform b3MulTransforms(B3Transform a, B3Transform b)
        {
            B3Transform @out = default;
            @out.p = b3Add(b3RotateVector(a.q, b.p), a.p);
            @out.q = b3MulQuat(a.q, b.q);
            return @out;
        }

        /// <summary>
        /// Creates a transform that converts a local point in frame B to a local point in frame A.
        /// This is useful for transforming points between the local spaces of two frames that are
        /// in world space.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Transform b3InvMulTransforms(B3Transform a, B3Transform b)
        {
            B3Transform @out = default;
            @out.p = b3InvRotateVector(a.q, b3Sub(b.p, a.p));
            @out.q = b3InvMulQuat(a.q, b.q);
            return @out;
        }

        /// <summary>
        /// Get the inverse of a transform.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Transform b3InvertTransform(B3Transform t)
        {
            B3Transform @out = default;
            @out.p = b3InvRotateVector(t.q, b3Neg(t.p));
            @out.q = b3Conjugate(t.q);
            return @out;
        }

        /// <summary>
        /// Transform a point.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3TransformPoint(B3Transform t, Vector3 v)
        {
            Vector3 rv = b3RotateVector(t.q, v);
            return b3Add(rv, t.p);
        }

        /// <summary>
        /// Inverse transform a point.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3InvTransformPoint(B3Transform t, Vector3 v)
        {
            return b3InvRotateVector(t.q, b3Sub(v, t.p));
        }

        /// <summary>
        /// Convert a vector to a world position.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Pos b3ToPos(Vector3 v)
        {
            return new Vector3(v.X, v.Y, v.Z);
        }

        /// <summary>
        /// Lossy conversion of a world position to a float vector.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3ToVec3(B3Pos p)
        {
            return new Vector3(p.X, p.Y, p.Z);
        }

        /// <summary>
        /// Narrow a world coordinate to float, rounding toward negative infinity. Use with
        /// b3RoundUpFloat to build a conservative float box that always contains the double bounds,
        /// where plain rounding far from the origin could clip. nextafterf is an exact IEEE operation,
        /// so this is cross-platform deterministic. With large world mode off this is a plain conversion.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3RoundDownFloat(double x)
        {
            return (float)x;
        }

        /// <summary>
        /// Narrow a world coordinate to float, rounding toward positive infinity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3RoundUpFloat(double x)
        {
            return (float)x;
        }

        /// <summary>
        /// a - b, demoted to float. The primary precision boundary operation.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3SubPos(B3Pos a, B3Pos b)
        {
            return new Vector3((a.X - b.X), (a.Y - b.Y), (a.Z - b.Z));
        }

        /// <summary>
        /// p + d
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Pos b3OffsetPos(B3Pos p, Vector3 d)
        {
            return new Vector3(p.X + d.X, p.Y + d.Y, p.Z + d.Z);
        }

        /// <summary>
        /// World position interpolation for sweeps and sampling.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Pos b3LerpPosition(B3Pos a, B3Pos b, float t)
        {
            return new Vector3((1.0f - t) * a.X + t * b.X, (1.0f - t) * a.Y + t * b.Y, (1.0f - t) * a.Z + t * b.Z);
        }

        /// <summary>
        /// Transform a local point to a world position. Rotation in float, translation in double.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Pos b3TransformWorldPoint(B3WorldTransform t, Vector3 p)
        {
            Vector3 r = b3RotateVector(t.q, p);
            return new Vector3(t.p.X + r.X, t.p.Y + r.Y, t.p.Z + r.Z);
        }

        /// <summary>
        /// Transform a world position to a local point. One double subtraction, then float.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3InvTransformWorldPoint(B3WorldTransform t, B3Pos p)
        {
            Vector3 d = new Vector3((p.X - t.p.X), (p.Y - t.p.Y), (p.Z - t.p.Z));
            return b3InvRotateVector(t.q, d);
        }

        /// <summary>
        /// Compose a world transform with a local transform.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3WorldTransform b3MulWorldTransforms(B3WorldTransform A, B3Transform B)
        {
            B3WorldTransform C = default;
            C.q = b3MulQuat(A.q, B.q);
            Vector3 r = b3RotateVector(A.q, B.p);
            C.p = new Vector3(A.p.X + r.X, A.p.Y + r.Y, A.p.Z + r.Z);
            return C;
        }

        /// <summary>
        /// Relative transform of frame B in frame A. The narrow phase boundary.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Transform b3InvMulWorldTransforms(B3WorldTransform A, B3WorldTransform B)
        {
            B3Transform C = default;
            C.q = b3InvMulQuat(A.q, B.q);
            Vector3 d = new Vector3((B.p.X - A.p.X), (B.p.Y - A.p.Y), (B.p.Z - A.p.Z));
            C.p = b3InvRotateVector(A.q, d);
            return C;
        }

        /// <summary>
        /// Shift a world transform into the frame of a base position.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Transform b3ToRelativeTransform(B3WorldTransform t, B3Pos @base)
        {
            B3Transform r = default;
            r.q = t.q;
            r.p = new Vector3((t.p.X - @base.X), (t.p.Y - @base.Y), (t.p.Z - @base.Z));
            return r;
        }

        /// <summary>
        /// Promote a float transform to a world transform. Lossless.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3WorldTransform b3MakeWorldTransform(B3Transform t)
        {
            B3WorldTransform w = default;
            w.p = b3ToPos(t.p);
            w.q = t.q;
            return w;
        }

        /// <summary>
        /// Translate a local AABB by a world position, rounding outward so the single precision box
        /// encloses the double precision box. Far from the origin a plain conversion could clip a
        /// shape out of its own box.
        /// In single precision mode the the rounding is a no-op.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3OffsetAABB(B3AABB localBox, B3Pos origin)
        {
            B3AABB @out = default;
            @out.lowerBound.X = b3RoundDownFloat(origin.X + localBox.lowerBound.X);
            @out.lowerBound.Y = b3RoundDownFloat(origin.Y + localBox.lowerBound.Y);
            @out.lowerBound.Z = b3RoundDownFloat(origin.Z + localBox.lowerBound.Z);
            @out.upperBound.X = b3RoundUpFloat(origin.X + localBox.upperBound.X);
            @out.upperBound.Y = b3RoundUpFloat(origin.Y + localBox.upperBound.Y);
            @out.upperBound.Z = b3RoundUpFloat(origin.Z + localBox.upperBound.Z);
            return @out;
        }

        /// <summary>
        /// Compute the determinant of a 3-by-3 matrix.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Det(B3Matrix3 m)
        {
            return b3Dot(m.cx, b3Cross(m.cy, m.cz));
        }

        /// <summary>
        /// Multiply a matrix times a column vector.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3MulMV(B3Matrix3 m, Vector3 a)
        {
            Vector3 b = new Vector3(m.cx.X * a.X + m.cy.X * a.Y + m.cz.X * a.Z, m.cx.Y * a.X + m.cy.Y * a.Y + m.cz.Y * a.Z, m.cx.Z * a.X + m.cy.Z * a.Y + m.cz.Z * a.Z);
            return b;
        }

        /// <summary>
        /// Negate a matrix.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3NegateMat3(B3Matrix3 a)
        {
            return new B3Matrix3
            {
                cx = new Vector3(-a.cx.X, -a.cx.Y, -a.cx.Z),
                cy = new Vector3(-a.cy.X, -a.cy.Y, -a.cy.Z),
                cz = new Vector3(-a.cz.X, -a.cz.Y, -a.cz.Z),
            };
        }

        /// <summary>
        /// Matrix addition.
        /// @return a + b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3AddMM(B3Matrix3 a, B3Matrix3 b)
        {
            return new B3Matrix3
            {
                cx = new Vector3(a.cx.X + b.cx.X, a.cx.Y + b.cx.Y, a.cx.Z + b.cx.Z),
                cy = new Vector3(a.cy.X + b.cy.X, a.cy.Y + b.cy.Y, a.cy.Z + b.cy.Z),
                cz = new Vector3(a.cz.X + b.cz.X, a.cz.Y + b.cz.Y, a.cz.Z + b.cz.Z),
            };
        }

        /// <summary>
        /// Matrix subtraction.
        /// @return a - b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3SubMM(B3Matrix3 a, B3Matrix3 b)
        {
            return new B3Matrix3
            {
                cx = new Vector3(a.cx.X - b.cx.X, a.cx.Y - b.cx.Y, a.cx.Z - b.cx.Z),
                cy = new Vector3(a.cy.X - b.cy.X, a.cy.Y - b.cy.Y, a.cy.Z - b.cy.Z),
                cz = new Vector3(a.cz.X - b.cz.X, a.cz.Y - b.cz.Y, a.cz.Z - b.cz.Z),
            };
        }

        /// <summary>
        /// Multiply a matrix by a scalar, component-wise.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3MulSM(float s, B3Matrix3 a)
        {
            return new B3Matrix3
            {
                cx = new Vector3(s * a.cx.X, s * a.cx.Y, s * a.cx.Z),
                cy = new Vector3(s * a.cy.X, s * a.cy.Y, s * a.cy.Z),
                cz = new Vector3(s * a.cz.X, s * a.cz.Y, s * a.cz.Z),
            };
        }

        /// <summary>
        /// Matrix multiplication.
        /// @return a * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3MulMM(B3Matrix3 a, B3Matrix3 b)
        {
            B3Matrix3 @out = default;
            @out.cx = b3MulMV(a, b.cx);
            @out.cy = b3MulMV(a, b.cy);
            @out.cz = b3MulMV(a, b.cz);
            return @out;
        }

        /// <summary>
        /// Matrix transpose.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3Transpose(B3Matrix3 m)
        {
            B3Matrix3 @out = default;
            @out.cx = new Vector3(m.cx.X, m.cy.X, m.cz.X);
            @out.cy = new Vector3(m.cx.Y, m.cy.Y, m.cz.Y);
            @out.cz = new Vector3(m.cx.Z, m.cy.Z, m.cz.Z);

            return @out;
        }

        /// <summary>
        /// General matrix inverse.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3InvertMatrix(B3Matrix3 m)
        {
            float det = b3Det(m);
            if (b3AbsFloat(det) > 1000.0f * FLT_MIN)
            {
                float invDet = 1.0f / det;
                B3Matrix3 @out = default;
                @out.cx = b3MulSV(invDet, b3Cross(m.cy, m.cz));
                @out.cy = b3MulSV(invDet, b3Cross(m.cz, m.cx));
                @out.cz = b3MulSV(invDet, b3Cross(m.cx, m.cy));

                return b3Transpose(@out);
            }

            return b3Mat3_zero;
        }

        /// <summary>
        /// Solve a matrix equation.
        /// @return inv(m) * a
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Solve3(B3Matrix3 m, Vector3 a)
        {
            float det = b3Det(m);
            if (b3AbsFloat(det) > 1000.0f * FLT_MIN)
            {
                float invDet = 1.0f / det;
                B3Matrix3 s = default;
                s.cx = b3Cross(m.cy, m.cz);
                s.cy = b3Cross(m.cz, m.cx);
                s.cz = b3Cross(m.cx, m.cy);

                Vector3 b = new Vector3(invDet * b3Dot(s.cx, a), invDet * b3Dot(s.cy, a), invDet * b3Dot(s.cz, a));

                return b;
            }

            return b3Vec3_zero;
        }

        /// <summary>
        /// Invert a matrix.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3InvertT(B3Matrix3 m)
        {
            float det = b3Det(m);
            if (b3AbsFloat(det) > 1000.0f * FLT_MIN)
            {
                float invDet = 1.0f / det;
                B3Matrix3 @out = default;
                @out.cx = b3MulSV(invDet, b3Cross(m.cy, m.cz));
                @out.cy = b3MulSV(invDet, b3Cross(m.cz, m.cx));
                @out.cz = b3MulSV(invDet, b3Cross(m.cx, m.cy));
                return @out;
            }

            return b3Mat3_zero;
        }

        /// <summary>
        /// Get the component-wise absolute value of a matrix.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3AbsMatrix3(B3Matrix3 m)
        {
            B3Matrix3 @out = default;
            @out.cx = b3Abs(m.cx);
            @out.cy = b3Abs(m.cy);
            @out.cz = b3Abs(m.cz);

            return @out;
        }

        /// <summary>
        /// Make a matrix from a quaternion. This is useful if you need to
        /// rotate many vectors.
        /// The force inline improves the performance of b3ShapeDistance.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3MakeMatrixFromQuat(B3Quat q)
        {
            float xx = q.v.X * q.v.X;
            float yy = q.v.Y * q.v.Y;
            float zz = q.v.Z * q.v.Z;
            float xy = q.v.X * q.v.Y;
            float xz = q.v.X * q.v.Z;
            float xw = q.v.X * q.s;
            float yz = q.v.Y * q.v.Z;
            float yw = q.v.Y * q.s;
            float zw = q.v.Z * q.s;

            return new B3Matrix3
            {
                cx = new Vector3(1.0f - 2.0f * (yy + zz), 2.0f * (xy + zw), 2.0f * (xz - yw)),
                cy = new Vector3(2.0f * (xy - zw), 1.0f - 2.0f * (xx + zz), 2.0f * (yz + xw)),
                cz = new Vector3(2.0f * (xz + yw), 2.0f * (yz - xw), 1.0f - 2.0f * (xx + yy)),
            };
        }

        /// <summary>
        /// Get the AABB of a point cloud.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3MakeAABB(ReadOnlySpan<Vector3> points, int count, float radius)
        {
            B3_ASSERT(count > 0);
            B3AABB a = new B3AABB { lowerBound = points[0], upperBound = points[0] };
            for (int i = 1; i < count; ++i)
            {
                a.lowerBound = b3Min(a.lowerBound, points[i]);
                a.upperBound = b3Max(a.upperBound, points[i]);
            }

            Vector3 r = new Vector3(radius, radius, radius);
            a.lowerBound = b3Sub(a.lowerBound, r);
            a.upperBound = b3Add(a.upperBound, r);

            return a;
        }

        /// <summary>
        /// Does a fully contain b?
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AABB_Contains(B3AABB a, B3AABB b)
        {
            if (a.lowerBound.X > b.lowerBound.X || b.upperBound.X > a.upperBound.X)
            {
                return false;
            }
            if (a.lowerBound.Y > b.lowerBound.Y || b.upperBound.Y > a.upperBound.Y)
            {
                return false;
            }
            if (a.lowerBound.Z > b.lowerBound.Z || b.upperBound.Z > a.upperBound.Z)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Get the surface area of an axis-aligned bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3AABB_Area(B3AABB a)
        {
            Vector3 delta = b3Sub(a.upperBound, a.lowerBound);
            return 2.0f * (delta.X * delta.Y + delta.Y * delta.Z + delta.Z * delta.X);
        }

        /// <summary>
        /// Get the center of an axis-aligned bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3AABB_Center(B3AABB a)
        {
            return b3MulSV(0.5f, b3Add(a.upperBound, a.lowerBound));
        }

        /// <summary>
        /// Get the extents (half-widths) of an axis-aligned bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3AABB_Extents(B3AABB a)
        {
            return b3MulSV(0.5f, b3Sub(a.upperBound, a.lowerBound));
        }

        /// <summary>
        /// Get the union of two axis-aligned bounding boxes.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3AABB_Union(B3AABB a, B3AABB b)
        {
            B3AABB @out = default;
            @out.lowerBound = b3Min(a.lowerBound, b.lowerBound);
            @out.upperBound = b3Max(a.upperBound, b.upperBound);
            return @out;
        }

        /// <summary>
        /// Add uniform padding to an axis-aligned bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3AABB_Inflate(B3AABB a, float extension)
        {
            Vector3 radius = new Vector3(extension, extension, extension);

            B3AABB @out = default;
            @out.lowerBound = b3Sub(a.lowerBound, radius);
            @out.upperBound = b3Add(a.upperBound, radius);
            return @out;
        }

        /// <summary>
        /// Do two axis-aligned boxes overlap?
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3AABB_Overlaps(B3AABB a, B3AABB b)
        {
            // No intersection if separated along one axis
            if (a.upperBound.X < b.lowerBound.X || a.lowerBound.X > b.upperBound.X)
            {
                return false;
            }
            if (a.upperBound.Y < b.lowerBound.Y || a.lowerBound.Y > b.upperBound.Y)
            {
                return false;
            }
            if (a.upperBound.Z < b.lowerBound.Z || a.lowerBound.Z > b.upperBound.Z)
            {
                return false;
            }

            // Overlapping on all axis means bounds are intersecting
            return true;
        }

        /// <summary>
        /// Transform an axis-aligned bounding box. This can create a larger box
        /// than if you recomputed the AABB of the original shape with the transform
        /// applied.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3AABB_Transform(B3Transform transform, B3AABB a)
        {
            Vector3 center = b3TransformPoint(transform, b3AABB_Center(a));
            B3Matrix3 m = b3MakeMatrixFromQuat(transform.q);
            Vector3 extent = b3MulMV(b3AbsMatrix3(m), b3AABB_Extents(a));
            B3AABB @out = new B3AABB { lowerBound = b3Sub(center, extent), upperBound = b3Add(center, extent) };
            return @out;
        }

        /// <summary>
        /// Get the closest point on an axis-aligned bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3ClosestPointToAABB(Vector3 point, B3AABB a)
        {
            return b3Clamp(point, a.lowerBound, a.upperBound);
        }

        /// <summary>
        /// One-dimensional mass-spring-damper simulation. Returns the new velocity given the position and
        /// time step. You can then compute the new position using:
        /// position += timeStep * newVelocity
        /// This drives towards a zero position. By using implicit integration we get a stable solution that
        /// doesn't require transcendental functions.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3SpringDamper(float hertz, float dampingRatio, float position, float velocity, float timeStep)
        {
            float omega = 2.0f * B3_PI * hertz;
            float omegaH = omega * timeStep;
            return (velocity - omega * omegaH * position) / (1.0f + 2.0f * dampingRatio * omegaH + omegaH * omegaH);
        }

        /// <summary>
        /// Align up to 8 byte alignment.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong b3AlignUp8(ulong x)
        {
            return (x + 7) & ~7ul;
        }

        /// <summary>
        /// https://en.wikipedia.org/wiki/Floor_and_ceiling_functions
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3CeilingInt(int numerator, int denominator)
        {
            B3_VALIDATE(denominator > 0);
            return (numerator + denominator - 1) / denominator;
        }

        /// <summary>
        /// Assumes denominator == 2^exponent
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3CeilingPow2(int numerator, int denominator, int exponent)
        {
            B3_VALIDATE(exponent > 0 && (denominator == 1 << exponent));
            return (numerator + denominator - 1) >> exponent;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Dot2(Vector2 v1, Vector2 v2)
        {
            return v1.X * v2.X + v1.Y * v2.Y;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Length2(Vector2 v)
        {
            return MathF.Sqrt(b3Dot2(v, v));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3LengthSquared2(Vector2 v)
        {
            return b3Dot2(v, v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3MinVec2(Vector2 v1, Vector2 v2)
        {
            Vector2 v = default;
            v.X = b3MinFloat(v1.X, v2.X);
            v.Y = b3MinFloat(v1.Y, v2.Y);
            return v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3MaxVec2(Vector2 v1, Vector2 v2)
        {
            Vector2 v = default;
            v.X = b3MaxFloat(v1.X, v2.X);
            v.Y = b3MaxFloat(v1.Y, v2.Y);
            return v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void b3Store(Span<float> dst, Vector3 src)
        {
            dst[0] = src.X;
            dst[1] = src.Y;
            dst[2] = src.Z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3ClampLength(Vector3 v, float maxLength)
        {
            float lengthSq = b3LengthSquared(v);
            if (lengthSq <= maxLength * maxLength)
            {
                return v;
            }

            float length = MathF.Sqrt(lengthSq);
            return b3MulSV(maxLength / length, v);
        }

        /// <summary>
        /// Assume v is a unit vector
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3ArbitraryPerp(Vector3 v)
        {
            // Suppose vector a has all equal components and is a unit vector: a = (s, s, s)
            // Then 3*s*s = 1, s = sqrt(1/3) = 0.57735. This means that at least one component
            // of a unit vector must be greater or equal to 0.57735.
            Vector3 p = default;
            if (v.X < -0.5f || 0.5f < v.X)
            {
                // x is non-zero and it should not go into the x component
                // dot([ay + bz, cx, dx], [x, y, z]) = ayx + bzx + cxy + dzx
                // for the dot product to be zero need: c = -a, d = -b
                float a = 0.67f;
                float b = -0.42f;
                p = new Vector3(a * v.Y + b * v.Z, -a * v.X, -b * v.X);
            }
            else if (v.Y < -0.5f || 0.5f < v.Y)
            {
                // y is non-zero and it should not go into the y component
                // p = [ay, bx + cz, dy]
                // axy + bxy + cyz + dyz = 0
                // b = -a, d = -c
                float a = 0.67f;
                float c = -0.42f;
                p = new Vector3(a * v.Y, -a * v.X + c * v.Z, -c * v.Y);
            }
            else
            {
                // This would trip if the input is not a unit vector
                B3_VALIDATE(v.Z < -0.5f || 0.5f < v.Z);

                // z is non-zero and it should not go into the z component
                // p = [az, bz, cx + dy]
                // axz + byz + cxz + dyz = 0
                // c = -a, d = -b
                float a = 0.67f;
                float b = -0.42f;
                p = new Vector3(a * v.Z, b * v.Z, -a * v.X - b * v.Y);
            }

            B3_VALIDATE(b3LengthSquared(p) > 0.1f);
            B3_VALIDATE(b3AbsFloat(b3Dot(p, v)) < 100.0f * 1.1920929e-07f);

            return b3Normalize(p);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3QuatFromExponentialMap(Vector3 v)
        {
            // Exponential map (Grassia)
            float threshold = 0.018581361f;

            float angle = b3Length(v);
            if (angle < threshold)
            {
                // Taylor expansion
                B3Quat @out = default;
                @out.v = b3MulSV(0.5f + angle * angle / 48.0f, v);
                @out.s = b3Cos(0.5f * angle);

                return @out;
            }

            return b3MakeQuatFromAxisAngle(b3MulSV(1.0f / angle, v), angle);
        }

        /// <summary>
        /// Integrate rotation from angular velocity
        /// @param q1 initial rotation
        /// @param deltaRotation the angular displacement vector in radians (angular velocity multiplied by the time step)
        /// q2 = q1 + 0.5 * omega * q1
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Quat b3IntegrateRotation(B3Quat q1, Vector3 deltaRotation)
        {
            // https://fgiesen.wordpress.com/2012/08/24/quaternion-differentiation/
            B3Quat qd = new B3Quat { v = b3MulSV(0.5f, deltaRotation), s = 0.0f };
            qd = b3MulQuat(qd, q1);
            B3Quat q2 = new B3Quat { v = b3Add(q1.v, qd.v), s = qd.s + q1.s };
            q2 = b3NormalizeQuat(q2);
            return q2;
        }

        /// <summary>
        /// Pseudo angular velocity from a quaternion target
        /// w = 2 * (target - q) * conj(q)
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3DeltaQuatToRotation(B3Quat q, B3Quat target)
        {
            B3Quat s = q;
            if (b3DotQuat(q, target) < 0.0f)
            {
                // Correct polarity
                s = b3NegateQuat(q);
            }

            B3Quat diff = new B3Quat { v = b3Sub(target.v, s.v), s = target.s - s.s };
            B3Quat product = b3MulQuat(diff, b3Conjugate(s));
            return b3MulSV(2.0f, product.v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3ScalarTripleProduct(Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 d = default;
            d.X = b.Y * c.Z - b.Z * c.Y;
            d.Y = b.Z * c.X - b.X * c.Z;
            d.Z = b.X * c.Y - b.Y * c.X;
            return a.X * d.X + a.Y * d.Y + a.Z * d.Z;
        }

        /// <summary>
        /// Get a value by index. Avoid undefined behavior of code like (&amp;v.x)[2].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetByIndex(Vector3 v, int index)
        {
            B3_VALIDATE(0 <= index && index < 3);
            Span<float> temp = [v.X, v.Y, v.Z];
            return temp[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MajorAxis(Vector3 v)
        {
            return v.X < v.Y ? (v.Y < v.Z ? 2 : 1) : (v.X < v.Z ? 2 : 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3MinElement(Vector3 v)
        {
            return b3MinFloat(v.X, b3MinFloat(v.Y, v.Z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3MaxElement(Vector3 v)
        {
            return b3MaxFloat(v.X, b3MaxFloat(v.Y, v.Z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int b3MaxElementIndex(Vector3 v)
        {
            return v.X < v.Y ? (v.Y < v.Z ? 2 : 1) : (v.X < v.Z ? 2 : 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3Add2(Vector2 a, Vector2 b)
        {
            Vector2 c = new Vector2(a.X + b.X, a.Y + b.Y);
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3Sub2(Vector2 a, Vector2 b)
        {
            Vector2 c = new Vector2(a.X - b.X, a.Y - b.Y);
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3Neg2(Vector2 v)
        {
            Vector2 c = new Vector2(-v.X, -v.Y);
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3MulSV2(float s, Vector2 v)
        {
            Vector2 c = new Vector2(s * v.X, s * v.Y);
            return c;
        }

        /// <summary>
        /// a + s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3MulAdd2(Vector2 a, float s, Vector2 b)
        {
            Vector2 c = new Vector2(a.X + s * b.X, a.Y + s * b.Y);
            return c;
        }

        /// <summary>
        /// a - s * b
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3MulSub2(Vector2 a, float s, Vector2 b)
        {
            Vector2 c = new Vector2(a.X - s * b.X, a.Y - s * b.Y);
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Cross2(Vector2 a, Vector2 b)
        {
            return a.X * b.Y - a.Y * b.X;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3DistanceSquared2(Vector2 a, Vector2 b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            return dx * dx + dy * dy;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3MulMV2(B3Matrix2 m, Vector2 a)
        {
            Vector2 b = new Vector2(m.cx.X * a.X + m.cy.X * a.Y, m.cx.Y * a.X + m.cy.Y * a.Y);
            return b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix2 b3MulMM2(B3Matrix2 m1, B3Matrix2 m2)
        {
            B3Matrix2 @out = default;
            @out.cx = b3MulMV2(m1, m2.cx);
            @out.cy = b3MulMV2(m1, m2.cy);
            return @out;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3Det2(B3Matrix2 m)
        {
            return m.cx.X * m.cy.Y - m.cx.Y * m.cy.X;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix2 b3Invert2(B3Matrix2 m)
        {
            float det = b3Det2(m);
            if (b3AbsFloat(det) > 1000.0f * FLT_MIN)
            {
                float invDet = 1.0f / det;
                return new B3Matrix2
                {
                    cx = new Vector2(invDet * m.cy.Y, -invDet * m.cx.Y),
                    cy = new Vector2(-invDet * m.cy.X, invDet * m.cx.X),
                };
            }

            return new B3Matrix2 { cx = Vector2.Zero, cy = Vector2.Zero };
        }

        /// <summary>
        /// Assumes positive semi-definite
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 b3Solve2(B3Matrix2 m, Vector2 b)
        {
            float det = b3Det2(m);
            if (det > 1000.0f * FLT_MIN)
            {
                float invDet = 1.0f / det;
                return new Vector2(invDet * m.cy.Y * b.X - invDet * m.cy.X * b.Y, -invDet * m.cx.Y * b.X + invDet * m.cx.X * b.Y);
            }

            return Vector2.Zero;
        }

        /// <summary>
        /// Convenience function: s * a + t * b + u * c
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3Blend3(float s, Vector3 a, float t, Vector3 b, float u, Vector3 c)
        {
            Vector3 d = new Vector3(s * a.X + t * b.X + u * c.X, s * a.Y + t * b.Y + u * c.Y, s * a.Z + t * b.Z + u * c.Z);
            return d;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3ModifiedCross(Vector3 a, Vector3 b)
        {
            Vector3 c = default;
            c.X = a.Y * b.Z + a.Z * b.Y;
            c.Y = a.Z * b.X + a.X * b.Z;
            c.Z = a.X * b.Y + a.Y * b.X;
            return c;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3MakeDiagonalMatrix(float a, float b, float c)
        {
            return new B3Matrix3
            {
                cx = new Vector3(a, 0.0f, 0.0f),
                cy = new Vector3(0.0f, b, 0.0f),
                cz = new Vector3(0.0f, 0.0f, c),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Plane b3NormalizePlane(B3Plane plane)
        {
            float invLength = 1.0f / b3Length(plane.normal);
            return new B3Plane { normal = b3MulSV(invLength, plane.normal), offset = invLength * plane.offset };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Plane b3MakePlaneFromNormalAndPoint(Vector3 normal, Vector3 point)
        {
            return new B3Plane { normal = normal, offset = b3Dot(normal, point) };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Plane b3MakePlaneFromPoints(Vector3 point1, Vector3 point2, Vector3 point3)
        {
            B3Plane plane = default;
            plane.normal = b3Cross(b3Sub(point2, point1), b3Sub(point3, point1));
            plane.normal = b3Normalize(plane.normal);
            plane.offset = b3Dot(plane.normal, point1);
            return plane;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 b3MakeNormalFromPoints(Vector3 point1, Vector3 point2, Vector3 point3)
        {
            Vector3 normal = b3Cross(b3Sub(point2, point1), b3Sub(point3, point1));
            return b3Normalize(normal);
        }

        /// <summary>
        /// normal2 = q * normal1
        /// offset2 = dot(normal2, p) + offset1
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Plane b3TransformPlane(B3Transform transform, B3Plane plane)
        {
            Vector3 normal = b3RotateVector(transform.q, plane.normal);
            return new B3Plane { normal = normal, offset = plane.offset + b3Dot(normal, transform.p) };
        }

        /// <summary>
        /// Signed separation of a point from a plane
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3PlaneSeparation(B3Plane plane, Vector3 point)
        {
            return b3Dot(plane.normal, point) - plane.offset;
        }

        /// <summary>
        /// Negative if p is below the triangle v1-v2-v3
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3SignedVolume(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 p)
        {
            Vector3 e1 = b3Sub(v2, v1);
            Vector3 e2 = b3Sub(v3, v1);
            Vector3 n = b3Cross(e1, e2);
            return b3Dot(n, b3Sub(p, v1));
        }

        /// <summary>
        /// todo eliminate this
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool b3IsWithinSegments(in B3SegmentDistanceResult result)
        {
            return (0.0f <= result.fraction1 && result.fraction1 <= 1.0f) && (0.0f <= result.fraction2 && result.fraction2 <= 1.0f);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3RotateInertia(B3Quat q, B3Matrix3 centralInertia)
        {
            B3Matrix3 rotationMatrix = b3MakeMatrixFromQuat(q);
            B3Matrix3 inertia = b3MulMM(rotationMatrix, b3MulMM(centralInertia, b3Transpose(rotationMatrix)));
            return inertia;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Matrix3 b3TransformInertia(B3Transform transform, B3Matrix3 centralInertia, float mass)
        {
            B3Matrix3 inertia = b3RotateInertia(transform.q, centralInertia);
            inertia = b3AddMM(inertia, b3Steiner(mass, transform.p));
            return inertia;
        }

        /// <summary>
        /// Add a point to an AABB.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3AABB b3AABB_AddPoint(B3AABB a, Vector3 point)
        {
            return new B3AABB { lowerBound = b3Min(a.lowerBound, point), upperBound = b3Max(a.upperBound, point) };
        }

        /// <summary>
        /// Is this a valid number? Not NaN or infinity.
        /// </summary>
        public static bool b3IsValidFloat(float a)
        {
            if (float.IsNaN(a))
            {
                return false;
            }

            if (((float.IsInfinity(a) ? 1 : 0) == (256 | 1024)))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Is this a valid vector? Not NaN or infinity.
        /// </summary>
        public static bool b3IsValidVec3(Vector3 a)
        {
            if (float.IsNaN(a.X) || float.IsNaN(a.Y) || float.IsNaN(a.Z))
            {
                return false;
            }

            if (((float.IsInfinity(a.X) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(a.Y) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(a.Z) ? 1 : 0) == (256 | 1024)))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Is this a valid quaternion? Not NaN or infinity. Is normalized.
        /// </summary>
        public static bool b3IsValidQuat(B3Quat a)
        {
            if (float.IsNaN(a.v.X) || float.IsNaN(a.v.Y) || float.IsNaN(a.v.Z) || float.IsNaN(a.s))
            {
                return false;
            }

            if (((float.IsInfinity(a.v.X) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(a.v.Y) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(a.v.Z) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(a.s) ? 1 : 0) == (256 | 1024)))
            {
                return false;
            }

            return b3IsNormalizedQuat(a);
        }

        /// <summary>
        /// Is this a valid transform? Not NaN or infinity. Is normalized.
        /// </summary>
        public static bool b3IsValidTransform(B3Transform a)
        {
            return b3IsValidVec3(a.p) && b3IsValidQuat(a.q);
        }

        /// <summary>
        /// Is this a valid matrix? Not NaN or infinity.
        /// </summary>
        public static bool b3IsValidMatrix3(B3Matrix3 a)
        {
            return b3IsValidVec3(a.cx) && b3IsValidVec3(a.cy) && b3IsValidVec3(a.cz);
        }

        /// <summary>
        /// Is this a valid bounding box? Not Nan or infinity. Upper bound greater than or equal to lower bound.
        /// </summary>
        public static bool b3IsValidAABB(B3AABB a)
        {
            if (b3IsValidVec3(a.lowerBound) == false)
            {
                return false;
            }

            if (b3IsValidVec3(a.upperBound) == false)
            {
                return false;
            }

            if (a.lowerBound.X > a.upperBound.X)
            {
                return false;
            }

            if (a.lowerBound.Y > a.upperBound.Y)
            {
                return false;
            }

            if (a.lowerBound.Z > a.upperBound.Z)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Is this AABB reasonably close to the origin? See B3_HUGE.
        /// </summary>
        public static bool b3IsBoundedAABB(B3AABB a)
        {
            if (a.lowerBound.X < -B3_HUGE || a.lowerBound.Y < -B3_HUGE || a.lowerBound.Z < -B3_HUGE)
            {
                return false;
            }

            if (a.upperBound.X > B3_HUGE || a.upperBound.Y > B3_HUGE || a.upperBound.Z > B3_HUGE)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Is this AABB valid and reasonable?
        /// </summary>
        public static bool b3IsSaneAABB(B3AABB a)
        {
            if (b3IsValidAABB(a) == false)
            {
                return false;
            }

            if (a.lowerBound.X < -B3_HUGE || a.lowerBound.Y < -B3_HUGE || a.lowerBound.Z < -B3_HUGE)
            {
                return false;
            }

            if (a.upperBound.X > B3_HUGE || a.upperBound.Y > B3_HUGE || a.upperBound.Z > B3_HUGE)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Is this a valid plane? Normal is a unit vector. Not Nan or infinity.
        /// </summary>
        public static bool b3IsValidPlane(B3Plane a)
        {
            if (b3IsValidVec3(a.normal) == false)
            {
                return false;
            }

            if (b3IsNormalized(a.normal) == false)
            {
                return false;
            }

            return b3IsValidFloat(a.offset);
        }

        /// <summary>
        /// Is this a valid world position? Not NaN or infinity.
        /// </summary>
        public static bool b3IsValidPosition(B3Pos p)
        {
            if (float.IsNaN(p.X) || float.IsNaN(p.Y) || float.IsNaN(p.Z))
            {
                return false;
            }

            if (((float.IsInfinity(p.X) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(p.Y) ? 1 : 0) == (256 | 1024)) || ((float.IsInfinity(p.Z) ? 1 : 0) == (256 | 1024)))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Is this a valid world transform? Not NaN or infinity. Rotation is normalized.
        /// </summary>
        public static bool b3IsValidWorldTransform(B3WorldTransform t)
        {
            return b3IsValidPosition(t.p) && b3IsValidQuat(t.q);
        }

        /// <summary>
        /// Compute the cosine and sine of an angle in radians. Implemented
        /// for cross-platform determinism.
        /// </summary>
        public static B3CosSin b3ComputeCosSin(float radians)
        {
            float x = b3UnwindAngle(radians);
            float pi2 = B3_PI * B3_PI;

            // cosine needs angle in [-pi/2, pi/2]
            float c = 0.0f;
            if (x < -0.5f * B3_PI)
            {
                float y = x + B3_PI;
                float y2 = y * y;
                c = -(pi2 - 4.0f * y2) / (pi2 + y2);
            }
            else if (x > 0.5f * B3_PI)
            {
                float y = x - B3_PI;
                float y2 = y * y;
                c = -(pi2 - 4.0f * y2) / (pi2 + y2);
            }
            else
            {
                float y2 = x * x;
                c = (pi2 - 4.0f * y2) / (pi2 + y2);
            }

            // sine needs angle in [0, pi]
            float s = 0.0f;
            if (x < 0.0f)
            {
                float y = x + B3_PI;
                s = -16.0f * y * (B3_PI - y) / (5.0f * pi2 - 4.0f * y * (B3_PI - y));
            }
            else
            {
                s = 16.0f * x * (B3_PI - x) / (5.0f * pi2 - 4.0f * x * (B3_PI - x));
            }

            float mag = MathF.Sqrt(s * s + c * c);
            float invMag = mag > 0.0f ? 1.0f / mag : 0.0f;
            B3CosSin cs = new B3CosSin { cosine = c * invMag, sine = s * invMag };
            return cs;
        }

        /// <summary>
        /// Extract a quaternion from a rotation matrix.
        /// </summary>
        public static B3Quat b3MakeQuatFromMatrix(in B3Matrix3 m)
        {
            Vector3 c1 = m.cx;
            Vector3 c2 = m.cy;
            Vector3 c3 = m.cz;

            B3Quat q = default;

            float trace = m.cx.X + m.cy.Y + m.cz.Z;
            if (trace >= 0.0f)
            {
                q.v.X = c2.Z - c3.Y;
                q.v.Y = c3.X - c1.Z;
                q.v.Z = c1.Y - c2.X;
                q.s = trace + 1.0f;
            }
            else
            {
                if (c1.X > c2.Y && c1.X > c3.Z)
                {
                    q.v.X = c1.X - c2.Y - c3.Z + 1.0f;
                    q.v.Y = c2.X + c1.Y;
                    q.v.Z = c3.X + c1.Z;
                    q.s = c2.Z - c3.Y;
                }
                else if (c2.Y > c3.Z)
                {
                    q.v.X = c1.Y + c2.X;
                    q.v.Y = c2.Y - c3.Z - c1.X + 1.0f;
                    q.v.Z = c3.Y + c2.Z;
                    q.s = c3.X - c1.Z;
                }
                else
                {
                    q.v.X = c1.Z + c3.X;
                    q.v.Y = c2.Z + c3.Y;
                    q.v.Z = c3.Z - c1.X - c2.Y + 1.0f;
                    q.s = c1.Y - c2.X;
                }
            }

            // The algorithm is simplified and made more accurate by normalizing at the end
            return b3NormalizeQuat(q);
        }

        /// <summary>
        /// Find a quaternion that rotates one vector to another.
        /// </summary>
        public static B3Quat b3ComputeQuatBetweenUnitVectors(Vector3 v1, Vector3 v2)
        {
            B3_ASSERT(b3IsNormalized(v1));
            B3_ASSERT(b3IsNormalized(v2));

            B3Quat @out = default;

            Vector3 m = b3Lerp(v1, v2, 0.5f);
            float tolerance = 100.0f * FLT_EPSILON;
            if (b3LengthSquared(m) > tolerance * tolerance)
            {
                @out.v = b3Cross(v1, m);
                @out.s = b3Dot(v1, m);
            }
            else
            {
                // Anti-parallel: Use a perpendicular vector
                if (b3AbsFloat(v1.X) > 0.5f)
                {
                    @out.v.X = v1.Y;
                    @out.v.Y = -v1.X;
                    @out.v.Z = 0.0f;
                }
                else
                {
                    @out.v.X = 0.0f;
                    @out.v.Y = v1.Z;
                    @out.v.Z = -v1.Y;
                }

                @out.s = 0.0f;
            }

            // The algorithm is simplified and made more accurate by normalizing at the end
            return b3NormalizeQuat(@out);
        }

        /// <summary>
        /// Compute the closest points on two infinite lines.
        /// </summary>
        public static B3SegmentDistanceResult b3LineDistance(Vector3 p1, Vector3 d1, Vector3 p2, Vector3 d2)
        {
            B3SegmentDistanceResult result = default;

            // Solve A*x = b
            float a11 = b3Dot(d1, d1);
            float a12 = -b3Dot(d1, d2);
            float a21 = b3Dot(d2, d1);
            float a22 = -b3Dot(d2, d2);

            Vector3 w = b3Sub(p1, p2);
            float b1 = -b3Dot(d1, w);
            float b2 = -b3Dot(d2, w);

            float det = a11 * a22 - a12 * a21;
            if (det * det < 1000.0f * FLT_MIN)
            {
                // Lines are parallel - project p2 onto line L1: x1 = p1 + s1 * d1
                float s12 = b3Dot(b3Sub(p2, p1), d1) / b3Dot(d1, d1);
                float s22 = 0.0f;

                result.point1 = b3MulAdd(p1, s12, d1);
                result.fraction1 = s12;
                result.point2 = b3MulAdd(p2, s22, d2);
                result.fraction2 = s22;

                return result;
            }

            float s1 = (a22 * b1 - a12 * b2) / det;
            float s2 = (a11 * b2 - a21 * b1) / det;

            result.point1 = b3MulAdd(p1, s1, d1);
            result.fraction1 = s1;
            result.point2 = b3MulAdd(p2, s2, d2);
            result.fraction2 = s2;
            return result;
        }

        /// <summary>
        /// Compute the closest points on two line segments.
        /// </summary>
        public static B3SegmentDistanceResult b3SegmentDistance(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2)
        {
            B3SegmentDistanceResult result = default;

            Vector3 d1 = b3Sub(q1, p1);
            Vector3 d2 = b3Sub(q2, p2);
            Vector3 r = b3Sub(p1, p2);

            float a = b3Dot(d1, d1);
            float b = b3Dot(d1, d2);
            float c = b3Dot(d1, r);
            float e = b3Dot(d2, d2);
            float f = b3Dot(d2, r);

            // Check if one of the segments degenerates into a point
            if (a < 100.0f * FLT_EPSILON && e < 100.0f * FLT_EPSILON)
            {
                // Both segments degenerate into points
                result.point1 = p1;
                result.fraction1 = 0.0f;
                result.point2 = p2;
                result.fraction2 = 0.0f;

                return result;
            }

            if (a < 100.0f * FLT_EPSILON)
            {
                // First segment degenerates into a point
                float s22 = b3ClampFloat(f / e, 0.0f, 1.0f);

                result.point1 = p1;
                result.fraction1 = 0.0f;
                result.point2 = b3MulAdd(p2, s22, d2);
                result.fraction2 = s22;

                return result;
            }

            if (e < 100.0f * FLT_EPSILON)
            {
                // Second segment degenerates into a point
                float s12 = b3ClampFloat(-c / a, 0.0f, 1.0f);

                result.point1 = b3MulAdd(p1, s12, d1);
                result.fraction1 = s12;
                result.point2 = p2;
                result.fraction2 = 0.0f;

                return result;
            }

            // Non-degenerate case
            float denom = a * e - b * b;
            float s1 = denom > 1000.0f * FLT_MIN ? b3ClampFloat((b * f - c * e) / denom, 0.0f, 1.0f) : 0.0f;
            float s2 = (b * s1 + f) / e;

            // Clamp lambda2 and recompute lambda1 if necessary
            if (s2 < 0.0f)
            {
                s1 = b3ClampFloat(-c / a, 0.0f, 1.0f);
                s2 = 0.0f;
            }
            else if (s2 > 1.0f)
            {
                s1 = b3ClampFloat((b - c) / a, 0.0f, 1.0f);
                s2 = 1.0f;
            }

            result.point1 = b3MulAdd(p1, s1, d1);
            result.fraction1 = s1;
            result.point2 = b3MulAdd(p2, s2, d2);
            result.fraction2 = s2;

            return result;
        }

        /// <summary>
        /// Compute the closest point on the segment a-b to the target q.
        /// </summary>
        public static Vector3 b3PointToSegmentDistance(Vector3 a, Vector3 b, Vector3 q)
        {
            Vector3 ab = b3Sub(b, a);
            Vector3 aq = b3Sub(q, a);

            float alpha = b3Dot(ab, aq);

            if (alpha <= 0.0f)
            {
                // q projects outside interval [a, b] on the side of a
                return a;
            }
            else
            {
                float denominator = b3Dot(ab, ab);
                if (alpha > denominator)
                {
                    // q projects outside interval [a, b] on the side of b
                    return b;
                }
                else
                {
                    // q projects inside interval [a, b]
                    alpha /= denominator;
                    return b3MulAdd(a, alpha, ab);
                }
            }
        }

        /// <summary>
        /// Real-Time Collision Detection p141.
        /// </summary>
        public static B3TrianglePoint b3ClosestPointOnTriangle(Vector3 a, Vector3 b, Vector3 c, Vector3 p)
        {
            // Check if P lies in vertex region of A
            Vector3 ab = b3Sub(b, a);
            Vector3 ac = b3Sub(c, a);
            Vector3 ap = b3Sub(p, a);

            float d1 = b3Dot(ab, ap);
            float d2 = b3Dot(ac, ap);
            if (d1 <= 0.0f && d2 <= 0.0f)
            {
                return new B3TrianglePoint { point = a, feature = B3TriangleFeature.b3_featureVertex1 };
            }

            // Check if P lies in vertex region of B
            Vector3 bp = b3Sub(p, b);

            float d3 = b3Dot(ab, bp);
            float d4 = b3Dot(ac, bp);
            if (d3 >= 0.0f && d4 <= d3)
            {
                return new B3TrianglePoint { point = b, feature = B3TriangleFeature.b3_featureVertex2 };
            }

            // Check if P lies in edge region AB
            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0.0f && d1 >= 0.0f && d3 <= 0.0f)
            {
                float t = d1 / (d1 - d3);
                return new B3TrianglePoint { point = b3MulAdd(a, t, ab), feature = B3TriangleFeature.b3_featureEdge1 };
            }

            // Check if P lies in vertex region of C
            Vector3 cp = b3Sub(p, c);

            float d5 = b3Dot(ab, cp);
            float d6 = b3Dot(ac, cp);
            if (d6 >= 0.0f && d5 <= d6)
            {
                return new B3TrianglePoint { point = c, feature = B3TriangleFeature.b3_featureVertex3 };
            }

            // Check if P lies in edge region AC
            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0.0f && d2 >= 0.0f && d6 <= 0.0f)
            {
                float t = d2 / (d2 - d6);
                return new B3TrianglePoint { point = b3MulAdd(a, t, ac), feature = B3TriangleFeature.b3_featureEdge3 };
            }

            // Check if P lies in edge region of BC
            float va = d3 * d6 - d5 * d4;
            if (va <= 0.0f && d4 >= d3 && d5 >= d6)
            {
                Vector3 bc = b3Sub(c, b);

                float t = (d4 - d3) / ((d4 - d3) + (d5 - d6));
                return new B3TrianglePoint { point = b3MulAdd(b, t, bc), feature = B3TriangleFeature.b3_featureEdge2 };
            }

            // P inside face region ABC
            float t1 = vb / (va + vb + vc);
            float t2 = vc / (va + vb + vc);

            Vector3 q = b3MulAdd(a, t1, ab);
            q = b3MulAdd(q, t2, ac);
            return new B3TrianglePoint { point = q, feature = B3TriangleFeature.b3_featureTriangleFace };
        }

        public static B3Matrix3 b3SphereInertia(float mass, float radius)
        {
            float i = 0.4f * mass * radius * radius;
            return b3MakeDiagonalMatrix(i, i, i);
        }

        public static B3Matrix3 b3CylinderInertia(float mass, float radius, float height)
        {
            float ixx = mass * (3.0f * radius * radius + height * height) / 12.0f;
            float iyy = 0.5f * mass * radius * radius;
            return b3MakeDiagonalMatrix(ixx, iyy, ixx);
        }

        public static B3Matrix3 b3BoxInertia(float mass, Vector3 min, Vector3 max)
        {
            Vector3 delta = b3Sub(max, min);
            float ixx = mass * (delta.Y * delta.Y + delta.Z * delta.Z) / 12.0f;
            float iyy = mass * (delta.X * delta.X + delta.Z * delta.Z) / 12.0f;
            float izz = mass * (delta.X * delta.X + delta.Y * delta.Y) / 12.0f;

            return b3MakeDiagonalMatrix(ixx, iyy, izz);
        }

        /// <summary>
        /// Get the inertia tensor of an offset point.
        /// https://en.wikipedia.org/wiki/Parallel_axis_theorem
        /// </summary>
        public static B3Matrix3 b3Steiner(float mass, Vector3 origin)
        {
            // Usage: Io = Ic + Is and Ic = Io - Is
            float ixx = mass * (origin.Y * origin.Y + origin.Z * origin.Z);
            float iyy = mass * (origin.X * origin.X + origin.Z * origin.Z);
            float izz = mass * (origin.X * origin.X + origin.Y * origin.Y);
            float ixy = -mass * origin.X * origin.Y;
            float ixz = -mass * origin.X * origin.Z;
            float iyz = -mass * origin.Y * origin.Z;

            // Write
            B3Matrix3 @out = default;
            @out.cx.X = ixx;
            @out.cy.X = ixy;
            @out.cz.X = ixz;
            @out.cx.Y = ixy;
            @out.cy.Y = iyy;
            @out.cz.Y = iyz;
            @out.cx.Z = ixz;
            @out.cy.Z = iyz;
            @out.cz.Z = izz;

            return @out;
        }

        /// <summary>
        /// Use this to ensure your ray cast input is valid and avoid internal assertions.
        /// </summary>
        public static bool b3IsValidRay(in B3RayCastInput input)
        {
            bool isValid = b3IsValidVec3(input.origin) && b3IsValidVec3(input.translation) && b3IsValidFloat(input.maxFraction) && 0.0f <= input.maxFraction && input.maxFraction < B3_HUGE;
            return isValid;
        }
    }
}
