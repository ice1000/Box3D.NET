// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// Solves one contact per lane
    /// </summary>
    public struct B3ContactConstraintW8
    {
        /// <summary>
        /// These are base 1
        /// </summary>
        public B3FixedArray8<int> indexA;
        public B3FixedArray8<int> indexB;
        public B3FixedArray8<B3Contact> contacts;
        public Vector256<float> invMassA;
        public Vector256<float> invMassB;
        public B3SymMatrix3W8 invIA;
        public B3SymMatrix3W8 invIB;
        public B3SymMatrix3W8 rollingMass;
        public Vector256<float> friction;
        public Vector256<float> rollingResistance;
        public Vector256<float> restitution;
        public int manifoldCount;
        /// <summary>
        /// The manifolds of this constraint. In C they follow the constraint in memory.
        /// </summary>
        public B3Slice<B3ContactManifoldW8> manifolds;
    }
}
