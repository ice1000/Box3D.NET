// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

namespace Box3D.NET
{
    public class B3StepTask
    {
        public b3TaskCallback fcn;
        public object context;
        public B3StepContext stepContext;

        public void CopyFrom(B3StepTask other)
        {
            fcn = other.fcn;
            context = other.context;
            stepContext = other.stepContext;
        }

        public B3StepTask Clone()
        {
            B3StepTask r = new B3StepTask();
            r.CopyFrom(this);
            return r;
        }
    }
}
