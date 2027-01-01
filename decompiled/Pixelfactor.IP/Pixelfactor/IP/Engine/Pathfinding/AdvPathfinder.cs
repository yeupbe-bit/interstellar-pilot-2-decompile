// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Pathfinding
// TypeDefIndex: 1727
// ============================================================================
namespace Pixelfactor.IP.Engine.Pathfinding
{
    public static class AdvPathfinder
    {
        // ---- Fields ----
        private static PriorityQueue<AdvPathfinder.SectorPathNode, float> sectorNodeQueue; // 0x0
        private static List<AdvPathfinder.SectorPathNode> sectorPathNodes; // 0x8
        private static HashSet<int> visitedSectorCellIds; // 0x10
        private static AdvPathfinder.WorldPoint[] sectorCellMoves; // 0x18

        // ---- Methods ----

        // RVA: 0x2064798 Offset: 0x2064798
        public static AdvPathfinder.PathfindResult Pathfind(Sector startSector, Vector3 startSectorPosition, Sector endSector, Vector3 endSectorPosition, Faction faction, bool ignoreHeat, List<WorldNavpoint> navpoints)
        {
            if ((*(0x3B0B685) & 1) != 0) {
                f10 = f0;
                f11 = f5;
                f12 = f4;
                f13 = f3;
                f8 = f2;
                f9 = f1;
                x0 = startSector;
                x1 = startSectorPosition;
                x19 = faction;
                x2 = endSector;
                x20 = startSectorPosition;
                x21 = startSector;
                x23 = endSectorPosition;
                x24 = endSector;
                x3 = endSectorPosition;
                x4 = faction;
                x5 = ignoreHeat;
                x6 = navpoints;
                goto L_206483C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B685) = 1;
            f10 = f0;
            f11 = f5;
            f12 = f4;
            f13 = f3;
            f8 = f2;
            f9 = f1;
            L_206483C:
            local_90 = 0;
            local_60 = 0;
            local_70 = f0;
            local_78 = f0;
            local_40 = f0;
            local_48 = f0;
            if (endSector == 0) goto L_2064C14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(endSector + 0xA0);
                x24 = MEM64(endSector + 0xA8);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2064874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(endSector + 0xA0);
            x24 = MEM64(endSector + 0xA8);
            x26 = &slot(typeof(UnityEngine.Object));
            L_2064874:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if (x24 != 0) goto L_206488C;
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_2064C14;
            }
            L_206488C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_206489C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_206489C:
            t2 = UnityEngine.Object.op_Equality(startSector, startSectorPosition);
            if ((t2 & 1) == 0) {
                x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
                goto L_20648F8;
            }
            if ((endSectorPosition & 1) != 0) {
                x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
                goto L_20649C4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
                goto L_20648CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            L_20648CC:
            t3 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t3 & 1) != 0) goto L_20649C4;
            if (x24 == 0) {
                x0 = t3;
                goto L_2064C14;
            }
            t4 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.HasHeatForSector(x24, startSector);
            if ((t4 & 1) == 0) goto L_20649C4;
            L_20648F8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2064908;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2064908:
            t5 = UnityEngine.Object.op_Equality(startSector, startSectorPosition);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                goto L_2064A64;
            }
            t6 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(startSectorPosition, 0);
            local_40 = local_d0;
            local_48 = local_d8;
            local_60 = local_f0;
            local_10 = local_d0;
            local_18 = local_d8;
            local_30 = local_f0;
            if (faction == 0) {
                x0 = t6;
                goto L_2064C14;
            }
            local_a0 = local_d0;
            local_a8 = local_d8;
            local_c0 = local_f0;
            MEM32(faction + 0x1C) = (MEM32(faction + 0x1C) + 1);
            if (MEM64(faction + 0x10) == 0) {
                x0 = t6;
                goto L_2064C14;
            }
            if (MEM64(faction + 0x18) >= MEM32(MEM64(faction + 0x10) + 0x18)) {
                x10 = MEM64(x25);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                goto L_2064CD4;
            }
            MEM32(faction + 0x18) = (MEM64(faction + 0x18) + 1);
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x40) = local_f0;
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x20) = local_d0;
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x28) = local_d8;
            IL2CPP_WRITE_BARRIER(((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x20), 0);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            goto L_2064CFC;
            L_20649C4:
            t7 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(startSectorPosition, 0);
            local_70 = local_d0;
            local_78 = local_d8;
            local_90 = local_f0;
            local_10 = local_d0;
            local_18 = local_d8;
            local_30 = local_f0;
            if (faction == 0) {
                x0 = t7;
                goto L_2064C14;
            }
            local_a0 = local_d0;
            local_a8 = local_d8;
            local_c0 = local_f0;
            MEM32(faction + 0x1C) = (MEM32(faction + 0x1C) + 1);
            if (MEM64(faction + 0x10) == 0) {
                x0 = t7;
                goto L_2064C14;
            }
            if (MEM64(faction + 0x18) >= MEM32(MEM64(faction + 0x10) + 0x18)) {
                x10 = MEM64(x25);
                goto L_2064C18;
            }
            MEM32(faction + 0x18) = (MEM64(faction + 0x18) + 1);
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x40) = local_f0;
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x20) = local_d0;
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x28) = local_d8;
            IL2CPP_WRITE_BARRIER(((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * 0x28)) + 0x20), 0);
            goto L_2064C40;
            L_2064A64:
            if (x22 == 0) goto L_2064C14;
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(x22, startSector, startSectorPosition);
            if (t8 == 0) goto L_2064D58;
            if (MEM64(t8 + 0x18) == 0) {
                x0 = MEM64(t8 + 0x18);
                goto L_2064C14;
            }
            x0 = MEM64(t8 + 0x18);
            x21 = t8;
            x22 = 0;
            x27 = &slot(methodof(System.Collections.Generic.List<UniversePathNode>.get_Item()));
            x28 = 0x28;
            L_2064A9C:
            if (x22 >= MEM32(x0 + 0x18)) goto L_2064CA0;
            t9 = System.Collections.Generic.List<UniversePathNode>.get_Item(x0, x22);
            if (x22 == 0) {
                x23 = x1;
                goto L_2064B7C;
            }
            if (t9 == 0) {
                x0 = t9;
                goto L_2064C14;
            }
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(t9);
            t10 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x1, 0);
            local_10 = local_d0;
            local_18 = local_d8;
            local_30 = local_f0;
            if (faction == 0) {
                x0 = t10;
                goto L_2064C14;
            }
            local_a0 = local_d0;
            local_a8 = local_d8;
            local_c0 = local_f0;
            MEM32(faction + 0x1C) = (MEM32(faction + 0x1C) + 1);
            if (MEM64(faction + 0x10) == 0) {
                x0 = t10;
                goto L_2064C14;
            }
            if (MEM64(faction + 0x18) >= MEM32(MEM64(faction + 0x10) + 0x18)) {
                x10 = MEM64(x25);
                x23 = x1;
                goto L_2064B54;
            }
            MEM32(faction + 0x18) = (MEM64(faction + 0x18) + 1);
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * x28)) + 0x40) = local_f0;
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * x28)) + 0x20) = local_d0;
            MEM64((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * x28)) + 0x28) = local_d8;
            IL2CPP_WRITE_BARRIER(((MEM64(faction + 0x10) + (MEM64(faction + 0x18) * x28)) + 0x20), 0);
            x23 = x1;
            goto L_2064B7C;
            L_2064B54:
            local_d0 = local_d0;
            local_d8 = local_d8;
            local_f0 = local_f0;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(faction, (sp + 0xd0));
            L_2064B7C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2064B8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2064B8C:
            t11 = UnityEngine.Object.op_Inequality(x23, startSectorPosition);
            if ((t11 & 1) == 0) goto L_2064BE0;
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_2064C14;
            }
            t12 = System.Collections.Generic.List<UniversePathNode>.get_Item(MEM64(x21 + 0x18), (x22 + 1));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = (x22 + 1);
                x23 = t12;
                goto L_2064BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = (x22 + 1);
            x23 = t12;
            L_2064BD0:
            Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.AddGateNavpoint(x23, faction);
            goto L_2064C0C;
            L_2064BE0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2064BF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2064BF0:
            Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.AddSectorPositionNavpoint(startSectorPosition, faction, x2);
            x22 = (x22 + 1);
            L_2064C0C:
            if (MEM64(x21 + 0x18) != 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_2064A9C;
            }
            x0 = MEM64(x21 + 0x18);
            L_2064C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2064C18:
            local_d0 = local_d0;
            local_d8 = local_d8;
            local_f0 = local_f0;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(faction, (sp + 0xd0));
            L_2064C40:
            if (*(0x3B06710) != 0) goto L_2064C60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            L_2064C60:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f8 = (f8 - f11);
                f9 = (f9 - f12);
                goto L_2064C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f8 = (f8 - f11);
            f9 = (f9 - f12);
            L_2064C84:
            f0 = sqrt(((f8 * f8) + ((f10 * f10) + (f9 * f9))));
            goto L_2064D20;
            L_2064CA0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2064CB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2064CB0:
            t13 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.GetTotalDistanceOfNavpoints(x19, x1);
            x0 = (MEM32(x21 + 0x10) | 0x100000000);
            x8 = t13;
            goto L_2064D28;
            L_2064CD4:
            local_d0 = local_d0;
            local_d8 = local_d8;
            local_f0 = local_f0;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(x19, (sp + 0xd0));
            L_2064CFC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2064D0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2064D0C:
            t14 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.GetTotalDistanceOfNavpoints(x19, x1);
            f0 = t14;
            L_2064D20:
            x0 = 0x100000000;
            x8 = f0;
            L_2064D28:
            return x0;
            L_2064D58:
            x0 = -1;
            x8 = 0;
            goto L_2064D28;
        }

        // RVA: 0x206529C Offset: 0x206529C
        private static void SectorPathFind(List<WorldNavpoint> navpoints, FactionHeatmap heatmap, Sector sector, ref Vector3 currentSectorPosition, ref Vector3 targetSectorPosition)
        {
            local_28 = x8;
            local_198 = MEM64(x8 + 0x28);
            if ((*(0x3B0B686) & 1) != 0) {
                x1 = heatmap;
                x2 = sector;
                x20 = navpoints;
                x21 = (sp + 0xe0);
                x22 = sector;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                x24 = currentSectorPosition;
                x25 = targetSectorPosition;
                x26 = heatmap;
                x3 = currentSectorPosition;
                x4 = targetSectorPosition;
                goto L_2065394;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<AdvPathfinder.SectorPathNode, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.get_Count()));
            *(0x3B0B686) = 1;
            x21 = (sp + 0xe0);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            L_2065394:
            local_70 = 0;
            local_78 = 0;
            local_68 = 0;
            local_58 = 0;
            local_60 = 0;
            local_160 = 0;
            local_130 = 0;
            MEM64(x21 + 0x60) = f0;
            MEM64(x21 + 0x68) = f0;
            MEM64(x21 + 0x30) = f0;
            MEM64(x21 + 0x38) = f0;
            local_100 = 0;
            MEM64(x21) = f0;
            MEM64(x21 + 0x8) = f0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20653D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20653D0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2065940;
            }
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) goto L_2065940;
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10);
                goto L_2065940;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10));
            if (heatmap == 0) goto L_2065940;
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCoordinatesFromLocalPosition(heatmap, (sp + 0x7c), (sp + 0x78), 0);
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCoordinatesFromLocalPosition(heatmap, (sp + 0x74), (sp + 0x70), 0);
            t1 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCellId(heatmap, local_7c, 0);
            t2 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCellId(heatmap, local_74, 0);
            local_54 = t2;
            if (t1 != t2) {
                f0 = MEM64(targetSectorPosition);
                f2 = MEM32(targetSectorPosition + 0x8);
                f8 = ((float)(MEM32(heatmap + 0x18)) * ?);
                goto L_2065548;
            }
            t3 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(sector, 0);
            MEM64(x21 + 0x60) = local_80;
            MEM64(x21 + 0x68) = local_88;
            local_160 = local_a0;
            local_b0 = local_80;
            local_b8 = local_88;
            local_d0 = local_a0;
            if (navpoints == 0) {
                x0 = t3;
                goto L_2065940;
            }
            MEM64(x21 + 0x90) = local_80;
            MEM64(x21 + 0x98) = local_88;
            local_190 = local_a0;
            MEM32(navpoints + 0x1C) = (MEM32(navpoints + 0x1C) + 1);
            if (MEM64(navpoints + 0x10) == 0) {
                x0 = t3;
                goto L_2065940;
            }
            if (MEM64(navpoints + 0x18) >= MEM32(MEM64(navpoints + 0x10) + 0x18)) {
                f8 = ((float)(MEM32(heatmap + 0x18)) * ?);
                x9 = methodof(System.Collections.Generic.List<WorldNavpoint>.Add());
                goto L_20658D8;
            }
            MEM32(navpoints + 0x18) = (MEM64(navpoints + 0x18) + 1);
            MEM32((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x40) = local_a0;
            MEM64((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x20) = MEM64(x21 + 0x90);
            MEM64((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x28) = MEM64(x21 + 0x98);
            MEM32((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x44) = ((float)(MEM32(heatmap + 0x18)) * ?);
            IL2CPP_WRITE_BARRIER(((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x20), 0);
            goto L_2065904;
            L_2065548:
            local_10 = targetSectorPosition;
            local_60 = (f0 - MEM64(currentSectorPosition));
            local_68 = (f2 - MEM32(currentSectorPosition + 0x8));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2065574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2065574:
            Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.GetSimplifiedMovement((sp + 0x60), (sp + 0x5c), (sp + 0x58));
            Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.QueueSectorNode(local_7c, 0, -1, heatmap, x4);
            local_3c = local_5c;
            local_18 = navpoints;
            local_40 = sector;
            local_38 = 0;
            x19 = &slot(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue()));
            x21 = 0;
            x24 = 0x1;
            L_20655C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20655D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20655D8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2065940;
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x28) <= 0) goto L_2065904;
            if (x21 == x24) goto L_2065948;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM32(x0 + 0xE0);
                x9 = MEM64(MEM64(x0 + 0xB8));
                goto L_2065614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) goto L_2065940;
            x8 = MEM64(MEM64(x23) + 0xB8);
            x9 = MEM64(MEM64(MEM64(x23) + 0xB8));
            L_2065614:
            t4 = Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue(x9);
            if (x29 == 0) {
                x0 = t4;
                goto L_2065940;
            }
            if (local_b18 < 1) {
                x21 = (x21 + 1);
                goto L_20655C4;
            }
            local_34 = (x21 + 1);
            local_4c = local_84;
            local_50 = local_88;
            local_24 = local_80;
            x0 = t4;
            x21 = (x29 + 0x20);
            x23 = 0;
            x28 = local_88;
            x8 = (local_b18 & 0xffffffff);
            L_206566C:
            if (x23 >= x8) goto L_2065944;
            t5 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.AreCoordinatesValid(heatmap, (x28 + MEM32((x21 + x23))), (x27 + MEM32((x21 + x23) + 0x4)));
            if ((t5 & 1) == 0) {
                x0 = t5;
                x19 = (x27 + MEM32((x21 + x23) + 0x4));
                x22 = (x28 + MEM32((x21 + x23)));
                goto L_2065790;
            }
            t6 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCellId(heatmap, (x28 + MEM32((x21 + x23))), (x27 + MEM32((x21 + x23) + 0x4)));
            if (t6 == t2) {
                x0 = t6;
                x20 = MEM32((x21 + x23) + 0x4);
                x24 = heatmap;
                goto L_20657C0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder);
                x19 = (x27 + MEM32((x21 + x23) + 0x4));
                x20 = MEM32((x21 + x23) + 0x4);
                x22 = (x28 + MEM32((x21 + x23)));
                x25 = MEM32((x21 + x23));
                x26 = t6;
                x27 = x29;
                x28 = x27;
                goto L_20656EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            x0 = typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder);
            x19 = (x27 + MEM32((x21 + x23) + 0x4));
            x20 = MEM32((x21 + x23) + 0x4);
            x22 = (x28 + MEM32((x21 + x23)));
            x25 = MEM32((x21 + x23));
            x26 = t6;
            x27 = x29;
            x28 = x27;
            L_20656EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2065940;
            }
            t7 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x10), x26);
            if ((t7 & 1) != 0) {
                x0 = t7;
                x21 = x29;
                x26 = heatmap;
                x27 = x28;
                goto L_2065790;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                x21 = x29;
                x27 = x28;
                goto L_206573C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            x21 = x29;
            x27 = x28;
            L_206573C:
            t8 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.GetSimpleCostOfMovement(x25, x20, local_5c, 0);
            t9 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetHeat(heatmap, sector, x22, x19);
            Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.QueueSectorNode(x22, x19, local_84, heatmap, x4);
            L_2065790:
            if ((x23 + 1) < local_b18) {
                x23 = (x23 + 1);
                x8 = local_b18;
                goto L_206566C;
            }
            x19 = &slot(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            x24 = 0x1;
            goto L_20655C4;
            L_20657C0:
            if (&slot(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue())) == 0) goto L_2065940;
            Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x21, 0);
            local_130 = local_a0;
            MEM64((sp + 0xe0) + 0x30) = local_80;
            MEM64((sp + 0xe0) + 0x38) = local_88;
            local_80 = local_80;
            local_88 = local_88;
            local_a0 = local_a0;
            local_a4 = f8;
            System.Collections.Generic.List<WorldNavpoint>.Insert(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue()), MEM32(&slot(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue())) + 0x18), (sp + 0x80));
            if (((x29 >> 31) & 1) != 0) goto L_2065904;
            x19 = &slot(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue()));
            x20 = (sp + 0xe0);
            x22 = x24;
            x23 = MEM32(&slot(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Dequeue())) + 0x18);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.Insert()));
            x26 = &slot(methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.get_Item()));
            L_2065844:
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetCellCenterLocalPosition(x22, x28, x27);
            Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x21, 0);
            local_100 = local_a0;
            MEM64(x20) = local_80;
            MEM64(x20 + 0x8) = local_88;
            local_80 = local_80;
            local_88 = local_88;
            local_a0 = local_a0;
            local_a4 = f8;
            System.Collections.Generic.List<WorldNavpoint>.Insert(x19, x23, (sp + 0x80));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20658AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20658AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2065940;
            }
            t10 = System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.get_Item(MEM64(MEM64(x0 + 0xB8) + 0x8), x29);
            if (((x29 >> 31) & 1) == 0) goto L_2065844;
            x0 = t10;
            goto L_2065904;
            L_20658D8:
            local_80 = MEM64(x21 + 0x90);
            local_88 = MEM64(x21 + 0x98);
            local_a0 = local_a0;
            local_a4 = f8;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(x20, (sp + 0x80));
            L_2065904:
            if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) goto L_2065994;
            return;
            L_2065940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2065944:
            il2cpp_helper_0xB0EBC8(x0);
            L_2065948:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Infinite loop detected in pathfinder" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.SectorPathFind()));
            il2cpp_helper_0xB0EA70(x0);
            L_2065994:
            __stack_chk_fail(x0);
        }

        // RVA: 0x2065A6C Offset: 0x2065A6C
        private static void QueueSectorNode(int cellX, int cellZ, int previousNodeIndex, float totalCost, FactionHeatmap heatmap)
        {
            if ((*(0x3B0B687) & 1) != 0) {
                f8 = f0;
                x1 = cellZ;
                x19 = cellZ;
                x2 = previousNodeIndex;
                x20 = cellX;
                x21 = previousNodeIndex;
                x22 = totalCost;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                x3 = totalCost;
                x4 = heatmap;
                goto L_2065AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Enqueue()));
            *(0x3B0B687) = 1;
            f8 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            L_2065AF0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2065B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2065B04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2065C2C;
            if (totalCost == 0) goto L_2065C2C;
            t1 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCellId(totalCost, cellX, cellZ);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = t1;
                goto L_2065C2C;
            }
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) == 0) {
                x0 = t1;
                goto L_2065C2C;
            }
            if (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.Add());
                x22 = t1;
                x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
                x8 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_2065B94;
            }
            MEM32(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) * 0x14)) + 0x20) = previousNodeIndex;
            MEM32((MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) * 0x14)) + 0x24) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
            MEM32((MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) * 0x14)) + 0x28) = cellX;
            MEM32((MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) * 0x14)) + 0x2C) = cellZ;
            MEM32((MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x10) + (MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18) * 0x14)) + 0x30) = f8;
            x22 = t1;
            x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
            goto L_2065BB8;
            L_2065B94:
            local_8 = previousNodeIndex;
            local_c = x24;
            local_10 = cellX;
            local_14 = cellZ;
            local_18 = f8;
            System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.AddWithResize(x8, (sp + 8));
            L_2065BB8:
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10);
                goto L_2065C2C;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), x22);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_2065C2C;
            }
            local_8 = previousNodeIndex;
            local_c = x24;
            local_10 = cellX;
            local_14 = cellZ;
            local_18 = f8;
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Enqueue(MEM64(MEM64(MEM64(x23) + 0xB8)), (sp + 8), methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.Enqueue()));
            return;
            L_2065C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2065170 Offset: 0x2065170
        private static void AddSectorPositionNavpoint(Sector sector, Vector3 sectorPosition, List<WorldNavpoint> navpoints)
        {
            if ((*(0x3B0B688) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = navpoints;
                x20 = sector;
                x8 = *(0x3B0B688);
                goto L_20651B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            *(0x3B0B688) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x8 = 1;
            L_20651B8:
            t1 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(sector, 0);
            local_0 = local_60;
            local_8 = local_68;
            local_20 = local_80;
            if (sectorPosition == 0) {
                x0 = t1;
                goto L_2065298;
            }
            local_30 = local_60;
            local_38 = local_68;
            local_50 = local_80;
            MEM32(sectorPosition + 0x1C) = (MEM32(sectorPosition + 0x1C) + 1);
            if (MEM64(sectorPosition + 0x10) == 0) {
                x0 = t1;
                goto L_2065298;
            }
            if (MEM64(sectorPosition + 0x18) >= MEM32(MEM64(sectorPosition + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<WorldNavpoint>.Add());
                goto L_2065258;
            }
            MEM32(sectorPosition + 0x18) = (MEM64(sectorPosition + 0x18) + 1);
            MEM64((MEM64(sectorPosition + 0x10) + (MEM64(sectorPosition + 0x18) * 0x28)) + 0x40) = local_80;
            MEM64((MEM64(sectorPosition + 0x10) + (MEM64(sectorPosition + 0x18) * 0x28)) + 0x20) = local_60;
            MEM64((MEM64(sectorPosition + 0x10) + (MEM64(sectorPosition + 0x18) * 0x28)) + 0x28) = local_68;
            IL2CPP_WRITE_BARRIER(((MEM64(sectorPosition + 0x10) + (MEM64(sectorPosition + 0x18) * 0x28)) + 0x20), 0);
            goto L_2065280;
            L_2065258:
            local_60 = local_60;
            local_68 = local_68;
            local_80 = local_80;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(sectorPosition, (sp + 0x60));
            L_2065280:
            return;
            L_2065298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2065008 Offset: 0x2065008
        private static void AddGateNavpoint(Wormhole jumpGate, List<WorldNavpoint> navpoints)
        {
            if ((*(0x3B0B689) & 1) != 0) {
                x0 = jumpGate;
                x1 = navpoints;
                x19 = navpoints;
                x20 = jumpGate;
                goto L_206503C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            *(0x3B0B689) = 1;
            L_206503C:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (jumpGate == 0) goto L_206516C;
            t1 = Pixelfactor.IP.Engine.Wormhole.get_Sector(jumpGate);
            if (MEM64(jumpGate + 0x68) == 0) {
                x0 = t1;
                goto L_206516C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(jumpGate + 0x68)) + 0x1B8))(MEM64(jumpGate + 0x68), MEM64(MEM64(MEM64(jumpGate + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(t1, 0);
            local_50 = local_b0;
            local_30 = local_90;
            local_38 = local_98;
            local_50 = 2;
            local_48 = MEM64(jumpGate + 0x68);
            IL2CPP_WRITE_BARRIER(((sp + 0x30) + 0x18), MEM64(jumpGate + 0x68));
            local_0 = local_90;
            local_8 = local_98;
            local_20 = 2;
            if (navpoints == 0) goto L_206516C;
            local_60 = local_90;
            local_68 = local_98;
            local_80 = 2;
            MEM32(navpoints + 0x1C) = (MEM32(navpoints + 0x1C) + 1);
            if (MEM64(navpoints + 0x10) == 0) goto L_206516C;
            if (MEM64(navpoints + 0x18) >= MEM32(MEM64(navpoints + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<WorldNavpoint>.Add());
                goto L_2065134;
            }
            MEM32(navpoints + 0x18) = (MEM64(navpoints + 0x18) + 1);
            MEM64((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x40) = 2;
            MEM64((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x20) = local_90;
            MEM64((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x28) = local_98;
            IL2CPP_WRITE_BARRIER(((MEM64(navpoints + 0x10) + (MEM64(navpoints + 0x18) * 0x28)) + 0x20), 0);
            goto L_206515C;
            L_2065134:
            local_90 = local_90;
            local_98 = local_98;
            local_b0 = 2;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(navpoints, (sp + 0x90));
            L_206515C:
            return;
            L_206516C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2064D74 Offset: 0x2064D74
        private static float GetTotalDistanceOfNavpoints(List<WorldNavpoint> navpoints, Vector3 startSectorPosition)
        {
            if ((*(0x3B0B68A) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f9 = f2;
                x0 = navpoints;
                x1 = startSectorPosition;
                x19 = navpoints;
                goto L_2064E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<WorldNavpoint>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<WorldNavpoint>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<WorldNavpoint>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B68A) = 1;
            f10 = f1;
            f11 = f0;
            f9 = f2;
            L_2064E08:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            if (navpoints == 0) goto L_2064F88;
            System.Collections.Generic.List<WorldNavpoint>.get_Item(navpoints, 0);
            t1 = System.Collections.Generic.List<WorldNavpoint>.GetEnumerator(navpoints);
            local_40 = local_8;
            local_48 = local_18;
            local_60 = local_28;
            local_70 = local_38;
            f8 = 0;
            x0 = t1;
            x19 = &slot(typeof(System.Math));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<WorldNavpoint>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<WorldNavpoint>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = 0x3b06000;
            x26 = 1;
            L_2064E9C:
            t2 = System.Collections.Generic.List.Enumerator<WorldNavpoint>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2064F4C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f12 = f11;
                f13 = f10;
                f14 = f9;
                x20 = x21;
                goto L_2064ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f12 = f11;
            f13 = f10;
            f14 = f9;
            x20 = x21;
            L_2064ED8:
            t3 = UnityEngine.Object.op_Equality(x21, x20);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2064E9C;
            }
            if (MEM8(x25 + 0x710) != 0) goto L_2064F00;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x25 + 0x710) = x26;
            L_2064F00:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2064F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2064F10:
            f10 = f13;
            f11 = f12;
            f8 = (f8 + sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))));
            f9 = f14;
            x21 = x20;
            goto L_2064E9C;
            L_2064F4C:
            System.Collections.Generic.List.Enumerator<WorldNavpoint>.Dispose((sp + 0x40));
            L_2064F58:
            return x0;
            L_2064F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2064F98;
            L_2064F98:
            if (x1 != 1) {
                x19 = x0;
                goto L_2064FCC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<WorldNavpoint>.Dispose((sp + 0x40));
            if (MEM64(t4) == 0) goto L_2064F58;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2064FCC:
            x20 = 0;
            goto L_2064FD8;
            L_2064FD8:
            System.Collections.Generic.List.Enumerator<WorldNavpoint>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2064FF0;
            _Unwind_Resume(x19);
            L_2064FF0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2065D04 Offset: 0x2065D04
        public static int GetSimpleCostOfMovement(ref Vector3 ourPosition, ref Vector3 targetPosition, ref Vector3 proposedPosition)
        {
            if ((*(0x3B0B68B) & 1) != 0) {
                x1 = targetPosition;
                x19 = proposedPosition;
                x2 = proposedPosition;
                x20 = ourPosition;
                x21 = targetPosition;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                goto L_2065D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            *(0x3B0B68B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            L_2065D50:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = MEM32(ourPosition);
                f11 = MEM32(proposedPosition);
                f12 = MEM32(targetPosition + 0x8);
                f13 = (MEM32(targetPosition) - MEM32(ourPosition));
                f8 = MEM32(ourPosition + 0x8);
                f9 = MEM32(proposedPosition + 0x8);
                goto L_2065D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = MEM32(ourPosition);
            f11 = MEM32(proposedPosition);
            f12 = MEM32(targetPosition + 0x8);
            f13 = (MEM32(targetPosition) - MEM32(ourPosition));
            f8 = MEM32(ourPosition + 0x8);
            f9 = MEM32(proposedPosition + 0x8);
            L_2065D7C:
            if (f13 <= *(0x2ADDC4C)) {
                f0 = *(0x2ADDC4C);
                f1 = (f12 - f8);
                x8 = 0x2b43000;
                goto L_2065D9C;
            }
            f0 = *(0x2ADDC4C);
            f1 = (f12 - f8);
            x8 = 0x2b43000;
            goto L_2065DB4;
            L_2065D9C:
            if (f13 >= 0) goto L_2065DB0;
            goto L_2065DB4;
            L_2065DB0:
            L_2065DB4:
            if (f1 <= f0) {
                f2 = (f11 - f10);
                goto L_2065DC8;
            }
            f2 = (f11 - f10);
            goto L_2065DE0;
            L_2065DC8:
            if (f1 >= 0) goto L_2065DDC;
            goto L_2065DE0;
            L_2065DDC:
            L_2065DE0:
            if (f2 <= f0) {
                f1 = (f9 - f8);
                goto L_2065DF4;
            }
            f1 = (f9 - f8);
            goto L_2065E0C;
            L_2065DF4:
            if (f2 >= 0) goto L_2065E08;
            goto L_2065E0C;
            L_2065E08:
            L_2065E0C:
            if (f1 <= f0) goto L_2065E1C;
            goto L_2065E34;
            L_2065E1C:
            if (f1 >= 0) goto L_2065E30;
            goto L_2065E34;
            L_2065E30:
            L_2065E34:
            return Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.GetSimpleCostOfMovement(0, 0, 0, 0); // tail call
        }

        // RVA: 0x2065C30 Offset: 0x2065C30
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
                goto L_2065C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x24 = 0x3b09000;
            L_2065C70:
            if (MEM32(typeof(System.Math) + 0xE0) == 0) {
                x0 = typeof(System.Math);
                x21 = (moveX - desiredMoveX);
                x23 = &slot(typeof(System.Math));
                goto L_2065C98;
            }
            x19 = (moveZ - desiredMoveZ);
            x21 = ((moveX - desiredMoveX) < 0 ? -(moveX - desiredMoveX) : (moveX - desiredMoveX));
            x23 = &slot(typeof(System.Math));
            goto L_2065CC4;
            L_2065C98:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x24 + 0xD98) != 0) {
                x19 = (moveZ - x19);
                x21 = (x21 < 0 ? -x21 : x21);
                goto L_2065CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x24 + 0xD98) = 1;
            x19 = (moveZ - x19);
            x21 = (x21 < 0 ? -x21 : x21);
            L_2065CC4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2065CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2065CD4:
            return ((x19 < 0 ? -x19 : x19) + x21);
        }

        // RVA: 0x2065998 Offset: 0x2065998
        public static void GetSimplifiedMovement(ref Vector3 movement, out int x, out int z)
        {
            if ((*(0x3B0B68C) & 1) != 0) {
                x1 = x;
                x19 = z;
                x2 = z;
                x20 = x;
                x21 = movement;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                goto L_20659DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            *(0x3B0B68C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            L_20659DC:
            MEM32(x) = 0;
            MEM32(z) = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = MEM32(movement + 0x8);
                f9 = MEM32(movement);
                goto L_20659FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = MEM32(movement + 0x8);
            f9 = MEM32(movement);
            L_20659FC:
            MEM32(x) = 0;
            MEM32(z) = 0;
            if (f9 <= *(0x2ADDC4C)) {
                f0 = *(0x2ADDC4C);
                x8 = 0x2b43000;
                goto L_2065A20;
            }
            f0 = *(0x2ADDC4C);
            x8 = 0x2b43000;
            x9 = 1;
            goto L_2065A30;
            L_2065A20:
            if (f9 >= 0) goto L_2065A34;
            x9 = -1;
            L_2065A30:
            MEM32(x) = x9;
            L_2065A34:
            if (f8 <= f0) goto L_2065A44;
            x8 = 1;
            goto L_2065A54;
            L_2065A44:
            if (f8 >= 0) goto L_2065A58;
            x8 = -1;
            L_2065A54:
            MEM32(z) = x8;
            L_2065A58:
            return;
        }

        // RVA: 0x2065EB0 Offset: 0x2065EB0
        public static void GetSimplifiedMovement(int moveX, int moveZ, out int x, out int z)
        {
            MEM32(x) = 0;
            MEM32(z) = 0;
            if (moveX <= 0) {
                x0 = moveX;
                x1 = moveZ;
                x2 = x;
                x3 = z;
                goto L_2065EC8;
            }
            x8 = 1;
            goto L_2065ED0;
            L_2065EC8:
            if (moveX == 0) goto L_2065ED4;
            x8 = -1;
            L_2065ED0:
            MEM32(x) = x8;
            L_2065ED4:
            if (moveZ <= 0) goto L_2065EE4;
            x8 = 1;
            goto L_2065EEC;
            L_2065EE4:
            if (moveZ == 0) goto L_2065EF0;
            x8 = -1;
            L_2065EEC:
            MEM32(z) = x8;
            L_2065EF0:
            return;
        }

        // RVA: 0x2065E50 Offset: 0x2065E50
        public static void GetSimplifiedMovement(float moveX, float moveZ, out int x, out int z)
        {
            MEM32(moveX) = 0;
            MEM32(moveZ) = 0;
            if (f0 <= *(0x2ADDC4C)) {
                f2 = *(0x2ADDC4C);
                x0 = moveX;
                x1 = moveZ;
                x8 = 0x2b43000;
                goto L_2065E74;
            }
            f2 = *(0x2ADDC4C);
            x8 = 0x2b43000;
            x9 = 1;
            goto L_2065E84;
            L_2065E74:
            if (f0 >= 0) goto L_2065E88;
            x9 = -1;
            L_2065E84:
            MEM32(moveX) = x9;
            L_2065E88:
            if (f1 <= f2) goto L_2065E98;
            x8 = 1;
            goto L_2065EA8;
            L_2065E98:
            if (f1 >= 0) goto L_2065EAC;
            x8 = -1;
            L_2065EA8:
            MEM32(moveZ) = x8;
            L_2065EAC:
            return;
        }

        // RVA: 0x2065EF4 Offset: 0x2065EF4
        private static void .cctor()
        {
            if ((*(0x3B0B68D) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>));
                goto L_2065F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.WorldPoint[]));
            *(0x3B0B68D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>));
            L_2065F78:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20660F4;
            Pixelfactor.IP.PriorityQueue<AdvPathfinder.SectorPathNode, float>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<AdvPathfinder.SectorPathNode>));
            if (x0 == 0) goto L_20660F4;
            System.Collections.Generic.List<AdvPathfinder.SectorPathNode>.ctor(x0, 0x64);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20660F4;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x80);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8) + 0x10), x0);
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.WorldPoint[]));
            if (x0 == 0) goto L_20660F4;
            if (MEM32(x0 + 0x18) == 0) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x20) = 0x1ffffffff;
            if (MEM32(x0 + 0x18) == 1) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x28) = 0x100000000;
            if (MEM32(x0 + 0x18) <= 2) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x30) = 0x100000001;
            if (MEM32(x0 + 0x18) == 3) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x38) = 1;
            if (MEM32(x0 + 0x18) <= 4) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x40) = -0xffffffff;
            if (MEM32(x0 + 0x18) == 5) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x48) = -0x100000000;
            if (MEM32(x0 + 0x18) <= 6) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x50) = -1;
            if (MEM32(x0 + 0x18) == 7) {
                x1 = x0;
                goto L_20660F0;
            }
            MEM64(x0 + 0x58) = -1;
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xB8) + 0x18), x0); // tail call
            return;
            L_20660F0:
            il2cpp_helper_0xB0EBC8(x0);
            L_20660F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
