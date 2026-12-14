// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-License-Identifier: MIT
// Generated from box3d by tools/c2cs, then adjusted by hand where noted there.

using static Box3D.NET.B3Arrays;
using static Box3D.NET.B3BitSets;
using static Box3D.NET.B3Bodies;
using static Box3D.NET.B3Constants;
using static Box3D.NET.B3Diagnostics;
using static Box3D.NET.B3MathFunction;

namespace Box3D.NET
{
    public static class B3ConstraintGraphs
    {
        public static B3HexColor[] b3_graphColors = [B3HexColor.b3_colorRed, B3HexColor.b3_colorOrange, B3HexColor.b3_colorYellow, B3HexColor.b3_colorLimeGreen, B3HexColor.b3_colorSpringGreen, B3HexColor.b3_colorAqua, B3HexColor.b3_colorDodgerBlue, B3HexColor.b3_colorBlueViolet, B3HexColor.b3_colorMagenta, B3HexColor.b3_colorDeepPink, B3HexColor.b3_colorCrimson, B3HexColor.b3_colorCoral, B3HexColor.b3_colorGold, B3HexColor.b3_colorGreenYellow, B3HexColor.b3_colorMediumSeaGreen, B3HexColor.b3_colorTurquoise, B3HexColor.b3_colorDeepSkyBlue, B3HexColor.b3_colorCornflowerBlue, B3HexColor.b3_colorMediumSlateBlue, B3HexColor.b3_colorMediumOrchid, B3HexColor.b3_colorHotPink, B3HexColor.b3_colorTomato, B3HexColor.b3_colorKhaki, B3HexColor.b3_colorSilver];

        /// <summary>
        /// Get the visualization color assigned to a constraint graph color slot. The last index
        /// (B3_GRAPH_COLOR_COUNT - 1) is the overflow color.
        /// </summary>
        public static B3HexColor b3GetGraphColor(int index)
        {
            B3_ASSERT(0 <= index && index < B3_GRAPH_COLOR_COUNT);
            return b3_graphColors[index];
        }

        public static void b3CreateGraph(B3ConstraintGraph graph, int bodyCapacity)
        {
            graph.CopyFrom(new B3ConstraintGraph());

            bodyCapacity = b3MaxInt(bodyCapacity, 8);

            // Initialize graph color bit set.
            // No bitset for overflow color.
            for (int i = 0; i < B3_OVERFLOW_INDEX; ++i)
            {
                B3GraphColor color = graph.colors[i];
                color.bodySet = b3CreateBitSet((uint)bodyCapacity);
                b3SetBitCountAndClear(ref color.bodySet, (uint)bodyCapacity);
            }
        }

        public static void b3DestroyGraph(B3ConstraintGraph graph)
        {
            for (int i = 0; i < B3_GRAPH_COLOR_COUNT; ++i)
            {
                B3GraphColor color = graph.colors[i];

                // The bit set should never be used on the overflow color
                B3_ASSERT(i != B3_OVERFLOW_INDEX || color.bodySet.bits == null);

                b3DestroyBitSet(ref color.bodySet);

                b3Array_Destroy(ref color.convexContacts);
                b3Array_Destroy(ref color.contacts);
                b3Array_Destroy(ref color.jointSims);
            }
        }

        /// <summary>
        /// Contacts are always created as non-touching. They get cloned into the constraint
        /// graph once they are found to be touching.
        /// </summary>
        public static void b3AddContactToGraph(B3World world, B3Contact contact)
        {
            B3_ASSERT(contact.manifoldCount > 0);
            B3_ASSERT((contact.flags & (uint)B3ContactFlags.b3_contactTouchingFlag) != 0);

            B3ConstraintGraph graph = world.constraintGraph;
            int colorIndex = B3_OVERFLOW_INDEX;

            int bodyIdA = contact.edges[0].bodyId;
            int bodyIdB = contact.edges[1].bodyId;
            B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);

            B3BodyType typeA = bodyA.type;
            B3BodyType typeB = bodyB.type;
            B3_ASSERT(typeA == B3BodyType.b3_dynamicBody || typeB == B3BodyType.b3_dynamicBody);

