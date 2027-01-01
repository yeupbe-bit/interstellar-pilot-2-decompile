// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.NpcPathfinding
// TypeDefIndex: 1746
// ============================================================================
namespace Pixelfactor.IP.Engine.NpcPathfinding
{
    public class NpcPathfinder
    {
        // ---- Fields ----
        private static NpcPathfinder.WorldPoint[] sectorCellMoves; // 0x0
        private static HashSet<int> visitedSectorCellIds; // 0x8
        private static PriorityQueue<NpcPathfinder.SectorPathNode, float> sectorNodeQueue; // 0x10
        private static List<NpcPathfinder.SectorPathNode> sectorPathNodes; // 0x18
        private const float blockedTargetCostThreshold = 0.5;
        private static Queue<NpcPathfinder.WorldPoint> queue; // 0x20

        // ---- Methods ----

        // RVA: 0x206BE50 Offset: 0x206BE50
        public void GetPathSectorPositionsNonAlloc(Vector3 startSectorPosition, Vector3 endSectorPosition, Vector3 currentForward, Unit unit, Fleet fleet, List<Vector3> sectorPositions)
        {
            local_38 = local_e8;
            local_30 = local_e0;
            if ((*(0x3B0B6C4) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = startSectorPosition;
                x19 = currentForward;
                x2 = endSectorPosition;
                x20 = endSectorPosition;
                x21 = startSectorPosition;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = currentForward;
                x4 = unit;
                x5 = fleet;
                x6 = sectorPositions;
                goto L_206BF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B0B6C4) = 1;
            f10 = f3;
            f11 = f2;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206BF08:
            local_48 = 0;
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_206BF24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_206BF24:
            if (*(0x3B067FB) != 0) goto L_206BF44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206BF44:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_206BF58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_206BF58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206C4AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) == 0) goto L_206C4AC;
            local_48 = (((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            local_4c = (((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            local_28 = (((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            local_2c = (((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            if ((((((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38)))))) >> 31) & 1) != 0) {
                x10 = ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38)))));
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108);
                x23 = (((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                x24 = (((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                x25 = (((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                x26 = (((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                goto L_206C008;
            }
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x3C) <= (((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))))) {
                x10 = ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38)))));
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108);
                x23 = (((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                x24 = (((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                x25 = (((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                x26 = (((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
                goto L_206C008;
            }
            x10 = ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38)))));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108);
            x23 = (((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            x24 = (((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f8 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            x25 = (((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f13 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x48)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            x26 = (((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f11 - MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x50)) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x38))))));
            goto L_206C00C;
            L_206C008:
            L_206C00C:
            if (((x25 >> 31) & 1) != 0) {
                x28 = &slot(methodof(System.Collections.Generic.List<Vector3>.Add()));
                goto L_206C030;
            }
            if (MEM32(x22 + 0x3C) <= x25) {
                x28 = &slot(methodof(System.Collections.Generic.List<Vector3>.Add()));
                goto L_206C030;
            }
            if (((x26 >> 31) & 1) != 0) {
                x28 = &slot(methodof(System.Collections.Generic.List<Vector3>.Add()));
                goto L_206C030;
            }
            if (MEM32(x22 + 0x3C) > x26) goto L_206C170;
            x28 = &slot(methodof(System.Collections.Generic.List<Vector3>.Add()));
            L_206C030:
            t1 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetGridIntersectionSectorPosition(x22, x1, x2);
            local_18 = t1;
            local_20 = x1;
            if ((t1 & 0xff) == 0) {
                x0 = t1;
                goto L_206C110;
            }
            t2 = System.Nullable<Vector3>.get_Value((sp + 0x18));
            local_48 = (((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))))));
            local_4c = (((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))))));
            t3 = System.Nullable<Vector3>.get_Value((sp + 0x18));
            if (currentForward == 0) {
                x0 = t3;
                goto L_206C4AC;
            }
            MEM32(currentForward + 0x1C) = (MEM32(currentForward + 0x1C) + 1);
            if (MEM64(currentForward + 0x10) == 0) {
                x0 = t3;
                goto L_206C4AC;
            }
            if (MEM64(currentForward + 0x18) >= MEM32(MEM64(currentForward + 0x10) + 0x18)) {
                x25 = (((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))))));
                x26 = (((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))))));
                x9 = MEM64(x28);
                goto L_206C150;
            }
            MEM32(currentForward + 0x18) = (MEM64(currentForward + 0x18) + 1);
            MEM64((MEM64(currentForward + 0x10) + (MEM64(currentForward + 0x18) * 12)) + 0x20) = f0;
            MEM64((MEM64(currentForward + 0x10) + (MEM64(currentForward + 0x18) * 12)) + 0x28) = f1;
            MEM32((MEM64(currentForward + 0x10) + (MEM64(currentForward + 0x18) * 12)) + 0x28) = f2;
            if ((((((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38)))))) >> 31) & 1) == 0) {
                x10 = MEM64(currentForward + 0x18);
                x25 = (((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f0 - MEM32(x22 + 0x48)) / (float)(MEM32(x22 + 0x38))))));
                x26 = (((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))))));
                goto L_206C170;
            }
            x10 = MEM64(currentForward + 0x18);
            x26 = (((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))) == 0x7f800000 ? -0x80000000 : ((int)(((f2 - MEM32(x22 + 0x50)) / (float)(MEM32(x22 + 0x38))))));
            goto L_206C168;
            L_206C110:
            if (currentForward == 0) goto L_206C4AC;
            MEM32(currentForward + 0x1C) = (MEM32(currentForward + 0x1C) + 1);
            if (MEM64(currentForward + 0x10) == 0) goto L_206C4AC;
            if (MEM64(currentForward + 0x18) >= MEM32(MEM64(currentForward + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_206C454;
            }
            MEM32(currentForward + 0x18) = (MEM64(currentForward + 0x18) + 1);
            x8 = (MEM64(currentForward + 0x10) + (MEM64(currentForward + 0x18) * 12));
            goto L_206C448;
            L_206C150:
            System.Collections.Generic.List<Vector3>.AddWithResize(currentForward, MEM64(MEM64(MEM64(x9 + 0x20) + 0xC0) + 0x70));
            if (((x25 >> 31) & 1) == 0) goto L_206C170;
            L_206C168:
            local_4c = 0;
            x25 = 0;
            L_206C170:
            if (x25 < MEM32(x22 + 0x3C)) {
                x8 = MEM32(x22 + 0x3C);
                goto L_206C184;
            }
            local_4c = (MEM32(x22 + 0x3C) - 1);
            x25 = (MEM32(x22 + 0x3C) - 1);
            x8 = MEM32(x22 + 0x3C);
            L_206C184:
            if (((x26 >> 31) & 1) != 0) {
                x9 = (x26 < 0 ? 0 : x26);
                goto L_206C198;
            }
            if ((x26 < 0 ? 0 : x26) < x8) goto L_206C1A8;
            x9 = (x26 < 0 ? 0 : x26);
            L_206C198:
            local_48 = (x9 < x8 ? x9 : (x8 - 1));
            x10 = (x8 - 1);
            x26 = (x9 < x8 ? x9 : (x8 - 1));
            L_206C1A8:
            local_28 = x24;
            local_2c = x23;
            if (((x23 >> 31) & 1) != 0) {
                x9 = (x23 < 0 ? 0 : x23);
                goto L_206C1C0;
            }
            if ((x23 < 0 ? 0 : x23) < x8) goto L_206C1D0;
            x9 = (x23 < 0 ? 0 : x23);
            L_206C1C0:
            local_2c = (x9 < x8 ? x9 : (x8 - 1));
            x10 = (x8 - 1);
            x23 = (x9 < x8 ? x9 : (x8 - 1));
            L_206C1D0:
            if (((x24 >> 31) & 1) != 0) {
                x9 = (x24 < 0 ? 0 : x24);
                goto L_206C1E4;
            }
            if ((x24 < 0 ? 0 : x24) < x8) goto L_206C1F4;
            x9 = (x24 < 0 ? 0 : x24);
            L_206C1E4:
            local_28 = (x9 < x8 ? x9 : (x8 - 1));
            x24 = (x9 < x8 ? x9 : (x8 - 1));
            L_206C1F4:
            if (*(0x3B0670F) != 0) goto L_206C214;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            L_206C214:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f12 = (f9 - f12);
                f13 = (f8 - f11);
                f14 = (f10 - f13);
                goto L_206C238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f12 = (f9 - f12);
            f13 = (f8 - f11);
            f14 = (f10 - f13);
            L_206C238:
            if (sqrt(((f13 * f13) + ((f14 * f14) + (f12 * f12)))) <= *(0x2ADDC54)) goto L_206C270;
            f11 = (f14 / sqrt(((f13 * f13) + ((f14 * f14) + (f12 * f12)))));
            f12 = (f12 / sqrt(((f13 * f13) + ((f14 * f14) + (f12 * f12)))));
            f13 = (f13 / sqrt(((f13 * f13) + ((f14 * f14) + (f12 * f12)))));
            goto L_206C2A8;
            L_206C270:
            if (*(0x3B0666F) != 0) goto L_206C290;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_206C290:
            f11 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f12 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f13 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_206C2A8:
            t4 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCost(x22, startSectorPosition, endSectorPosition, x25, x26, x5);
            if (t4 <= ?) {
                f14 = ?;
                x28 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                goto L_206C310;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xE0) != 0) {
                f14 = ?;
                x28 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                goto L_206C2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            f14 = ?;
            x28 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            L_206C2F0:
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.FindNearestPassableGridCell(x25, x26, startSectorPosition, endSectorPosition, x22, (sp + 0x4c), (sp + 0x48));
            L_206C310:
            t5 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCost(x22, startSectorPosition, endSectorPosition, x23, x24, x5);
            if (t5 <= f14) goto L_206C36C;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_206C34C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_206C34C:
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.FindNearestPassableGridCell(x23, x24, startSectorPosition, endSectorPosition, x22, (sp + 0x2c), (sp + 0x28));
            L_206C36C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_206C37C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_206C37C:
            if (*(0x3B067FB) != 0) goto L_206C39C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206C39C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_206C3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_206C3B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206C4AC;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = 0x3b06000;
                x8 = MEM32(MEM64(x28) + 0xE0);
                goto L_206C3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = 0x3b06000;
            L_206C3D4:
            local_0 = (sp + 0x30);
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.SectorPathFind(startSectorPosition, endSectorPosition, currentForward, x3, x25, x24, x22, x23);
            if (x29 != 0) goto L_206C47C;
            if (currentForward == 0) goto L_206C4AC;
            MEM32(currentForward + 0x1C) = (MEM32(currentForward + 0x1C) + 1);
            if (MEM64(currentForward + 0x10) == 0) goto L_206C4AC;
            if (MEM64(currentForward + 0x18) >= MEM32(MEM64(currentForward + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<Vector3>.Add());
                goto L_206C45C;
            }
            MEM32(currentForward + 0x18) = (MEM64(currentForward + 0x18) + 1);
            x8 = (MEM64(currentForward + 0x10) + (MEM64(currentForward + 0x18) * 12));
            L_206C448:
            MEM64(x8 + 0x20) = f10;
            MEM64(x8 + 0x28) = f9;
            MEM32(x8 + 0x28) = f8;
            goto L_206C47C;
            L_206C454:
            x8 = MEM64(x9 + 0x20);
            goto L_206C460;
            L_206C45C:
            x8 = MEM64(x10 + 0x20);
            L_206C460:
            System.Collections.Generic.List<Vector3>.AddWithResize(currentForward, MEM64(MEM64(x8 + 0xC0) + 0x70));
            L_206C47C:
            return;
            L_206C4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206CB6C Offset: 0x206CB6C
        private static void FindNearestPassableGridCell(int sx, int sz, Unit unit, Fleet fleet, NpcPathfindingController npcPathfindingController, out int resultX, out int resultZ)
        {
            local_38 = fleet;
            local_20 = sz;
            local_28 = unit;
            local_1c = sx;
            if ((*(0x3B0B6C5) & 1) != 0) {
                x1 = sz;
                x2 = unit;
                x20 = resultZ;
                x21 = resultX;
                x23 = npcPathfindingController;
                x3 = fleet;
                x4 = npcPathfindingController;
                x5 = resultX;
                x6 = resultZ;
                goto L_206CC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.get_Count()));
            *(0x3B0B6C5) = 1;
            L_206CC14:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                goto L_206CC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            L_206CC28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_206CEA0;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (MEM64(MEM64(local_b0 + 0xB8) + 0x20) == 0) {
                x0 = MEM64(MEM64(local_b0 + 0xB8) + 0x20);
                goto L_206CEA0;
            }
            local_8 = resultX;
            local_10 = resultZ;
            System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Clear(MEM64(MEM64(local_b0 + 0xB8) + 0x20));
            if (MEM64(MEM64(local_b0 + 0xB8) + 0x20) == 0) {
                x0 = MEM64(MEM64(local_b0 + 0xB8) + 0x20);
                goto L_206CEA0;
            }
            System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Enqueue(MEM64(MEM64(local_b0 + 0xB8) + 0x20), sx);
            f8 = ?;
            x0 = local_b0;
            x19 = &slot(methodof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Enqueue()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_206CCA8:
            if (MEM32(x0 + 0xE0) != 0) goto L_206CCB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = local_b0;
            L_206CCB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) == 0) goto L_206CEA0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x20) + 0x20) < 1) goto L_206CE5C;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_206CCEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(local_b0 + 0xB8) + 0x20) == 0) goto L_206CEA0;
            x8 = MEM64(MEM64(local_b0 + 0xB8) + 0x20);
            L_206CCEC:
            t1 = System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Dequeue(x8);
            if (npcPathfindingController == 0) {
                x0 = t1;
                goto L_206CEA0;
            }
            if (*(0x3B0666E) != 0) {
                x27 = t1;
                x28 = (t1 >> 32);
                goto L_206CD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            x27 = t1;
            x28 = (t1 >> 32);
            L_206CD30:
            t2 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCost(npcPathfindingController, unit, fleet, x27, x28, x5);
            if (t2 < 0) goto L_206CE68;
            x20 = 0;
            x22 = 0;
            L_206CD70:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                goto L_206CD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            L_206CD84:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_206CEA0;
            if (x22 >= MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_206CCA8;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(x0 + 0xB8);
                x9 = MEM64(MEM64(x0 + 0xB8));
                goto L_206CDB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(local_b0 + 0xB8)) == 0) {
                x0 = local_b0;
                goto L_206CEA0;
            }
            x0 = local_b0;
            x8 = MEM64(local_b0 + 0xB8);
            x9 = MEM64(MEM64(local_b0 + 0xB8));
            L_206CDB8:
            if (x22 >= MEM32(x9 + 0x18)) goto L_206CEA4;
            if (x22 < 0) {
                x26 = (MEM32((x9 + x20) + 0x20) + x27);
                goto L_206CE50;
            }
            if (MEM32(npcPathfindingController + 0x3C) <= (MEM32((x9 + x20) + 0x20) + x27)) {
                x26 = (MEM32((x9 + x20) + 0x20) + x27);
                goto L_206CE50;
            }
            if ((((MEM32((x9 + x20) + 0x24) + x28) >> 31) & 1) != 0) {
                x24 = (MEM32((x9 + x20) + 0x24) + x28);
                x26 = (MEM32((x9 + x20) + 0x20) + x27);
                goto L_206CE50;
            }
            if (MEM32(npcPathfindingController + 0x3C) <= (MEM32((x9 + x20) + 0x24) + x28)) {
                x24 = (MEM32((x9 + x20) + 0x24) + x28);
                x26 = (MEM32((x9 + x20) + 0x20) + x27);
                goto L_206CE50;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = (MEM32((x9 + x20) + 0x24) + x28);
                x25 = MEM32(npcPathfindingController + 0x3C);
                x26 = (MEM32((x9 + x20) + 0x20) + x27);
                goto L_206CE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x24 = (MEM32((x9 + x20) + 0x24) + x28);
            x25 = MEM32(npcPathfindingController + 0x3C);
            x26 = (MEM32((x9 + x20) + 0x20) + x27);
            x8 = MEM64(local_b0 + 0xB8);
            L_206CE08:
            if (MEM64(x8 + 0x8) == 0) {
                x0 = MEM64(x8 + 0x8);
                goto L_206CEA0;
            }
            t3 = System.Collections.Generic.HashSet<int>.Add(MEM64(x8 + 0x8), (x26 + (x25 * x24)));
            if ((t3 & 1) == 0) goto L_206CE50;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                goto L_206CE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            L_206CE34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_206CEA0;
            }
            System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.Enqueue(MEM64(MEM64(x0 + 0xB8) + 0x20), x26);
            L_206CE50:
            x20 = (x20 + 8);
            x22 = (x22 + 1);
            goto L_206CD70;
            L_206CE5C:
            x9 = sx;
            goto L_206CE6C;
            L_206CE68:
            x9 = x27;
            L_206CE6C:
            MEM32(resultX) = x9;
            MEM32(resultZ) = x28;
            return;
            L_206CEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206CEA4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x206CEA8 Offset: 0x206CEA8
        private static void SectorPathFind(Unit unit, Fleet fleet, List<Vector3> navpoints, Sector sector, int startCellX, int startCellZ, int endCellX, int endCellZ, ref Vector3 currentForward)
        {
            local_4c = endCellX;
            local_50 = endCellZ;
            local_10 = startCellX;
            local_14 = startCellZ;
            local_30 = fleet;
            local_38 = unit;
            if ((*(0x3B0B6C6) & 1) != 0) {
                x1 = fleet;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x2 = navpoints;
                x22 = navpoints;
                x3 = sector;
                x4 = startCellX;
                x5 = startCellZ;
                x6 = endCellX;
                x7 = endCellZ;
                goto L_206CFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<NpcPathfinder.SectorPathNode, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("Pathfinding failure. Total nodes visited: {0}. Start: {1},{2} End: {3},{4} Unit: {5}" /* string literal */);
            *(0x3B0B6C6) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206CFE4:
            local_98 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_206CFF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_206CFF8:
            if (*(0x3B067FB) != 0) goto L_206D018;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206D018:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_206D02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_206D02C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206DAF0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                x26 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108);
                goto L_206D058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            x0 = typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            x26 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108);
            L_206D058:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206DAF0;
            }
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) == 0) goto L_206DAF0;
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_206DAF0;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8));
            if (x26 == 0) goto L_206DAF0;
            if ((startCellX + (MEM32(x26 + 0x3C) * startCellZ)) == (endCellX + (MEM32(x26 + 0x3C) * endCellZ))) goto L_206DABC;
            local_98 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = 0x3b06000;
                x21 = ((sp + 0x98) | 4);
                goto L_206D0F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = 0x3b06000;
            x21 = ((sp + 0x98) | 4);
            L_206D0F0:
            local_28 = x20;
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.GetSimplifiedMovement(x20, (sp + 0x98), x21);
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.QueueSectorNode(startCellX, startCellZ, -1, 0, x26, x5);
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_206D12C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_206D12C:
            if (*(0x3B07B16) != 0) goto L_206D14C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_206D14C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_206D160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_206D160:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206DAF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_206DAF0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_206DAF0;
            local_20 = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2A);
            local_8 = navpoints;
            local_1c = (float)(endCellX);
            local_18 = (float)(endCellZ);
            f13 = *(0x2ADDC54);
            x20 = 0;
            x21 = &slot(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Dequeue()));
            x24 = 0x1;
            L_206D1BC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_206D1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_206D1D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206DAF0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) <= 0) goto L_206D864;
            if (x20 == x24) goto L_206DAF4;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM32(x0 + 0xE0);
                x9 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206D20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) goto L_206DAF0;
            x8 = MEM64(MEM64(x23) + 0xB8);
            x9 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10);
            L_206D20C:
            t1 = Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Dequeue(x9);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = t1;
                goto L_206DAF0;
            }
            if (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x18) < 1) {
                x20 = (x20 + 1);
                goto L_206D1BC;
            }
            local_24 = (x20 + 1);
            local_44 = local_7c;
            local_48 = local_78;
            local_60 = local_90;
            local_64 = local_8c;
            local_58 = (MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x20);
            f10 = (((float)(endCellX) - (float)(local_80)) / sqrt(((((float)(endCellX) - (float)(local_80)) * ((float)(endCellX) - (float)(local_80))) + (((float)(endCellZ) - (float)(x21)) * ((float)(endCellZ) - (float)(x21))))));
            f11 = (((float)(endCellZ) - (float)(x21)) / sqrt(((((float)(endCellX) - (float)(local_80)) * ((float)(endCellX) - (float)(local_80))) + (((float)(endCellZ) - (float)(x21)) * ((float)(endCellZ) - (float)(x21))))));
            f15 = sqrt(((((float)(endCellX) - (float)(local_80)) * ((float)(endCellX) - (float)(local_80))) + (((float)(endCellZ) - (float)(x21)) * ((float)(endCellZ) - (float)(x21)))));
            x0 = t1;
            x19 = MEM64(MEM64(MEM64(x23) + 0xB8));
            x20 = local_80;
            x27 = (MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x20);
            x8 = (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x18) & 0xffffffff);
            L_206D2A4:
            if (x29 >= x8) goto L_206DAEC;
            t2 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.IsCellPassable(x26, (x20 + MEM64(x27[x29])), (x21 + (MEM64(x27[x29]) >> 32)));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x22 = (x20 + MEM64(x27[x29]));
                x25 = (x21 + (MEM64(x27[x29]) >> 32));
                goto L_206D68C;
            }
            if ((((x20 + MEM64(x27[x29])) >> 31) & 1) != 0) {
                x0 = t2;
                x22 = (x20 + MEM64(x27[x29]));
                x25 = (x21 + (MEM64(x27[x29]) >> 32));
                goto L_206D68C;
            }
            if (MEM32(x26 + 0x3C) <= (x20 + MEM64(x27[x29]))) {
                x0 = t2;
                x22 = (x20 + MEM64(x27[x29]));
                x25 = (x21 + (MEM64(x27[x29]) >> 32));
                goto L_206D68C;
            }
            if ((((x21 + (MEM64(x27[x29]) >> 32)) >> 31) & 1) != 0) {
                x0 = t2;
                x22 = (x20 + MEM64(x27[x29]));
                x25 = (x21 + (MEM64(x27[x29]) >> 32));
                goto L_206D68C;
            }
            if (MEM32(x26 + 0x3C) <= (x21 + (MEM64(x27[x29]) >> 32))) {
                x0 = t2;
                x22 = (x20 + MEM64(x27[x29]));
                x25 = (x21 + (MEM64(x27[x29]) >> 32));
                goto L_206D68C;
            }
            if (MEM32(x26 + 0x3C) != (x21 + (MEM64(x27[x29]) >> 32))) {
                x22 = (x20 + MEM64(x27[x29]));
                x23 = (MEM64(x27[x29]) >> 32);
                x24 = MEM64(x27[x29]);
                x25 = (x21 + (MEM64(x27[x29]) >> 32));
                x28 = MEM32(x26 + 0x3C);
                x9 = ((x20 + MEM64(x27[x29])) - endCellX);
                goto L_206D304;
            }
            if ((x21 + (MEM64(x27[x29]) >> 32)) == endCellZ) {
                x0 = t2;
                x23 = (MEM64(x27[x29]) >> 32);
                x24 = MEM64(x27[x29]);
                goto L_206D6BC;
            }
            x22 = (x20 + MEM64(x27[x29]));
            x23 = (MEM64(x27[x29]) >> 32);
            x24 = MEM64(x27[x29]);
            x25 = (x21 + (MEM64(x27[x29]) >> 32));
            x28 = MEM32(x26 + 0x3C);
            x9 = ((x20 + MEM64(x27[x29])) - endCellX);
            L_206D304:
            local_54 = x9;
            if (MEM32(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder);
                x27 = x26;
                goto L_206D328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            x0 = typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder);
            x27 = x26;
            L_206D328:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_206DAF0;
            }
            t3 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x8), (x22 + (x28 * x25)));
            if ((t3 & 1) != 0) {
                x0 = t3;
                x26 = x27;
                goto L_206D68C;
            }
            if (*(0x3B067AA) != 0) {
                x26 = x27;
                goto L_206D378;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AA) = 1;
            x26 = x27;
            L_206D378:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f12 = (float)(x24);
                f8 = (float)(x23);
                goto L_206D398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f12 = (float)(x24);
            f8 = (float)(x23);
            L_206D398:
            if (sqrt(((f12 * f12) + (f8 * f8))) <= f13) {
                x28 = 0x3b09000;
                goto L_206D3C4;
            }
            f12 = (f12 / sqrt(((f12 * f12) + (f8 * f8))));
            f14 = (f8 / sqrt(((f12 * f12) + (f8 * f8))));
            x28 = 0x3b09000;
            goto L_206D3FC;
            L_206D3C4:
            if (*(0x3B0670E) != 0) goto L_206D3E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            L_206D3E8:
            f12 = MEM32(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            f14 = MEM32(MEM64(typeof(UnityEngine.Vector2) + 0xB8) + 0x4);
            L_206D3FC:
            if (*(0x3B067AA) != 0) goto L_206D420;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AA) = 1;
            L_206D420:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_206D438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_206D438:
            if (f15 > f13) {
                f0 = f11;
                f1 = f10;
                goto L_206D480;
            }
            if (*(0x3B0670E) != 0) goto L_206D46C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            L_206D46C:
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector2) + 0xB8) + 0x4);
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            L_206D480:
            if (MEM8(x28 + 0xD98) != 0) {
                f12 = (x27 == 1 ? (MEM32(x26 + 0x1C) * ?) : MEM32(x26 + 0x1C));
                f14 = MEM32(x26 + 0x18);
                f8 = MEM32(x26 + 0x20);
                f9 = (((f14 * f0) + (f12 * f1)) + ?);
                goto L_206D4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x28 + 0xD98) = 1;
            f12 = (x27 == 1 ? (MEM32(x26 + 0x1C) * ?) : MEM32(x26 + 0x1C));
            f14 = MEM32(x26 + 0x18);
            f8 = MEM32(x26 + 0x20);
            f9 = (((f14 * f0) + (f12 * f1)) + ?);
            L_206D4C8:
            if (MEM32(typeof(System.Math) + 0xE0) == 0) {
                f9 = (? - f9);
                x0 = typeof(System.Math);
                x28 = (x24 - local_8c);
                goto L_206D4F4;
            }
            f9 = (? - f9);
            x28 = (x24 - local_8c);
            x8 = 1;
            goto L_206D500;
            L_206D4F4:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x8 = *(0x3B09D98);
            L_206D500:
            if (x8 != 0) {
                f9 = (f9 * ?);
                x28 = (x28 < 0 ? -x28 : x28);
                goto L_206D52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            f9 = (f9 * ?);
            x28 = (x28 < 0 ? -x28 : x28);
            L_206D52C:
            if (MEM32(typeof(System.Math) + 0xE0) == 0) {
                f8 = (float)(x28);
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                x23 = (x23 - local_90);
                goto L_206D55C;
            }
            f8 = (float)(x28);
            f9 = (f8 * f9);
            x23 = (x23 - local_90);
            x27 = 0x3b09000;
            x8 = 1;
            goto L_206D568;
            L_206D55C:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x27 = 0x3b09000;
            x8 = *(0x3B09D98);
            L_206D568:
            if (x8 != 0) {
                f14 = (float)((x23 < 0 ? -x23 : x23));
                f8 = (f12 * f8);
                f9 = (f14 + f9);
                goto L_206D594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x27 + 0xD98) = 1;
            f14 = (float)((x23 < 0 ? -x23 : x23));
            f8 = (f12 * f8);
            f9 = (f14 + f9);
            L_206D594:
            if (MEM32(typeof(System.Math) + 0xE0) == 0) {
                f12 = (f12 * f14);
                f8 = (f8 + f9);
                x0 = typeof(System.Math);
                goto L_206D5C8;
            }
            f12 = (f12 * f14);
            f8 = (f8 + f9);
            x23 = (x9 < 0 ? -x9 : x9);
            x28 = (x25 - endCellZ);
            goto L_206D5FC;
            L_206D5C8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x27 + 0xD98) != 0) {
                x23 = (x9 < 0 ? -x9 : x9);
                x28 = (x25 - endCellZ);
                goto L_206D5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x27 + 0xD98) = 1;
            x23 = (x9 < 0 ? -x9 : x9);
            x28 = (x25 - endCellZ);
            L_206D5FC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f12 + f8);
                goto L_206D61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f12 + f8);
            L_206D61C:
            t4 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCost(x26, unit, fleet, x22, x25, x5);
            if (MEM32(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xE0) != 0) {
                f8 = (f8 + (t4 * MEM32(x26 + 0x24)));
                x23 = ((x28 < 0 ? -x28 : x28) + x23);
                goto L_206D66C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            f8 = (f8 + (t4 * MEM32(x26 + 0x24)));
            x23 = ((x28 < 0 ? -x28 : x28) + x23);
            L_206D66C:
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.QueueSectorNode(x22, x25, local_7c, x24, x26, x5);
            L_206D68C:
            if (x29 < MEM32(x19 + 0x18)) {
                x8 = MEM32(x19 + 0x18);
                goto L_206D2A4;
            }
            x21 = &slot(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Dequeue()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            x24 = 0x1;
            goto L_206D1BC;
            L_206D6BC:
            if (x29 == 0) goto L_206DAF0;
            if (((x19 >> 31) & 1) != 0) {
                x13 = local_b18;
                goto L_206D7D8;
            }
            local_58 = local_b18;
            f8 = 0;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            L_206D6E0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_206D6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_206D6F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_206DAF0;
            }
            t5 = System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.get_Item(MEM64(MEM64(x0 + 0xB8) + 0x18), x19);
            local_60 = local_90;
            local_64 = local_8c;
            if (x22 != x23) goto L_206D764;
            if (x25 != x24) goto L_206D764;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2A) == 0) goto L_206D764;
            if (x25 != local_8c) goto L_206D764;
            if (x22 == local_90) {
                x0 = t5;
                goto L_206D7B8;
            }
            L_206D764:
            System.Collections.Generic.List<Vector3>.Insert(x29, local_b18, methodof(System.Collections.Generic.List<Vector3>.Insert()));
            L_206D7B8:
            if (((x19 >> 31) & 1) == 0) {
                x20 = x28;
                x21 = x27;
                x23 = x22;
                x24 = x25;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                goto L_206D6E0;
            }
            x13 = local_b18;
            L_206D7D8:
            local_b1c = (local_b1c + 1);
            if (local_b10 == 0) goto L_206DAF0;
            if (x13 >= MEM32(local_b10 + 0x18)) {
                f0 = ((MEM64(x26 + 0x48) + (float)((MEM32(x26 + 0x38) * endCellX))) + MEM64(x26 + 0x6C));
                x8 = methodof(System.Collections.Generic.List<Vector3>.Add());
                goto L_206DAA4;
            }
            local_b18 = (x13 + 1);
            MEM64((x13 + 1) + 0x20) = ((MEM64(x26 + 0x48) + (float)((MEM32(x26 + 0x38) * endCellX))) + MEM64(x26 + 0x6C));
            MEM32((x13 + 1) + 0x28) = ((MEM32(x26 + 0x50) + (float)((MEM32(x26 + 0x38) * endCellZ))) + MEM32(x26 + 0x74));
            goto L_206DABC;
            L_206D864:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = x0;
                x8 = MEM64(x23);
                goto L_206D894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = x0;
            x8 = MEM64(x23);
            L_206D894:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) == 0) goto L_206DAF0;
            local_78 = MEM32(MEM64(MEM64(x8 + 0xB8) + 0x8) + 0x20);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (x21 == 0) goto L_206DAF0;
            if (x0 == 0) {
                x19 = &slot(typeof(int));
                x22 = x0;
                goto L_206D8DC;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_206DB40;
            x19 = &slot(typeof(int));
            x22 = x0;
            L_206D8DC:
            if (MEM32(x21 + 0x18) == 0) goto L_206DAEC;
            MEM64(x21 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
            local_74 = startCellX;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x22 = x0;
                goto L_206D924;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_206DB40;
            x22 = x0;
            L_206D924:
            if (MEM32(x21 + 0x18) <= 1) goto L_206DAEC;
            MEM64(x21 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x22);
            local_70 = startCellZ;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x22 = x0;
                goto L_206D970;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_206DB40;
            x22 = x0;
            L_206D970:
            if (MEM32(x21 + 0x18) <= 2) goto L_206DAEC;
            MEM64(x21 + 0x30) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x22);
            local_6c = endCellX;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x20 = x0;
                goto L_206D9BC;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_206DB40;
            x20 = x0;
            L_206D9BC:
            if (MEM32(x21 + 0x18) <= 3) goto L_206DAEC;
            MEM64(x21 + 0x38) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x20);
            local_68 = endCellZ;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            if (x0 == 0) {
                x19 = x0;
                goto L_206DA08;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_206DB40;
            x19 = x0;
            L_206DA08:
            if (MEM32(x21 + 0x18) <= 4) goto L_206DAEC;
            MEM64(x21 + 0x40) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x19);
            if (x19 == 0) goto L_206DA40;
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_206DB40;
            L_206DA40:
            if (MEM32(x21 + 0x18) <= 5) goto L_206DAEC;
            MEM64(x21 + 0x48) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), x19);
            t6 = System.String.Format("Pathfinding failure. Total nodes visited: {0}. Start: {1},{2} End: {3},{4} Unit: {5}" /* string literal */, x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t6;
                goto L_206DA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t6;
            L_206DA94:
            UnityEngine.Debug.LogError(x19);
            goto L_206DABC;
            L_206DAA4:
            System.Collections.Generic.List<Vector3>.AddWithResize(x29, MEM64(MEM64(MEM64(x8 + 0x20) + 0xC0) + 0x70));
            L_206DABC:
            return;
            L_206DAEC:
            il2cpp_helper_0xB0EBC8(x0);
            L_206DAF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206DAF4:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Infinite loop detected in pathfinder" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.SectorPathFind()));
            il2cpp_helper_0xB0EA70(x0);
            L_206DB40:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x206DC78 Offset: 0x206DC78
        private static void QueueSectorNode(int cellX, int cellZ, int previousNodeIndex, float totalCost, NpcPathfinder.WorldPoint movement, NpcPathfindingController pathfindingController)
        {
            if ((*(0x3B0B6C7) & 1) != 0) {
                f8 = f0;
                x1 = cellZ;
                x19 = totalCost;
                x2 = previousNodeIndex;
                x20 = cellZ;
                x21 = cellX;
                x22 = previousNodeIndex;
                x23 = movement;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                x3 = totalCost;
                x4 = movement;
                x5 = pathfindingController;
                goto L_206DD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Enqueue()));
            *(0x3B0B6C7) = 1;
            f8 = f0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            L_206DD00:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_206DD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_206DD14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_206DE18;
            }
            if (movement == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_206DE18;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_206DE18;
            }
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18);
                x25 = MEM32(movement + 0x3C);
                x9 = methodof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.Add());
                goto L_206DD7C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + ((int)(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18)) * 0x1c)) + 0x20) = previousNodeIndex;
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + ((int)(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18)) * 0x1c)) + 0x24) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18);
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + ((int)(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18)) * 0x1c)) + 0x28) = cellX;
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + ((int)(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18)) * 0x1c)) + 0x2C) = cellZ;
            MEM32((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + ((int)(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18)) * 0x1c)) + 0x30) = f8;
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x10) + ((int)(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18)) * 0x1c)) + 0x34) = totalCost;
            x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x18) + 0x18);
            x25 = MEM32(movement + 0x3C);
            goto L_206DDA0;
            L_206DD7C:
            local_0 = previousNodeIndex;
            local_4 = x23;
            local_8 = cellX;
            local_c = cellZ;
            local_10 = f8;
            local_14 = totalCost;
            System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.AddWithResize(x0, sp);
            L_206DDA0:
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8);
                goto L_206DE18;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8), (cellX + (x25 * cellZ)));
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
                goto L_206DE18;
            }
            local_0 = previousNodeIndex;
            local_4 = x23;
            local_8 = cellX;
            local_c = cellZ;
            local_10 = f8;
            local_14 = totalCost;
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Enqueue(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10), sp, methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.Enqueue()));
            return;
            L_206DE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206DE84 Offset: 0x206DE84
        public static int GetSimpleCostOfMovement(ref Vector3 ourPosition, ref Vector3 targetPosition, ref Vector3 proposedPosition)
        {
            if ((*(0x3B0B6C8) & 1) != 0) {
                x1 = targetPosition;
                x19 = proposedPosition;
                x2 = proposedPosition;
                x20 = ourPosition;
                x21 = targetPosition;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                goto L_206DED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            *(0x3B0B6C8) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            L_206DED0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = MEM32(ourPosition);
                f11 = MEM32(proposedPosition);
                f12 = MEM32(targetPosition + 0x8);
                f13 = (MEM32(targetPosition) - MEM32(ourPosition));
                f8 = MEM32(ourPosition + 0x8);
                f9 = MEM32(proposedPosition + 0x8);
                goto L_206DEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = MEM32(ourPosition);
            f11 = MEM32(proposedPosition);
            f12 = MEM32(targetPosition + 0x8);
            f13 = (MEM32(targetPosition) - MEM32(ourPosition));
            f8 = MEM32(ourPosition + 0x8);
            f9 = MEM32(proposedPosition + 0x8);
            L_206DEFC:
            if (f13 <= *(0x2ADDC4C)) {
                f0 = *(0x2ADDC4C);
                f1 = (f12 - f8);
                x8 = 0x2b43000;
                goto L_206DF1C;
            }
            f0 = *(0x2ADDC4C);
            f1 = (f12 - f8);
            x8 = 0x2b43000;
            goto L_206DF34;
            L_206DF1C:
            if (f13 >= 0) goto L_206DF30;
            goto L_206DF34;
            L_206DF30:
            L_206DF34:
            if (f1 <= f0) {
                f2 = (f11 - f10);
                goto L_206DF48;
            }
            f2 = (f11 - f10);
            goto L_206DF60;
            L_206DF48:
            if (f1 >= 0) goto L_206DF5C;
            goto L_206DF60;
            L_206DF5C:
            L_206DF60:
            if (f2 <= f0) {
                f1 = (f9 - f8);
                goto L_206DF74;
            }
            f1 = (f9 - f8);
            goto L_206DF8C;
            L_206DF74:
            if (f2 >= 0) goto L_206DF88;
            goto L_206DF8C;
            L_206DF88:
            L_206DF8C:
            if (f1 <= f0) goto L_206DF9C;
            goto L_206DFB4;
            L_206DF9C:
            if (f1 >= 0) goto L_206DFB0;
            goto L_206DFB4;
            L_206DFB0:
            L_206DFB4:
            return Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.GetSimpleCostOfMovement(0, 0, 0, 0); // tail call
        }

        // RVA: 0x206E030 Offset: 0x206E030
        public static int GetSimpleCostOfMovement(int moveX, int moveZ, int desiredMoveX, int desiredMoveZ)
        {
            if (*(0x3B09D98) != 0) {
                x1 = moveZ;
                x19 = desiredMoveZ;
                x2 = desiredMoveX;
                x20 = moveZ;
                x21 = desiredMoveX;
                x22 = moveX;
                x24 = 0x3b09000;
                x3 = desiredMoveZ;
                goto L_206E070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x24 = 0x3b09000;
            L_206E070:
            if (MEM32(typeof(System.Math) + 0xE0) == 0) {
                x0 = typeof(System.Math);
                x21 = (moveX - desiredMoveX);
                x23 = &slot(typeof(System.Math));
                goto L_206E098;
            }
            x19 = (moveZ - desiredMoveZ);
            x21 = ((moveX - desiredMoveX) < 0 ? -(moveX - desiredMoveX) : (moveX - desiredMoveX));
            x23 = &slot(typeof(System.Math));
            goto L_206E0C4;
            L_206E098:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x24 + 0xD98) != 0) {
                x19 = (moveZ - x19);
                x21 = (x21 < 0 ? -x21 : x21);
                goto L_206E0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x24 + 0xD98) = 1;
            x19 = (moveZ - x19);
            x21 = (x21 < 0 ? -x21 : x21);
            L_206E0C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_206E0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_206E0D4:
            return ((x19 < 0 ? -x19 : x19) + x21);
        }

        // RVA: 0x206DBA4 Offset: 0x206DBA4
        public static void GetSimplifiedMovement(ref Vector3 movement, out int x, out int z)
        {
            if ((*(0x3B0B6C9) & 1) != 0) {
                x1 = x;
                x19 = z;
                x2 = z;
                x20 = x;
                x21 = movement;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                goto L_206DBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            *(0x3B0B6C9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            L_206DBE8:
            MEM32(x) = 0;
            MEM32(z) = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = MEM32(movement + 0x8);
                f9 = MEM32(movement);
                goto L_206DC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = MEM32(movement + 0x8);
            f9 = MEM32(movement);
            L_206DC08:
            MEM32(x) = 0;
            MEM32(z) = 0;
            if (f9 <= *(0x2ADDC4C)) {
                f0 = *(0x2ADDC4C);
                x8 = 0x2b43000;
                goto L_206DC2C;
            }
            f0 = *(0x2ADDC4C);
            x8 = 0x2b43000;
            x9 = 1;
            goto L_206DC3C;
            L_206DC2C:
            if (f9 >= 0) goto L_206DC40;
            x9 = -1;
            L_206DC3C:
            MEM32(x) = x9;
            L_206DC40:
            if (f8 <= f0) goto L_206DC50;
            x8 = 1;
            goto L_206DC60;
            L_206DC50:
            if (f8 >= 0) goto L_206DC64;
            x8 = -1;
            L_206DC60:
            MEM32(z) = x8;
            L_206DC64:
            return;
        }

        // RVA: 0x206E0F4 Offset: 0x206E0F4
        public static void GetSimplifiedMovement(int moveX, int moveZ, out int x, out int z)
        {
            MEM32(x) = 0;
            MEM32(z) = 0;
            if (moveX <= 0) {
                x0 = moveX;
                x1 = moveZ;
                x2 = x;
                x3 = z;
                goto L_206E10C;
            }
            x8 = 1;
            goto L_206E114;
            L_206E10C:
            if (moveX == 0) goto L_206E118;
            x8 = -1;
            L_206E114:
            MEM32(x) = x8;
            L_206E118:
            if (moveZ <= 0) goto L_206E128;
            x8 = 1;
            goto L_206E130;
            L_206E128:
            if (moveZ == 0) goto L_206E134;
            x8 = -1;
            L_206E130:
            MEM32(z) = x8;
            L_206E134:
            return;
        }

        // RVA: 0x206DFD0 Offset: 0x206DFD0
        public static void GetSimplifiedMovement(float moveX, float moveZ, out int x, out int z)
        {
            MEM32(moveX) = 0;
            MEM32(moveZ) = 0;
            if (f0 <= *(0x2ADDC4C)) {
                f2 = *(0x2ADDC4C);
                x0 = moveX;
                x1 = moveZ;
                x8 = 0x2b43000;
                goto L_206DFF4;
            }
            f2 = *(0x2ADDC4C);
            x8 = 0x2b43000;
            x9 = 1;
            goto L_206E004;
            L_206DFF4:
            if (f0 >= 0) goto L_206E008;
            x9 = -1;
            L_206E004:
            MEM32(moveX) = x9;
            L_206E008:
            if (f1 <= f2) goto L_206E018;
            x8 = 1;
            goto L_206E028;
            L_206E018:
            if (f1 >= 0) goto L_206E02C;
            x8 = -1;
            L_206E028:
            MEM32(moveZ) = x8;
            L_206E02C:
            return;
        }

        // RVA: 0x206E138 Offset: 0x206E138
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x206E140 Offset: 0x206E140
        private static void .cctor()
        {
            if ((*(0x3B0B6CA) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.WorldPoint[]));
                goto L_206E1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.WorldPoint[]));
            *(0x3B0B6CA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.WorldPoint[]));
            L_206E1DC:
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            if (x0 == 0) goto L_206E39C;
            if (MEM32(x0 + 0x18) == 0) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x20) = 0x1ffffffff;
            if (MEM32(x0 + 0x18) == 1) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x28) = 0x100000000;
            if (MEM32(x0 + 0x18) <= 2) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x30) = 0x100000001;
            if (MEM32(x0 + 0x18) == 3) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x38) = 1;
            if (MEM32(x0 + 0x18) <= 4) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x40) = -0xffffffff;
            if (MEM32(x0 + 0x18) == 5) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x48) = -0x100000000;
            if (MEM32(x0 + 0x18) <= 6) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x50) = -1;
            if (MEM32(x0 + 0x18) == 7) {
                x1 = x0;
                goto L_206E398;
            }
            MEM64(x0 + 0x58) = -1;
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_206E39C;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x3e8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>));
            if (x0 == 0) goto L_206E39C;
            Pixelfactor.IP.PriorityQueue<NpcPathfinder.SectorPathNode, float>.ctor(x0, 0x3e8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<NpcPathfinder.SectorPathNode>));
            if (x0 == 0) goto L_206E39C;
            System.Collections.Generic.List<NpcPathfinder.SectorPathNode>.ctor(x0, 0x3e8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>));
            if (x0 == 0) goto L_206E39C;
            System.Collections.Generic.Queue<NpcPathfinder.WorldPoint>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder) + 0xB8) + 0x20), x0); // tail call
            return;
            L_206E398:
            il2cpp_helper_0xB0EBC8(x0);
            L_206E39C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
