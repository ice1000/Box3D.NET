// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3GraphColor
    {
        /// <summary>
        /// This bitset is indexed by bodyId so this is over-sized to encompass static bodies
        /// however I never traverse these bits or use the bit count for anything
        /// This bitset is unused on the overflow color.
        /// </summary>
        public B3BitSet bodySet;

        /// <summary>
        /// cache friendly arrays
        /// </summary>
        public B3Array<B3JointSim> jointSims;
        public B3Array<int> convexContacts;
        public B3Array<B3ContactSpec> contacts;

        /// <summary>
        /// These are used for convex contacts
        /// </summary>
        public B3WideConstraints wideConstraints;
        public int wideConstraintCount;
        public B3WideConstraints wideMeshConstraints;
        public B3Slice<int> wideMeshManifoldStarts;
        public int wideMeshConstraintCount;

        /// <summary>
        /// These are used for mesh and overflow contacts
        /// </summary>
        public B3ManifoldConstraint[] manifoldConstraints;
        public B3ContactConstraint[] contactConstraints;

        public void CopyFrom(B3GraphColor other)
        {
            bodySet = other.bodySet;
            jointSims = other.jointSims;
            convexContacts = other.convexContacts;
            contacts = other.contacts;
            wideConstraints = other.wideConstraints;
            wideConstraintCount = other.wideConstraintCount;
            wideMeshConstraints = other.wideMeshConstraints;
            wideMeshManifoldStarts = other.wideMeshManifoldStarts;
            wideMeshConstraintCount = other.wideMeshConstraintCount;
            manifoldConstraints = other.manifoldConstraints;
            contactConstraints = other.contactConstraints;
        }

        public B3GraphColor Clone()
        {
            B3GraphColor r = new B3GraphColor();
            r.CopyFrom(this);
            return r;
        }
    }
}