            if (typeA == B3BodyType.b3_dynamicBody && typeB == B3BodyType.b3_dynamicBody)
            {
                // Dynamic constraint colors cannot encroach on colors reserved for static constraints
                for (int i = 0; i < B3_DYNAMIC_COLOR_COUNT; ++i)
                {
                    B3GraphColor color2 = graph.colors[i];
                    if (b3GetBit(color2.bodySet, (uint)bodyIdA) || b3GetBit(color2.bodySet, (uint)bodyIdB))
                    {
                        continue;
                    }

                    b3SetBitGrow(ref color2.bodySet, (uint)bodyIdA);
                    b3SetBitGrow(ref color2.bodySet, (uint)bodyIdB);
                    colorIndex = i;
                    break;
                }
            }
            else if (typeA == B3BodyType.b3_dynamicBody)
            {
                // Static constraint colors build from the end to get higher priority than dyn-dyn constraints
                for (int i = B3_OVERFLOW_INDEX - 1; i >= 1; --i)
                {
                    B3GraphColor color3 = graph.colors[i];
                    if (b3GetBit(color3.bodySet, (uint)bodyIdA))
                    {
                        continue;
                    }

                    b3SetBitGrow(ref color3.bodySet, (uint)bodyIdA);
                    colorIndex = i;
                    break;
                }
            }
            else if (typeB == B3BodyType.b3_dynamicBody)
            {
                // Static constraint colors build from the end to get higher priority than dyn-dyn constraints
                for (int i = B3_OVERFLOW_INDEX - 1; i >= 1; --i)
                {
                    B3GraphColor color4 = graph.colors[i];
                    if (b3GetBit(color4.bodySet, (uint)bodyIdB))
                    {
                        continue;
                    }

                    b3SetBitGrow(ref color4.bodySet, (uint)bodyIdB);
                    colorIndex = i;
                    break;
                }
            }

            bool isScalar = (contact.flags & (uint)B3ContactFlags.b3_simMeshContact) != 0 || colorIndex == B3_OVERFLOW_INDEX;

            B3GraphColor color = graph.colors[colorIndex];
            contact.colorIndex = colorIndex;
            contact.localIndex = isScalar ? color.contacts.count : color.convexContacts.count;
            contact.encodedBodySimA = b3EncodeBodySimIndex(bodyA);
            contact.encodedBodySimB = b3EncodeBodySimIndex(bodyB);

            if (isScalar)
            {
                B3_ASSERT(contact.manifoldCount <= B3_MAX_MANIFOLDS);
                B3ContactSpec spec = new B3ContactSpec { contactId = contact.contactId, manifoldCount = (ushort)contact.manifoldCount };
                b3Array_Push(ref color.contacts, spec);
            }
            else
            {
                b3Array_Push(ref color.convexContacts, contact.contactId);
            }
        }

        public static void b3RemoveContactFromGraph(B3World world, int bodyIdA, int bodyIdB, int colorIndex, int localIndex, bool meshContact)
        {
            B3ConstraintGraph graph = world.constraintGraph;

            B3_ASSERT(0 <= colorIndex && colorIndex < B3_GRAPH_COLOR_COUNT);
            B3GraphColor color = graph.colors[colorIndex];

            if (colorIndex != B3_OVERFLOW_INDEX)
            {
                // This might clear a bit for a static body, but this has no effect
                b3ClearBit(ref color.bodySet, (uint)bodyIdA);
                b3ClearBit(ref color.bodySet, (uint)bodyIdB);
            }

            if (meshContact || colorIndex == B3_OVERFLOW_INDEX)
            {
                int movedIndex = b3Array_RemoveSwap(ref color.contacts, localIndex);
                if (movedIndex != B3_NULL_INDEX)
                {
                    // Fix index on swapped contact
                    int movedContactId = color.contacts.data[localIndex].contactId;
                    B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactId);
                    B3_ASSERT(movedContact.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(movedContact.colorIndex == colorIndex);
                    B3_ASSERT(movedContact.localIndex == movedIndex);
                    movedContact.localIndex = localIndex;
                }
            }
            else
            {
                int movedIndex = b3Array_RemoveSwap(ref color.convexContacts, localIndex);
                if (movedIndex != B3_NULL_INDEX)
                {
                    // Fix index on swapped contact
                    int movedContactId = color.convexContacts.data[localIndex];
                    B3Contact movedContact = b3Array_Get(ref world.contacts, movedContactId);
                    B3_ASSERT(movedContact.setIndex == (int)B3SetType.b3_awakeSet);
                    B3_ASSERT(movedContact.colorIndex == colorIndex);
                    B3_ASSERT(movedContact.localIndex == movedIndex);
                    B3_ASSERT((movedContact.flags & (uint)B3ContactFlags.b3_simMeshContact) == 0);
                    movedContact.localIndex = localIndex;
                }
            }
        }

