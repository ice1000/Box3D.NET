// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using Box3D.NET.Shared;
using Box3D.NET;
using NUnit.Framework;
using static Box3D.NET.B3Ids;
using static Box3D.NET.Test.MathTest;
using static Box3D.NET.Test.RestitutionTest;
using static Box3D.NET.Test.TableTest;

namespace Box3D.NET.Test
{
    public class IdTest
    {
        [Test]
        public static void Run()
        {
            ulong x = 0x0123456789ABCDEFul;

            {
                B3BodyId id = b3LoadBodyId(x);
                ulong y = b3StoreBodyId(id);
                Assert.That(x == y);
            }

            {
                B3ShapeId id = b3LoadShapeId(x);
                ulong y = b3StoreShapeId(id);
                Assert.That(x == y);
            }

            {
                B3JointId id = b3LoadJointId(x);
                ulong y = b3StoreJointId(id);
                Assert.That(x == y);
            }
        }
    }
}
