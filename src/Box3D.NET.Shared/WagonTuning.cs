// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET;

namespace Box3D.NET.Shared
{
    /// <summary>
    /// Everything above the joint that a designer tunes. Forces are multiples of the wagon's weight so a
    /// heavier wagon keeps its handling.
    /// </summary>
    public struct WagonTuning
    {
        /// <summary>
        /// Suspension travel from full compression to full extension, meters
        /// </summary>
        public float suspensionTravel;

        /// <summary>
        /// Spring length where the spring force is zero, measured like the travel
        /// </summary>
        public float suspensionRestLength;
        public float suspensionHertz;

        /// <summary>
        /// Damping while the wheel extends and while it compresses
        /// </summary>
        public float suspensionDampingRatio;
        public float bumpDampingRatio;

        /// <summary>
        /// Per wheel, as a multiple of the wagon weight
        /// </summary>
        public float maxSuspensionForce;

        /// <summary>
        /// Zero is a rigid stop at full compression
        /// </summary>
        public float bumpStopHertz;
        public float bumpStopDampingRatio;
        public float lateralFriction;
        public float rollingFriction;
        public float rollingResistance;

        /// <summary>
        /// Per braked wheel, as a multiple of the wagon weight
        /// </summary>
        public float brakeForce;

        /// <summary>
        /// Height above the contact where the tire friction acts on the chassis, meters
        /// </summary>
        public float tireForceHeight;

        /// <summary>
        /// Draft servo gain, 1/s
        /// </summary>
        public float draftGain;

        /// <summary>
        /// Draft and holdback caps as multiples of the wagon weight. Holdback is also the push when backing.
        /// </summary>
        public B3FixedArray6<float> draft;
        public float holdback;

        /// <summary>
        /// A horse pulling forward that is held below the strain speed digs in and pulls up to the strain
        /// draft, a multiple of the wagon weight. It can keep that up for the strain duration and needs the
        /// recovery time to get it all back. Speed in meters per second, times in seconds.
        /// </summary>
        public float strainDraft;
        public float strainSpeed;
        public float strainDuration;
        public float strainRecovery;
        public B3FixedArray6<float> gaitSpeed;

        /// <summary>
        /// Front gear cramp limit and turn rate, radians and radians per second
        /// </summary>
        public float maxSteer;
        public float steerRate;

        /// <summary>
        /// Hardest turn the horse will take, as a multiple of g. It narrows the cramp limit with speed.
        /// </summary>
        public float maxLateralAcceleration;

        /// <summary>
        /// Steeper cast hits are walls, not ground, radians from the chassis up axis
        /// </summary>
        public float maxGroundAngle;

        /// <summary>
        /// A soft parallel joint that holds the chassis level across the ground under its wheels, for a
        /// wagon that should never tip over. The torque cap is a multiple of weight times half track,
        /// the moment gravity already gives against tipping. Zero turns it off.
        /// </summary>
        public float rollHertz;
        public float rollDampingRatio;
        public float maxRollTorque;

        /// <summary>
        /// The horse's legs take up the ground, so the shaft and body pitch follow the hooves through a
        /// spring rather than snapping to a step
        /// </summary>
        public float horsePitchHertz;
        public float horsePitchDampingRatio;

        /// <summary>
        /// Shaft pitch limits above the level heading, radians. The shafts drop less than they rise, so a
        /// horse stepping into a drop floats rather than tucking under the bed. How far they can drop
        /// before the horse reaches the hull depends on the hull.
        /// </summary>
        public float minShaftPitch;
        public float maxShaftPitch;

        /// <summary>
        /// Body pitch limits of the horse, radians. A hoof lower than these allow floats.
        /// </summary>
        public float minHorsePitch;
        public float maxHorsePitch;

        /// <summary>
        /// Friction of the horse and the hull, low so they slide around trunks
        /// </summary>
        public float bumperFriction;
    }
}
