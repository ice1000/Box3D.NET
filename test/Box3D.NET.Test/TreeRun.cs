// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;

namespace Box3D.NET.Test
{
    public struct TreeRun
    {
        /// <summary>
        /// Step the whole wagon cleared the tree, or -1
        /// </summary>
        public int passStep;
        public float minHorseGap;
        public float minHullGap;
        public float maxHorseOffset;
        public float minUp;
        public int horseContactSteps;
        public int hullContactSteps;
        public bool asleep;
    }
}
