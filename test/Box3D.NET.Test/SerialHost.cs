// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    /// <summary>
    /// Runs every batch on the calling thread. Honoring the deferred flag holds the tree rebuild back until
    /// right before the Continue that joins it, which catches a join list placed on the wrong batch.
    /// </summary>
    public class SerialHost
    {
        public TaskOrder order;
        public bool honorDeferred;
        public int batchCount;
        public int deferredBatch;
        public int joinBatch;
        public int deferredOnlyBatchCount;
        public int maxBatchSize;
        public int taskCount;
        public B3Slice<B3Task> heldTask;
    }
}
