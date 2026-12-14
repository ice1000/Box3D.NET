// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    /// <summary>
    /// Prototype for user allocation function.
    /// @param size the allocation size in bytes
    /// @param alignment the required alignment, guaranteed to be a power of 2
    /// </summary>
    public delegate object b3AllocFcn(ulong size, int alignment);

    /// <summary>
    /// Prototype for user free function.
    /// @param mem the memory previously allocated through `b3AllocFcn`
    /// @param size the size of the allocation in bytes.
    /// </summary>
    public delegate void b3FreeFcn(object mem, ulong size);

    /// <summary>
    /// Prototype for the user assert callback. Return 0 to skip the debugger break.
    /// </summary>
    public delegate int b3AssertFcn(string condition, string fileName, int lineNumber);

    /// <summary>
    /// Prototype for user log callback. Used to log warnings.
    /// </summary>
    public delegate void b3LogFcn(string message);

    /// <summary>
    /// Task interface
    /// This is the prototype for a Box3D task. Your task system is expected to run this callback on a
    /// worker thread, exactly once per enqueue, passing back the same taskContext pointer supplied to
    /// b3EnqueueTaskCallback.
    /// @ingroup world
    /// </summary>
    public delegate void b3TaskCallback(object taskContext);

    /// <summary>
    /// These functions can be provided to Box3D to invoke a task system.
    /// Returns a pointer to the user's task object. May be nullptr. A nullptr indicates to Box3D that
    /// the work was executed serially within the callback and there is no need to call
    /// b3FinishTaskCallback. Otherwise the returned value must be non-null will be passed to
    /// b3FinishTaskCallback as the userTask.
    /// @param task the Box3D task to be called by the scheduler
    /// @param taskContext the Box3D context object that the scheduler must pass to the task
    /// @param userContext the scheduler context object that is opaque to Box3D
    /// @param taskType the task type that the scheduler can use for diagnostics
    /// @ingroup world
    /// </summary>
    public delegate object b3EnqueueTaskCallback(b3TaskCallback task, object taskContext, object userContext, B3TaskType taskType);

    /// <summary>
    /// Finishes a user task object that wraps a Box3D task. This must block until the task has
    /// completed. The step blocks here on the tasks it spawned, so b3World_Step holds its stack across
    /// every fork/join. Drive it from a thread you can dedicate to the step, or from a fiber this
    /// callback can park to free the underlying thread. In a job system that cannot park a job's stack,
    /// do not call b3World_Step from inside a job: a job that blocks on its own sub-jobs without
    /// yielding its thread can deadlock. The in-tree scheduler instead runs other pending tasks on the
    /// waiting thread.
    /// This callback is optional. Without it b3World_Step waits on an internal semaphore that the last
    /// task of each phase signals, which suits task systems that can launch work but cannot wait on a
    /// single task.
    /// @ingroup world
    /// </summary>
    public delegate void b3FinishTaskCallback(object userTask, object userContext);

    /// <summary>
    /// The user needs to be able to create debug draw shapes for multi-pass rendering to work
    /// efficiently. These user shapes are created and destroyed via callback so they can be bound to
    /// shape lifetime and scaling updates.
    /// @ingroup debug_draw
    /// </summary>
    public delegate object b3CreateDebugShapeCallback(B3DebugShape debugShape, object userContext);

    public delegate void b3DestroyDebugShapeCallback(object userShape, object userContext);

    /// <summary>
    /// Optional friction mixing callback. This intentionally provides no context objects because this
    /// is called from a worker thread.
    /// @warning This function should not attempt to modify Box3D state or user application state.
    /// @ingroup world
    /// </summary>
    public delegate float b3FrictionCallback(float frictionA, ulong userMaterialIdA, float frictionB, ulong userMaterialIdB);

    /// <summary>
    /// Optional restitution mixing callback. This intentionally provides no context objects because
    /// this is called from a worker thread.
    /// @warning This function should not attempt to modify Box3D state or user application state.
    /// @ingroup world
    /// </summary>
    public delegate float b3RestitutionCallback(float restitutionA, ulong userMaterialIdA, float restitutionB, ulong userMaterialIdB);

    /// <summary>
    /// Prototype for a contact filter callback.
    /// This is called when a contact pair is considered for collision. This allows you to
    /// perform custom logic to prevent collision between shapes. This is only called if
    /// one of the two shapes has custom filtering enabled. @see b3ShapeDef.
    /// Notes:
    /// - this function must be thread-safe
    /// - this is only called if one of the two shapes has enabled custom filtering
    /// - this is called only for awake dynamic bodies
    /// Return false if you want to disable the collision
    /// @warning Do not attempt to modify the world inside this callback
    /// @ingroup world
    /// </summary>
    public delegate bool b3CustomFilterFcn(B3ShapeId shapeIdA, B3ShapeId shapeIdB, object context);

    /// <summary>
    /// Prototype for a pre-solve callback.
    /// This is called after a contact is updated. This allows you to inspect a
    /// collision before it goes to the solver.
    /// Notes:
    /// - this function must be thread-safe
    /// - this is only called if the shape has enabled pre-solve events
    /// - this may be called for awake dynamic bodies and sensors
    /// - this is not called for sensors
    /// Return false if you want to disable the contact this step
    /// This has limited information because it is used during CCD which does not have the
    /// full contact manifold.
    /// @warning Do not attempt to modify the world inside this callback
    /// @ingroup world
    /// </summary>
    public delegate bool b3PreSolveFcn(B3ShapeId shapeIdA, B3ShapeId shapeIdB, B3Pos point, Vector3 normal, object context);

    /// <summary>
    /// Prototype callback for overlap queries.
    /// Called for each shape found in the query.
    /// @see b3World_OverlapAABB
    /// @return false to terminate the query.
    /// @ingroup world
    /// </summary>
    public delegate bool b3OverlapResultFcn(B3ShapeId shapeId, object context);

    /// <summary>
    /// Prototype callback for ray casts.
    /// Called for each shape found in the query. You control how the ray cast
    /// proceeds by returning a float:
    /// return -1: ignore this shape and continue
    /// return 0: terminate the ray cast
    /// return fraction: clip the ray to this point
    /// return 1: don't clip the ray and continue
    /// @param shapeId the shape hit by the ray
    /// @param point the point of initial intersection
    /// @param normal the normal vector at the point of intersection
    /// @param fraction the fraction along the ray at the point of intersection
    /// @param userMaterialId the shape or triangle surface type
    /// @param triangleIndex the triangle index for mesh or height field shapes or -1 for other shape
    /// types
    /// @param childIndex the child shape index for compound shapes
    /// @param context the user context
    /// @return -1 to filter, 0 to terminate, fraction to clip the ray for closest hit, 1 to continue
    /// @see b3World_CastRay
    /// @ingroup world
    /// </summary>
    public delegate float b3CastResultFcn(B3ShapeId shapeId, B3Pos point, Vector3 normal, float fraction, ulong userMaterialId, int triangleIndex, int childIndex, object context);

    /// <summary>
    /// This function receives proxies found in the AABB query.
    /// @return true if the query should continue
    /// </summary>
    public delegate bool b3TreeQueryCallbackFcn(int proxyId, ulong userData, object context);

    /// <summary>
    /// This function receives the minimum distance squared so far and proxy to check in the closest
    /// query.
    /// @return minimum distance squared to user objects in the proxy
    /// </summary>
    public delegate float b3TreeQueryClosestCallbackFcn(float distanceSqrMin, int proxyId, ulong userData, object context);

    /// <summary>
    /// This function receives clipped AABB cast input for a proxy. The function returns the new cast
    /// fraction.
    /// - return a value of 0 to terminate the cast
    /// - return a value less than input-&gt;maxFraction to clip the cast
    /// - return a value of input-&gt;maxFraction to continue the cast without clipping
    /// </summary>
    public delegate float b3TreeBoxCastCallbackFcn(in B3BoxCastInput input, int proxyId, ulong userData, object context);

    /// <summary>
    /// This function receives clipped ray cast input for a proxy. The function
    /// returns the new ray fraction.
    /// - return a value of 0 to terminate the ray cast
    /// - return a value less than input-&gt;maxFraction to clip the ray
    /// - return a value of input-&gt;maxFraction to continue the ray cast without clipping
    /// </summary>
    public delegate float b3TreeRayCastCallbackFcn(in B3RayCastInput input, int proxyId, ulong userData, object context);

    /// <summary>
    /// Used to collect collision planes for character movers.
    /// Return true to continue gathering planes.
    /// </summary>
    public delegate bool b3PlaneResultFcn(B3ShapeId shapeId, ReadOnlySpan<B3PlaneResult> plane, int planeCount, object context);

    /// <summary>
    /// Used to filter shapes for shape casting character movers.
    /// Return true to accept the collision
    /// </summary>
    public delegate bool b3MoverFilterFcn(B3ShapeId shapeId, object context);

    /// <summary>
    /// Callback for compound overlap queries.
    /// </summary>
    public delegate bool b3CompoundQueryFcn(B3CompoundData compound, int childIndex, object context);

    public delegate void b3ThreadFunction(object context);

    /// <summary>
    /// Query callback.
    /// </summary>
    public delegate bool b3MeshQueryFcn(Vector3 a, Vector3 b, Vector3 c, int triangleIndex, object context);

    /// <summary>
    /// Callback invoked by a staged parallel-for to process a range of items. May be called
    /// multiple times per worker: work is divided into blocks that workers claim
    /// atomically, so a worker that finishes early picks up the next unclaimed
    /// block instead of sitting idle. workerIndex is the worker identity and is
    /// stable across all invocations from the same worker, so it is safe to use as
    /// an index into per-worker state (e.g. world-&gt;taskContexts.data + workerIndex).
    /// </summary>
    public delegate void b3ParallelForCallback(int startIndex, int endIndex, int workerIndex, object context);
}
