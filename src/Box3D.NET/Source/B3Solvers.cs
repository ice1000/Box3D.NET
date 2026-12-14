// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using System.Numerics;
using System.Runtime.CompilerServices;
using System;
using static Box3D.NET.B3AABBs;
using static Box3D.NET.B3ArenaAllocators;
using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3Atomics;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3BroadPhases;
using static Box3D.NET.B3Buffers;
using static Box3D.NET.B3CTZs;
using static Box3D.NET.B3Collisions;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3ContactSolvers;
using static Box3D.NET.B3Contacts;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3DynamicTrees;
using static Box3D.NET.B3IdPools;
using static Box3D.NET.B3Islands;
using static Box3D.NET.B3Joints;
using static Box3D.NET.B3MathFunction;
using static Box3D.NET.B3NameCaches;
using static Box3D.NET.B3ParallelFors;
using static Box3D.NET.B3Shapes;
using static Box3D.NET.B3SolverSets;
using static Box3D.NET.B3Timers;
using static Box3D.NET.B3Worlds;

namespace Box3D.NET
{
    public static class B3Solvers
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3Softness b3MakeSoft(float hertz, float zeta, float h)
        {
            if (hertz == 0.0f)
            {
                return new B3Softness { biasRate = 0.0f, massScale = 0.0f, impulseScale = 0.0f };
            }

            float omega = 2.0f * B3_PI * hertz;
            float a1 = 2.0f * zeta + h * omega;
            float a2 = h * omega * a1;
            float a3 = 1.0f / (1.0f + a2);

            // bias = w / (2 * z + hw)
            // massScale = hw * (2 * z + hw) / (1 + hw * (2 * z + hw))
            // impulseScale = 1 / (1 + hw * (2 * z + hw))

            // If z == 0
            // bias = 1/h
            // massScale = hw^2 / (1 + hw^2)
            // impulseScale = 1 / (1 + hw^2)

            // w -> inf
            // bias = 1/h
            // massScale = 1
            // impulseScale = 0

            // if w = pi / 4  * inv_h
            // massScale = (pi/4)^2 / (1 + (pi/4)^2) = pi^2 / (16 + pi^2) ~= 0.38
            // impulseScale = 1 / (1 + (pi/4)^2) = 16 / (16 + pi^2) ~= 0.62

            // In all cases:
            // massScale + impulseScale == 1

            return new B3Softness { biasRate = omega / a1, massScale = a2 * a3, impulseScale = a3 };
        }

        /// <summary>
        /// Integrate velocities, apply damping, and gyroscopic torque
        /// </summary>
        public static void b3IntegrateVelocitiesTask(B3SolverBlock block, B3StepContext context)
        {
            B3_VALIDATE(block.startIndex + block.count <= b3GetSolverSet(context.world, (int)B3SetType.b3_awakeSet).bodyStates.count);

            Span<B3BodyState> states = context.states;
            B3BodySim[] sims = context.sims;

            Vector3 gravity = context.world.gravity;
            float h = context.h;

            for (int i = block.startIndex; i < block.startIndex + block.count; ++i)
            {
                ref B3BodySim sim = ref sims[i];
                ref B3BodyState state = ref states[i];

                Vector3 v = state.linearVelocity;
                Vector3 w = state.angularVelocity;

                // Damping math
                // Differential equation: dv/dt + c * v = 0
                // Solution: v(t) = v0 * exp(-c * t)
                // Time step: v(t + dt) = v0 * exp(-c * (t + dt)) = v0 * exp(-c * t) * exp(-c * dt) = v(t) * exp(-c * dt)
                // v2 = exp(-c * dt) * v1
                // Pade approximation:
                // v2 = v1 * 1 / (1 + c * dt)
                float linearDamping = 1.0f / (1.0f + h * sim.linearDamping);
                float angularDamping = 1.0f / (1.0f + h * sim.angularDamping);

                // Gravity scale will be zero for kinematic bodies
                float gravityScale = sim.invMass > 0.0f ? sim.gravityScale : 0.0f;

                Vector3 linearVelocityDelta = b3Blend2(h * sim.invMass, sim.force, h * gravityScale, gravity);
                v = b3MulAdd(linearVelocityDelta, linearDamping, v);

                Vector3 angularVelocityDelta = b3MulSV(h, b3MulMV(sim.invInertiaWorld, sim.torque));
                w = b3MulAdd(angularVelocityDelta, angularDamping, w);

                // Gyroscopic torque by solving this nonlinear equation using Newton-Raphson.
                // I * (w2 - w1) + h * cross(w2, I * w2) = 0
                // This is all done in local coordinates where the Jacobian is easier to compute.
                // This improves the simulation of long skinny bodies.
                // If the principal inertia values of I are roughly equal (isotropic) then
                // cross(w2, I * w2) ~= 0, so this can be skipped.
                if ((sim.flags & (uint)B3BodyFlags.b3_enableGyroscopicTorque) != 0)
                {
                    // Get current rotation.
                    B3Quat q0 = sim.transform.q;
                    B3Quat q = b3MulQuat(state.deltaRotation, q0);

                    // Compute local angular velocity
                    Vector3 omega1 = b3InvRotateVector(q, w);
                    Vector3 omega2 = omega1;

                    // Symmetric inertia tensor: 6 unique entries (column-major)
                    float i00 = sim.inertia.cx.X;
                    float i01 = sim.inertia.cy.X;
                    float i02 = sim.inertia.cz.X;
                    float i11 = sim.inertia.cy.Y;
                    float i12 = sim.inertia.cz.Y;
                    float i22 = sim.inertia.cz.Z;

                    for (int gyroIteration = 0; gyroIteration < B3_GYROSCOPIC_ITERATIONS; ++gyroIteration)
                    {
                        float w1 = omega2.X;
                        float w2 = omega2.Y;
                        float w3 = omega2.Z;

                        // Iw = I * omega2 (shared between residual and Jacobian)
                        float Iw1 = i00 * w1 + i01 * w2 + i02 * w3;
                        float Iw2 = i01 * w1 + i11 * w2 + i12 * w3;
                        float Iw3 = i02 * w1 + i12 * w2 + i22 * w3;

                        // Residual: b = I * (omega2 - omega1) + h * cross(omega2, I * omega2)
                        Vector3 dw = b3Sub(omega2, omega1);
                        Vector3 b = new Vector3(i00 * dw.X + i01 * dw.Y + i02 * dw.Z + h * (w2 * Iw3 - w3 * Iw2), i01 * dw.X + i11 * dw.Y + i12 * dw.Z + h * (w3 * Iw1 - w1 * Iw3), i02 * dw.X + i12 * dw.Y + i22 * dw.Z + h * (w1 * Iw2 - w2 * Iw1));

                        // Jacobian J = I + h * (skew(omega2) * I - skew(I * omega2))
                        // Jacobian derived by Erin Catto, Ph.D. Do not attempt to do this without a Ph.D.
                        // Doubled inertia terms above fold into Iw, e.g. row 2 col 1: i00*w3 - i02*w1 - Iw3.
                        B3Matrix3 J = new B3Matrix3
                        {
                            cx = new Vector3(i00 + h * (w2 * i02 - w3 * i01), i01 + h * (w3 * i00 - w1 * i02 - Iw3), i02 + h * (w1 * i01 - w2 * i00 + Iw2)),
                            cy = new Vector3(i01 + h * (w2 * i12 - w3 * i11 + Iw3), i11 + h * (w3 * i01 - w1 * i12), i12 + h * (w1 * i11 - w2 * i01 - Iw1)),
                            cz = new Vector3(i02 + h * (w2 * i22 - w3 * i12 - Iw2), i12 + h * (w3 * i02 - w1 * i22 + Iw1), i22 + h * (w1 * i12 - w2 * i02)),
                        };

                        omega2 = b3Sub(omega2, b3Solve3(J, b));
                    }

                    w = b3RotateVector(q, omega2);
                }

                state.linearVelocity = v;
                state.angularVelocity = w;
            }
        }

        public static void b3IntegratePositionsTask(B3SolverBlock block, B3StepContext context)
        {
            B3_VALIDATE(block.startIndex + block.count <= b3GetSolverSet(context.world, (int)B3SetType.b3_awakeSet).bodyStates.count);

            Span<B3BodyState> states = context.states;
            float h = context.h;
            float maxLinearSpeed = context.maxLinearVelocity;
            float maxAngularSpeed = B3_MAX_ROTATION * context.inv_dt;
            float maxLinearSpeedSquared = maxLinearSpeed * maxLinearSpeed;
            float maxAngularSpeedSquared = maxAngularSpeed * maxAngularSpeed;

            for (int i = block.startIndex; i < block.startIndex + block.count; ++i)
            {
                ref B3BodyState state = ref states[i];

                Vector3 v = state.linearVelocity;
                Vector3 w = state.angularVelocity;

                // Clamp to max linear speed
                if (b3Dot(v, v) > maxLinearSpeedSquared)
                {
                    float ratio = maxLinearSpeed / b3Length(v);
                    v = b3MulSV(ratio, v);
                    state.flags |= (uint)B3BodyFlags.b3_isSpeedCapped;
                }

                // Clamp to max angular speed
                if (b3Dot(w, w) > maxAngularSpeedSquared && (state.flags & (uint)B3BodyFlags.b3_allowFastRotation) == 0)
                {
                    float ratio = maxAngularSpeed / b3Length(w);
                    w = b3MulSV(ratio, w);
                    state.flags |= (uint)B3BodyFlags.b3_isSpeedCapped;
                }

                state.linearVelocity = v;
                state.angularVelocity = w;
                state.deltaPosition = b3MulAdd(state.deltaPosition, h, v);
                state.deltaRotation = b3IntegrateRotation(state.deltaRotation, b3MulSV(h, w));
            }
        }

        public static void b3PrepareJointsTask(B3SolverBlock block, B3StepContext context)
        {
            Span<B3JointPrepareSpan> spans = context.jointPrepareSpans;

            int index = block.startIndex;
            int endIndex = block.startIndex + block.count;

            // Find color for start index. Linear search but fast.
            int colorIndex = 0;
            while (spans[colorIndex + 1].start <= index)
            {
                colorIndex += 1;
            }

            // Loop over block
            while (index < endIndex)
            {
                int colorStart = spans[colorIndex].start;
                int colorEndIndex = b3MinInt(spans[colorIndex + 1].start, endIndex);
                Span<B3JointSim> joints = spans[colorIndex].joints;

                // Loop over color
                for (; index < colorEndIndex; ++index)
                {
                    B3_ASSERT(0 <= index - colorStart && index - colorStart < spans[colorIndex].count);
                    ref B3JointSim joint = ref joints[(index - colorStart)];
                    b3PrepareJoint(ref joint, context);
                }

                // Advance to next color
                colorIndex += 1;
            }
        }

        public static void b3WarmStartJointsTask(B3SolverBlock block, B3StepContext context)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            Span<B3JointSim> joints = color.jointSims.data;

