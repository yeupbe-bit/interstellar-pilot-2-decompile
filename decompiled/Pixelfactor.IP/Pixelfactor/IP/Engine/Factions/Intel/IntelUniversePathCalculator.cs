// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Intel
// TypeDefIndex: 2037
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Intel
{
    public static class IntelUniversePathCalculator
    {
        // ---- Fields ----
        private static HashSet<int> visitedSectors; // 0x0
        private static PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float> nodeQueue; // 0x8
        private static List<IntelUniversePathCalculator.UniversePathCalcNode> nodes; // 0x10

        // ---- Methods ----

        // RVA: 0x210CCBC Offset: 0x210CCBC
        public static UniversePath Calculate(FactionIntel intel, Sector s1, Sector s2, bool includeUnstableWormholes = False)
        {
            if ((*(0x3B0BCCB) & 1) != 0) {
                x1 = s1;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x2 = s2;
                x20 = includeUnstableWormholes;
                x21 = s2;
                x24 = s1;
                x27 = intel;
                x3 = includeUnstableWormholes;
                goto L_210CE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Priority()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Intel.UniversePath));
            *(0x3B0BCCB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_210CE28:
            local_e8 = 0;
            local_d8 = 0;
            local_e0 = 0;
            local_d0 = 0;
            local_c8 = 0;
            local_b8 = 0;
            local_c0 = 0;
            local_b0 = 0;
            local_80 = 0;
            local_88 = 0;
            local_78 = 0;
            local_f0 = f0;
            local_f8 = f0;
            local_90 = f0;
            local_98 = f0;
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_210CE6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_210CE6C:
            if (*(0x3B067FB) != 0) goto L_210CE8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_210CE8C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_210CEA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_210CEA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_210D6E0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.AreSectorsConnectedByStableWormholes(MEM64(MEM64(x0 + 0xB8) + 0x10), s1, s2);
            if ((t1 & 1) == 0) {
                x23 = 0;
                goto L_210D6B8;
            }
            if (intel == 0) {
                x0 = t1;
                goto L_210D6E0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(intel, s1);
            if ((t2 & 1) == 0) {
                x23 = 0;
                goto L_210D6B8;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(intel, s2);
            if ((t3 & 1) == 0) {
                x23 = 0;
                goto L_210D6B8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_210CF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = &slot(typeof(UnityEngine.Object));
            L_210CF10:
            t4 = UnityEngine.Object.op_Equality(s1, s2);
            if ((t4 & 1) == 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Intel.UniversePath));
                goto L_210CFC8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.Intel.UniversePath));
            if (x0 == 0) goto L_210D6E0;
            Pixelfactor.IP.Engine.Factions.Intel.UniversePath.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            local_d0 = 0;
            local_d8 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0xd0), 0);
            local_d8 = s1;
            IL2CPP_WRITE_BARRIER(((sp + 0xd0) + 8), s1);
            if (MEM64(x0 + 0x18) == 0) goto L_210D6E0;
            MEM32(MEM64(x0 + 0x18) + 0x1C) = (MEM32(MEM64(x0 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x0 + 0x18) + 0x10) == 0) {
                x1 = 0;
                x2 = s1;
                goto L_210D6E0;
            }
            if (MEM64(MEM64(x0 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x0 + 0x18) + 0x10) + 0x18)) {
                x1 = 0;
                x20 = MEM64(x0 + 0x18);
                x23 = x0;
                x9 = methodof(System.Collections.Generic.List<UniversePathNode>.Add());
                goto L_210D130;
            }
            MEM32(MEM64(x0 + 0x18) + 0x18) = (MEM64(MEM64(x0 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x0 + 0x18) + 0x10) + MEM64(MEM64(x0 + 0x18) + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(MEM64(x0 + 0x18) + 0x10) + MEM64(MEM64(x0 + 0x18) + 0x18)) + 0x20) + 0x8) = s1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x0 + 0x18) + 0x10) + MEM64(MEM64(x0 + 0x18) + 0x18)) + 0x20), 0);
            x23 = x0;
            goto L_210D6B8;
            L_210CFC8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator);
                x28 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
                goto L_210CFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator);
            x28 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
            L_210CFE4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_210D6E0;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8);
                goto L_210D6E0;
            }
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Clear(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8));
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) == 0) goto L_210D6E0;
            MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18);
                goto L_210D054;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18));
            L_210D054:
            local_108 = 0;
            IL2CPP_WRITE_BARRIER(((sp + 0xf0) + 0x18), 0);
            local_f8 = s1;
            IL2CPP_WRITE_BARRIER(((sp + 0xf0) | 8), s1);
            local_f0 = 0;
            local_100 = f0;
            local_130 = 0;
            local_138 = s1;
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8);
                goto L_210D6E0;
            }
            local_20 = 0;
            local_28 = s1;
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8), (sp + 0x20), methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue()));
            local_110 = 0;
            local_118 = s1;
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10);
                goto L_210D6E0;
            }
            local_150 = 0;
            local_158 = s1;
            MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10);
                goto L_210D6E0;
            }
            if (MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10);
                x10 = methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.Add());
                goto L_210D148;
            }
            MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18)) + 0x20) = 0;
            MEM64((MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18)) + 0x28) = s1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18)) + 0x28), 0);
            goto L_210D164;
            L_210D130:
            System.Collections.Generic.List<UniversePathNode>.AddWithResize(x20, x1);
            goto L_210D6B8;
            L_210D148:
            local_20 = 0;
            local_28 = s1;
            System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.AddWithResize(x0, (sp + 0x20));
            L_210D164:
            local_8 = s1;
            if (x21 == 0) goto L_210D6E0;
            local_178 = intel;
            local_e8 = MEM32(x21 + 0xA8);
            local_e0 = MEM64(x21 + 0xA0);
            local_10 = ((sp + 0x50) | 8);
            local_18 = ((sp + 0x50) + 0x18);
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_210D1A0:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_210D1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_210D1B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_210D6E0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) < 1) goto L_210D5BC;
            if (MEM32(x0 + 0xE0) != 0) {
                x9 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_210D1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) == 0) goto L_210D6E0;
            x9 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8);
            L_210D1E8:
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Dequeue(x9);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_210D220;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_210D220:
            t5 = UnityEngine.Object.op_Equality(x26, x21);
            if ((t5 & 1) != 0) goto L_210D5C4;
            if (x26 == 0) {
                x0 = t5;
                goto L_210D6E0;
            }
            local_c8 = MEM32(x26 + 0xA8);
            local_c0 = MEM64(x26 + 0xA0);
            if (MEM64(x26 + 0xB8) == 0) {
                x0 = MEM64(x26 + 0xB8);
                goto L_210D6E0;
            }
            t6 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x26 + 0xB8));
            local_90 = 0;
            local_98 = s1;
            x0 = t6;
            x24 = (s1 + 1);
            L_210D274:
            t7 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x90));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_210D4C0;
            }
            local_80 = local_a0;
            t8 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x80));
            if (((t8 | x20) & 1) == 0) {
                x0 = t8;
                goto L_210D274;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_210D2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_210D2B4:
            if (local_a0 == 0) goto L_210D4D8;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_210D4E0;
            }
            t9 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8)), MEM32(local_a0 + 0x70));
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_210D274;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_210D2EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_210D2EC:
            t10 = UnityEngine.Object.op_Inequality(x26, x21);
            t11 = Pixelfactor.IP.Engine.Factions.FactionIntel.CanTraverseIntoNeighbour(intel, x26, x25);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_210D274;
            }
            if (local_a0 == 0) {
                x0 = t11;
                goto L_210D4E8;
            }
            local_78 = MEM32(local_a0 + 0xA8);
            local_70 = MEM64(local_a0 + 0xA0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder);
                goto L_210D348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            L_210D348:
            t12 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.GetSimpleCostOfMovement((sp + 0xc0), (sp + 0xe0), (sp + 0x70));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                x25 = t12;
                goto L_210D378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            x25 = t12;
            L_210D378:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210D4F0;
            local_68 = intel;
            IL2CPP_WRITE_BARRIER(((sp + 0x50) + 0x18), intel);
            local_58 = x26;
            IL2CPP_WRITE_BARRIER(((sp + 0x50) | 8), x26);
            local_50 = x24;
            local_60 = x23;
            local_64 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18);
            local_20 = x24;
            local_28 = x26;
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8);
                goto L_210D4F8;
            }
            local_150 = x24;
            local_158 = x26;
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8), (sp + 0x150), methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.Enqueue()));
            local_150 = x24;
            local_158 = x26;
            if (MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10);
                goto L_210D500;
            }
            local_110 = x24;
            local_118 = x26;
            MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10);
                goto L_210D508;
            }
            if (MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10);
                x10 = methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.Add());
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_210D474;
            }
            MEM32(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18)) + 0x20) = x24;
            MEM64((MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18)) + 0x28) = x26;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) + 0x18)) + 0x28), 0);
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_210D490;
            L_210D474:
            local_130 = x24;
            local_138 = x26;
            System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.AddWithResize(x0, (sp + 0x130));
            L_210D490:
            if (local_a0 == 0) goto L_210D510;
            if (MEM64(MEM64(MEM64(x28) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x28) + 0xB8));
                goto L_210D518;
            }
            t13 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x28) + 0xB8)), MEM32(local_a0 + 0x70));
            x0 = t13;
            goto L_210D274;
            L_210D4C0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x90));
            goto L_210D1A0;
            L_210D4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E0;
            L_210D4E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E0;
            L_210D4E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D4F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210D6E4;
            L_210D5BC:
            x23 = 0;
            goto L_210D6B8;
            L_210D5C4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.Intel.UniversePath));
            if (x0 == 0) goto L_210D6E0;
            Pixelfactor.IP.Engine.Factions.Intel.UniversePath.ctor(x0);
            MEM32(x0 + 0x10) = x24;
            x19 = &slot(methodof(System.Collections.Generic.List<UniversePathNode>.Insert()));
            x20 = ((sp + 0xb0) + 8);
            x21 = &slot(methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.get_Item()));
            x23 = x0;
            L_210D5FC:
            local_b0 = 0;
            local_b8 = x26;
            IL2CPP_WRITE_BARRIER(x20, x26);
            local_b0 = intel;
            IL2CPP_WRITE_BARRIER((sp + 0xb0), intel);
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_210D6E0;
            }
            System.Collections.Generic.List<UniversePathNode>.Insert(MEM64(x23 + 0x18), 0, intel);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_210D648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_210D648:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_210D6E0;
            }
            t14 = System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.get_Item(MEM64(MEM64(x0 + 0xB8) + 0x10), x25);
            if (((x25 >> 31) & 1) == 0) goto L_210D5FC;
            local_d0 = 0;
            local_d8 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0xd0), 0);
            local_d8 = s1;
            IL2CPP_WRITE_BARRIER(((sp + 0xd0) + 8), s1);
            if (MEM64(x23 + 0x18) == 0) goto L_210D6E0;
            System.Collections.Generic.List<UniversePathNode>.Insert(MEM64(x23 + 0x18), 0, 0);
            L_210D6B8:
            return x23;
            L_210D6E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210D6E4:
            x26 = 0;
            goto L_210D6F0;
            L_210D6F0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x90));
            if (x26 != 0) goto L_210D710;
            _Unwind_Resume(x25);
            L_210D710:
            il2cpp_helper_0xAF5570(x26);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210D7F8 Offset: 0x210D7F8
        private static void .cctor()
        {
            if ((*(0x3B0BCCC) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_210D870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>));
            *(0x3B0BCCC) = 1;
            x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_210D870:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_210D940;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>));
            if (x0 == 0) goto L_210D940;
            Pixelfactor.IP.PriorityQueue<IntelUniversePathCalculator.UniversePathCalcNode, float>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>));
            if (x0 == 0) goto L_210D940;
            System.Collections.Generic.List<IntelUniversePathCalculator.UniversePathCalcNode>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xB8) + 0x10), x0); // tail call
            return;
            L_210D940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
