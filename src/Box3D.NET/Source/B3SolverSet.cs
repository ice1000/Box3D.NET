// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// This holds solver set data. The following sets are used:
    /// - static set for all static bodies and joints between static bodies
    /// - active set for all active bodies with body states (no
    /// contacts or joints)
    /// - disabled set for disabled bodies and their joints
    /// - all further sets are sleeping island sets along with their contacts and joints
    /// The purpose of solver sets is to achieve high memory locality.
    /// https://www.youtube.com/watch?v=nZNd5FjSquk
    /// </summary>
    public class B3SolverSet
    {
        /// <summary>
        /// Body array. Empty for unused set.
        /// </summary>
        public B3Array<B3BodySim> bodySims;

        /// <summary>
        /// Body state only exists for active set
        /// </summary>
        public B3Array<B3BodyState> bodyStates;

        /// <summary>
        /// This holds sleeping/disabled joints. Empty for static/active set.
        /// </summary>
        public B3Array<B3JointSim> jointSims;

        /// <summary>
        /// This holds all contacts for sleeping sets.
        /// This holds non-touching contacts for the awake set.
        /// This should be empty for the static and disabled sets.
        /// </summary>
        public B3Array<int> contactIndices;

        /// <summary>
        /// The awake set has an array of islands. Sleeping sets normally have a single islands. However, joints
        /// created between sleeping sets causes the sets to merge, leaving them with multiple islands. These sleeping
        /// islands will be naturally merged with the set is woken.
        /// The static and disabled sets have no islands.
        /// Islands live in the solver sets to limit the number of islands that need to be considered for sleeping.
        /// </summary>
        public B3Array<B3IslandSim> islandSims;

        /// <summary>
        /// Aligns with b3World::solverSetIdPool. Used to create a stable id for body/contact/joint/islands.
        /// </summary>
        public int setIndex;

        public void CopyFrom(B3SolverSet other)
        {
            bodySims = other.bodySims;
            bodyStates = other.bodyStates;
            jointSims = other.jointSims;
            contactIndices = other.contactIndices;
            islandSims = other.islandSims;
            setIndex = other.setIndex;
        }

        public B3SolverSet Clone()
        {
            B3SolverSet r = new B3SolverSet();
            r.CopyFrom(this);
            return r;
        }
    }
}
