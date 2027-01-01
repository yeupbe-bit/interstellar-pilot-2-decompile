// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2168
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public static class FleetExtensions
    {
        // ---- Methods ----

        // RVA: 0x212BE10 Offset: 0x212BE10
        public static string GetLeaderPilotName(Fleet fleet)
        {
            if ((*(0x3B0BE01) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_212BE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE01) = 1;
            L_212BE3C:
            if (fleet == 0) goto L_212BEA8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x168);
                goto L_212BE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x168);
            L_212BE5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_212BE98;
            if (MEM64(fleet + 0x168) == 0) {
                x0 = t1;
                goto L_212BEA8;
            }
            if (MEM64(MEM64(fleet + 0x168) + 0x58) == 0) {
                x0 = MEM64(MEM64(fleet + 0x168) + 0x58);
                goto L_212BEA8;
            }
            return Pixelfactor.IP.Engine.Person.GetNameAndRank(MEM64(MEM64(fleet + 0x168) + 0x58), 1, 1); // tail call
            L_212BE98:
            return 0;
            L_212BEA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212BEAC Offset: 0x212BEAC
        public static Person GetLeaderPilot(Fleet fleet)
        {
            if ((*(0x3B0BE02) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_212BED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE02) = 1;
            L_212BED8:
            if (fleet == 0) goto L_212BF2C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x168);
                goto L_212BEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x168);
            L_212BEF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_212BF20;
            }
            if (MEM64(fleet + 0x168) == 0) {
                x0 = 0;
                goto L_212BF2C;
            }
            x0 = MEM64(MEM64(fleet + 0x168) + 0x58);
            L_212BF20:
            return x0;
            L_212BF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212BF30 Offset: 0x212BF30
        public static bool HasOrderToJoinFleet(Fleet fleet)
        {
            if ((*(0x3B0BE03) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                x20 = 0x3b0b000;
                goto L_212BFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE03) = 1;
            x20 = 0x3b0b000;
            L_212BFAC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (fleet == 0) goto L_212C108;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_212BFD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            L_212BFD4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_212C024;
            if (MEM64(fleet + 0x110) == 0) goto L_212C024;
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder) + 0x12C)) goto L_212C024;
            if (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder)) goto L_212C100;
            L_212C024:
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_212C108;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder));
            L_212C058:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212C0CC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_212C07C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_212C07C:
            t4 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212C058;
            }
            if (fleet == 0) {
                x0 = t4;
                goto L_212C058;
            }
            if (MEM8(MEM64(fleet) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x0 = t4;
                goto L_212C058;
            }
            if (MEM64((MEM64(MEM64(fleet) + 0xC8) + MEM8(MEM64(x23) + 0x12C)) - 0x8) != MEM64(x23)) {
                x0 = t4;
                goto L_212C058;
            }
            x0 = t4;
            x19 = 1;
            x21 = 5;
            goto L_212C0D4;
            L_212C0CC:
            x19 = 0;
            x21 = 6;
            L_212C0D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_212C0E0:
            x0 = ((x21 == 5 ? 1 : 0) & x19);
            L_212C0EC:
            return x0;
            L_212C100:
            x0 = 1;
            goto L_212C0EC;
            L_212C108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212C114;
            L_212C114:
            if (x1 != 1) {
                x19 = x0;
                x21 = x20;
                goto L_212C150;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                x21 = x20;
                goto L_212C158;
            }
            x19 = 0;
            x21 = 0;
            goto L_212C0E0;
            L_212C150:
            x20 = 0;
            goto L_212C164;
            L_212C158:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212C164:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_212C17C;
            _Unwind_Resume(x19);
            L_212C17C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212C188 Offset: 0x212C188
        public static bool IsEscortingFleet(Fleet fleet, out Fleet escortedFleet)
        {
            if ((*(0x3B0BE04) & 1) != 0) {
                x19 = escortedFleet;
                x20 = fleet;
                goto L_212C1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE04) = 1;
            L_212C1D4:
            MEM64(escortedFleet) = 0;
            IL2CPP_WRITE_BARRIER(escortedFleet, 0);
            if (fleet == 0) goto L_212C2F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x110);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_212C204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x110);
            x22 = &slot(typeof(UnityEngine.Object));
            L_212C204:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_212C2B0;
            }
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t1;
                goto L_212C2B0;
            }
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder) + 0x12C)) {
                x0 = t1;
                goto L_212C2B0;
            }
            if (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder)) {
                x0 = t1;
                goto L_212C2B0;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x58) == 0) {
                x0 = t1;
                goto L_212C2F0;
            }
            if (MEM64(MEM64(MEM64(fleet + 0x110) + 0x58) + 0x70) == 0) {
                x0 = t1;
                goto L_212C2F0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x58) + 0x70) + 0x38);
                x23 = MEM64(fleet + 0x110);
                goto L_212C278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x58) + 0x70) + 0x38);
            x23 = MEM64(fleet + 0x110);
            L_212C278:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212C2B0;
            }
            if (MEM64(x23 + 0x58) == 0) {
                x0 = t2;
                goto L_212C2F0;
            }
            if (MEM64(MEM64(x23 + 0x58) + 0x70) == 0) {
                x0 = t2;
                goto L_212C2F0;
            }
            MEM64(escortedFleet) = MEM64(MEM64(MEM64(x23 + 0x58) + 0x70) + 0x38);
            IL2CPP_WRITE_BARRIER(escortedFleet, MEM64(MEM64(MEM64(x23 + 0x58) + 0x70) + 0x38));
            goto L_212C2D4;
            L_212C2B0:
            if (MEM64(fleet + 0x180) == 0) goto L_212C2F0;
            if (MEM32(MEM64(fleet + 0x180) + 0x18) < 1) goto L_212C2DC;
            t3 = Pixelfactor.IP.Engine.Core.FleetExtensions.HasQueuedOrderToProtectFleet(fleet, escortedFleet);
            if ((t3 & 1) == 0) goto L_212C2DC;
            L_212C2D4:
            x0 = 1;
            goto L_212C2E0;
            L_212C2DC:
            x0 = 0;
            L_212C2E0:
            return x0;
            L_212C2F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212C2F4 Offset: 0x212C2F4
        public static bool HasQueuedOrderToProtectFleet(Fleet fleet, out Fleet escortedFleet)
        {
            if ((*(0x3B0BE05) & 1) != 0) {
                x19 = escortedFleet;
                x20 = fleet;
                x21 = 0x3b0b000;
                goto L_212C36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ProtectOrder));
            *(0x3B0BE05) = 1;
            x21 = 0x3b0b000;
            L_212C36C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(escortedFleet) = 0;
            IL2CPP_WRITE_BARRIER(escortedFleet, 0);
            if (fleet == 0) goto L_212C4A8;
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_212C4A8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ProtectOrder));
            x24 = &slot(typeof(UnityEngine.Object));
            L_212C3D4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212C46C;
            }
            if (x25 == 0) {
                x0 = t2;
                goto L_212C3D4;
            }
            if (MEM8(MEM64(x25) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x0 = t2;
                goto L_212C3D4;
            }
            if (MEM64((MEM64(MEM64(x25) + 0xC8) + MEM8(MEM64(x23) + 0x12C)) - 0x8) != MEM64(x23)) {
                x0 = t2;
                goto L_212C3D4;
            }
            if (MEM64(x25 + 0x70) == 0) {
                x0 = t2;
                goto L_212C4A4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x25 + 0x70) + 0x38);
                goto L_212C434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(MEM64(x25 + 0x70) + 0x38);
            L_212C434:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212C3D4;
            }
            if (MEM64(x25 + 0x70) == 0) {
                x0 = t3;
                goto L_212C4AC;
            }
            MEM64(escortedFleet) = MEM64(MEM64(x25 + 0x70) + 0x38);
            IL2CPP_WRITE_BARRIER(escortedFleet, MEM64(MEM64(x25 + 0x70) + 0x38));
            x19 = 1;
            x20 = 4;
            goto L_212C474;
            L_212C46C:
            x19 = 0;
            x20 = 5;
            L_212C474:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212C480:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_212C4A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212C4C4;
            L_212C4C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_212C4F8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_212C500;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_212C480;
            L_212C4F8:
            x20 = 0;
            goto L_212C50C;
            L_212C500:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212C50C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_212C524;
            _Unwind_Resume(x19);
            L_212C524:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212C530 Offset: 0x212C530
        public static bool IsPlayerFaction(Fleet group)
        {
            if ((*(0x3B0BE06) & 1) != 0) {
                x0 = group;
                x19 = group;
                goto L_212C55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE06) = 1;
            L_212C55C:
            if (group == 0) goto L_212C5B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(group + 0x148);
                goto L_212C57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(group + 0x148);
            L_212C57C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_212C5A8;
            if (MEM64(group + 0x148) == 0) {
                x0 = MEM64(group + 0x148);
                goto L_212C5B8;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(group + 0x148)); // tail call
            L_212C5A8:
            return 0;
            L_212C5B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212C5BC Offset: 0x212C5BC
        public static bool AreRepairsNeeded(Fleet group, bool examineShields = True, bool examineComponents = True, float threshold = 1)
        {
            if ((*(0x3B0BE07) & 1) != 0) {
                f8 = f0;
                x0 = group;
                x1 = examineShields;
                x19 = examineShields;
                x2 = examineComponents;
                x20 = examineComponents;
                x21 = group;
                x22 = 0x3b0b000;
                x3 = threshold;
                goto L_212C644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BE07) = 1;
            f8 = f0;
            x22 = 0x3b0b000;
            L_212C644:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (group == 0) goto L_212C764;
            if (MEM64(group + 0x120) == 0) {
                x0 = MEM64(group + 0x120);
                goto L_212C764;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(group + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = (examineShields & 1);
            x20 = (examineComponents & 1);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_212C6A4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212C720;
            }
            if (x26 == 0) {
                x0 = t2;
                goto L_212C760;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x26 + 0x18);
                goto L_212C6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x26 + 0x18);
            L_212C6D0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212C6A4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x26 + 0x18);
                goto L_212C6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x26 + 0x18);
            L_212C6F8:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.RequiresRepair(x21, x19, x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212C6A4;
            }
            x0 = t4;
            x19 = 1;
            x20 = 4;
            goto L_212C728;
            L_212C720:
            x19 = 0;
            x20 = 5;
            L_212C728:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212C734:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_212C760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212C77C;
            L_212C77C:
            if (x1 != 1) {
                x19 = x0;
                goto L_212C7B0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_212C7B8;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_212C734;
            L_212C7B0:
            x20 = 0;
            goto L_212C7C4;
            L_212C7B8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212C7C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_212C7DC;
            _Unwind_Resume(x19);
            L_212C7DC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212C7E8 Offset: 0x212C7E8
        public static bool CanAllUnitsCloak(Fleet group)
        {
            if ((*(0x3B0BE08) & 1) != 0) {
                x0 = group;
                x19 = group;
                goto L_212C84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE08) = 1;
            L_212C84C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (group == 0) goto L_212C950;
            if (MEM64(group + 0x120) == 0) {
                x0 = MEM64(group + 0x120);
                goto L_212C950;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(group + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_212C89C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212C914;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_212C948;
            }
            if (MEM64(local_18 + 0x20) == 0) {
                x0 = t2;
                goto L_212C94C;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(MEM64(local_18 + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_212C940;
            }
            if (MEM64(t3 + 0x20) == 0) {
                x0 = t3;
                goto L_212C944;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(local_18 + 0x20);
                x20 = MEM64(MEM64(t3 + 0x20) + 0xD8);
                goto L_212C8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(local_18 + 0x20);
            x20 = MEM64(MEM64(t3 + 0x20) + 0xD8);
            L_212C8E8:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_212C90C;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(x19);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_212C89C;
            }
            x0 = t5;
            L_212C90C:
            x19 = 5;
            goto L_212C918;
            L_212C914:
            x19 = 6;
            L_212C918:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212C924:
            return (x19 != 5 ? 1 : 0);
            L_212C940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C94C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212C950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212C974;
            L_212C974:
            if (x1 != 1) {
                x19 = x0;
                goto L_212C9A8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_212C9B0;
            }
            x19 = 0;
            goto L_212C924;
            L_212C9A8:
            x20 = 0;
            goto L_212C9BC;
            L_212C9B0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212C9BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_212C9D4;
            _Unwind_Resume(x19);
            L_212C9D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212C9E0 Offset: 0x212C9E0
        public static void CloakAllUnitsImmediate(Fleet group)
        {
            if ((*(0x3B0BE09) & 1) != 0) {
                x0 = group;
                x19 = group;
                goto L_212CA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE09) = 1;
            L_212CA44:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (group == 0) goto L_212CB5C;
            if (MEM64(group + 0x120) == 0) {
                x0 = MEM64(group + 0x120);
                goto L_212CB5C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(group + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_212CA94:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212CB20;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_212CB40;
            }
            if (MEM64(local_18 + 0x20) == 0) {
                x0 = t2;
                goto L_212CB44;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(MEM64(local_18 + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_212CB48;
            }
            if (MEM64(t3 + 0x20) == 0) {
                x0 = t3;
                goto L_212CB4C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(local_18 + 0x20);
                x20 = MEM64(MEM64(t3 + 0x20) + 0xD8);
                goto L_212CAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(local_18 + 0x20);
            x20 = MEM64(MEM64(t3 + 0x20) + 0xD8);
            L_212CAE0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212CA94;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(x19);
            if (t5 == 0) {
                x0 = t5;
                goto L_212CB50;
            }
            if (MEM64(t5 + 0x20) == 0) {
                x0 = t5;
                goto L_212CB54;
            }
            if (MEM64(MEM64(t5 + 0x20) + 0xD8) == 0) {
                x0 = MEM64(MEM64(t5 + 0x20) + 0xD8);
                goto L_212CB58;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(MEM64(MEM64(t5 + 0x20) + 0xD8), 2);
            goto L_212CA94;
            L_212CB20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212CB2C:
            return;
            L_212CB40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212CB90;
            L_212CB90:
            if (x1 != 1) goto L_212CBBC;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_212CB2C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_212CBBC:
            local_0 = x0;
            x19 = 0;
            goto L_212CBCC;
            L_212CBCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_212CBE4;
            _Unwind_Resume(x0);
            L_212CBE4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212CBF0 Offset: 0x212CBF0
        public static bool AreAllUnitsCloakedOrDecloaking(Fleet group)
        {
            if ((*(0x3B0BE0A) & 1) != 0) {
                x0 = group;
                x19 = group;
                goto L_212CC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0BE0A) = 1;
            L_212CC44:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (group == 0) goto L_212CD08;
            if (MEM64(group + 0x120) == 0) {
                x0 = MEM64(group + 0x120);
                goto L_212CD08;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(group + 0x120));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_212CC7C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212CCD0;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_212CD00;
            }
            if (*(0x20) == 0) {
                x0 = t2;
                goto L_212CD04;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CloakState(*(0x20));
            if (t3 == 2) {
                x0 = t3;
                goto L_212CCC4;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CloakState(*(0x20));
            if (t4 != 1) {
                x0 = t4;
                goto L_212CC7C;
            }
            x0 = t4;
            L_212CCC4:
            x19 = 1;
            x21 = 5;
            goto L_212CCD8;
            L_212CCD0:
            x19 = 0;
            x21 = 6;
            L_212CCD8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_212CCE4:
            return ((x21 == 5 ? 1 : 0) & x19);
            L_212CD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CD04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212CD1C;
            L_212CD1C:
            if (x1 != 1) {
                x19 = x0;
                goto L_212CD5C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_212CD64;
            }
            x19 = 0;
            x21 = 0;
            goto L_212CCE4;
            L_212CD5C:
            x20 = 0;
            goto L_212CD70;
            L_212CD64:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212CD70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_212CD90;
            _Unwind_Resume(x19);
            L_212CD90:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212CD9C Offset: 0x212CD9C
        public static int GetUnitsSaleCost(Fleet group)
        {
            if ((*(0x3B0BE0B) & 1) != 0) {
                x0 = group;
                x19 = group;
                goto L_212CE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE0B) = 1;
            L_212CE04:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (group == 0) goto L_212CEE0;
            if (MEM64(group + 0x120) == 0) {
                x0 = MEM64(group + 0x120);
                goto L_212CEE0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(group + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_212CE58:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212CEB4;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_212CEDC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x18);
                goto L_212CE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x18);
            L_212CE84:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212CE58;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = t3;
                goto L_212CEE4;
            }
            if (MEM64(MEM64(x24 + 0x18) + 0xE0) == 0) {
                x0 = t3;
                goto L_212CEE8;
            }
            x0 = t3;
            x19 = (MEM32(MEM64(MEM64(x24 + 0x18) + 0xE0) + 0xC0) + x19);
            goto L_212CE58;
            L_212CEB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212CEC0:
            return x19;
            L_212CEDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CEE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CEE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212CEE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212CF00;
            L_212CF00:
            if (x1 != 1) {
                x20 = x0;
                goto L_212CF3C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_212CEC0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_212CF3C:
            x21 = 0;
            goto L_212CF48;
            L_212CF48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_212CF68;
            _Unwind_Resume(x20);
            L_212CF68:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212CF74 Offset: 0x212CF74
        public static bool IsHostileTo(Fleet fleet, Unit unit)
        {
            if ((*(0x3B0BE0C) & 1) != 0) {
                x0 = fleet;
                x1 = unit;
                x19 = unit;
                x20 = fleet;
                goto L_212CFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE0C) = 1;
            L_212CFA4:
            if (fleet == 0) goto L_212D004;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x148);
                goto L_212CFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x148);
            L_212CFC4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_212CFF4;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = MEM64(fleet + 0x148);
                goto L_212D004;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(fleet + 0x148), unit); // tail call
            L_212CFF4:
            return 0;
            L_212D004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212D008 Offset: 0x212D008
        public static bool IsHostileTo(Fleet fleet, Fleet otherFleet)
        {
            if ((*(0x3B0BE0D) & 1) != 0) {
                x0 = fleet;
                x1 = otherFleet;
                x19 = otherFleet;
                x20 = fleet;
                goto L_212D044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE0D) = 1;
            L_212D044:
            if (fleet == 0) goto L_212D0BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x148);
                goto L_212D064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x148);
            L_212D064:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_212D0AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x148);
                goto L_212D094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = MEM64(fleet + 0x148);
            L_212D094:
            return Pixelfactor.IP.Engine.FactionExtensions.IsHostileTo(x20, otherFleet); // tail call
            L_212D0AC:
            return 0;
            L_212D0BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212D0C0 Offset: 0x212D0C0
        public static bool NeedsRepair(Fleet fleet, float hullConditionThreshold, float componentsConditionThreshold, float shieldConditionThreshold)
        {
            if ((*(0x3B0BE0E) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = fleet;
                x1 = hullConditionThreshold;
                x19 = fleet;
                x2 = componentsConditionThreshold;
                x3 = shieldConditionThreshold;
                goto L_212D138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE0E) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_212D138:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (fleet == 0) goto L_212D21C;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_212D21C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_212D178:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212D1DC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_212D19C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_212D19C:
            t3 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212D178;
            }
            if (fleet == 0) {
                x0 = t3;
                goto L_212D218;
            }
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveWaitForAutoRepairOrder.DoesUnitNeedRepair(MEM64(fleet + 0x188), 0, x2, x3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212D178;
            }
            x0 = t4;
            x19 = 1;
            x21 = 4;
            goto L_212D1E4;
            L_212D1DC:
            x19 = 0;
            x21 = 5;
            L_212D1E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_212D1F0:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_212D218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212D21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212D230;
            L_212D230:
            if (x1 != 1) {
                x19 = x0;
                goto L_212D270;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_212D278;
            }
            x19 = 0;
            x21 = 0;
            goto L_212D1F0;
            L_212D270:
            x20 = 0;
            goto L_212D284;
            L_212D278:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212D284:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_212D2A4;
            _Unwind_Resume(x19);
            L_212D2A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212D2B0 Offset: 0x212D2B0
        public static void DumpTradeableCargoOfType(Fleet fleet, CargoClass cargoClass)
        {
            if ((*(0x3B0BE0F) & 1) != 0) {
                x0 = fleet;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = fleet;
                goto L_212D34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE0F) = 1;
            L_212D34C:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (fleet == 0) goto L_212D658;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_212D658;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_40 = local_28;
            local_30 = local_18;
            f10 = ?;
            f11 = *(0x2B42320);
            f12 = ?;
            f13 = ?;
            f9 = ?;
            x0 = t1;
            x21 = &slot(typeof(System.Math));
            x24 = 0;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x27 = 0x3b06000;
            x28 = &slot(typeof(UnityEngine.Object));
            L_212D3CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212D5B0;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_212D3F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_212D3F0:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212D3CC;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_212D654;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xC8);
                goto L_212D41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = MEM64(x22 + 0xC8);
            L_212D41C:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212D3CC;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.GetCargoCountOf(x22, cargoClass);
            if (t5 < 1) {
                x0 = t5;
                goto L_212D3CC;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t5;
                x24 = MEM64(fleet + 0x148);
                goto L_212D460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t5;
            x24 = MEM64(fleet + 0x148);
            L_212D460:
            t6 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t6 & 1) == 0) goto L_212D594;
            if (cargoClass == 0) {
                x0 = t6;
                goto L_212D65C;
            }
            if (MEM8(x27 + 0xC10) != 0) {
                x24 = MEM32(cargoClass + 0x28);
                goto L_212D494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0xC10) = 1;
            x24 = MEM32(cargoClass + 0x28);
            L_212D494:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_212D4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_212D4A4:
            t7 = modf((sp + 0x18));
            if (((float)((x24 * x23)) * f11) >= 0) {
                f8 = ((int)(((float)((x24 * x23)) * f11)));
                x0 = t7;
                goto L_212D4E0;
            }
            if (f0 != f9) {
                f8 = ((int)(((float)((x24 * x23)) * f11)));
                x0 = t7;
                goto L_212D500;
            }
            f0 = local_18;
            f1 = (local_18 + f10);
            x0 = t7;
            x8 = ((int)(local_18));
            goto L_212D4F4;
            L_212D4E0:
            if (f0 != f12) goto L_212D50C;
            f0 = local_18;
            f1 = (local_18 + f13);
            x8 = ((int)(local_18));
            L_212D4F4:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_212D514;
            L_212D500:
            f0 = ((int)((f8 + f9)));
            goto L_212D514;
            L_212D50C:
            f0 = ((int)((f8 + f12)));
            L_212D514:
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), x23);
            if (MEM64(fleet + 0x148) == 0) goto L_212D660;
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(fleet + 0x148), (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), 4, 0, MEM64(x22 + 0x188), cargoClass, 0, 0);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            L_212D594:
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = MEM64(x22 + 0xC8);
                goto L_212D664;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.SetCount(MEM64(x22 + 0xC8), cargoClass, 0);
            x24 = 1;
            goto L_212D3CC;
            L_212D5B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if ((x24 & 1) == 0) goto L_212D624;
            L_212D5C0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_212D5D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_212D5D0:
            if (*(0x3B067FB) != 0) goto L_212D5F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212D5F0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_212D604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_212D604:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212D658;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_212D658;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE8) + 1);
            L_212D624:
            return;
            L_212D654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212D658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212D65C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212D660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212D664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212D688;
            L_212D688:
            x19 = x0;
            x24 = 1;
            x8 = x1;
            goto L_212D6B4;
            L_212D6B4:
            if (x8 != 1) goto L_212D6F4;
            t8 = __cxa_begin_catch(x19);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_212D6FC;
            }
            if ((x24 & 1) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212D5C0;
            }
            goto L_212D624;
            L_212D6F4:
            x20 = 0;
            goto L_212D708;
            L_212D6FC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212D708:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_212D728;
            _Unwind_Resume(x19);
            L_212D728:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212D734 Offset: 0x212D734
        public static void DumpAllIncompatibleAmmo(Fleet fleet)
        {
            if ((*(0x3B0BE10) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                x24 = fleet;
                goto L_212D87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE10) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_212D87C:
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_212E068;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            if (fleet == 0) goto L_212E068;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_212E068;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_98 = 0;
            local_80 = local_48;
            local_70 = local_38;
            f10 = ?;
            f11 = *(0x2B42320);
            f12 = ?;
            f13 = ?;
            f9 = ?;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x20 = x0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_212D924:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212DEE0;
            }
            if (MEM32(local_b0 + 0xE0) != 0) goto L_212D948;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_212D948:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212D924;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_212E064;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xC8);
                goto L_212D974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x22 + 0xC8);
            L_212D974:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212D924;
            }
            MEM32(x20 + 0x18) = 0;
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM32(x20 + 0x18) < 1) {
                x2 = MEM32(x20 + 0x18);
                goto L_212D9AC;
            }
            System.Array.Clear(MEM64(x20 + 0x10), 0, MEM32(x20 + 0x18));
            L_212D9AC:
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = MEM64(x22 + 0xC8);
                goto L_212E06C;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(MEM64(x22 + 0xC8));
            if (t5 == 0) {
                x0 = t5;
                goto L_212E070;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x23 = t5;
                goto L_212D9F8;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x23 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_212D9E0:
            if (MEM64(x10 - 0x8) == x1) goto L_212DA08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212D9E0;
            }
            L_212D9F8:
            il2cpp_helper_0xB00148(x23);
            goto L_212DA14;
            L_212DA08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212DA14:
            t6 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_30 = fleet;
            if (t6 == 0) {
                x0 = t6;
                goto L_212DE38;
            }
            x0 = t6;
            x23 = t6;
            L_212DA2C:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_212DA5C;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_212DA44:
            if (MEM64(x10 - 0x8) == x1) goto L_212DA6C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212DA44;
            }
            L_212DA5C:
            il2cpp_helper_0xB00148(x23);
            goto L_212DA78;
            L_212DA6C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212DA78:
            t7 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_212DD20;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_212DAB8;
            }
            x0 = t7;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_212DAA0:
            if (MEM64(x10 - 0x8) == x1) goto L_212DAC8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212DAA0;
            }
            L_212DAB8:
            il2cpp_helper_0xB00148(x23);
            goto L_212DAD4;
            L_212DAC8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212DAD4:
            t8 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_212DE10;
            }
            if (MEM8(t8 + 0x48) == 0) {
                x0 = t8;
                goto L_212DA2C;
            }
            if (x1 < 1) {
                x0 = t8;
                x25 = x1;
                goto L_212DA2C;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(x22);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t8;
                x25 = x1;
                x26 = t9;
                goto L_212DB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t8;
            x25 = x1;
            x26 = t9;
            L_212DB1C:
            t10 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_212DA2C;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(x22);
            if (t11 == 0) {
                x0 = t11;
                goto L_212DE20;
            }
            t12 = Pixelfactor.IP.Engine.NpcPilot.IsCargoClassCompatible(t11, x24);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_212DA2C;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x26 = MEM64(fleet + 0x148);
                goto L_212DB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x26 = MEM64(fleet + 0x148);
            L_212DB68:
            t13 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_212DCA8;
            }
            if (*(0x3B06C10) != 0) {
                x26 = MEM32(x24 + 0x28);
                goto L_212DBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            x26 = MEM32(x24 + 0x28);
            L_212DBA4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_212DBBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_212DBBC:
            t14 = modf((sp + 0x38));
            if (((float)((x26 * x25)) * f11) >= 0) {
                f8 = ((int)(((float)((x26 * x25)) * f11)));
                x0 = t14;
                goto L_212DBF8;
            }
            if (f0 != f9) {
                f8 = ((int)(((float)((x26 * x25)) * f11)));
                x0 = t14;
                goto L_212DC18;
            }
            f0 = local_38;
            f1 = (local_38 + f10);
            x0 = t14;
            x8 = ((int)(local_38));
            goto L_212DC0C;
            L_212DBF8:
            if (f0 != f12) goto L_212DC24;
            f0 = local_38;
            f1 = (local_38 + f13);
            x8 = ((int)(local_38));
            L_212DC0C:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_212DC2C;
            L_212DC18:
            f0 = ((int)((f8 + f9)));
            goto L_212DC2C;
            L_212DC24:
            f0 = ((int)((f8 + f12)));
            L_212DC2C:
            local_98 = MEM64(x22 + 0x188);
            local_38 = 0;
            local_2c = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            System.Nullable<int>.ctor((sp + 0x38), x25);
            if (MEM64(fleet + 0x148) == 0) goto L_212DE28;
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(fleet + 0x148), (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), 4, 0, MEM64(x22 + 0x188), x24, 0, 0);
            L_212DCA8:
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_212DE30;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<CargoClass>.Add());
                goto L_212DCFC;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x24;
            local_98 = 1;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x24);
            goto L_212DA2C;
            L_212DCFC:
            local_98 = 1;
            System.Collections.Generic.List<object>.AddWithResize(x20, x24);
            goto L_212DA2C;
            L_212DD20:
            if (x23 == 0) {
                x24 = 7;
                x25 = 0;
                goto L_212DD8C;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x24 = 7;
                x25 = 0;
                goto L_212DD64;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x24 = 7;
            x25 = 0;
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_212DD4C:
            if (MEM64(x10 - 0x8) == x1) goto L_212DD74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212DD4C;
            }
            L_212DD64:
            il2cpp_helper_0xB00148(x23);
            goto L_212DD80;
            L_212DD74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212DD80:
            t15 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t15;
            L_212DD8C:
            if (x25 != 0) goto L_212E07C;
            if (x24 == 7) goto L_212DD9C;
            if (x24 != 0) goto L_212DF98;
            L_212DD9C:
            t16 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            local_50 = 0;
            local_60 = local_48;
            x0 = t16;
            L_212DDC8:
            t17 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_212DDF0;
            }
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = MEM64(x22 + 0xC8);
                goto L_212DE18;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.SetCount(MEM64(x22 + 0xC8), local_48, 0);
            goto L_212DDC8;
            L_212DDF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (0 == 0) {
                x22 = 0;
                goto L_212D924;
            }
            x22 = 0;
            goto L_212E074;
            L_212DE10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212E068;
            L_212DE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212E068;
            L_212DE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212E06C;
            L_212DE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212E07C;
            L_212DE30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212E07C;
            L_212DE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212E07C;
            L_212DEE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            L_212DEF4:
            if ((1 & 1) == 0) goto L_212DF68;
            L_212DEFC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212DF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212DF14:
            if (*(0x3B067FB) != 0) goto L_212DF34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212DF34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212DF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212DF48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212E068;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_212E068;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xEC) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xEC) + 1);
            L_212DF68:
            return;
            L_212DF98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x24 != 0) goto L_212DF68;
            if ((0 & 1) == 0) goto L_212DEFC;
            goto L_212DF68;
            L_212E064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212E068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212E06C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212E070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212E074:
            il2cpp_helper_0xAF5570(x22);
            L_212E07C:
            il2cpp_helper_0xAF5570(x25);
            goto L_212E0DC;
            L_212E0DC:
            if (x1 != 1) {
                x26 = x0;
                goto L_212E118;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (MEM64(t18) == 0) goto L_212DEF4;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x26 = x0;
            L_212E118:
            x19 = 0;
            goto L_212E124;
            L_212E124:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x19 != 0) goto L_212E144;
            _Unwind_Resume(x26);
            L_212E144:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212E150 Offset: 0x212E150
        public static void DumpAllTradeableCargo(Fleet fleet)
        {
            if ((*(0x3B0BE11) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                x24 = fleet;
                goto L_212E298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE11) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_212E298:
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_212EA34;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            if (fleet == 0) {
                x25 = x0;
                goto L_212EA34;
            }
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                x25 = x0;
                goto L_212EA34;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_80 = local_48;
            local_70 = local_38;
            f10 = ?;
            f11 = *(0x2B42320);
            f12 = ?;
            f13 = ?;
            f9 = ?;
            x0 = t1;
            x19 = &slot(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x25 = x0;
            x26 = 0;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            L_212E348:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212E8D0;
            }
            if (MEM32(local_b0 + 0xE0) != 0) goto L_212E36C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_212E36C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212E348;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_212EA30;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xC8);
                goto L_212E398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x22 + 0xC8);
            L_212E398:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_212E348;
            }
            MEM32(x25 + 0x18) = 0;
            MEM32(x25 + 0x1C) = (MEM32(x25 + 0x1C) + 1);
            if (MEM32(x25 + 0x18) < 1) {
                x2 = MEM32(x25 + 0x18);
                goto L_212E3D0;
            }
            System.Array.Clear(MEM64(x25 + 0x10), 0, MEM32(x25 + 0x18));
            L_212E3D0:
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = MEM64(x22 + 0xC8);
                goto L_212EA38;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(MEM64(x22 + 0xC8));
            if (t5 == 0) {
                x0 = t5;
                goto L_212EA3C;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x23 = t5;
                goto L_212E41C;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x23 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_212E404:
            if (MEM64(x10 - 0x8) == x1) goto L_212E42C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212E404;
            }
            L_212E41C:
            il2cpp_helper_0xB00148(x23);
            goto L_212E438;
            L_212E42C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212E438:
            t6 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_98 = fleet;
            local_30 = x25;
            if (t6 == 0) {
                x0 = t6;
                goto L_212E814;
            }
            x0 = t6;
            x23 = t6;
            L_212E454:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_212E484;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_212E46C:
            if (MEM64(x10 - 0x8) == x1) goto L_212E494;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212E46C;
            }
            L_212E484:
            il2cpp_helper_0xB00148(x23);
            goto L_212E4A0;
            L_212E494:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212E4A0:
            t7 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_212E6F8;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x19);
                goto L_212E4E0;
            }
            x0 = t7;
            x1 = MEM64(x19);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_212E4C8:
            if (MEM64(x10 - 0x8) == x1) goto L_212E4F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212E4C8;
            }
            L_212E4E0:
            il2cpp_helper_0xB00148(x23);
            goto L_212E4FC;
            L_212E4F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212E4FC:
            t8 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_212E7F4;
            }
            if (MEM8(t8 + 0x4A) == 0) {
                x0 = t8;
                goto L_212E454;
            }
            if (x1 < 1) {
                x0 = t8;
                x25 = x1;
                goto L_212E454;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t8;
                x25 = x1;
                x26 = MEM64(fleet + 0x148);
                goto L_212E53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t8;
            x25 = x1;
            x26 = MEM64(fleet + 0x148);
            L_212E53C:
            t9 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_212E684;
            }
            if (*(0x3B06C10) != 0) {
                x26 = MEM32(x24 + 0x28);
                goto L_212E578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            x26 = MEM32(x24 + 0x28);
            L_212E578:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_212E590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_212E590:
            t10 = modf((sp + 0x38));
            if (((float)((x26 * x25)) * f11) >= 0) {
                f8 = ((int)(((float)((x26 * x25)) * f11)));
                x0 = t10;
                goto L_212E5CC;
            }
            if (f0 != f9) {
                f8 = ((int)(((float)((x26 * x25)) * f11)));
                x0 = t10;
                goto L_212E5EC;
            }
            f0 = local_38;
            f1 = (local_38 + f10);
            x0 = t10;
            x8 = ((int)(local_38));
            goto L_212E5E0;
            L_212E5CC:
            if (f0 != f12) goto L_212E5F8;
            f0 = local_38;
            f1 = (local_38 + f13);
            x8 = ((int)(local_38));
            L_212E5E0:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_212E600;
            L_212E5EC:
            f0 = ((int)((f8 + f9)));
            goto L_212E600;
            L_212E5F8:
            f0 = ((int)((f8 + f12)));
            L_212E600:
            local_38 = 0;
            System.Nullable<int>.ctor((sp + 0x38), x25);
            if (MEM64(fleet + 0x148) == 0) {
                x26 = MEM64(x22 + 0x188);
                goto L_212E804;
            }
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(fleet + 0x148), (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), 4, 0, MEM64(x22 + 0x188), x24, 0, 0);
            x26 = MEM64(x22 + 0x188);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            L_212E684:
            MEM32(x25 + 0x1C) = (MEM32(x25 + 0x1C) + 1);
            if (MEM64(x25 + 0x10) == 0) goto L_212E80C;
            if (MEM64(x25 + 0x18) >= MEM32(MEM64(x25 + 0x10) + 0x18)) {
                x12 = x25;
                x9 = methodof(System.Collections.Generic.List<CargoClass>.Add());
                goto L_212E6D8;
            }
            MEM32(x25 + 0x18) = (MEM64(x25 + 0x18) + 1);
            MEM64((MEM64(x25 + 0x10) + MEM64(x25 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x25 + 0x10) + MEM64(x25 + 0x18)) + 0x20), x24);
            x26 = 1;
            goto L_212E454;
            L_212E6D8:
            System.Collections.Generic.List<object>.AddWithResize(x12, x24);
            x26 = 1;
            goto L_212E454;
            L_212E6F8:
            if (x23 == 0) {
                x24 = 7;
                x25 = 0;
                goto L_212E764;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x24 = 7;
                x25 = 0;
                goto L_212E73C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x24 = 7;
            x25 = 0;
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_212E724:
            if (MEM64(x10 - 0x8) == x1) goto L_212E74C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_212E724;
            }
            L_212E73C:
            il2cpp_helper_0xB00148(x23);
            goto L_212E758;
            L_212E74C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_212E758:
            t11 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t11;
            L_212E764:
            if (x25 != 0) goto L_212EA48;
            if (x24 == 7) goto L_212E774;
            if (x24 != 0) goto L_212E974;
            L_212E774:
            t12 = System.Collections.Generic.List<object>.GetEnumerator(x25);
            local_50 = 0;
            local_60 = local_48;
            x0 = t12;
            L_212E7A4:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_212E7D4;
            }
            if (MEM64(x22 + 0xC8) == 0) {
                x0 = MEM64(x22 + 0xC8);
                goto L_212E7FC;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.SetCount(MEM64(x22 + 0xC8), local_48, 0);
            goto L_212E7A4;
            L_212E7D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (0 == 0) {
                x22 = 0;
                goto L_212E348;
            }
            x22 = 0;
            goto L_212EA40;
            L_212E7F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EA34;
            L_212E7FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EA34;
            L_212E804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EA48;
            L_212E80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EA48;
            L_212E814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EA48;
            L_212E8D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if ((x26 & 1) == 0) goto L_212E944;
            L_212E8E0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_212E8F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_212E8F0:
            if (*(0x3B067FB) != 0) goto L_212E910;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212E910:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_212E924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_212E924:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212EA34;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_212EA34;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE8) + 1);
            L_212E944:
            return;
            L_212E974:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x24 != 0) goto L_212E944;
            if (((x26 ^ 1) & 1) == 0) goto L_212E8E0;
            goto L_212E944;
            L_212EA30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212EA34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212EA38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212EA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212EA40:
            il2cpp_helper_0xAF5570(x22);
            L_212EA48:
            il2cpp_helper_0xAF5570(x25);
            goto L_212EAA8;
            L_212EAA8:
            if (x1 != 1) {
                x24 = x0;
                goto L_212EAEC;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (MEM64(t14) != 0) {
                x19 = MEM64(t14);
                goto L_212EAF4;
            }
            if ((x26 & 1) != 0) {
                x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212E8E0;
            }
            goto L_212E944;
            L_212EAEC:
            x19 = 0;
            goto L_212EB00;
            L_212EAF4:
            il2cpp_helper_0xAF5570(x19);
            x24 = x0;
            L_212EB00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x19 != 0) goto L_212EB20;
            _Unwind_Resume(x24);
            L_212EB20:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212EB2C Offset: 0x212EB2C
        public static bool IsPlayerAutoPilotFleet(Fleet fleet)
        {
            if ((*(0x3B0BE12) & 1) != 0) {
                x19 = fleet;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212EB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BE12) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212EB7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_212EB8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_212EB8C:
            if (*(0x3B067FB) != 0) goto L_212EBAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212EBAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212EBC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212EBC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_212ECCC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_212EBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_212EBF4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_212ECB8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_212EC18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_212EC18:
            t3 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t3 & 1) == 0) goto L_212ECB8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_212EC44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_212EC44:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_212ECCC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                x21 = MEM64(t4 + 0x58);
                goto L_212EC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            x21 = MEM64(t4 + 0x58);
            L_212EC6C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_212ECB8;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t5;
                goto L_212ECCC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20 + 0x58) + 0x98);
                goto L_212EC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x20 + 0x58) + 0x98);
            L_212EC9C:
            return UnityEngine.Object.op_Equality(x20, fleet); // tail call
            L_212ECB8:
            return 0;
            L_212ECCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212ECD0 Offset: 0x212ECD0
        public static int GetCargoCountOf(Fleet fleet, CargoClass cargoClass)
        {
            if ((*(0x3B0BE13) & 1) != 0) {
                x0 = fleet;
                x1 = cargoClass;
                x19 = fleet;
                x20 = cargoClass;
                goto L_212ED2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            *(0x3B0BE13) = 1;
            L_212ED2C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (fleet == 0) goto L_212EDBC;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_212EDBC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_212ED68:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212ED94;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_212EDB8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.GetCargoCountOf(0, cargoClass);
            x0 = t3;
            x19 = (t3 + x19);
            goto L_212ED68;
            L_212ED94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_212EDA0:
            return x19;
            L_212EDB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212EDBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EDC8;
            L_212EDC8:
            if (x1 != 1) {
                x20 = x0;
                goto L_212EE04;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_212EDA0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_212EE04:
            x21 = 0;
            goto L_212EE10;
            L_212EE10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_212EE30;
            _Unwind_Resume(x20);
            L_212EE30:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212EE3C Offset: 0x212EE3C
        public static bool HasBounty(Fleet fleet)
        {
            if ((*(0x3B0BE14) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_212EE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            *(0x3B0BE14) = 1;
            L_212EE90:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (fleet == 0) goto L_212EF30;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_212EF30;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_212EEC8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212EEFC;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_212EF2C;
            }
            t3 = Pixelfactor.IP.Engine.PersonExtensions.HasBounty(*(0x140));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212EEC8;
            }
            x0 = t3;
            x20 = 1;
            x21 = 4;
            goto L_212EF04;
            L_212EEFC:
            x20 = 0;
            x21 = 5;
            L_212EF04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_212EF10:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_212EF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212EF30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212EF3C;
            L_212EF3C:
            if (x1 != 1) {
                x19 = x0;
                goto L_212EF78;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_212EF80;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_212EF10;
            L_212EF78:
            x20 = 0;
            goto L_212EF8C;
            L_212EF80:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_212EF8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_212EFAC;
            _Unwind_Resume(x19);
            L_212EFAC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212EFB8 Offset: 0x212EFB8
        public static float GetClaimRateMultiplier(Fleet fleet)
        {
            if ((*(0x3B0BE15) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                x20 = 0x3b0b000;
                goto L_212F02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BE15) = 1;
            x20 = 0x3b0b000;
            L_212F02C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_212F114;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_212F114;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_212F088:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212F0EC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_212F0AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_212F0AC:
            t3 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_212F088;
            }
            if (fleet == 0) {
                x0 = t3;
                goto L_212F118;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(fleet + 0x188);
                goto L_212F0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(fleet + 0x188);
            L_212F0D8:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetClaimRateMultiplier(x19);
            f8 = (f8 + t4);
            goto L_212F088;
            L_212F0EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212F0F8:
            return x0;
            L_212F114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212F118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            goto L_212F138;
            L_212F138:
            if (x1 != 1) {
                x19 = x0;
                goto L_212F16C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_212F0F8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_212F16C:
            x20 = 0;
            goto L_212F178;
            L_212F178:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_212F190;
            _Unwind_Resume(x19);
            L_212F190:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
            Pixelfactor.IP.Engine.Core.GameData.Init(x0); // tail call
            return x0;
        }
    }
}
