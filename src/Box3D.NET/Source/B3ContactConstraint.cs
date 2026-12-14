// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public struct B3ContactConstraint
    {
        public B3Slice<B3ManifoldConstraint> constraints;
        public B3Contact contact;
        public int indexA;
        public int indexB;
        public float invMassA;
        public float invMassB;
        public B3Matrix3 invIA;
        public B3Matrix3 invIB;
        public B3Softness softness;
        public B3Matrix3 rollingMass;
        public float friction;
        public float restitution;
        public float rollingResistance;
        public int manifoldCount;
    }
}