        public static int b3AssignJointColor(B3ConstraintGraph graph, int bodyIdA, int bodyIdB, B3BodyType typeA, B3BodyType typeB)
        {
            B3_ASSERT(typeA == B3BodyType.b3_dynamicBody || typeB == B3BodyType.b3_dynamicBody);

            if (typeA == B3BodyType.b3_dynamicBody && typeB == B3BodyType.b3_dynamicBody)
            {
                // Dynamic constraint colors cannot encroach on colors reserved for static constraints
                for (int i = 0; i < B3_DYNAMIC_COLOR_COUNT; ++i)
                {
                    B3GraphColor color = graph.colors[i];
                    if (b3GetBit(color.bodySet, (uint)bodyIdA) || b3GetBit(color.bodySet, (uint)bodyIdB))
                    {
                        continue;
                    }

                    b3SetBitGrow(ref color.bodySet, (uint)bodyIdA);
                    b3SetBitGrow(ref color.bodySet, (uint)bodyIdB);
                    return i;
                }
            }
            else if (typeA == B3BodyType.b3_dynamicBody)
            {
                // Static constraint colors build from the end to get higher priority than dyn-dyn constraints
                for (int i = B3_OVERFLOW_INDEX - 1; i >= 1; --i)
                {
                    B3GraphColor color = graph.colors[i];
                    if (b3GetBit(color.bodySet, (uint)bodyIdA))
                    {
                        continue;
                    }

                    b3SetBitGrow(ref color.bodySet, (uint)bodyIdA);
                    return i;
                }
            }
            else if (typeB == B3BodyType.b3_dynamicBody)
            {
                // Static constraint colors build from the end to get higher priority than dyn-dyn constraints
                for (int i = B3_OVERFLOW_INDEX - 1; i >= 1; --i)
                {
                    B3GraphColor color = graph.colors[i];
                    if (b3GetBit(color.bodySet, (uint)bodyIdB))
                    {
                        continue;
                    }

                    b3SetBitGrow(ref color.bodySet, (uint)bodyIdB);
                    return i;
                }
            }

            return B3_OVERFLOW_INDEX;
        }

        public static ref B3JointSim b3CreateJointInGraph(B3World world, B3Joint joint)
        {
            B3ConstraintGraph graph = world.constraintGraph;

            int bodyIdA = joint.edges[0].bodyId;
            int bodyIdB = joint.edges[1].bodyId;
            B3Body bodyA = b3Array_Get(ref world.bodies, bodyIdA);
            B3Body bodyB = b3Array_Get(ref world.bodies, bodyIdB);

            int colorIndex = b3AssignJointColor(graph, bodyIdA, bodyIdB, bodyA.type, bodyB.type);

            ref B3JointSim jointSim = ref b3Array_Emplace(ref graph.colors[colorIndex].jointSims);
            jointSim = default;

            joint.colorIndex = colorIndex;
            joint.localIndex = graph.colors[colorIndex].jointSims.count - 1;
            return ref jointSim;
        }

        public static void b3AddJointToGraph(B3World world, ref B3JointSim jointSim, B3Joint joint)
        {
            ref B3JointSim jointDst = ref b3CreateJointInGraph(world, joint);
            jointDst = jointSim;
        }

        public static void b3RemoveJointFromGraph(B3World world, int bodyIdA, int bodyIdB, int colorIndex, int localIndex)
        {
            B3ConstraintGraph graph = world.constraintGraph;

            B3_ASSERT(0 <= colorIndex && colorIndex < B3_GRAPH_COLOR_COUNT);
            B3GraphColor color = graph.colors[colorIndex];

            if (colorIndex != B3_OVERFLOW_INDEX)
            {
                // May clear static bodies, no effect
                b3ClearBit(ref color.bodySet, (uint)bodyIdA);
                b3ClearBit(ref color.bodySet, (uint)bodyIdB);
            }

            int movedIndex = b3Array_RemoveSwap(ref color.jointSims, localIndex);
            if (movedIndex != B3_NULL_INDEX)
            {
                // Fix moved joint
                ref B3JointSim movedJointSim = ref color.jointSims.data[localIndex];
                int movedId = movedJointSim.jointId;
                B3Joint movedJoint = b3Array_Get(ref world.joints, movedId);
                B3_ASSERT(movedJoint.setIndex == (int)B3SetType.b3_awakeSet);
                B3_ASSERT(movedJoint.colorIndex == colorIndex);
                B3_ASSERT(movedJoint.localIndex == movedIndex);
                movedJoint.localIndex = localIndex;
            }
        }
    }
}
