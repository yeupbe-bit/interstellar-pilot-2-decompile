// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1121
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PathFinder : MonoBehaviour
    {
        // ---- Fields ----
        private static PriorityQueue<PathFinder.SectorPathNode, float> gateQueue; // 0x0
        private static List<PathFinder.SectorPathNode> pathNodes; // 0x8
        private static HashSet<int> visitedSectorIds; // 0x10
        private bool DisconnectedGraphErrorShow; // 0x18

        // ---- Methods ----

        // RVA: 0x1F1F338 Offset: 0x1F1F338
        public bool PathfindIgnoringIntel(Sector startSector, Vector3 startSectorPosition, Sector endSector, Vector3 endSectorPosition, List<WorldNavpoint> navpoints, bool includeUnstableWormholes = False)
        {
            if ((*(0x3B0AB93) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = startSector;
                x19 = endSector;
                x2 = startSectorPosition;
                x22 = endSectorPosition;
                x24 = this;
                x25 = startSector;
                x26 = startSectorPosition;
                x3 = endSector;
                x4 = endSectorPosition;
                x5 = navpoints;
                x6 = includeUnstableWormholes;
                goto L_1F1F4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PathFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<PathFinder.SectorPathNode, float>.get_Priority()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<PathFinder.SectorPathNode, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("Could not calculate a path from scenes \"{0}\" to \"{1}\". Scene connections are stale and need recompiling or the world graph is disconnected" /* string literal */);
            *(0x3B0AB93) = 1;
            f10 = f3;
            f11 = f2;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_1F1F4C4:
            local_150 = 0;
            local_170 = f0;
            local_178 = f0;
            local_160 = f0;
            local_130 = f0;
            local_138 = f0;
            local_110 = f0;
            local_118 = f0;
            local_f0 = f0;
            local_f8 = f0;
            local_e0 = f0;
            local_d0 = 0;
            local_b0 = f0;
            local_b8 = f0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1F1F504;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1F1F504:
            t1 = UnityEngine.Object.op_Equality(startSector, startSectorPosition);
            if ((t1 & 1) == 0) goto L_1F1F5C0;
            t2 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(startSectorPosition, 0);
            local_130 = local_70;
            local_138 = local_78;
            local_150 = local_90;
            local_1c0 = local_70;
            local_1c8 = local_78;
            local_1e0 = local_90;
            if (endSector == 0) {
                x0 = t2;
                goto L_1F1FEF8;
            }
            local_1f0 = local_70;
            local_1f8 = local_78;
            local_210 = local_90;
            MEM32(endSector + 0x1C) = (MEM32(endSector + 0x1C) + 1);
            if (MEM64(endSector + 0x10) == 0) {
                x0 = t2;
                goto L_1F1FEF8;
            }
            if (MEM64(endSector + 0x18) >= MEM32(MEM64(endSector + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<WorldNavpoint>.Add());
                goto L_1F1F79C;
            }
            MEM32(endSector + 0x18) = (MEM64(endSector + 0x18) + 1);
            MEM64((MEM64(endSector + 0x10) + (MEM64(endSector + 0x18) * 0x28)) + 0x40) = local_90;
            MEM64((MEM64(endSector + 0x10) + (MEM64(endSector + 0x18) * 0x28)) + 0x20) = local_70;
            MEM64((MEM64(endSector + 0x10) + (MEM64(endSector + 0x18) * 0x28)) + 0x28) = local_78;
            IL2CPP_WRITE_BARRIER(((MEM64(endSector + 0x10) + (MEM64(endSector + 0x18) * 0x28)) + 0x20), 0);
            goto L_1F1FE54;
            L_1F1F5C0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F1F5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F1F5D8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F1F5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F1F5F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F1F60C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F1F60C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F1FEF8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.AreSectorsConnectedByStableWormholes(MEM64(MEM64(x0 + 0xB8) + 0x10), startSector, startSectorPosition);
            if ((t3 & 1) == 0) goto L_1F1FE68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.PathFinder);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.PathFinder));
                goto L_1F1F648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PathFinder));
            x0 = typeof(Pixelfactor.IP.Engine.PathFinder);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.PathFinder));
            L_1F1F648:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F1FEF8;
            }
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) == 0) goto L_1F1FEF8;
            MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18);
                x8 = MEM64(MEM64(x20) + 0xB8);
                goto L_1F1F6A0;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18));
            x8 = MEM64(MEM64(x20) + 0xB8);
            L_1F1F6A0:
            if (MEM64(x8 + 0x10) == 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1F1FEF8;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(x8 + 0x10));
            MEM64((sp + 0x160) + 0x4) = f0;
            local_180 = f0;
            MEM64((sp + 0x160) + 0x14) = f0;
            local_170 = 0;
            local_160 = -1;
            local_168 = startSector;
            IL2CPP_WRITE_BARRIER(((sp + 0x160) | 8), startSector);
            local_174 = 0;
            local_178 = 0;
            IL2CPP_WRITE_BARRIER(((sp + 0x160) + 0x18), 0);
            local_180 = f13;
            local_188 = f11;
            local_184 = f12;
            local_1c0 = -1;
            local_1c8 = startSector;
            local_1e0 = f13;
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                goto L_1F1FEF8;
            }
            local_1f0 = -1;
            local_1f8 = startSector;
            local_210 = f13;
            MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                goto L_1F1FEF8;
            }
            if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                x10 = methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>.Add());
                x21 = (sp + 0x160);
                goto L_1F1F7C8;
            }
            MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x30) = local_200;
            MEM64((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x38) = local_208;
            MEM64((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x20) = -1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x28), 0);
            x21 = (sp + 0x160);
            goto L_1F1F7EC;
            L_1F1F79C:
            local_70 = -1;
            local_78 = startSector;
            local_90 = f13;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(endSector, (sp + 0x70));
            goto L_1F1FE54;
            L_1F1F7C8:
            local_70 = -1;
            local_78 = startSector;
            local_90 = f13;
            System.Collections.Generic.List<PathFinder.SectorPathNode>.AddWithResize(x0, (sp + 0x70));
            L_1F1F7EC:
            local_10 = startSector;
            local_18 = this;
            local_1f0 = -1;
            local_1f8 = startSector;
            local_210 = f13;
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8));
                goto L_1F1FEF8;
            }
            local_70 = -1;
            local_78 = startSector;
            local_90 = f13;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue(MEM64(MEM64(MEM64(x20) + 0xB8)), (sp + 0x70), methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue()));
            local_28 = ((sp + 0xe0) + 0x18);
            local_30 = ((sp + 0xe0) | 8);
            local_20 = ((sp + 0xb0) + 0x18);
            local_38 = startSectorPosition;
            f15 = ?;
            x21 = ((sp + 0xe0) | 4);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_1F1F870:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x8 = MEM64(x20);
                goto L_1F1F888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x8 = MEM64(x20);
            L_1F1F888:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) goto L_1F1FEF8;
            if (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x28) < 1) goto L_1F1FE5C;
            if (MEM32(x8 + 0xE0) != 0) {
                x9 = MEM64(MEM64(x8 + 0xB8));
                goto L_1F1F8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1F1FEF8;
            x9 = MEM64(MEM64(MEM64(x20) + 0xB8));
            L_1F1F8C0:
            t4 = Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Dequeue(x9);
            if (x27 == 0) {
                x0 = t4;
                goto L_1F1FEF8;
            }
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
                goto L_1F1FEF8;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10), MEM32(x27 + 0x70));
            if (MEM64(x27 + 0xB8) == 0) {
                x0 = MEM64(x27 + 0xB8);
                goto L_1F1FEF8;
            }
            t5 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x27 + 0xB8));
            local_110 = -1;
            local_118 = startSector;
            f11 = (f11 + f15);
            x0 = t5;
            x25 = (startSector + 1);
            L_1F1F938:
            t6 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x110));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F1FB60;
            }
            if (x27 == 0) {
                x0 = t6;
                goto L_1F1FD20;
            }
            if (MEM8(x27 + 0x30) == 0) goto L_1F1F960;
            if ((endSectorPosition & 1) == 0) {
                x0 = t6;
                goto L_1F1F938;
            }
            L_1F1F960:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F1F974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F1F974:
            if (x28 == 0) goto L_1F1FD28;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F1FD30;
            }
            t7 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(x28 + 0x70));
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1F1F938;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F1F9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F1F9B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F1FD38;
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(x27);
            MEM64(x21 + 0x1C) = f0;
            MEM64(x21) = f0;
            MEM64(x21 + 0x8) = f0;
            local_f0 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
            local_e0 = this;
            local_e8 = x28;
            IL2CPP_WRITE_BARRIER(((sp + 0xe0) | 8), x28);
            local_f4 = x25;
            local_f8 = x27;
            IL2CPP_WRITE_BARRIER(((sp + 0xe0) + 0x18), x27);
            local_100 = f0;
            local_108 = f2;
            local_104 = f1;
            local_70 = this;
            local_78 = x28;
            local_90 = f0;
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                goto L_1F1FD40;
            }
            local_1c0 = this;
            local_1c8 = x28;
            local_1e0 = f0;
            MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                goto L_1F1FD48;
            }
            if (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                x10 = methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>.Add());
                x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
                goto L_1F1FAB0;
            }
            MEM32(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x30) = local_1d0;
            MEM64((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x38) = local_1d8;
            MEM64((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) + 0x18) * 0x30)) + 0x28), 0);
            x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
            goto L_1F1FAD4;
            L_1F1FAB0:
            local_1f0 = this;
            local_1f8 = x28;
            local_210 = f0;
            System.Collections.Generic.List<PathFinder.SectorPathNode>.AddWithResize(x0, (sp + 0x1f0));
            L_1F1FAD4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1F1FAF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1F1FAF0:
            t8 = UnityEngine.Object.op_Equality(x27, x26);
            if ((t8 & 1) != 0) goto L_1F1FB78;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F1FB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F1FB18:
            local_70 = this;
            local_78 = x28;
            local_90 = f0;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F1FD50;
            }
            local_190 = this;
            local_198 = x28;
            local_1b0 = f0;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue(MEM64(MEM64(x0 + 0xB8)), (sp + 0x190), methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.Enqueue()));
            goto L_1F1F938;
            L_1F1FB60:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x110));
            goto L_1F1F870;
            L_1F1FB78:
            t9 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x26, 0);
            local_70 = this;
            local_78 = x28;
            local_90 = f0;
            if (endSector == 0) {
                x0 = t9;
                goto L_1F1FD80;
            }
            local_220 = this;
            local_228 = x28;
            local_240 = f0;
            System.Collections.Generic.List<WorldNavpoint>.Insert(endSector, 0, (sp + 0x220));
            x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.Insert()));
            L_1F1FBD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F1FBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F1FBE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F1FD58;
            }
            System.Collections.Generic.List<PathFinder.SectorPathNode>.get_Item(MEM64(MEM64(x0 + 0xB8) + 0x8), this);
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                goto L_1F1FD60;
            }
            System.Collections.Generic.List<PathFinder.SectorPathNode>.get_Item(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8), MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18));
            Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x28, 0);
            local_40 = this;
            local_48 = x28;
            local_60 = f0;
            local_250 = this;
            local_258 = x28;
            local_270 = f0;
            System.Collections.Generic.List<WorldNavpoint>.Insert(endSector, 0, (sp + 0x250));
            if (this == 0) goto L_1F1FD68;
            if (MEM64(this + 0x68) == 0) {
                x0 = MEM64(this + 0x68);
                goto L_1F1FD70;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x68)) + 0x1B8))(MEM64(this + 0x68), MEM64(MEM64(MEM64(this + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x27, 0);
            local_d0 = f0;
            local_b0 = this;
            local_b8 = x28;
            local_d0 = 2;
            local_c8 = MEM64(this + 0x68);
            IL2CPP_WRITE_BARRIER(((sp + 0xb0) + 0x18), MEM64(this + 0x68));
            local_280 = this;
            local_288 = x28;
            local_2a0 = 2;
            System.Collections.Generic.List<WorldNavpoint>.Insert(endSector, 0, (sp + 0x280));
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8);
                goto L_1F1FD78;
            }
            t11 = System.Collections.Generic.List<PathFinder.SectorPathNode>.get_Item(MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8), this);
            local_e0 = this;
            local_e8 = x28;
            local_100 = f0;
            if (((this >> 31) & 1) == 0) goto L_1F1FBD4;
            x0 = t11;
            goto L_1F1FE40;
            L_1F1FD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEF8;
            L_1F1FD28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEF8;
            L_1F1FD30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEF8;
            L_1F1FD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1FEFC;
            L_1F1FE40:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x110));
            L_1F1FE54:
            x0 = 1;
            goto L_1F1FE6C;
            L_1F1FE5C:
            if (MEM8(x20 + 0x18) == 0) goto L_1F1FE9C;
            L_1F1FE68:
            x0 = 0;
            L_1F1FE6C:
            return x0;
            L_1F1FE9C:
            t12 = System.String.Format("Could not calculate a path from scenes \"{0}\" to \"{1}\". Scene connections are stale and need recompiling or the world graph is disconnected" /* string literal */, startSector, x26);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t12;
                goto L_1F1FED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t12;
            L_1F1FED8:
            UnityEngine.Debug.LogWarning(x19, x20);
            MEM8(x20 + 0x18) = 1;
            x0 = 0;
            goto L_1F1FE6C;
            L_1F1FEF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1FEFC:
            x19 = x0;
            x27 = 0;
            goto L_1F1FF0C;
            L_1F1FF0C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x110));
            if (x27 != 0) goto L_1F1FF2C;
            _Unwind_Resume(x19);
            L_1F1FF2C:
            il2cpp_helper_0xAF5570(x27);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F1FFDC Offset: 0x1F1FFDC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1F1FFE4 Offset: 0x1F1FFE4
        private static void .cctor()
        {
            if ((*(0x3B0AB94) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>));
                goto L_1F2005C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PathFinder.SectorPathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PathFinder.SectorPathNode>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PathFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>));
            *(0x3B0AB94) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>));
            L_1F2005C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F20124;
            Pixelfactor.IP.PriorityQueue<PathFinder.SectorPathNode, float>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<PathFinder.SectorPathNode>));
            if (x0 == 0) goto L_1F20124;
            System.Collections.Generic.List<PathFinder.SectorPathNode>.ctor(x0, 0x64);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_1F20124;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.PathFinder) + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F20124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
