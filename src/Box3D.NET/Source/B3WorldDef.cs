// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Types;

namespace Box3D.NET
{
    /// <summary>
    /// World definition used to create a simulation world. Must be initialized using b3DefaultWorldDef.
    /// @ingroup world
    /// </summary>
    public struct B3WorldDef
    {
        /// <summary>
        /// Gravity vector. Box3D has no up-vector defined.
        /// </summary>
        public Vector3 gravity;

        /// <summary>
        /// Restitution speed threshold, usually in m/s. Collisions above this
        /// speed have restitution applied (will bounce).
        /// </summary>
        public float restitutionThreshold;

        /// <summary>
        /// Number of iterations of the restitution solver. More iterations can lead to less box
        /// spinning.
        /// @see B3_MAX_RESTITUTION_ITERATIONS
        /// </summary>
        public int restitutionIterations;

        /// <summary>
        /// Enable full contact propagation in the restitution solver. Expensive.
        /// </summary>
        public bool enableRestitutionPropagation;

        /// <summary>
        /// Hit event speed threshold, usually in m/s. Collisions above this
        /// speed can generate hit events if the shape also enables hit events.
        /// </summary>
        public float hitEventThreshold;

        /// <summary>
        /// Contact stiffness. Cycles per second. Increasing this increases the speed of overlap
        /// recovery, but can introduce jitter.
        /// </summary>
        public float contactHertz;

        /// <summary>
        /// Contact bounciness. Non-dimensional. You can speed up overlap recovery by decreasing this
        /// with the trade-off that overlap resolution becomes more energetic.
        /// </summary>
        public float contactDampingRatio;

        /// <summary>
        /// This parameter controls how fast overlap is resolved and usually has units of meters per
        /// second. This only puts a cap on the resolution speed. The resolution speed is increased by
        /// increasing the hertz and/or decreasing the damping ratio.
        /// </summary>
        public float contactSpeed;

        /// <summary>
        /// Maximum linear speed. Usually meters per second.
        /// </summary>
        public float maximumLinearSpeed;

        /// <summary>
        /// Use this to disable gyroscopic torque on sphere-like objects automatically.
        /// Range is [0, 1]. A sphere is 0 and a 1x1x2 box is 0.5.
        /// </summary>
        public float isotropicInertiaTolerance;

        /// <summary>
        /// Optional mixing callback for friction. The default uses sqrt(frictionA * frictionB).
        /// </summary>
        public b3FrictionCallback frictionCallback;

        /// <summary>
        /// Optional mixing callback for restitution. The default uses max(restitutionA, restitutionB).
        /// </summary>
        public b3RestitutionCallback restitutionCallback;

        /// <summary>
        /// Can bodies go to sleep to improve performance
        /// </summary>
        public bool enableSleep;

        /// <summary>
        /// Enable continuous collision
        /// </summary>
        public bool enableContinuous;

        /// <summary>
        /// Number of workers to use with the provided task system. Box3D performs best when using only
        /// performance cores and accessing a single L2 cache. Efficiency cores and hyper-threading
        /// provide little benefit and may even harm performance. This is clamped to the range [1,
        /// B3_MAX_WORKERS]. Using a value above 1 will turn on multithreading. If task callbacks are
        /// provided then Box3D will use the user provided task system. Otherwise Box3D will create
        /// threads and use an internal scheduler.
        /// </summary>
        public uint workerCount;

        /// <summary>
        /// function to spawn task
        /// </summary>
        public b3EnqueueTaskCallback enqueueTask;

        /// <summary>
        /// function to finish a task. Blocks and helps make progress.
        /// </summary>
        public b3FinishTaskCallback finishTask;

        /// <summary>
        /// User context that is provided to enqueueTask and finishTask
        /// </summary>
        public object userTaskContext;

        /// <summary>
        /// User data associated with a world
        /// </summary>
        public object userData;

        /// <summary>
        /// Used to create debug draw shapes. This is called when a shape is
        /// first drawn using b3DebugDraw.
        /// </summary>
        public b3CreateDebugShapeCallback createDebugShape;

        /// <summary>
        /// Used to destroy debug draw shapes. This is called when a shape is modified or destroyed.
        /// </summary>
        public b3DestroyDebugShapeCallback destroyDebugShape;

        /// <summary>
        /// This is passed to the debug shape callbacks to provide a user context.
        /// </summary>
        public object userDebugShapeContext;

        /// <summary>
        /// Optional initial capacities
        /// </summary>
        public B3Capacity capacity;

        /// <summary>
        /// Used internally to detect a valid definition. DO NOT SET.
        /// </summary>
        public int internalValue;
    }
}
