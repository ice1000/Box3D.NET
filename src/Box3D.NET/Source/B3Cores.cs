// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3Cores
    {
        public const float FLT_EPSILON = 1.1920929e-7f;
        public const float FLT_MIN = 1.17549435e-38f;

        /// <summary>
        /// A single zero body sim, stands in for static bodies without a solver body
        /// </summary>
        internal static readonly B3BodySim[] b3_zeroBodySims = new B3BodySim[1];

        internal static float b3_lengthUnitsPerMeter = 1.0f;

        /// <summary>
        /// Box3D bases all length units on meters, but you may need different units for your game.
        /// You can set this value to use different units. This should be done at application startup
        /// and only modified once. Default value is 1.
        /// @warning This must be modified before any calls to Box3D
        /// </summary>
        public static void b3SetLengthUnitsPerMeter(float lengthUnits)
        {
            B3_ASSERT(b3IsValidFloat(lengthUnits) && lengthUnits > 0.0f);
            b3_lengthUnitsPerMeter = lengthUnits;
        }

        /// <summary>
        /// Get the current length units per meter.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float b3GetLengthUnitsPerMeter()
        {
            return b3_lengthUnitsPerMeter;
        }

        /// <summary>
        /// Get the version of Box3D that this port follows
        /// </summary>
        public static B3Version b3GetVersion()
        {
            return new B3Version { major = 0, minor = 2, revision = 0 };
        }

        /// <summary>
        /// @return true if the library was built with BOX3D_DOUBLE_PRECISION (large world mode).
        /// Box3D.NET is always single precision.
        /// </summary>
        public static bool b3IsDoublePrecision()
        {
            return false;
        }

        public static int b3GetMaxManifoldPoints()
        {
            return B3_MAX_MANIFOLD_POINTS;
        }

        /// <summary>
        /// @return true if the current CPU has the AVX2 instruction set.
        /// </summary>
        public static bool b3IsAVX2Available()
        {
            return Avx2.IsSupported;
        }
    }
}
