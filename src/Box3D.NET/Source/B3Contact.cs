// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Contacts;

namespace Box3D.NET
{
    /// <summary>
    /// Represents the persistent interaction between two shapes
    /// </summary>
    public class B3Contact
    {
        /// <summary>
        /// index of simulation set stored in b3World
        /// B3_NULL_INDEX when slot is free
        /// </summary>
        public int setIndex;

        /// <summary>
        /// index into the constraint graph color array
        /// B3_NULL_INDEX for non-touching or sleeping contacts
        /// B3_NULL_INDEX when slot is free
        /// </summary>
        public int colorIndex;

        /// <summary>
        /// contact index within set or graph color
        /// B3_NULL_INDEX when slot is free
        /// </summary>
        public int localIndex;
        public B3FixedArray2<B3ContactEdge> edges;
        public int shapeIdA;
        public int shapeIdB;
        public int childIndex;

        /// <summary>
        /// A contact only belongs to an island if touching, otherwise B3_NULL_INDEX.
        /// </summary>
        public int islandId;

        /// <summary>
        /// Index into the island's contacts array for O(1) swap-removal.
        /// B3_NULL_INDEX when not in an island.
        /// </summary>
        public int islandIndex;

        /// <summary>
        /// Back index into b3World::contacts
        /// </summary>
        public int contactId;

        /// <summary>
        /// Encoded body sim indices to avoid a cache miss accessing the body in the narrow phase.
        /// </summary>
        public int encodedBodySimA;
        public int encodedBodySimB;

        /// <summary>
        /// b3ContactFlags
        /// </summary>
        public uint flags;

        /// <summary>
        /// Use b3ResizeContactManifolds to change the manifold count.
        /// </summary>
        public B3Manifold[] manifolds;
        public int manifoldCount;

        /// <summary>
        /// Cache for contact recycling.
        /// </summary>
        public B3Quat cachedRotationA;
        public B3Quat cachedRotationB;
        public B3Transform cachedRelativePose;

        /// <summary>
        /// Mixed friction and restitution
        /// </summary>
        public float friction;
        public B3ConvexContact convexContact;
        public B3MeshContact meshContact;
        public float restitution;
        public float rollingResistance;
        public Vector3 tangentVelocity;

        /// <summary>
        /// This is monotonically advanced when a contact is allocated in this slot
        /// Used to check for invalid b3ContactId
        /// </summary>
        public uint generation;

        public void CopyFrom(B3Contact other)
        {
            setIndex = other.setIndex;
            colorIndex = other.colorIndex;
            localIndex = other.localIndex;
            edges = other.edges;
            shapeIdA = other.shapeIdA;
            shapeIdB = other.shapeIdB;
            childIndex = other.childIndex;
            islandId = other.islandId;
            islandIndex = other.islandIndex;
            contactId = other.contactId;
            encodedBodySimA = other.encodedBodySimA;
            encodedBodySimB = other.encodedBodySimB;
            flags = other.flags;
            manifolds = other.manifolds;
            manifoldCount = other.manifoldCount;
            cachedRotationA = other.cachedRotationA;
            cachedRotationB = other.cachedRotationB;
            cachedRelativePose = other.cachedRelativePose;
            friction = other.friction;
            convexContact = other.convexContact;
            meshContact = other.meshContact;
            restitution = other.restitution;
            rollingResistance = other.rollingResistance;
            tangentVelocity = other.tangentVelocity;
            generation = other.generation;
        }

        public B3Contact Clone()
        {
            B3Contact r = new B3Contact();
            r.CopyFrom(this);
            return r;
        }
    }
}
