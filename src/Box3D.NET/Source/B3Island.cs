// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Islands;

namespace Box3D.NET
{
    /// <summary>
    /// Persistent island for awake bodies, joints, and contacts.
    /// Contacts are touching.
    /// Contacts and joints may connect to static bodies, but static bodies are not in the island.
    /// https://en.wikipedia.org/wiki/Component_(graph_theory)
    /// https://en.wikipedia.org/wiki/Dynamic_connectivity
    /// </summary>
    public class B3Island
    {
        /// <summary>
        /// index of solver set stored in b3World
        /// may be B3_NULL_INDEX
        /// </summary>
        public int setIndex;

        /// <summary>
        /// island index within set
        /// may be B3_NULL_INDEX
        /// </summary>
        public int localIndex;
        public int islandId;

        /// <summary>
        /// Keeps track of how many contacts have been removed from this island.
        /// This is used to determine if an island is a candidate for splitting.
        /// </summary>
        public int constraintRemoveCount;

        /// <summary>
        /// I tried using a stack array for this but the data pointer goes out of
        /// sync when the world island array grows.
        /// </summary>
        public B3Array<int> bodies;

        /// <summary>
        /// Contacts and joints that belong to this island. May connect to static
        /// bodies not in the island.
        /// Each link has the two body ids so that b3SplitIsland's union-find pass
        /// never needs to touch b3Contact/b3Joint.
        /// </summary>
        public B3Array<B3ContactLink> contacts;
        public B3Array<B3JointLink> joints;
    }
}
