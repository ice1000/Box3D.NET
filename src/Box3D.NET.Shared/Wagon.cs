// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;
using System.Numerics;

namespace Box3D.NET.Shared
{
    public class Wagon
    {
        public B3WorldId worldId;
        public B3BodyId chassisId;
        public ulong categoryBits;
        public WagonTuning tuning;
        public bool tuningChanged;
        public float mass;
        public float weight;

        /// <summary>
        /// Local position of the king bolt.
        /// </summary>
        public Vector3 kingbolt;
        public float halfTrack;
        public float wheelbase;
        public float shaftLength;

        /// <summary>
        /// Horse geometry along the shafts. The shafts rest in the tugs on the horse's back, the tug
        /// distance from the kingbolt and the tug height above the ground under the hooves.
        /// </summary>
        public float tugDistance;
        public float tugHeight;
        public float halfStride;
        public B3FixedArray4<WagonWheel> wheels;

        /// <summary>
        /// Anti roll joint to a static anchor and the up axis it last aimed for
        /// </summary>
        public B3BodyId rollAnchorId;
        public B3JointId rollJointId;
        public Vector3 rollUp;
        public float rollTorque;
        public WagonGait gait;
        public bool brake;
        public float steer;

        /// <summary>
        /// Cramp limit at the current speed
        /// </summary>
        public float steerLimit;
        public float speed;
        public float draftForce;

        /// <summary>
        /// How far the horse has dug in, 0 to 1, and the strain time used. A spent horse cannot strain
        /// again until it has fully recovered.
        /// </summary>
        public float strain;
        public float strainTime;
        public bool strainSpent;

        /// <summary>
        /// Wheel casts that started inside the ground and fell back to a ray
        /// </summary>
        public int overlapCastCount;

        /// <summary>
        /// Shaft pitch above the horizontal heading and the shaft direction the draft acts along. The pitch
        /// springs toward the target where the tugs sit over the hooves.
        /// </summary>
        public float shaftPitch;
        public float shaftPitchRate;
        public float targetShaftPitch;
        public Vector3 shaftDirection;
        public float horsePitch;
        public float horsePitchRate;

        /// <summary>
        /// Horse root on the ground under the tugs, x forward and y up, pitched to its fore and hind hooves.
        /// Hooves 0 and 1 are fore and hind. A hoof that found no ground takes the other's height.
        /// </summary>
        public B3WorldTransform horseTransform;
        public B3FixedArray2<B3Pos> hooves;
        public B3FixedArray2<bool> hoofGrounded;

        /// <summary>
        /// Horse body, its legs on a static anchor and its shafts on the chassis. The capsule is in the
        /// horse body frame, whose origin is the horse root. The frames are the joint frames last set, so
        /// an unchanged frame records nothing.
        /// </summary>
        public B3BodyId horseId;
        public B3BodyId horseAnchorId;
        public B3JointId legJointId;
        public B3JointId shaftJointId;
        public B3JointId tugJointId;
        public B3ShapeId horseShapeId;
        public B3Capsule horseCapsule;
        public B3Transform legFrameA;
        public B3Transform legFrameB;
        public B3Transform shaftFrameB;
        public B3Transform tugFrameA;
        public B3Transform tugFrameB;
        public B3ShapeId chassisShapeId;

        /// <summary>
        /// How far the shafts give at the kingbolt and the horse's heading off the front gear, meters and
        /// radians, and the horse's touching contacts
        /// </summary>
        public float horseOffset;
        public float horseOffsetAngle;
        public int horseContactCount;

        public void CopyFrom(Wagon other)
        {
            worldId = other.worldId;
            chassisId = other.chassisId;
            categoryBits = other.categoryBits;
            tuning = other.tuning;
            tuningChanged = other.tuningChanged;
            mass = other.mass;
            weight = other.weight;
            kingbolt = other.kingbolt;
            halfTrack = other.halfTrack;
            wheelbase = other.wheelbase;
            shaftLength = other.shaftLength;
            tugDistance = other.tugDistance;
            tugHeight = other.tugHeight;
            halfStride = other.halfStride;
            wheels = other.wheels;
            rollAnchorId = other.rollAnchorId;
            rollJointId = other.rollJointId;
            rollUp = other.rollUp;
            rollTorque = other.rollTorque;
            gait = other.gait;
            brake = other.brake;
            steer = other.steer;
            steerLimit = other.steerLimit;
            speed = other.speed;
            draftForce = other.draftForce;
            strain = other.strain;
            strainTime = other.strainTime;
            strainSpent = other.strainSpent;
            overlapCastCount = other.overlapCastCount;
            shaftPitch = other.shaftPitch;
            shaftPitchRate = other.shaftPitchRate;
            targetShaftPitch = other.targetShaftPitch;
            shaftDirection = other.shaftDirection;
            horsePitch = other.horsePitch;
            horsePitchRate = other.horsePitchRate;
            horseTransform = other.horseTransform;
            hooves = other.hooves;
            hoofGrounded = other.hoofGrounded;
            horseId = other.horseId;
            horseAnchorId = other.horseAnchorId;
            legJointId = other.legJointId;
            shaftJointId = other.shaftJointId;
            tugJointId = other.tugJointId;
            horseShapeId = other.horseShapeId;
            horseCapsule = other.horseCapsule;
            legFrameA = other.legFrameA;
            legFrameB = other.legFrameB;
            shaftFrameB = other.shaftFrameB;
            tugFrameA = other.tugFrameA;
            tugFrameB = other.tugFrameB;
            chassisShapeId = other.chassisShapeId;
            horseOffset = other.horseOffset;
            horseOffsetAngle = other.horseOffsetAngle;
            horseContactCount = other.horseContactCount;
        }

        public Wagon Clone()
        {
            Wagon r = new Wagon();
            r.CopyFrom(this);
            return r;
        }
    }
}
