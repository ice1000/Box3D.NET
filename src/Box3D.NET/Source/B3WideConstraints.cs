// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT

namespace Box3D.NET
{
    /// <summary>
    /// Storage of the 4 or 8 wide contact constraints. The C code uses raw memory where each constraint is
    /// followed by its manifolds. Here constraints and manifolds are two arrays of the matching width.
    /// </summary>
    public class B3WideConstraints
    {
        /// <summary>
        /// B3ContactConstraintW4[] or B3ContactConstraintW8[]
        /// </summary>
        public object constraints;

        /// <summary>
        /// B3ContactManifoldW4[] or B3ContactManifoldW8[]
        /// </summary>
        public object manifolds;

        /// <summary>
        /// The first constraint of this view
        /// </summary>
        public int start;

        public static B3WideConstraints Create(int simdWidth, int constraintCount, int manifoldCount)
        {
            if (constraintCount == 0)
            {
                return null;
            }

            return simdWidth == 8
                ? new B3WideConstraints { constraints = new B3ContactConstraintW8[constraintCount], manifolds = new B3ContactManifoldW8[manifoldCount] }
                : new B3WideConstraints { constraints = new B3ContactConstraintW4[constraintCount], manifolds = new B3ContactManifoldW4[manifoldCount] };
        }

        public B3WideConstraints Slice(int index)
        {
            return new B3WideConstraints { constraints = constraints, manifolds = manifolds, start = start + index };
        }
    }
}
