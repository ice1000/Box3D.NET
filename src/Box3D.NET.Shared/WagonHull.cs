// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// The chassis collision hull in the chassis frame, meters. From the side it is a box from the floor
    /// to the top with its lower front cut away up to the nose. From above it is full width back of the
    /// shoulder and narrows to a point at the nose. Fixed at creation.
    /// </summary>
    public struct WagonHull
    {
        /// <summary>
        /// Back face, behind the rear wheel rims
        /// </summary>
        public float rear;

        /// <summary>
        /// Where the sides start to narrow, ahead of the front wheel rims
        /// </summary>
        public float shoulder;

        /// <summary>
        /// The point of the wedge, inside the tail of the horse capsule
        /// </summary>
        public float nose;

        /// <summary>
        /// Outside the wheels
        /// </summary>
        public float halfWidth;

        /// <summary>
        /// Floor height, kept below the wheel mounts
        /// </summary>
        public float bottom;
        public float top;

        /// <summary>
        /// The nose edge runs from here up to the top. Above the shoulder floor, so the lower front slopes
        /// back from the horse to the front wheels.
        /// </summary>
        public float noseBottom;
    }
}
