// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Cores;

namespace Box3D.NET
{
    public static class B3Constants
    {
        public const float B3_PI = 3.14159265359f;
        public const float B3_MIN_SCALE = 0.01f;
        public const uint B3_LEAF_NODE = (1u << 31);
        public const uint B3_MOVED_NODE = (1u << 30);
        public const uint B3_EMPTY_NODE = B3_NODE_INDEX_MASK | B3_LEAF_NODE;
        public const uint B3_NODE_INDEX_MASK = (0xFFFFFFFFu & ~(B3_MOVED_NODE | B3_LEAF_NODE));
        public const int B3_ROOT_NODE = 0;
        public const int B3_SHAPE_MASK = (B3_MAX_SHAPES - 1);
        public const int B3_SHAPE_POWER = 22;
        public const int B3_CHILD_MASK = (B3_MAX_CHILD_SHAPES - 1);
        public const int B3_NULL_INDEX = -1;
        public const int B3_SECRET_COOKIE = 1152023;
        public static float B3_HUGE => (1.0e5f * b3GetLengthUnitsPerMeter());
        public static float B3_SPECULATIVE_DISTANCE => (4.0f * B3_LINEAR_SLOP);
        public const ulong B3_DEFAULT_MASK_BITS = 18446744073709551615ul;
        public const int B3_CANDIDATE_BATCH = 32;
        public const int B3_TREE_STACK_SIZE = 512;
        public const int B3_CROSS_SEED_COUNT = 64;
        public static float B3_OVERLAP_SLOP => 0.1f * B3_LINEAR_SLOP;
        public static float B3_LINEAR_SLOP => (0.005f * b3GetLengthUnitsPerMeter());
        public const int B3_HULL_SOA_PADDING = 8;
        public const int B3_MAX_CHILD_SHAPES = 1 << B3_CHILD_POWER;
        public const ulong B3_COMPOUND_VERSION = (0x9E4B17D3A25C68F1ul ^ B3_MESH_VERSION ^ B3_HULL_VERSION);
        public const int B3_MAX_HULL_VERTICES = 128;
        public const int B3_GRAPH_COLOR_COUNT = 24;
        public const int B3_OVERFLOW_INDEX = B3_GRAPH_COLOR_COUNT - 1;
        public const int B3_DYNAMIC_COLOR_COUNT = B3_GRAPH_COLOR_COUNT - 4;
        public const int B3_MAX_MANIFOLDS = 8;
        public const int B3_MAX_MANIFOLD_POINTS = 4;
        public static float B3_TOI_RIGID_SEPARATION => (0.01f * B3_LINEAR_SLOP);
        public static float B3_TOI_RIGID_SEPARATION_LIMIT => -B3_MESH_REST_OFFSET - B3_LINEAR_SLOP;
        public const float B3_MIN_FRICTION_WEIGHT = 1e-10f;
        public const float B3_PARALLEL_EDGE_TOL = 0.005f;
        public static float B3_MIN_CAPSULE_LENGTH => 0.005f * b3GetLengthUnitsPerMeter();
        public const int B3_MAX_CLIP_POINTS = 64;
        public const int B3_MAX_SIMPLEX_VERTICES = 4;
        public const int B3_MAX_GJK_ITERATIONS = 32;
        public const ulong B3_DYNAMIC_TREE_VERSION = 0x1D6F4C2A73B80E91ul;
        public const ulong B3_HEIGHT_FIELD_VERSION = 0x5A69A297D7ACE1CDul;
        public const int B3_HEIGHT_FIELD_HOLE = 0xFF;
        public static float B3_MAX_AABB_MARGIN => (0.05f * b3GetLengthUnitsPerMeter());
        public const int B3_MARK_VISIBLE = 0;
        public const int B3_AXIS_X = 0;
        public const int B3_AXIS_Y = 1;
        public const int B3_AXIS_Z = 2;
        public const int B3_MARK_DELETE = 1;
        public const float B3_SQRT3 = 1.732050808f;
        public const int B3_HULL_MAX_COUNT = (255 + 1);
        public const ulong B3_HULL_VERSION = 0x6B1E39D4A87C25F3ul;
        public const int B3_MAX_HULL_FACES = 128;
        public const int B3_MAX_HULL_EDGES = 128;
        public const ulong B3_MESH_VERSION = 0x24AA0BF74682501Dul;
        public const int B3_BIN_COUNT = 8;
        public const int B3_DESIRED_TRIANGLES_PER_LEAF = 4;
        public const int B3_MAXIMUM_TRIANGLES_PER_LEAF = 8;
        public const int B3_MESH_STACK_SIZE = 256;
        public const float B3_EDGE_ANGLE_STEPS = 127.0f;
        public const int B3_BOUNDARY_EDGE_ANGLE = -128;
        public const float B3_TWO_PI = 6.283185307f;
        public const int B3_MAX_STRIDE = 4096;
        public const int B3_INITIAL_TRIANGLE_CAPACITY = 512;
        public const int B3_CULL_FILTER_THRESHOLD = 64;
        public const int B3_CULL_SWEEP_THRESHOLD = 256;
        public const float B3_NEIGHBOR_TOLERANCE = 0.0175f;
        public static float B3_MESH_REST_OFFSET => (1.0f * B3_LINEAR_SLOP);
        public const int B3_MAX_POINTS_PER_TRIANGLE = 32;
        public const int B3_FORCE_GHOST_COLLISIONS = 0;
        public const int B3_MAX_WORKERS = 32;
        public const int B3_STEP_TASK_CAPACITY = (B3_MAX_WORKERS + 2);
        public const int B3_MAX_WORLDS = 128;
        public const int B3_MAX_RESTITUTION_ITERATIONS = 63;
        public static float B3_CONTACT_RECYCLE_DISTANCE => (10.0f * B3_LINEAR_SLOP);
        public const float B3_CONTACT_RECYCLE_ANGULAR_DISTANCE = 0.99240388f;
        public const int B3_MAX_TASKS = 256;
        public const int B3_BLOCK_SIZE = (1 << B3_BLOCK_EXPONENT);
        public const float B3_AABB_MARGIN_FRACTION = 0.125f;
        public const int B3_MAX_SHAPES = 1 << B3_SHAPE_POWER;
        public const int B3_GYROSCOPIC_ITERATIONS = 1;
        public const float B3_MAX_ROTATION = (0.25f * B3_PI);
        public const int B2_MAX_CONTINUOUS_SENSOR_HITS = 8;
        public const float B3_TIME_TO_SLEEP = 0.5f;
        public const int ITERATIONS = 1;
        public const int RELAX_ITERATIONS = 1;
        public const float B3_TIRE_MIN_COSINE = 0.25f;
        public const float B3_CROSSING_TOLERANCE = 0.1f;
        public const ulong B3_DEFAULT_CATEGORY_BITS = 18446744073709551615ul;
        public const int B3_HULL_BIT_COUNT = 7;
        public const float B3_PARALLEL_TOL = 1e-4f;
        public const int B3_EDGE_PROBE_MIN_TESTS = 10;
        public const int B3_HASH_INIT = 5381;
        public const float B3_DEG_TO_RAD = 0.01745329251f;
        public static B3WorldId B3_NULL_ID => new B3WorldId { index1 = 0 };
        public static B3SimplexCache B3_ZERO_INIT => new B3SimplexCache { metric = 0.0f };
        public const int B3_CHILD_POWER = 64 - 2 * B3_SHAPE_POWER;
        public const int B3_BLOCK_EXPONENT = 8;
    }
}
