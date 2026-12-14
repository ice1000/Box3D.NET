// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Runtime.Intrinsics;

namespace Box3D.NET
{
    /// <summary>
    /// Solves one contact per lane
    /// </summary>
    public struct B3ContactConstraintW4
    {
        /// <summary>
        /// These are base 1
        /// </summary>
        public B3FixedArray4<int> indexA;
        public B3FixedArray4<int> indexB;
        public B3FixedArray4<B3Contact> contacts;
        public Vector128<float> invMassA;
        public Vector128<float> invMassB;
        public B3SymMatrix3W4 invIA;
        public B3SymMatrix3W4 invIB;
        public B3SymMatrix3W4 rollingMass;
        public Vector128<float> friction;
        public Vector128<float> rollingResistance;
        public Vector128<float> restitution;
        public int manifoldCount;
        /// <summary>
        /// The manifolds of this constraint. In C they follow the constraint in memory.
        /// </summary>
        public B3Slice<B3ContactManifoldW4> manifolds;
    }
}
