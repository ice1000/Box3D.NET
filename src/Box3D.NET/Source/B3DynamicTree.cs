// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;

namespace Box3D.NET
{
    /// <summary>
    /// The dynamic tree structure. This should be considered private data.
    /// It is placed here for performance reasons.
    /// </summary>
    public class B3DynamicTree
    {
        /// <summary>
        /// The dynamic tree version. Always the first field. Useful
        /// if the tree is serialized.
        /// </summary>
        public ulong version;

        /// <summary>
        /// Array of nodes. The root is at index zero and index 1 is empty.
        /// Otherwise siblings are paired at even indices. Has holes for free node pairs.
        /// </summary>
        public B3TreeNode[] nodes;

        /// <summary>
        /// Parent index per node. The free list is interweaved.
        /// </summary>
        public int[] parents;

        /// <summary>
        /// Proxy data split from node array as cold data.
        /// </summary>
        public B3TreeProxy[] proxies;

        /// <summary>
        /// Every allocated node has a lower index than this.
        /// </summary>
        public int nodeEnd;

        /// <summary>
        /// The allocated node space
        /// </summary>
        public int nodeCapacity;

        /// <summary>
        /// Free pairs below nodeEnd
        /// </summary>
        public int pairFreeList;

        /// <summary>
        /// Number of proxies created
        /// </summary>
        public int proxyCount;

        /// <summary>
        /// The allocated proxy space
        /// </summary>
        public int proxyCapacity;

        /// <summary>
        /// Proxy free list
        /// </summary>
        public int proxyFreeList;

        /// <summary>
        /// Array of nodes for rebuild.
        /// </summary>
        public B3TreeNode[] swapNodes;

        /// <summary>
        /// Leaf indices for rebuild
        /// </summary>
        public int[] leafIndices;

        /// <summary>
        /// Leaves for the rebuild. May represent a proxy or a retained subtree.
        /// </summary>
        public B3TreeNode[] leafNodes;

        /// <summary>
        /// Leaf bounding boxes for rebuild
        /// </summary>
        public B3AABB[] leafBoxes;

        /// <summary>
        /// Leaf bounding box centers for rebuild
        /// </summary>
        public Vector3[] leafCenters;

        /// <summary>
        /// Bins for sorting during rebuild
        /// </summary>
        public int[] binIndices;

        /// <summary>
        /// Allocated space for rebuilding
        /// </summary>
        public int rebuildCapacity;

        /// <summary>
        /// Rebuild orders the nodes so the children follow parents. Cache friendly for queries
        /// and refitting. The order can be disrupted by proxy creation.
        /// </summary>
        public bool dfsOrdered;

        public void CopyFrom(B3DynamicTree other)
        {
            version = other.version;
            nodes = other.nodes;
            parents = other.parents;
            proxies = other.proxies;
            nodeEnd = other.nodeEnd;
            nodeCapacity = other.nodeCapacity;
            pairFreeList = other.pairFreeList;
            proxyCount = other.proxyCount;
            proxyCapacity = other.proxyCapacity;
            proxyFreeList = other.proxyFreeList;
            swapNodes = other.swapNodes;
            leafIndices = other.leafIndices;
            leafNodes = other.leafNodes;
            leafBoxes = other.leafBoxes;
            leafCenters = other.leafCenters;
            binIndices = other.binIndices;
            rebuildCapacity = other.rebuildCapacity;
            dfsOrdered = other.dfsOrdered;
        }

        public B3DynamicTree Clone()
        {
            B3DynamicTree r = new B3DynamicTree();
            r.CopyFrom(this);
            return r;
        }
    }
}
