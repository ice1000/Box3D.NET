// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3PairContext
    {
        public B3World world;
        public B3TaskContext taskContext;
        public B3FixedArray32<B3CandidatePair> batch;
        public int batchCount;

        /// <summary>
        /// Compound shapes are static only, so only the static cross pass can meet one. Elsewhere
        /// this stays false and the batch never reads a shape type.
        /// </summary>
        public bool checkCompounds;
    }
}
