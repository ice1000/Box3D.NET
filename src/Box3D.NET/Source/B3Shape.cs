// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;

namespace Box3D.NET
{
    public class B3Shape
    {
        public int id;
        public int bodyId;
        public int prevShapeId;
        public int nextShapeId;
        public int sensorIndex;
        public int proxyKey;
        public B3ShapeType type;
        public float density;
        public float explosionScale;
        public float aabbMargin;
        public B3AABB aabb;
        public Vector3 localCentroid;
        public int materialCount;
        public B3SurfaceMaterial material;
        public B3SurfaceMaterial[] materials;
        public B3Filter filter;
        public object userData;
        public object userShape;
        public uint nameId;
        public ushort generation;

        /// <summary>
        /// b3ShapeFlags
        /// </summary>
        public byte flags;
        public B3ShapeUnion us;

        public void CopyFrom(B3Shape other)
        {
            id = other.id;
            bodyId = other.bodyId;
            prevShapeId = other.prevShapeId;
            nextShapeId = other.nextShapeId;
            sensorIndex = other.sensorIndex;
            proxyKey = other.proxyKey;
            type = other.type;
            density = other.density;
            explosionScale = other.explosionScale;
            aabbMargin = other.aabbMargin;
            aabb = other.aabb;
            localCentroid = other.localCentroid;
            materialCount = other.materialCount;
            material = other.material;
            materials = other.materials;
            filter = other.filter;
            userData = other.userData;
            userShape = other.userShape;
            nameId = other.nameId;
            generation = other.generation;
            flags = other.flags;
            us = other.us;
        }

        public B3Shape Clone()
        {
            B3Shape r = new B3Shape();
            r.CopyFrom(this);
            return r;
        }
    }
}