            for (int i = block.startIndex; i < block.startIndex + block.count; ++i)
            {
                ref B3JointSim joint = ref joints[i];
                b3WarmStartJoint(ref joint, context);
            }
        }

        public static void b3SolveJointsTask(B3SolverBlock block, B3StepContext context, bool useBias, int workerIndex)
        {
            B3GraphColor color = context.graph.colors[block.colorIndex];
            Span<B3JointSim> joints = color.jointSims.data;

            B3_ASSERT(0 <= block.startIndex && block.startIndex + block.count <= color.jointSims.count);

            ref B3BitSet jointStateBitSet = ref context.world.taskContexts.data[workerIndex].jointStateBitSet;

            for (int i = block.startIndex; i < block.startIndex + block.count; ++i)
            {
                ref B3JointSim joint = ref joints[i];
                b3SolveJoint(ref joint, context, useBias);

                if (useBias && (joint.forceThreshold < float.MaxValue || joint.torqueThreshold < float.MaxValue) && b3GetBit(jointStateBitSet, (uint)joint.jointId) == false)
                {
                    float force = 0.0f;
                    float torque = 0.0f;
                    b3GetJointReaction(context.world, ref joint, context.inv_h, ref force, ref torque);

                    // Check thresholds. A zero threshold means all awake joints get reported.
                    if (force >= joint.forceThreshold || torque >= joint.torqueThreshold)
                    {
                        // Flag this joint for processing.
                        b3SetBit(ref jointStateBitSet, (uint)joint.jointId);
                    }
                }
            }
        }

        /// <summary>
        /// This is called from b3DynamicTree_Query for continuous collision
        /// </summary>
        public static bool b3ContinuousQueryCallback(int proxyId, ulong userData, object context)
        {
            int shapeId = (int)userData;
            B3ContinuousContext continuousContext = (B3ContinuousContext)context;

            B3Shape fastShape = continuousContext.fastShape;
            ref B3BodySim fastBodySim = ref continuousContext.fastBodySim[0];

            B3_ASSERT(fastShape.sensorIndex == B3_NULL_INDEX);

            // Skip same shape
            if (shapeId == fastShape.id)
            {
                return true;
            }

            B3World world = continuousContext.world;
            B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

            // Skip same body
            if (shape.bodyId == fastShape.bodyId)
            {
                return true;
            }

            // Skip sensors unless both shapes want sensor events
            bool isSensor = shape.sensorIndex != B3_NULL_INDEX;
            if (isSensor && ((shape.flags & (int)B3ShapeFlags.b3_enableSensorEvents) == 0 || (fastShape.flags & (int)B3ShapeFlags.b3_enableSensorEvents) == 0))
            {
                return true;
            }

            // Skip filtered shapes
            bool canCollide = b3ShouldShapesCollide(fastShape.filter, shape.filter);
            if (canCollide == false)
            {
                return true;
            }

            B3Body body = b3Array_Get(ref world.bodies, shape.bodyId);

            ref B3BodySim bodySim = ref b3GetBodySim(world, body);
            B3_ASSERT(body.type == B3BodyType.b3_staticBody || (fastBodySim.flags & (uint)B3BodyFlags.b3_isBullet) != 0);

            // Skip bullets
            if ((body.flags & (uint)B3BodyFlags.b3_isBullet) != 0)
            {
                return true;
            }

            // Skip filtered bodies
            B3Body fastBody = b3Array_Get(ref world.bodies, fastBodySim.bodyId);
            canCollide = b3ShouldBodiesCollide(world, fastBody, body);
            if (canCollide == false)
            {
                return true;
            }

            // Custom user filtering
            if ((shape.flags & (int)B3ShapeFlags.b3_enableCustomFiltering) != 0 || (fastShape.flags & (int)B3ShapeFlags.b3_enableCustomFiltering) != 0)
            {
                b3CustomFilterFcn customFilterFcn = world.customFilterFcn;
                if (customFilterFcn != null)
                {
                    B3ShapeId idA = new B3ShapeId { index1 = shape.id + 1, world0 = world.worldId, generation = shape.generation };
                    B3ShapeId idB = new B3ShapeId { index1 = fastShape.id + 1, world0 = world.worldId, generation = fastShape.generation };
                    canCollide = customFilterFcn(idA, idB, world.customFilterContext);
                    if (canCollide == false)
                    {
                        return true;
                    }
                }
            }

            // todo does having a sweep on shapeA help with bullets?
            B3Sweep sweepA = b3MakeRelativeSweep(bodySim, continuousContext.@base);

            // Time of impact versus shape. Supports all shape types
            B3TOIOutput output = b3ShapeTimeOfImpact(shape, fastShape, ref sweepA, ref continuousContext.sweep, continuousContext.fraction);
            if (isSensor)
            {
                // Only accept a sensor hit that is sooner than the current solid hit.
                if (output.fraction <= continuousContext.fraction && continuousContext.sensorCount < B2_MAX_CONTINUOUS_SENSOR_HITS)
                {
                    int index = continuousContext.sensorCount;

                    // The hit shape is a sensor
                    B3SensorHit sensorHit = new B3SensorHit { sensorId = shape.id, visitorId = fastShape.id };

                    continuousContext.sensorHits[index] = sensorHit;
                    continuousContext.sensorFractions[index] = output.fraction;
                    continuousContext.sensorCount += 1;
                }
            }
            else if (0.0f < output.fraction && output.fraction < continuousContext.fraction)
            {
                bool didHit = true;

                if (didHit && ((shape.flags & (int)B3ShapeFlags.b3_enablePreSolveEvents) != 0 || (fastShape.flags & (int)B3ShapeFlags.b3_enablePreSolveEvents) != 0))
                {
                    B3ShapeId shapeIdA = new B3ShapeId { index1 = shape.id + 1, world0 = world.worldId, generation = shape.generation };
                    B3ShapeId shapeIdB = new B3ShapeId { index1 = fastShape.id + 1, world0 = world.worldId, generation = fastShape.generation };
                    B3Pos point = b3OffsetPos(continuousContext.@base, output.point);
                    didHit = world.preSolveFcn(shapeIdA, shapeIdB, point, output.normal, world.preSolveContext);
                }

                if (didHit)
                {
                    continuousContext.fraction = output.fraction;
                    continuousContext.distanceIterations = b3MaxInt(continuousContext.distanceIterations, output.distanceIterations);
                    continuousContext.pushBackIterations = b3MaxInt(continuousContext.pushBackIterations, output.pushBackIterations);
                    continuousContext.rootIterations = b3MaxInt(continuousContext.rootIterations, output.rootIterations);
                }
            }

            // Continue query
            return true;
        }

        public static bool b3IsShapeFast(B3Shape shape, Vector3 centroid1, Vector3 centroid2, float rotationChord, float safetyFactor)
        {
            float radius = 0.0f;
            switch (shape.type)
            {
                case B3ShapeType.b3_sphereShape:
                    radius = shape.us.sphere.radius;
                    break;

                case B3ShapeType.b3_capsuleShape:
                    radius = 0.5f * b3Distance(shape.us.capsule.center1, shape.us.capsule.center2) + shape.us.capsule.radius;
                    break;

                case B3ShapeType.b3_hullShape:
                    {
                        Vector3 farthestPoint = b3FarthestPointOnAABB(shape.us.hull.aabb, shape.localCentroid);
                        radius = b3Distance(farthestPoint, shape.localCentroid);
                    }
                    break;

                default:
                    return true;
            }

            float minExtent = b3ComputeShapeMinExtent(shape, shape.localCentroid);
            float maxMotion = b3Distance(centroid1, centroid2) + rotationChord * radius;
            return maxMotion > safetyFactor * minExtent;
        }

        /// <summary>
        /// Continuous collision of dynamic versus static
        /// </summary>
        public static void b3SolveContinuous(B3World world, int bodySimIndex, B3TaskContext taskContext, float dt)
        {
            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            B3Slice<B3BodySim> fastBodySim = b3Array_Slice(ref awakeSet.bodySims, bodySimIndex);
            B3_VALIDATE((fastBodySim[0].flags & (uint)B3BodyFlags.b3_isFast) != 0);

            // Re-center the sweep on the fast body so the TOI and the swept query stay in float precision
            B3Pos @base = fastBodySim[0].center0;

            B3Sweep sweep = b3MakeRelativeSweep(fastBodySim[0], @base);

            B3Transform xf1 = default;
            xf1.q = sweep.q1;
            xf1.p = b3Sub(sweep.c1, b3RotateVector(sweep.q1, sweep.localCenter));

            B3Transform xf2 = default;
            xf2.q = sweep.q2;
            xf2.p = b3Sub(sweep.c2, b3RotateVector(sweep.q2, sweep.localCenter));

            B3DynamicTree staticTree = world.broadPhase.trees[(int)B3BodyType.b3_staticBody];
            B3DynamicTree kinematicTree = world.broadPhase.trees[(int)B3BodyType.b3_kinematicBody];
            B3DynamicTree dynamicTree = world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody];
            B3Body fastBody = b3Array_Get(ref world.bodies, fastBodySim[0].bodyId);

            B3ContinuousContext context = new B3ContinuousContext();
            context.world = world;
            context.sweep = sweep;
            context.@base = @base;
            context.fastBodySim = fastBodySim;
            context.fraction = 1.0f;

            bool isBullet = (fastBodySim[0].flags & (uint)B3BodyFlags.b3_isBullet) != 0;
            float safetyFactor = fastBody.safetyFactor;
            float rotationChord = 2.0f * b3Length(b3InvMulQuat(sweep.q1, sweep.q2).v);

            int shapeId = fastBody.headShapeId;
            while (shapeId != B3_NULL_INDEX)
            {
                B3Shape fastShape = b3Array_Get(ref world.shapes, shapeId);
                shapeId = fastShape.nextShapeId;

                context.fastShape = fastShape;
                context.centroid1 = b3TransformPoint(xf1, fastShape.localCentroid);
                context.centroid2 = b3TransformPoint(xf2, fastShape.localCentroid);

                B3AABB box1 = fastShape.aabb;
                // xf2 is relative to the base, so translate the box back to world space, rounding outward
                B3AABB box2 = b3OffsetAABB(b3ComputeShapeAABB(fastShape, xf2), @base);

                // Store this to avoid double computation in the case there is no impact event
                fastShape.aabb = box2;

                // No continuous collision for meshes
                if (fastShape.type == B3ShapeType.b3_meshShape || fastShape.type == B3ShapeType.b3_heightShape)
                {
                    continue;
                }

                // No continuous collision for sensors
                if (fastShape.sensorIndex != B3_NULL_INDEX)
                {
                    continue;
                }

                if (isBullet == false)
                {
                    bool isShapeFast = b3IsShapeFast(fastShape, context.centroid1, context.centroid2, rotationChord, safetyFactor);
                    if (isShapeFast == false)
                    {
                        continue;
                    }
                }

                B3AABB sweptBox = b3AABB_Union(box1, box2);
                b3DynamicTree_Query(staticTree, sweptBox, B3_DEFAULT_MASK_BITS, false, b3ContinuousQueryCallback, context);

                if (isBullet)
                {
                    b3DynamicTree_Query(kinematicTree, sweptBox, B3_DEFAULT_MASK_BITS, false, b3ContinuousQueryCallback, context);
                    b3DynamicTree_Query(dynamicTree, sweptBox, B3_DEFAULT_MASK_BITS, false, b3ContinuousQueryCallback, context);
                }
            }

            float speculativeScalar = B3_SPECULATIVE_DISTANCE;

            if (context.fraction < 1.0f)
            {
                // Handle time of impact event. The sweep is relative to the base, so re-add the base
                // to return the advanced pose to world space.
                B3Quat q = b3NLerp(sweep.q1, sweep.q2, context.fraction);
                Vector3 c = b3Lerp(sweep.c1, sweep.c2, context.fraction);
                Vector3 origin = b3Sub(c, b3RotateVector(q, sweep.localCenter));

                // Advance body
                B3WorldTransform transform = new B3WorldTransform { p = b3OffsetPos(@base, origin), q = q };
                B3Pos center = b3OffsetPos(@base, c);
                fastBodySim[0].transform = transform;
                fastBodySim[0].center = center;
                fastBodySim[0].rotation0 = q;
                fastBodySim[0].center0 = center;
                fastBodySim[0].flags |= (uint)B3BodyFlags.b3_hadTimeOfImpact;

                // Timeloss means there is a lost gravity contribution. Other forces and torques are ignored for now.
                ref B3BodyState fastBodyState = ref b3Array_Get(ref awakeSet.bodyStates, bodySimIndex);
                Vector3 v = fastBodyState.linearVelocity;
                float timeLoss = (1.0f - context.fraction) * dt;
                Vector3 dv = b3MulSV(-timeLoss * fastBodySim[0].gravityScale, world.gravity);
                fastBodyState.linearVelocity = b3Add(v, dv);

                // The move event was written before CCD, so correct it with the impact pose
                ref B3BodyMoveEvent @event = ref b3Array_Get(ref world.bodyMoveEvents, bodySimIndex);
                @event.transform = fastBodySim[0].transform;

                // Prepare AABBs for broad-phase.
                // Even though a body is fast, it may not move much. So the AABB may not need enlargement.

                shapeId = fastBody.headShapeId;
                while (shapeId != B3_NULL_INDEX)
                {
                    B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

                    // Must recompute aabb at the interpolated transform
                    B3AABB aabb = b3ComputeFatShapeAABB(shape, transform, speculativeScalar);
                    shape.aabb = aabb;

                    ref B3AABB shapeFatAABB = ref world.fatAABBs.data[shapeId];
                    if (b3AABB_Contains(shapeFatAABB, aabb) == false)
                    {
                        shapeFatAABB = b3AABB_Inflate(aabb, shape.aabbMargin);

                        // Regular bodies mark the hierarchy as moved using atomic operations.
                        // Bullets are handled separately at a later stage.
                        if (isBullet == false)
                        {
                            b3BroadPhase_MarkProxyMoved(world.broadPhase, shape.proxyKey, shapeFatAABB);
                        }
                        else
                        {
                            fastBodySim[0].flags |= (uint)B3BodyFlags.b3_enlargeBulletBounds;
                        }
                    }

                    shapeId = shape.nextShapeId;
                }
            }
            else
            {
                // No time of impact event

                // Advance body
                fastBodySim[0].rotation0 = fastBodySim[0].transform.q;
                fastBodySim[0].center0 = fastBodySim[0].center;

                // Prepare AABBs for broad-phase
                shapeId = fastBody.headShapeId;
                while (shapeId != B3_NULL_INDEX)
                {
                    B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

                    // shape->aabb is still valid from above

                    ref B3AABB shapeFatAABB = ref world.fatAABBs.data[shapeId];
                    if (b3AABB_Contains(shapeFatAABB, shape.aabb) == false)
                    {
                        shapeFatAABB = b3AABB_Inflate(shape.aabb, shape.aabbMargin);

                        if (isBullet == false)
                        {
                            b3BroadPhase_MarkProxyMoved(world.broadPhase, shape.proxyKey, shapeFatAABB);
                        }
                        else
                        {
                            fastBodySim[0].flags |= (uint)B3BodyFlags.b3_enlargeBulletBounds;
                        }
                    }

                    shapeId = shape.nextShapeId;
                }
            }

            // Push sensor hits on the the task context for serial processing.
            for (int i = 0; i < context.sensorCount; ++i)
            {
                // Skip any sensor hits that occurred after a solid hit
                if (context.sensorFractions[i] < context.fraction)
                {
                    b3Array_Push(ref taskContext.sensorHits, context.sensorHits[i]);
                }
            }

            taskContext.distanceIterations = b3MaxInt(taskContext.distanceIterations, context.distanceIterations);
            taskContext.pushBackIterations = b3MaxInt(taskContext.pushBackIterations, context.pushBackIterations);
            taskContext.rootIterations = b3MaxInt(taskContext.rootIterations, context.rootIterations);
        }

        /// <summary>
        /// Implements b3ParallelForCallback
        /// </summary>
        public static void b3FinalizeBodiesTask(int startIndex, int endIndex, int workerIndex, object context)
        {
            B3StepContext stepContext = (B3StepContext)context;
            B3World world = stepContext.world;
            B3Body[] bodies = world.bodies.data;
            Span<B3BodySim> sims = stepContext.sims;
            Span<B3BodyState> states = stepContext.states;

            B3_ASSERT(endIndex <= world.bodyMoveEvents.count);

            bool enableSleep = world.enableSleep;
            bool enableContinuous = world.enableContinuous;
            float timeStep = stepContext.dt;
            float invTimeStep = stepContext.inv_dt;
            ushort worldId = world.worldId;

            // The body move event array has should already have the correct size
            Span<B3BodyMoveEvent> moveEvents = world.bodyMoveEvents.data;

            B3TaskContext taskContext = world.taskContexts.data[workerIndex];
            ref B3BitSet awakeIslandBitSet = ref taskContext.awakeIslandBitSet;

            float speculativeScalar = B3_SPECULATIVE_DISTANCE;

            for (int simIndex = startIndex; simIndex < endIndex; ++simIndex)
            {
                ref B3BodyState state = ref states[simIndex];
                ref B3BodySim sim = ref sims[simIndex];

                Vector3 v = state.linearVelocity;
                Vector3 w = state.angularVelocity;
                Vector3 localOmega = b3InvRotateVector(sim.transform.q, w);
                Vector3 localDeltaRotation = b3InvRotateVector(sim.transform.q, state.deltaRotation.v);

                if (b3IsValidVec3(v) == false || b3IsValidVec3(w) == false)
                {
                    string name = b3FindNameWithDefault(world.names, bodies[sim.bodyId].nameId, "NULL");
                    b3Log($"unstable: {name}");
                }

                B3_ASSERT(b3IsValidVec3(v));
                B3_ASSERT(b3IsValidVec3(w));

                sim.center = b3OffsetPos(sim.center, state.deltaPosition);
                sim.transform.q = b3NormalizeQuat(b3MulQuat(state.deltaRotation, sim.transform.q));

                // Use the velocity of the farthest point on the body to account for rotation.
                Vector3 velocityArc = b3ModifiedCross(b3Abs(localOmega), sim.maxExtent);
                float maxVelocity = b3Length(v) + b3Length(velocityArc);

                // Sleep needs to observe position correction as well as true velocity.
                // q = [sin(theta/2) * v, cos(theta/2)]
                // for small angles abs(theta) ~= 2 * length(sin(theta/2) * v)
                Vector3 rotationArc = b3ModifiedCross(b3Abs(localDeltaRotation), sim.maxExtent);
                float maxDeltaPosition = b3Length(state.deltaPosition) + 2.0f * b3Length(rotationArc);

                // Position correction is not as important for sleep as true velocity.
                float positionSleepFactor = 0.5f;
                float sleepVelocity = b3MaxFloat(maxVelocity, positionSleepFactor * invTimeStep * maxDeltaPosition);

                // reset state deltas
                state.deltaPosition = b3Vec3_zero;
                state.deltaRotation = b3Quat_identity;

                sim.transform.p = b3OffsetPos(sim.center, b3Neg(b3RotateVector(sim.transform.q, sim.localCenter)));

                // cache miss here, however I need the shape list below
                B3Body body = bodies[sim.bodyId];
                body.bodyMoveIndex = simIndex;
                body.sleepVelocity = sleepVelocity;

                moveEvents[simIndex].userData = body.userData;
                moveEvents[simIndex].transform = sim.transform;
                moveEvents[simIndex].bodyId = new B3BodyId { index1 = sim.bodyId + 1, world0 = worldId, generation = body.generation };
                moveEvents[simIndex].fellAsleep = false;

                // reset applied force and torque
                sim.force = b3Vec3_zero;
                sim.torque = b3Vec3_zero;

                // If you hit this then it means you deferred mass computation but never called b3Body_ApplyMassFromShapes
                // or b3Body_SetMassData.
                B3_ASSERT((body.flags & (uint)B3BodyFlags.b3_dirtyMass) == 0);

                // Clear the transient flags (fast, speed capped, had TOI). These flags are conditionally set
                // as part of the code below.
                body.flags &= ~(uint)B3BodyFlags.b3_bodyTransientFlags;
                sim.flags &= ~((uint)B3BodyFlags.b3_isFast | (uint)B3BodyFlags.b3_bodyTransientFlags);

                // The body state flag knows about speed capping (used for debug draw).
                body.flags |= (state.flags & (uint)B3BodyFlags.b3_isSpeedCapped);
                state.flags &= ~(uint)B3BodyFlags.b3_bodyTransientFlags;

                if (enableSleep == false || (body.flags & (uint)B3BodyFlags.b3_enableSleep) == 0 || sleepVelocity > body.sleepThreshold)
                {
                    // Body is not sleepy
                    body.sleepTime = 0.0f;

                    float safetyFactor = body.safetyFactor;
                    float maxMotion = b3MaxFloat(maxDeltaPosition, maxVelocity * timeStep);
                    if (body.type == B3BodyType.b3_dynamicBody && enableContinuous && maxMotion > safetyFactor * sim.minExtent)
                    {
                        // This flag is used for debug draw and contact recycling.
                        sim.flags |= (uint)B3BodyFlags.b3_isFast;

                        // Store in fast array for the continuous collision stage
                        // This is deterministic because the order of TOI sweeps doesn't matter
                        if ((sim.flags & (uint)B3BodyFlags.b3_isBullet) != 0)
                        {
                            int bulletIndex = b3AtomicFetchAddInt(ref stepContext.bulletBodyCount, 1);
                            stepContext.bulletBodies[bulletIndex] = simIndex;
                        }
                        else
                        {
                            b3SolveContinuous(world, simIndex, taskContext, timeStep);
                        }
                    }
                    else
                    {
                        // Body is safe to advance
                        sim.center0 = sim.center;
                        sim.rotation0 = sim.transform.q;
                    }
                }
                else
                {
                    // Body is safe to advance and is falling asleep
                    sim.center0 = sim.center;
                    sim.rotation0 = sim.transform.q;
                    body.sleepTime += timeStep;
                }

                // Update world space inverse inertia tensor.
                B3Matrix3 rotationMatrix = b3MakeMatrixFromQuat(sim.transform.q);
                sim.invInertiaWorld = b3MulMM(b3MulMM(rotationMatrix, sim.invInertiaLocal), b3Transpose(rotationMatrix));

                // Any single body in an island can keep it awake
                B3Island island = b3Array_Get(ref world.islands, body.islandId);
                if (body.sleepTime < B3_TIME_TO_SLEEP)
                {
                    // keep island awake
                    int islandIndex = island.localIndex;
                    b3SetBit(ref awakeIslandBitSet, (uint)islandIndex);
                }
                else if (island.constraintRemoveCount > 0)
                {
                    // Body wants to sleep but its island needs splitting first. Track the sleepiest candidate.
                    // Break sleep time ties using the island id to ensure determinism. The cross worker reduction
                    // breaks ties the same way.
                    if (body.sleepTime > taskContext.splitSleepTime || (body.sleepTime == taskContext.splitSleepTime && body.islandId > taskContext.splitIslandId))
                    {
                        // pick the sleepiest candidate
                        taskContext.splitIslandId = body.islandId;
                        taskContext.splitSleepTime = body.sleepTime;
                    }
                }

                // Update shapes AABBs
                // For fast non-bullet bodies the AABB has already been updated in b3SolveContinuous
                // For fast bullet bodies the AABB will be updated at a later stage
                if ((sim.flags & (uint)B3BodyFlags.b3_isFast) == 0)
                {
                    B3WorldTransform transform = sim.transform;
                    int shapeId = body.headShapeId;
                    while (shapeId != B3_NULL_INDEX)
                    {
                        B3Shape shape = b3Array_Get(ref world.shapes, shapeId);

                        B3AABB aabb = b3ComputeFatShapeAABB(shape, transform, speculativeScalar);
                        shape.aabb = aabb;

                        ref B3AABB shapeFatAABB = ref world.fatAABBs.data[shapeId];
                        if (b3AABB_Contains(shapeFatAABB, aabb) == false)
                        {
                            shapeFatAABB = b3AABB_Inflate(aabb, shape.aabbMargin);

                            // Mark the hierarchy as moved using atomic operations.
                            b3BroadPhase_MarkProxyMoved(world.broadPhase, shape.proxyKey, shapeFatAABB);
                        }

                        shapeId = shape.nextShapeId;
                    }
                }
            }
        }

        /// <summary>
        /// A block is a range of tasks, a start index and count as a sub-array. Each worker receives at
        /// most M blocks of work. The workers may receive less blocks if there is not sufficient work.
        /// Each block of work has a minimum number of elements (block size). This in turn may limit the
        /// number of blocks. If there are many elements then the block size is increased so there are
        /// still at most M blocks of work per worker. M is a tunable number that has two goals:
        /// 1. keep M small to reduce overhead
        /// 2. keep M large enough for other workers to be able to steal work
        /// The block size is a power of two to make math efficient.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static B3BlockDim b3ComputeBlockCount(int itemCount, int minSize, int maxBlockCount)
        {
            B3BlockDim dim = default;
            if (itemCount == 0)
            {
                return dim;
            }

            if (itemCount <= minSize * maxBlockCount)
            {
                dim.size = minSize;
            }
            else
            {
                dim.size = (itemCount + maxBlockCount - 1) / maxBlockCount;
            }

            dim.count = (itemCount + dim.size - 1) / dim.size;

            B3_ASSERT(dim.count >= 1);
            B3_ASSERT(dim.size * dim.count >= itemCount);

            return dim;
        }

        /// <summary>
        /// Initialize solver blocks for a contiguous range of items. Computes block size internally
        /// from the same parameters used by b3ComputeBlockCount. The atomic claim counter is zeroed
        /// so workers can CAS (0, 1) on the first stage that owns these blocks.
        /// </summary>
        public static void b3InitBlocks(Span<B3SyncBlock> blocks, B3BlockDim dim, int itemCount, byte blockType, byte colorIndex)
        {
            if (dim.count == 0)
            {
                return;
            }

            B3_ASSERT(itemCount >= dim.count);

            // Compute the number of elements per block
            int blockSize = dim.size;

            // Simulation too big
            B3_ASSERT(blockSize <= 65535);

            for (int i = 0; i < dim.count; ++i)
            {
                blocks[i].block.startIndex = i * blockSize;
                blocks[i].block.count = (ushort)blockSize;
                blocks[i].block.blockType = blockType;
                blocks[i].block.colorIndex = colorIndex;
                b3AtomicStoreInt(ref blocks[i].syncIndex, 0);
            }

            // The last block may not be full
            blocks[dim.count - 1].block.count = (ushort)(itemCount - (dim.count - 1) * blockSize);

            B3_VALIDATE(blocks[dim.count - 1].block.count <= blockSize);
            B3_VALIDATE((dim.count - 1) * dim.size + blocks[dim.count - 1].block.count == itemCount);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<B3SolverStage> b3InitStage(Span<B3SolverStage> stage, B3SolverStageType type, B3Slice<B3SyncBlock> blocks,
            int blockCount, byte colorIndex)
        {
            stage[0].type = type;
            stage[0].blocks = blocks;
            stage[0].blockCount = blockCount;
            stage[0].colorIndex = colorIndex;
            b3AtomicStoreInt(ref stage[0].completionCount, 0);
            return stage[1..];
        }

        /// <summary>
        /// Initialize one stage per color for each iteration. Used for warm start, solve, relax, and restitution.
        /// All iterations of a given color share the same b3SyncBlock array so the per-block syncIndex
        /// grows monotonically across stages within that color.
        /// </summary>
        public static Span<B3SolverStage> b3InitColorStages(Span<B3SolverStage> stage, B3SolverStageType type, int iterations,
            int activeColorCount, scoped Span<B3Slice<B3SyncBlock>> colorBlocks, scoped Span<int> colorBlockCounts, scoped Span<int> activeColorIndices)
        {
            for (int j = 0; j < iterations; ++j)
            {
                for (int i = 0; i < activeColorCount; ++i)
                {
                    stage = b3InitStage(stage, type, colorBlocks[i], colorBlockCounts[i], (byte)activeColorIndices[i]);
                }
            }
            return stage;
        }

        public static void b3ExecuteBlock(ref B3SolverStage stage, B3StepContext context, B3SolverBlock block, int workerIndex)
        {
            B3SolverStageType stageType = stage.type;
            B3SolverBlockType blockType = (B3SolverBlockType)block.blockType;

            switch (stageType)
            {
                case B3SolverStageType.b3_stagePrepareJoints:
                    b3PrepareJointsTask(block, context);
                    break;

                case B3SolverStageType.b3_stagePrepareWideContacts:
                    b3PrepareContacts_Convex(block, context);
                    break;

                case B3SolverStageType.b3_stagePrepareContacts:
                    b3PrepareContacts_MeshWide(block, context);
                    break;

                case B3SolverStageType.b3_stageIntegrateVelocities:
                    b3IntegrateVelocitiesTask(block, context);
                    break;

                case B3SolverStageType.b3_stageWarmStart:
                    if (blockType == B3SolverBlockType.b3_graphJointBlock)
                    {
                        b3WarmStartJointsTask(block, context);
                    }
                    else if (blockType == B3SolverBlockType.b3_graphWideContactBlock)
                    {
                        b3WarmStartContacts_Convex(block, context);
                    }
                    else
                    {
                        b3WarmStartContacts_MeshWide(block, context);
                    }
                    break;

                case B3SolverStageType.b3_stageSolve:
                    if (blockType == B3SolverBlockType.b3_graphJointBlock)
                    {
                        bool useBias = true;
                        b3SolveJointsTask(block, context, useBias, workerIndex);
                    }
                    else if (blockType == B3SolverBlockType.b3_graphWideContactBlock)
                    {
                        b3PushContacts_Convex(block, context);
                    }
                    else
                    {
                        b3PushContacts_MeshWide(block, context);
                    }
                    break;

                case B3SolverStageType.b3_stageIntegratePositions:
                    b3IntegratePositionsTask(block, context);
                    break;

                case B3SolverStageType.b3_stageRelax:
                    if (blockType == B3SolverBlockType.b3_graphJointBlock)
                    {
                        bool useBias = false;
                        b3SolveJointsTask(block, context, useBias, workerIndex);
                    }
                    else if (blockType == B3SolverBlockType.b3_graphWideContactBlock)
                    {
                        b3SolveContacts_Convex(block, context);
                    }
                    else
                    {
                        b3SolveContacts_MeshWide(block, context);
                    }
                    break;

                case B3SolverStageType.b3_stageRestitution:
                    if (blockType == B3SolverBlockType.b3_graphWideContactBlock)
                    {
                        b3ApplyRestitution_Convex(block, context);
                    }
                    else if (blockType == B3SolverBlockType.b3_graphContactBlock)
                    {
                        b3ApplyRestitution_MeshWide(block, context);
                    }
                    break;

                case B3SolverStageType.b3_stageStoreWideImpulses:
                    b3StoreImpulses_Convex(block, context, workerIndex);
                    break;

                case B3SolverStageType.b3_stageStoreImpulses:
                    b3StoreImpulses_MeshWide(block, context, workerIndex);
                    break;
            }
        }

        /// <summary>
        /// This staggers the worker start indices so they avoid touching the same solver blocks
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetWorkerStartIndex(int workerIndex, int blockCount, int workerCount)
        {
            if (blockCount <= workerCount)
            {
                return workerIndex < blockCount ? workerIndex : B3_NULL_INDEX;
            }

            int blocksPerWorker = blockCount / workerCount;
            int remainder = blockCount - blocksPerWorker * workerCount;
            return blocksPerWorker * workerIndex + b3MinInt(remainder, workerIndex);
        }

        /// <summary>
        /// Execute a stage, which is an array of solver blocks, each controlled with an atomic sync index.
        /// Each worker starts at its home index and sweeps the ring, CAS-claiming any unclaimed blocks.
        /// </summary>
        public static void b3ExecuteStage(ref B3SolverStage stage, B3StepContext context, int previousSyncIndex, int syncIndex, int workerIndex)
        {
            int completedCount = 0;
            Span<B3SyncBlock> blocks = stage.blocks;
            int blockCount = stage.blockCount;

            int startIndex = GetWorkerStartIndex(workerIndex, blockCount, context.workerCount);
            if (startIndex == B3_NULL_INDEX)
            {
                if (workerIndex != context.orchestratorIndex)
                {
                    return;
                }

                startIndex = 0;
            }

            B3_ASSERT(0 <= startIndex && startIndex < blockCount);

            int blockIndex = startIndex;
            for (int i = 0; i < blockCount; ++i)
            {
                if (b3AtomicCompareExchangeInt(ref blocks[blockIndex].syncIndex, previousSyncIndex, syncIndex))
                {
                    B3_ASSERT(completedCount < blockCount);

                    // Pass the descriptor by value -- the wrapping b3SyncBlock holds the atomic
                    // syncIndex but we only copy .block, so the struct copy never aliases the CAS target.
                    b3ExecuteBlock(ref stage, context, blocks[blockIndex].block, workerIndex);
                    completedCount += 1;
                }

                blockIndex += 1;
                if (blockIndex >= blockCount)
                {
                    blockIndex = 0;
                }
            }

            b3AtomicFetchAddInt(ref stage.completionCount, completedCount);
        }

        /// <summary>
        /// Execute a stage on the orchestrator, whichever solver task claimed that role.
        /// </summary>
        public static void b3ExecuteMainStage(ref B3SolverStage stage, B3StepContext context, uint syncBits)
        {
            int blockCount = stage.blockCount;
            if (blockCount == 0)
            {
                return;
            }

            int workerIndex = context.orchestratorIndex;

            if (blockCount == 1)
            {
                b3ExecuteBlock(ref stage, context, stage.blocks[0].block, workerIndex);
            }
            else
            {
                b3AtomicStoreU32(ref context.atomicSyncBits, syncBits);

                int syncIndex = (int)((syncBits >> 16) & 0xFFFF);
                B3_ASSERT(syncIndex > 0);
                int previousSyncIndex = syncIndex - 1;

                b3ExecuteStage(ref stage, context, previousSyncIndex, syncIndex, workerIndex);

                // Spin waiting for thieves to finish
                while (b3AtomicLoadInt(ref stage.completionCount) != blockCount)
                {
                    b3Pause();
                }

                b3AtomicStoreInt(ref stage.completionCount, 0);
            }
        }

        /// <summary>
        /// Parallel solver task
        /// </summary>
        public static void b3SolverTask(object taskContext)
        {
            B3WorkerContext workerContext = (B3WorkerContext)taskContext;
            int workerIndex = workerContext.workerIndex;
            B3StepContext context = workerContext.context;
            int activeColorCount = context.activeColorCount;
            Span<B3SolverStage> stages = context.stages;
            ref B3Profile profile = ref context.world.profile;

            if (b3AtomicCompareExchangeInt(ref context.orchestratorClaimed, 0, 1))
            {
                context.orchestratorIndex = workerIndex;

                // The orchestrator synchronizes the workers and does work itself.
                //
                // This needs to be a task for the main thread because the user's task system may execute
                // the tasks serially and this is the first task. This single task is able to fully
                // complete all work even if all other workers are blocked.

                // Stages are re-used by loops so that I don't need more stages for large substep counts.
                // The sync indices grow monotonically for the body/graph/constraint groupings because they share solver blocks.
                // The stage index and sync indices are combined in to sync bits for atomic synchronization.
                // The workers need to compute the previous sync index for a given stage so that CAS works correctly. This
                // setup makes this easy to do.

                ulong ticks = b3GetTicks();

                int bodySyncIndex = 1;
                int stageIndex = 0;

                // Prepare joint constraints
                uint jointSyncIndex = 1;
                uint syncBits = (jointSyncIndex << 16) | (uint)stageIndex;
                B3_ASSERT(stages[stageIndex].type == B3SolverStageType.b3_stagePrepareJoints);
                b3ExecuteMainStage(ref stages[stageIndex], context, syncBits);
                stageIndex += 1;
                jointSyncIndex += 1;

                // Prepare convex contact constraints
                uint convexSyncIndex = 1;
                syncBits = (convexSyncIndex << 16) | (uint)stageIndex;
                B3_ASSERT(stages[stageIndex].type == B3SolverStageType.b3_stagePrepareWideContacts);
                b3ExecuteMainStage(ref stages[stageIndex], context, syncBits);
                stageIndex += 1;
                convexSyncIndex += 1;

                // Prepare mesh contact constraints
                uint meshSyncIndex = 1;
                syncBits = (meshSyncIndex << 16) | (uint)stageIndex;
                B3_ASSERT(stages[stageIndex].type == B3SolverStageType.b3_stagePrepareContacts);
                b3ExecuteMainStage(ref stages[stageIndex], context, syncBits);
                stageIndex += 1;
                meshSyncIndex += 1;

                // Single-threaded overflow work. These constraints don't fit in the graph coloring.
                b3PrepareJoints_Overflow(context);
                b3PrepareContacts_Overflow(context);

                profile.prepareConstraints += b3GetMillisecondsAndReset(ref ticks);

                int graphSyncIndex = 1;
                int subStepCount = context.subStepCount;
                for (int subStepIndex = 0; subStepIndex < subStepCount; ++subStepIndex)
                {
                    // stageIndex restarted each iteration
                    // syncBits still increases monotonically because the upper bits increase each iteration
                    int iterationStageIndex = stageIndex;

                    // Integrate velocities
                    syncBits = (uint)((bodySyncIndex << 16) | iterationStageIndex);
                    B3_ASSERT(stages[iterationStageIndex].type == B3SolverStageType.b3_stageIntegrateVelocities);
                    b3ExecuteMainStage(ref stages[iterationStageIndex], context, syncBits);
                    iterationStageIndex += 1;
                    bodySyncIndex += 1;

                    profile.integrateVelocities += b3GetMillisecondsAndReset(ref ticks);

                    // Warm start constraints
                    b3WarmStartJoints_Overflow(context);
                    b3WarmStartContacts_Overflow(context);

                    for (int colorIndex = 0; colorIndex < activeColorCount; ++colorIndex)
                    {
                        syncBits = (uint)((graphSyncIndex << 16) | iterationStageIndex);
                        B3_ASSERT(stages[iterationStageIndex].type == B3SolverStageType.b3_stageWarmStart);
                        b3ExecuteMainStage(ref stages[iterationStageIndex], context, syncBits);
                        iterationStageIndex += 1;
                    }
                    graphSyncIndex += 1;

                    profile.warmStart += b3GetMillisecondsAndReset(ref ticks);

                    // Solve constraints
                    bool useBias = true;
                    for (int j = 0; j < ITERATIONS; ++j)
                    {
                        // Overflow constraints have lower priority. Typically these are dynamic-vs-dynamic.
                        b3SolveJoints_Overflow(context, useBias);
                        b3PushContacts_Overflow(context);

                        for (int colorIndex = 0; colorIndex < activeColorCount; ++colorIndex)
                        {
                            syncBits = (uint)((graphSyncIndex << 16) | iterationStageIndex);
                            B3_ASSERT(stages[iterationStageIndex].type == B3SolverStageType.b3_stageSolve);
                            b3ExecuteMainStage(ref stages[iterationStageIndex], context, syncBits);
                            iterationStageIndex += 1;
                        }
                        graphSyncIndex += 1;
                    }

                    profile.solveImpulses += b3GetMillisecondsAndReset(ref ticks);

                    // Integrate positions
                    B3_ASSERT(stages[iterationStageIndex].type == B3SolverStageType.b3_stageIntegratePositions);
                    syncBits = (uint)((bodySyncIndex << 16) | iterationStageIndex);
                    b3ExecuteMainStage(ref stages[iterationStageIndex], context, syncBits);
                    iterationStageIndex += 1;
                    bodySyncIndex += 1;

                    profile.integratePositions += b3GetMillisecondsAndReset(ref ticks);

                    // Relax constraints
                    useBias = false;
                    for (int j = 0; j < RELAX_ITERATIONS; ++j)
                    {
                        b3SolveJoints_Overflow(context, useBias);
                        b3SolveContacts_Overflow(context);

                        for (int colorIndex = 0; colorIndex < activeColorCount; ++colorIndex)
                        {
                            syncBits = (uint)((graphSyncIndex << 16) | iterationStageIndex);
                            B3_ASSERT(stages[iterationStageIndex].type == B3SolverStageType.b3_stageRelax);
                            b3ExecuteMainStage(ref stages[iterationStageIndex], context, syncBits);
                            iterationStageIndex += 1;
                        }
                        graphSyncIndex += 1;
                    }

                    profile.relaxImpulses += b3GetMillisecondsAndReset(ref ticks);
                }

                // Advance the stage according to the sub-stepping tasks just completed
                // integrate velocities / warm start / solve / integrate positions / relax
                stageIndex += 1 + activeColorCount + ITERATIONS * activeColorCount + 1 + RELAX_ITERATIONS * activeColorCount;

                int restitutionIterations = context.world.restitutionIterations;
                if (restitutionIterations > 0 && b3AtomicLoadInt(ref context.anyRestitution) != 0)
                {
                    for (int j = 0; j < restitutionIterations; ++j)
                    {
                        b3ApplyRestitution_Overflow(context);

                        int iterationStageIndex = stageIndex;
                        for (int colorIndex = 0; colorIndex < activeColorCount; ++colorIndex)
                        {
                            syncBits = (uint)((graphSyncIndex << 16) | iterationStageIndex);
                            B3_ASSERT(stages[iterationStageIndex].type == B3SolverStageType.b3_stageRestitution);
                            b3ExecuteMainStage(ref stages[iterationStageIndex], context, syncBits);
                            iterationStageIndex += 1;
                        }
                        graphSyncIndex += 1;
                    }

                    profile.restitution += b3GetMillisecondsAndReset(ref ticks);
                }

                stageIndex += activeColorCount;

                // Store impulses
                b3StoreImpulses_Overflow(context);

                syncBits = (convexSyncIndex << 16) | (uint)stageIndex;
                B3_ASSERT(stages[stageIndex].type == B3SolverStageType.b3_stageStoreWideImpulses);
                b3ExecuteMainStage(ref stages[stageIndex], context, syncBits);
                stageIndex += 1;

                syncBits = (meshSyncIndex << 16) | (uint)stageIndex;
                B3_ASSERT(stages[stageIndex].type == B3SolverStageType.b3_stageStoreImpulses);
                b3ExecuteMainStage(ref stages[stageIndex], context, syncBits);
                stageIndex += 1;

                profile.storeImpulses += b3GetMillisecondsAndReset(ref ticks);

                // Signal workers to finish
                b3AtomicStoreU32(ref context.atomicSyncBits, (2147483647 * 2u + 1u));

                B3_ASSERT(stageIndex == context.stageCount);
                return;
            }

            // Worker spins and waits for work
            uint lastSyncBits = 0;
            // uint64_t maxSpinTime = 10;
            while (true)
            {
                // Spin until main thread bumps changes the sync bits. This can waste significant time overall, but it is necessary for
                // parallel simulation with graph coloring.
                // todo improve this spinner
                uint syncBits = 0;
                int spinCount = 0;
                while ((syncBits = b3AtomicLoadU32(ref context.atomicSyncBits)) == lastSyncBits)
                {
                    if (spinCount > 5)
                    {
                        b3Yield();
                        spinCount = 0;
                    }
                    else
                    {
                        // Using the cycle counter helps to account for variation in mm_pause timing across different
                        // CPUs. However, this is X64 only.
                        // uint64_t prev = __rdtsc();
                        // do
                        //{
                        //	b3Pause();
                        //}
                        // while ((__rdtsc() - prev) < maxSpinTime);
                        // maxSpinTime += 10;
                        b3Pause();
                        b3Pause();
                        spinCount += 1;
                    }
                }

                if (syncBits == (2147483647 * 2u + 1u))
                {
                    // sentinel hit
                    break;
                }

                int stageIndex = (int)(syncBits & 0xFFFF);
                B3_ASSERT(stageIndex < context.stageCount);

                int syncIndex = (int)((syncBits >> 16) & 0xFFFF);
                B3_ASSERT(syncIndex > 0);

                int previousSyncIndex = syncIndex - 1;

                ref B3SolverStage stage = ref stages[stageIndex];
                b3ExecuteStage(ref stage, context, previousSyncIndex, syncIndex, workerIndex);

                lastSyncBits = syncBits;
            }
        }

        public static void b3BulletBodyTask(int startIndex, int endIndex, int workerIndex, object context)
        {
            B3StepContext stepContext = (B3StepContext)context;
            B3TaskContext taskContext = b3Array_Get(ref stepContext.world.taskContexts, workerIndex);

            B3_ASSERT(startIndex <= endIndex);

            for (int i = startIndex; i < endIndex; ++i)
            {
                int simIndex = stepContext.bulletBodies[i];
                b3SolveContinuous(stepContext.world, simIndex, taskContext, stepContext.dt);
            }
        }

        /// <summary>
        /// Solve with graph coloring
        /// </summary>
        public static bool b3BeginSolve(B3World world, B3StepContext stepContext)
        {
            int simdShift = world.simdWidth == 8 ? 3 : 2;

            // Only count steps that advance the simulation
            world.stepIndex += 1;

            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            int awakeBodyCount = awakeSet.bodySims.count;
            if (awakeBodyCount == 0)
            {
                return false;
            }

            stepContext.awakeBodyCount = awakeBodyCount;

            // Solve constraints using graph coloring
            {
                ulong setupTicks = b3GetTicks();

                // Prepare buffers for continuous collision (fast bodies)
                b3AtomicStoreInt(ref stepContext.bulletBodyCount, 0);
                stepContext.bulletBodies = b3StackAlloc<int>(world.stack, awakeBodyCount, "bullet bodies");

                B3ConstraintGraph graph = world.constraintGraph;
                B3GraphColor[] colors = graph.colors;

                stepContext.sims = awakeSet.bodySims.data;
                stepContext.staticSims = b3GetSolverSet(world, (int)B3SetType.b3_staticSet).bodySims.data;
                stepContext.states = awakeSet.bodyStates.data;

                // count contacts, joints, and colors
                int activeColorCount = 0;
                for (int i = 0; i < B3_GRAPH_COLOR_COUNT - 1; ++i)
                {
                    int perColorContactCount = colors[i].convexContacts.count + colors[i].contacts.count;
                    int perColorJointCount = colors[i].jointSims.count;
                    int occupancyCount = perColorContactCount + perColorJointCount;
                    activeColorCount += occupancyCount > 0 ? 1 : 0;
                }

                // prepare for move events
                b3Array_Resize(ref world.bodyMoveEvents, awakeBodyCount);

                int workerCount = world.workerCount;

                // Target 4 blocks per worker to allow work stealing
                int maxBlockCount = 4 * workerCount;

                // Body blocks are for parallel iteration over bodies directly (integration, update transforms)
                int minBodiesPerBlock = 32;
                B3BlockDim bodyDim = b3ComputeBlockCount(awakeBodyCount, minBodiesPerBlock, maxBlockCount);

                int minContactsPerBlock = 4;
                int minJointsPerBlock = 4;

                // Configure blocks for tasks parallel-for each active graph color
                // The blocks are a mix of convex contact, mesh contact, and joint blocks
                B3FixedArray24<int> activeColorIndices = default;
                B3FixedArray24<int> colorWideContactCounts = default;
                B3FixedArray24<int> colorMeshContactCounts = default;
                B3FixedArray24<int> colorMeshGroupCounts = default;
                B3FixedArray24<int> colorJointCounts = default;
                B3FixedArray24<B3BlockDim> graphWideContactDims = default;
                B3FixedArray24<B3BlockDim> graphMeshContactDims = default;
                B3FixedArray24<B3BlockDim> graphJointDims = default;
                int graphBlockCount = 0;

                // c is the active color index
                int wideContactCount = 0;
                int meshContactCount = 0;
                int meshGroupCount = 0;
                int jointCount = 0;
                int c = 0;
                for (int i = 0; i < B3_GRAPH_COLOR_COUNT - 1; ++i)
                {
                    B3GraphColor color = colors[i];
                    int colorConvexContactCount = color.convexContacts.count;
                    int colorMeshContactCount = color.contacts.count;
                    int colorJointCount = color.jointSims.count;

                    if (colorConvexContactCount + colorMeshContactCount + colorJointCount == 0)
                    {
                        continue;
                    }

                    activeColorIndices[c] = i;

                    // Ceiling for wide constraint count
                    int colorWideConstraintCount = colorConvexContactCount > 0 ? ((colorConvexContactCount - 1) >> simdShift) + 1 : 0;
                    wideContactCount += colorWideConstraintCount;
                    colorWideContactCounts[c] = colorWideConstraintCount;

                    colorMeshContactCounts[c] = colorMeshContactCount;
                    meshContactCount += colorMeshContactCount;

                    int colorMeshGroupCount = colorMeshContactCount > 0 ? ((colorMeshContactCount - 1) >> simdShift) + 1 : 0;
                    colorMeshGroupCounts[c] = colorMeshGroupCount;
                    meshGroupCount += colorMeshGroupCount;

                    colorJointCounts[c] = colorJointCount;
                    jointCount += colorJointCount;

                    // Solver block dimensions
                    graphWideContactDims[c] = b3ComputeBlockCount(colorWideConstraintCount, minContactsPerBlock, maxBlockCount);
                    graphMeshContactDims[c] = b3ComputeBlockCount(colorMeshGroupCount, minContactsPerBlock, maxBlockCount);
                    graphJointDims[c] = b3ComputeBlockCount(colorJointCount, minJointsPerBlock, maxBlockCount);
                    graphBlockCount += graphWideContactDims[c].count + graphMeshContactDims[c].count + graphJointDims[c].count;

                    c += 1;
                }
                activeColorCount = c;

                // Prepare and store run as one flat parallel-for over the entire wide constraint range,
                // partitioned into uniformly sized blocks. Color info is consulted inside the task via
                // a small span array, so blocks do not need to honor color boundaries here.
                B3BlockDim convexPrepareDim = b3ComputeBlockCount(wideContactCount, minContactsPerBlock, maxBlockCount);
                B3BlockDim meshPrepareDim = b3ComputeBlockCount(meshGroupCount, minContactsPerBlock, maxBlockCount);
                B3BlockDim jointPrepareDim = b3ComputeBlockCount(jointCount, minJointsPerBlock, maxBlockCount);

                B3WideConstraints wideConstraints = B3WideConstraints.Create(world.simdWidth, wideContactCount, wideContactCount);

                int[] meshLaneOrder = b3StackAlloc<int>(world.stack, meshContactCount, "mesh lane order");
                int[] meshManifoldStarts = b3StackAlloc<int>(world.stack, (meshGroupCount + 1), "mesh manifold starts");

                // Sort mesh contacts by manifold count so that contacts with more manifolds are solved
                // together keeping the SIMD lanes fuller and less ragged.
                int meshSlotCount = 0;
                {
                    int maxManifoldCount = 0;
                    for (int i = 0; i < activeColorCount; ++i)
                    {
                        B3GraphColor color = colors[activeColorIndices[i]];
                        ReadOnlySpan<B3ContactSpec> specs = color.contacts.data;
                        int colorContactCount = colorMeshContactCounts[i];
                        for (int j = 0; j < colorContactCount; ++j)
                        {
                            maxManifoldCount = b3MaxInt(maxManifoldCount, specs[j].manifoldCount);
                        }
                    }

                    Span<int> bucketStarts = b3StackAlloc<int>(world.stack, (maxManifoldCount + 1), "mesh buckets");

                    int orderBase = 0;
                    int groupBase = 0;
                    for (int i = 0; i < activeColorCount; ++i)
                    {
                        B3GraphColor color = colors[activeColorIndices[i]];
                        int colorContactCount = colorMeshContactCounts[i];
                        if (colorContactCount == 0)
                        {
                            continue;
                        }

                        ReadOnlySpan<B3ContactSpec> specs = color.contacts.data;
                        Span<int> order = meshLaneOrder.AsSpan(orderBase);

                        for (int k = 0; k <= maxManifoldCount; ++k)
                        {
                            bucketStarts[k] = 0;
                        }

                        for (int j = 0; j < colorContactCount; ++j)
                        {
                            bucketStarts[specs[j].manifoldCount] += 1;
                        }

                        int start = 0;
                        for (int k = maxManifoldCount; k >= 0; --k)
                        {
                            int count = bucketStarts[k];
                            bucketStarts[k] = start;
                            start += count;
                        }

                        for (int j = 0; j < colorContactCount; ++j)
                        {
                            order[bucketStarts[specs[j].manifoldCount]++] = j;
                        }

                        int colorMeshGroupCount = colorMeshGroupCounts[i];
                        for (int g = 0; g < colorMeshGroupCount; ++g)
                        {
                            int slotCount = specs[order[g << simdShift]].manifoldCount;
                            meshManifoldStarts[groupBase + g] = meshSlotCount;
                            meshSlotCount += slotCount;
                        }

                        orderBase += colorContactCount;
                        groupBase += colorMeshGroupCount;
                    }

                    B3_ASSERT(orderBase == meshContactCount);
                    B3_ASSERT(groupBase == meshGroupCount);
                    meshManifoldStarts[meshGroupCount] = meshSlotCount;

                    b3StackFree(world.stack, bucketStarts);
                }

                B3WideConstraints wideMeshConstraints = B3WideConstraints.Create(world.simdWidth, meshGroupCount, meshSlotCount);

                B3GraphColor overflow = colors[B3_OVERFLOW_INDEX];
                int overflowCount = overflow.contacts.count;
                int overflowManifoldCount = 0;
                for (int i = 0; i < overflowCount; ++i)
                {
                    overflow.contacts.data[i].manifoldStart = overflowManifoldCount;
                    overflowManifoldCount += overflow.contacts.data[i].manifoldCount;
                }

                overflow.contactConstraints = b3StackAlloc<B3ContactConstraint>(world.stack, overflowCount, "overflow contacts");
                overflow.manifoldConstraints = b3StackAlloc<B3ManifoldConstraint>(world.stack, overflowManifoldCount, "overflow manifolds");

                // Build the span table for the flat prepare/store parallel-for while I slice the
                // wide constraint buffer across colors. One entry per active color plus a sentinel
                // at wideContactCount.
                Span<B3WidePrepareSpan> widePrepareSpans = stepContext.widePrepareSpans;
                Span<B3MeshPrepareSpan> meshPrepareSpans = stepContext.meshPrepareSpans;
                Span<B3JointPrepareSpan> jointPrepareSpans = stepContext.jointPrepareSpans;

                // Distribute transient constraints to each graph color and prepare spans
                {
                    int wideBase = 0;
                    int contactBase = 0;
                    int meshGroupBase = 0;
                    int jointBase = 0;
                    for (int i = 0; i < activeColorCount; ++i)
                    {
                        int j = activeColorIndices[i];
                        B3GraphColor color = colors[j];

                        int colorConvexContactCount = color.convexContacts.count;
                        widePrepareSpans[i].start = wideBase;
                        widePrepareSpans[i].count = colorConvexContactCount;
                        widePrepareSpans[i].contacts = color.convexContacts.data;

                        if (colorConvexContactCount == 0)
                        {
                            color.wideConstraints = null;
                            color.wideConstraintCount = 0;
                        }
                        else
                        {
                            color.wideConstraints = wideConstraints.Slice(wideBase);

                            int colorContactCountW = ((colorConvexContactCount - 1) >> simdShift) + 1;
                            color.wideConstraintCount = colorContactCountW;
                            wideBase += colorContactCountW;
                        }

                        int colorContactCount = color.contacts.count;
                        meshPrepareSpans[i].start = meshGroupBase;
                        meshPrepareSpans[i].count = colorContactCount;
                        meshPrepareSpans[i].contacts = color.contacts.data;
                        meshPrepareSpans[i].order = new B3Slice<int>(meshLaneOrder, contactBase);

                        if (colorContactCount == 0)
                        {
                            color.wideMeshConstraints = null;
                            color.wideMeshManifoldStarts = null;
                            color.wideMeshConstraintCount = 0;
                        }
                        else
                        {
                            int colorMeshGroupCount = colorMeshGroupCounts[i];
                            color.wideMeshConstraints = wideMeshConstraints.Slice(meshGroupBase);
                            color.wideMeshManifoldStarts = new B3Slice<int>(meshManifoldStarts, meshGroupBase);
                            color.wideMeshConstraintCount = colorMeshGroupCount;
                            meshGroupBase += colorMeshGroupCount;
                            contactBase += colorContactCount;
                        }

                        jointPrepareSpans[i].start = jointBase;
                        jointPrepareSpans[i].count = color.jointSims.count;
                        jointPrepareSpans[i].joints = color.jointSims.data;
                        jointBase += color.jointSims.count;
                    }

                    // Sentinels
                    widePrepareSpans[activeColorCount].start = wideContactCount;
                    widePrepareSpans[activeColorCount].count = 0;
                    widePrepareSpans[activeColorCount].contacts = null;
                    B3_ASSERT(wideBase == wideContactCount);

                    meshPrepareSpans[activeColorCount].start = meshGroupCount;
                    meshPrepareSpans[activeColorCount].count = 0;
                    meshPrepareSpans[activeColorCount].contacts = null;
                    meshPrepareSpans[activeColorCount].order = null;
                    B3_ASSERT(contactBase == meshContactCount);
                    B3_ASSERT(meshGroupBase == meshGroupCount);

                    jointPrepareSpans[activeColorCount].start = jointCount;
                    jointPrepareSpans[activeColorCount].count = 0;
                    jointPrepareSpans[activeColorCount].joints = null;
                    B3_ASSERT(jointBase == jointCount);
                }

                int stageCount = 0;

                // b3_stagePrepareJoints
                stageCount += 1;
                // b3_stagePrepareWideContacts
                stageCount += 1;
                // b3_stagePrepareContacts
                stageCount += 1;
                // b3_stageIntegrateVelocities
                stageCount += 1;
                // b3_stageWarmStart
                stageCount += activeColorCount;
                // b3_stageSolve
                stageCount += ITERATIONS * activeColorCount;
                // b3_stageIntegratePositions
                stageCount += 1;
                // b3_stageRelax
                stageCount += RELAX_ITERATIONS * activeColorCount;
                // b3_stageRestitution
                stageCount += activeColorCount;
                // b3_stageStoreWideImpulses
                stageCount += 1;
                // b3_stageStoreImpulses
                stageCount += 1;

                B3SolverStage[] stages = b3StackAlloc<B3SolverStage>(world.stack, stageCount, "stages");
                B3SyncBlock[] bodyBlocks = b3StackAlloc<B3SyncBlock>(world.stack, bodyDim.count, "body blocks");
                B3SyncBlock[] convexBlocks = b3StackAlloc<B3SyncBlock>(world.stack, convexPrepareDim.count, "convex blocks");
                B3SyncBlock[] meshBlocks = b3StackAlloc<B3SyncBlock>(world.stack, meshPrepareDim.count, "mesh blocks");
                B3SyncBlock[] jointBlocks = b3StackAlloc<B3SyncBlock>(world.stack, jointPrepareDim.count, "joint blocks");
                B3SyncBlock[] graphBlocks = b3StackAlloc<B3SyncBlock>(world.stack, graphBlockCount, "graph blocks");

                // Prepare body blocks
                b3InitBlocks(bodyBlocks, bodyDim, awakeBodyCount, (byte)B3SolverBlockType.b3_bodyBlock, byte.MaxValue);

                // Prepare blocks as a single flat parallel-for over the whole constraint range.
                // The task walks spans to decode flat slot indices back to per-color arrays.
                b3InitBlocks(convexBlocks, convexPrepareDim, wideContactCount, (byte)B3SolverBlockType.b3_wideContactBlock, byte.MaxValue);
                b3InitBlocks(meshBlocks, meshPrepareDim, meshGroupCount, (byte)B3SolverBlockType.b3_contactBlock, byte.MaxValue);
                b3InitBlocks(jointBlocks, jointPrepareDim, jointCount, (byte)B3SolverBlockType.b3_jointBlock, byte.MaxValue);

                // Prepare graph work blocks. Each color gets joint blocks followed by contact blocks.
                B3Slice<B3SyncBlock>[] graphColorBlocks = new B3Slice<B3SyncBlock>[B3_GRAPH_COLOR_COUNT];
                int baseGraphIndex = 0;
                B3FixedArray24<int> graphBlockCounts = default;
                for (int i = 0; i < activeColorCount; ++i)
                {
                    graphColorBlocks[i] = new B3Slice<B3SyncBlock>(graphBlocks, baseGraphIndex);

                    byte colorIndex = (byte)activeColorIndices[i];
                    b3InitBlocks(graphBlocks.AsSpan(baseGraphIndex), graphJointDims[i], colorJointCounts[i], (byte)B3SolverBlockType.b3_graphJointBlock, colorIndex);
                    baseGraphIndex += graphJointDims[i].count;

                    b3InitBlocks(graphBlocks.AsSpan(baseGraphIndex), graphWideContactDims[i], colorWideContactCounts[i], (byte)B3SolverBlockType.b3_graphWideContactBlock, colorIndex);
                    baseGraphIndex += graphWideContactDims[i].count;

                    b3InitBlocks(graphBlocks.AsSpan(baseGraphIndex), graphMeshContactDims[i], colorMeshGroupCounts[i], (byte)B3SolverBlockType.b3_graphContactBlock, colorIndex);
                    baseGraphIndex += graphMeshContactDims[i].count;

                    graphBlockCounts[i] = graphJointDims[i].count + graphWideContactDims[i].count + graphMeshContactDims[i].count;
                }

                B3_ASSERT(baseGraphIndex == graphBlockCount);

                Span<B3SolverStage> stage = stages;
                stage = b3InitStage(stage, B3SolverStageType.b3_stagePrepareJoints, jointBlocks, jointPrepareDim.count, byte.MaxValue);
                stage = b3InitStage(stage, B3SolverStageType.b3_stagePrepareWideContacts, convexBlocks, convexPrepareDim.count, byte.MaxValue);
                stage = b3InitStage(stage, B3SolverStageType.b3_stagePrepareContacts, meshBlocks, meshPrepareDim.count, byte.MaxValue);
                stage = b3InitStage(stage, B3SolverStageType.b3_stageIntegrateVelocities, bodyBlocks, bodyDim.count, byte.MaxValue);
                stage = b3InitColorStages(stage, B3SolverStageType.b3_stageWarmStart, 1, activeColorCount, graphColorBlocks, graphBlockCounts, activeColorIndices);
                stage = b3InitColorStages(stage, B3SolverStageType.b3_stageSolve, ITERATIONS, activeColorCount, graphColorBlocks, graphBlockCounts, activeColorIndices);
                stage = b3InitStage(stage, B3SolverStageType.b3_stageIntegratePositions, bodyBlocks, bodyDim.count, byte.MaxValue);
                stage = b3InitColorStages(stage, B3SolverStageType.b3_stageRelax, RELAX_ITERATIONS, activeColorCount, graphColorBlocks, graphBlockCounts, activeColorIndices);
                stage = b3InitColorStages(stage, B3SolverStageType.b3_stageRestitution, 1, activeColorCount, graphColorBlocks, graphBlockCounts, activeColorIndices);
                stage = b3InitStage(stage, B3SolverStageType.b3_stageStoreWideImpulses, convexBlocks, convexPrepareDim.count, byte.MaxValue);
                stage = b3InitStage(stage, B3SolverStageType.b3_stageStoreImpulses, meshBlocks, meshPrepareDim.count, byte.MaxValue);

                B3_ASSERT((int)b3PtrDiff<B3SolverStage>(stage, stages) == stageCount);

                B3_ASSERT(workerCount <= B3_MAX_WORKERS);

                stepContext.graph = graph;
                stepContext.activeColorCount = activeColorCount;
                stepContext.workerCount = workerCount;
                stepContext.stageCount = stageCount;
                stepContext.stages = stages;
                stepContext.bodyBlocks = bodyBlocks;
                stepContext.convexBlocks = convexBlocks;
                stepContext.meshBlocks = meshBlocks;
                stepContext.jointBlocks = jointBlocks;
                stepContext.graphBlocks = graphBlocks;
                stepContext.wideConstraints = wideConstraints;
                stepContext.wideContactCount = wideContactCount;
                stepContext.wideMeshConstraints = wideMeshConstraints;
                stepContext.wideMeshManifoldStarts = meshManifoldStarts;
                stepContext.meshLaneOrder = meshLaneOrder;
                stepContext.orchestratorIndex = B3_NULL_INDEX;
                b3AtomicStoreU32(ref stepContext.atomicSyncBits, 0);
                b3AtomicStoreInt(ref stepContext.orchestratorClaimed, 0);

                world.profile.solverSetup = b3GetMillisecondsAndReset(ref setupTicks);

                stepContext.constraintTicks = b3GetTicks();

                int jointIdCapacity = b3GetIdCapacity(world.jointIdPool);
                int contactIdCapacity = b3GetIdCapacity(world.contactIdPool);
                for (int i = 0; i < workerCount; ++i)
                {
                    B3TaskContext taskContext = b3Array_Get(ref world.taskContexts, i);
                    b3SetBitCountAndClear(ref taskContext.jointStateBitSet, (uint)jointIdCapacity);
                    b3SetBitCountAndClear(ref taskContext.hitEventBitSet, (uint)contactIdCapacity);
                    taskContext.hasHitEvents = false;
                }

                // Split an awake island. This modifies:
                // - stack allocator
                // - world island array and solver set
                // - island indices on bodies, contacts, and joints
                // I'm squeezing this task in here because it may be expensive and this is a safe place to put it.
                // Note: cannot split islands in parallel with FinalizeBodies
                if (world.splitIslandId != B3_NULL_INDEX)
                {
                    b3AddTask(stepContext, B3TaskType.b3_taskIslandSplit, b3SplitIslandTask, world);
                }

                for (int i = 0; i < workerCount; ++i)
                {
                    B3WorkerContext workerContext = stepContext.workerContexts[i];
                    workerContext.context = stepContext;
                    workerContext.workerIndex = i;

                    b3AddTask(stepContext, B3TaskType.b3_taskSolver, b3SolverTask, workerContext);
                }
            }

            return true;
        }

        public static void b3BeginFinalize(B3World world, B3StepContext stepContext)
        {
            world.splitIslandId = B3_NULL_INDEX;
            world.profile.constraints = b3GetMilliseconds(stepContext.constraintTicks);

            stepContext.transformTicks = b3GetTicks();

            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);
            int awakeBodyCount = stepContext.awakeBodyCount;
            B3_ASSERT(awakeBodyCount == awakeSet.bodySims.count);

            // Prepare the island bit set used in body finalization.
            int awakeIslandCount = awakeSet.islandSims.count;
            for (int i = 0; i < world.workerCount; ++i)
            {
                B3TaskContext taskContext = world.taskContexts.data[i];
                b3Array_Clear(ref taskContext.sensorHits);
                b3SetBitCountAndClear(ref taskContext.awakeIslandBitSet, (uint)awakeIslandCount);
                taskContext.splitIslandId = B3_NULL_INDEX;
                taskContext.splitSleepTime = 0.0f;
            }

            b3ValidateNoMoved(world.broadPhase);

            // Finalize bodies. Must happen after the constraint solver and after island splitting.
            b3StageParallelFor(world, B3TaskType.b3_taskFinalize, b3FinalizeBodiesTask, awakeBodyCount, 8, stepContext);
        }

        public static void b3BeginBullets(B3World world, B3StepContext stepContext)
        {
            // Free in reverse order
            B3GraphColor overflow = world.constraintGraph.colors[B3_OVERFLOW_INDEX];

            b3StackFree(world.stack, stepContext.graphBlocks);
            b3StackFree(world.stack, stepContext.jointBlocks);
            b3StackFree(world.stack, stepContext.meshBlocks);
            b3StackFree(world.stack, stepContext.convexBlocks);
            b3StackFree(world.stack, stepContext.bodyBlocks);
            b3StackFree(world.stack, stepContext.stages);
            b3StackFree(world.stack, overflow.manifoldConstraints);
            b3StackFree(world.stack, overflow.contactConstraints);
            b3StackFree(world.stack, stepContext.wideMeshConstraints);
            b3StackFree(world.stack, stepContext.wideMeshManifoldStarts);
            b3StackFree(world.stack, stepContext.meshLaneOrder);
            b3StackFree(world.stack, stepContext.wideConstraints);

            stepContext.graphBlocks = null;
            stepContext.jointBlocks = null;
            stepContext.meshBlocks = null;
            stepContext.convexBlocks = null;
            stepContext.bodyBlocks = null;
            stepContext.stages = null;
            stepContext.wideMeshConstraints = null;
            stepContext.wideMeshManifoldStarts = null;
            stepContext.meshLaneOrder = null;
            stepContext.wideConstraints = null;

            world.profile.transforms = b3GetMilliseconds(stepContext.transformTicks);

            // Report joint events
            {
                ulong jointEventTicks = b3GetTicks();

                // Gather bits for all joints that have force/torque events
                ref B3BitSet jointStateBitSet = ref world.taskContexts.data[0].jointStateBitSet;
                for (int i = 1; i < world.workerCount; ++i)
                {
                    b3InPlaceUnion(ref jointStateBitSet, world.taskContexts.data[i].jointStateBitSet);
                }

                {
                    uint wordCount = jointStateBitSet.blockCount;
                    Span<ulong> bits = jointStateBitSet.bits;

                    B3Joint[] jointArray = world.joints.data;
                    ushort worldIndex0 = world.worldId;

                    for (uint k = 0; k < wordCount; ++k)
                    {
                        ulong word = bits[(int)k];
                        while (word != 0)
                        {
                            uint ctz = b3CTZ64(word);
                            int jointId = (int)(64 * k + ctz);

                            B3_ASSERT(jointId < world.joints.capacity);

                            B3Joint joint = jointArray[jointId];

                            B3_ASSERT(joint.setIndex == (int)B3SetType.b3_awakeSet);

                            B3JointEvent @event = new B3JointEvent
                            {
                                jointId = new B3JointId { index1 = jointId + 1, world0 = worldIndex0, generation = joint.generation },
                                userData = joint.userData,
                            };

                            b3Array_Push(ref world.jointEvents, @event);

                            // Clear the smallest set bit
                            word = word & (word - 1);
                        }
                    }
                }

                world.profile.jointEvents = b3GetMilliseconds(jointEventTicks);
            }

            // Report hit events
            {
                ulong hitTicks = b3GetTicks();

                B3_ASSERT(world.contactHitEvents.count == 0);

                // Fast path: if no worker flagged any hit-event candidates during b2StoreImpulsesTask, skip entirely.
                bool anyHitEvents = false;
                for (int i = 0; i < world.workerCount; ++i)
                {
                    if (world.taskContexts.data[i].hasHitEvents)
                    {
                        anyHitEvents = true;
                        break;
                    }
                }

                if (anyHitEvents)
                {
                    // Union per-worker bits into worker 0's bit set.
                    ref B3BitSet hitEventBitSet = ref world.taskContexts.data[0].hitEventBitSet;
                    for (int i = 1; i < world.workerCount; ++i)
                    {
                        if (world.taskContexts.data[i].hasHitEvents)
                        {
                            b3InPlaceUnion(ref hitEventBitSet, world.taskContexts.data[i].hitEventBitSet);
                        }
                    }

                    float threshold = world.hitEventThreshold;
                    B3Contact[] contactArray = world.contacts.data;
                    ushort worldId = world.worldId;

                    uint wordCount = hitEventBitSet.blockCount;
                    Span<ulong> bits = hitEventBitSet.bits;
                    for (uint k = 0; k < wordCount; ++k)
                    {
                        ulong word = bits[(int)k];
                        while (word != 0)
                        {
                            uint ctz = b3CTZ64(word);
                            int contactId = (int)(64 * k + ctz);

                            B3Contact contact = contactArray[contactId];
                            B3_ASSERT(contact.setIndex == (int)B3SetType.b3_awakeSet && contact.colorIndex != B3_NULL_INDEX);

                            B3Shape shapeA = b3Array_Get(ref world.shapes, contact.shapeIdA);
                            B3Shape shapeB = b3Array_Get(ref world.shapes, contact.shapeIdB);
                            B3Body bodyA = b3Array_Get(ref world.bodies, shapeA.bodyId);
                            B3Body bodyB = b3Array_Get(ref world.bodies, shapeB.bodyId);
                            ref B3BodySim simA = ref b3GetBodySim(world, bodyA);
                            ref B3BodySim simB = ref b3GetBodySim(world, bodyB);
                            B3Pos midCenter = b3LerpPosition(simA.center, simB.center, 0.5f);

                            B3ContactHitEvent @event = default;
                            @event.approachSpeed = threshold;

                            bool found = false;
                            int triangleIndex = 0;
                            int manifoldCount = contact.manifoldCount;
                            Span<B3Manifold> manifolds = contact.manifolds;
                            for (int i = 0; i < manifoldCount; ++i)
                            {
                                ref B3Manifold manifold = ref manifolds[i];
                                int pointCount = manifold.pointCount;
                                for (int p = 0; p < pointCount; ++p)
                                {
                                    ref B3ManifoldPoint mp = ref manifold.points[p];
                                    float approachSpeed = -mp.normalVelocity;

                                    // Need to check total impulse because the point may be speculative and not colliding
                                    if (approachSpeed > @event.approachSpeed && mp.totalNormalImpulse > 0.0f)
                                    {
                                        @event.approachSpeed = approachSpeed;
                                        @event.point = b3OffsetPos(midCenter, b3Lerp(mp.anchorA, mp.anchorB, 0.5f));
                                        @event.normal = manifold.normal;
                                        triangleIndex = mp.triangleIndex;
                                        found = true;
                                    }
                                }
                            }

                            if (found == true)
                            {
                                @event.shapeIdA = new B3ShapeId { index1 = shapeA.id + 1, world0 = worldId, generation = shapeA.generation };
                                @event.shapeIdB = new B3ShapeId { index1 = shapeB.id + 1, world0 = worldId, generation = shapeB.generation };

                                @event.contactId = new B3ContactId { index1 = contact.contactId + 1, world0 = worldId, generation = contact.generation };

                                // shapeB is never a compound today (asserted in b3CreateContact), so the
                                // childIndex argument is irrelevant for it. shapeA carries the compound.
                                @event.userMaterialIdA = b3GetShapeUserMaterialId(shapeA, contact.childIndex, triangleIndex);
                                @event.userMaterialIdB = b3GetShapeUserMaterialId(shapeB, 0, triangleIndex);

                                b3Array_Push(ref world.contactHitEvents, @event);
                            }

                            // Clear the smallest set bit
                            word = word & (word - 1);
                        }
                    }
                }

                world.profile.hitEvents = b3GetMilliseconds(hitTicks);
            }

            {
                ulong refitTicks = b3GetTicks();

                b3DynamicTree_Refit(world.broadPhase.trees[(int)B3BodyType.b3_kinematicBody]);
                b3DynamicTree_Refit(world.broadPhase.trees[(int)B3BodyType.b3_dynamicBody]);

                b3ValidateBroadPhase(world.broadPhase);

                world.profile.refit = b3GetMilliseconds(refitTicks);
            }

            int bulletBodyCount = b3AtomicLoadInt(ref stepContext.bulletBodyCount);
            if (bulletBodyCount > 0)
            {
                stepContext.bulletTicks = b3GetTicks();

                // Fast bullet bodies
                // Note: a bullet body may be moving slow
                int minRange = 8;
                b3StageParallelFor(world, B3TaskType.b3_taskContinuous, b3BulletBodyTask, bulletBodyCount, minRange, stepContext);
            }
        }

        public static void b3EndBullets(B3World world, B3StepContext stepContext)
        {
            B3SolverSet awakeSet = b3GetSolverSet(world, (int)B3SetType.b3_awakeSet);

            int bulletBodyCount = b3AtomicLoadInt(ref stepContext.bulletBodyCount);
            if (bulletBodyCount > 0)
            {
                // Serially enlarge broad-phase proxies for bullet shapes
                B3BroadPhase broadPhase = world.broadPhase;
                B3DynamicTree dynamicTree = broadPhase.trees[(int)B3BodyType.b3_dynamicBody];

                // Fast array access is important here
                B3Body[] bodyArray = world.bodies.data;
                Span<B3BodySim> bodySimArray = awakeSet.bodySims.data;
                B3Shape[] shapeArray = world.shapes.data;

                // Serially enlarge broad-phase proxies for bullet shapes
                Span<int> bulletBodySimIndices = stepContext.bulletBodies;

                // This loop has non-deterministic order but it shouldn't affect the result
                for (int i = 0; i < bulletBodyCount; ++i)
                {
                    ref B3BodySim bulletBodySim = ref bodySimArray[bulletBodySimIndices[i]];
                    if ((bulletBodySim.flags & (uint)B3BodyFlags.b3_enlargeBulletBounds) == 0)
                    {
                        continue;
                    }

                    // Clear flag
                    bulletBodySim.flags &= ~(uint)B3BodyFlags.b3_enlargeBulletBounds;

                    int bodyId = bulletBodySim.bodyId;
                    B3_ASSERT(0 <= bodyId && bodyId < world.bodies.count);
                    B3Body bulletBody = bodyArray[bodyId];

                    int shapeId = bulletBody.headShapeId;
                    while (shapeId != B3_NULL_INDEX)
                    {
                        B3Shape shape = shapeArray[shapeId];

                        int proxyKey = shape.proxyKey;
                        int proxyId = (proxyKey >> 2);
                        B3_VALIDATE((B3BodyType)(proxyKey & 3) == B3BodyType.b3_dynamicBody);

                        B3AABB treeAABB = b3DynamicTree_GetAABB(dynamicTree, proxyId);
                        B3AABB shapeFatAABB = world.fatAABBs.data[shapeId];

                        if (b3AABB_Contains(treeAABB, shapeFatAABB) == false)
                        {
                            b3DynamicTree_EnlargeProxy(dynamicTree, proxyId, shapeFatAABB);
                        }

                        shapeId = shape.nextShapeId;
                    }
                }

                world.profile.bullets = b3GetMilliseconds(stepContext.bulletTicks);
            }

            b3StackFree(world.stack, stepContext.bulletBodies);
            stepContext.bulletBodies = null;
            b3AtomicStoreInt(ref stepContext.bulletBodyCount, 0);

            // Report sensor hits. This may include bullets sensor hits.
            {
                ulong sensorHitTicks = b3GetTicks();

                int workerCount = world.workerCount;
                B3_ASSERT(workerCount == world.taskContexts.count);

                for (int i = 0; i < workerCount; ++i)
                {
                    B3TaskContext taskContext = world.taskContexts.data[i];
                    int hitCount = taskContext.sensorHits.count;
                    Span<B3SensorHit> hits = taskContext.sensorHits.data;

                    for (int j = 0; j < hitCount; ++j)
                    {
                        B3SensorHit hit = hits[j];
                        B3Shape sensorShape = b3Array_Get(ref world.shapes, hit.sensorId);
                        B3Shape visitor = b3Array_Get(ref world.shapes, hit.visitorId);

                        B3Sensor sensor = b3Array_Get(ref world.sensors, sensorShape.sensorIndex);
                        B3Visitor shapeRef = new B3Visitor { shapeId = hit.visitorId, generation = visitor.generation };
                        b3Array_Push(ref sensor.hits, shapeRef);
                    }
                }

                world.profile.sensorHits = b3GetMilliseconds(sensorHitTicks);
            }

            // Island sleeping
            // This must be done last because putting islands to sleep invalidates the enlarged body bits.
            // todo_erin figure out how to do this in parallel with tree refit
            if (world.enableSleep == true)
            {
                ulong sleepTicks = b3GetTicks();

                // Collect split island candidate for the next time step. No need to split if sleeping is disabled.
                B3_ASSERT(world.splitIslandId == B3_NULL_INDEX);
                float splitSleepTimer = 0.0f;
                for (int i = 0; i < world.workerCount; ++i)
                {
                    B3TaskContext taskContext = world.taskContexts.data[i];
                    if (taskContext.splitIslandId != B3_NULL_INDEX && taskContext.splitSleepTime >= splitSleepTimer)
                    {
                        B3_ASSERT(taskContext.splitSleepTime > 0.0f);

                        // Tie breaking for determinism. Largest island id wins. Needed due to work stealing.
                        if (taskContext.splitSleepTime == splitSleepTimer && taskContext.splitIslandId < world.splitIslandId)
                        {
                            continue;
                        }

                        world.splitIslandId = taskContext.splitIslandId;
                        splitSleepTimer = taskContext.splitSleepTime;
                    }
                }

                ref B3BitSet awakeIslandBitSet = ref world.taskContexts.data[0].awakeIslandBitSet;
                for (int i = 1; i < world.workerCount; ++i)
                {
                    b3InPlaceUnion(ref awakeIslandBitSet, world.taskContexts.data[i].awakeIslandBitSet);
                }

                // Need to process in reverse because this moves islands to sleeping solver sets.
                Span<B3IslandSim> islands = awakeSet.islandSims.data;
                int count = awakeSet.islandSims.count;
                for (int islandIndex = count - 1; islandIndex >= 0; islandIndex -= 1)
                {
                    if (b3GetBit(awakeIslandBitSet, (uint)islandIndex) == true)
                    {
                        // this island is still awake
                        continue;
                    }

                    ref B3IslandSim island = ref islands[islandIndex];
                    int islandId = island.islandId;

                    b3TrySleepIsland(world, islandId);
                }

                b3ValidateSolverSets(world);

                world.profile.sleepIslands = b3GetMilliseconds(sleepTicks);
            }
        }
    }
}
