// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public struct B3ShapeUnion
    {
        public B3Capsule capsule;
        public B3Sphere sphere;
        public B3HullData hull;
        public B3Mesh mesh;
        public B3HeightFieldData heightField;
        public B3CompoundData compound;
    }
}
