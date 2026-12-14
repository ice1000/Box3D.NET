// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    /// <summary>
    /// The query filter is used to filter collisions between queries and shapes. For example,
    /// you may want a ray-cast representing a projectile to hit players and the static environment
    /// but not debris.
    /// </summary>
    public struct B3QueryFilter
    {
        /// <summary>
        /// The collision category bits of this query. Normally you would just set one bit.
        /// </summary>
        public ulong categoryBits;

        /// <summary>
        /// The collision mask bits. This states the shape categories that this
        /// query would accept for collision.
        /// </summary>
        public ulong maskBits;

        /// <summary>
        /// Optional id combined with @ref name to identify this query in a recording, e.g. an entity
        /// id. Need not be unique on its own. 0 with a null name means untagged. Ignored when not
        /// recording.
        /// </summary>
        public ulong id;

        /// <summary>
        /// Optional label combined with @ref id to identify this query, e.g. "bullet". Need not be
        /// unique on its own. The recorder hashes (id, name) into one stable key the viewer tracks the
        /// query by, so the same id and name pair identifies the same query across frames. NULL means
        /// none. Ignored when not recording.
        /// </summary>
        public string name;
    }
}
