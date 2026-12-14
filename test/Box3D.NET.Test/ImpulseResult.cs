// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    public struct ImpulseResult
    {
        public float worstError;
        public float approachSpeed;
        public float firstSeparation;
        public float bounceImpulse;
        public int contactSteps;
        public int toiSteps;
        public int toiImpulseSteps;
    }
}
