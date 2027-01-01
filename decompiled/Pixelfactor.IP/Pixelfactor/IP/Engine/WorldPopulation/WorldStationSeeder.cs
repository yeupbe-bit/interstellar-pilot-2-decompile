// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldPopulation
// TypeDefIndex: 1575
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldPopulation
{
    public static class WorldStationSeeder
    {
        // ---- Fields ----
        private static PriorityQueue<WorldStationSeeder.StationBuild, float> stationBuildCache; // 0x0
        private static PriorityQueue<WorldStationSeeder.StationSpawnSector, float> spawnSectorPriorityQueue; // 0x8

        // ---- Methods ----

        // RVA: 0x201307C Offset: 0x201307C
        public static Sector GetBestSectorForNewStation(EngineASX engine, Faction faction, UnitClass stationToBuild, int maxBuildJumpDistanceFromHomeSector)
        {
            if ((*(0x3B0B47D) & 1) != 0) {
                x1 = faction;
                x19 = stationToBuild;
                x2 = stationToBuild;
                x20 = faction;
                x21 = maxBuildJumpDistanceFromHomeSector;
                x22 = 0x3b0b000;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                x3 = maxBuildJumpDistanceFromHomeSector;
                goto L_201315C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<WorldStationSeeder.StationSpawnSector, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B47D) = 1;
            x22 = 0x3b0b000;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_201315C:
            local_30 = f0;
            local_38 = f0;
            local_20 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201317C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201317C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20133A0;
            }
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (faction == 0) goto L_20133A0;
            local_58 = 0;
            System.Nullable<int>.ctor((sp + 0x58), maxBuildJumpDistanceFromHomeSector);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x70);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_20131D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x22 = MEM64(faction + 0x70);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_20131D4:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x22, 0, faction, 0);
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_20133A0;
            }
            t1 = System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator(MEM64(MEM64(MEM64(x24) + 0xB8)));
            local_30 = local_0;
            local_38 = local_8;
            x0 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Dequeue()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            x27 = &slot(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Enqueue()));
            L_2013240:
            t2 = System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20132D4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2013264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2013264:
            t3 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.CanBuildStationInSector(stationToBuild, faction, maxBuildJumpDistanceFromHomeSector);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2013240;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2013288;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2013288:
            t4 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationSectorScore(maxBuildJumpDistanceFromHomeSector, faction, stationToBuild);
            local_20 = maxBuildJumpDistanceFromHomeSector;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), maxBuildJumpDistanceFromHomeSector);
            local_28 = t4;
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_201339C;
            }
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Enqueue(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8), maxBuildJumpDistanceFromHomeSector, t4);
            goto L_2013240;
            L_20132D4:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            L_20132E0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20132F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20132F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20133A0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) <= 0) goto L_2013378;
            if (MEM32(x0 + 0xE0) != 0) {
                x9 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2013328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) goto L_20133A0;
            x9 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
            L_2013328:
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.Dequeue(x9);
            local_20 = stationToBuild;
            local_28 = faction;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2013350;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2013350:
            t5 = UnityEngine.Object.op_Inequality(stationToBuild, 0);
            if ((t5 & 1) == 0) {
                x0 = 0;
                goto L_201337C;
            }
            local_20 = stationToBuild;
            local_28 = faction;
            x0 = stationToBuild;
            goto L_201337C;
            L_2013378:
            x0 = 0;
            L_201337C:
            return x0;
            L_201339C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20133A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20133C0;
            L_20133C0:
            if (x1 != 1) {
                x19 = x0;
                goto L_20133F4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (MEM64(t6) == 0) goto L_20132E0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20133F4:
            x20 = 0;
            goto L_2013400;
            L_2013400:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_2013418;
            _Unwind_Resume(x19);
            L_2013418:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2013C9C Offset: 0x2013C9C
        private static int GetSectorCountOfStationClass(Sector sector, UnitClass unitClass)
        {
            if ((*(0x3B0B47E) & 1) != 0) {
                x0 = sector;
                x1 = unitClass;
                x19 = sector;
                x20 = unitClass;
                goto L_2013D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B47E) = 1;
            L_2013D08:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_2013E08;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_2013DE4;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2013D68:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2013DD4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_2013D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b0b000;
            L_2013D8C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2013D68;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_2013E04;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x21 + 0xE0);
                goto L_2013DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x21 + 0xE0);
            L_2013DB8:
            t5 = UnityEngine.Object.op_Equality(x21, unitClass);
            x0 = t5;
            x19 = (x19 + (t5 & 1));
            goto L_2013D68;
            L_2013DD4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2013DE8;
            L_2013DE4:
            x19 = 0;
            L_2013DE8:
            return x19;
            L_2013E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2013E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2013E20;
            L_2013E20:
            if (x1 != 1) {
                x20 = x0;
                goto L_2013E54;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2013DE8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_2013E54:
            x21 = 0;
            goto L_2013E60;
            L_2013E60:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2013E78;
            _Unwind_Resume(x20);
            L_2013E78:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2013838 Offset: 0x2013838
        public static float GetNewStationSectorScore(Sector sector, Faction faction, UnitClass unitClass)
        {
            if ((*(0x3B0B47F) & 1) != 0) {
                x0 = sector;
                x1 = faction;
                x19 = faction;
                x2 = unitClass;
                x20 = sector;
                x21 = unitClass;
                goto L_20138B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B47F) = 1;
            L_20138B8:
            local_30 = f0;
            local_38 = f0;
            local_20 = 0;
            local_28 = 0;
            if (faction == 0) goto L_2013C18;
            t1 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetScoreBasedOnAdjustedSecurityType(sector, MEM64(faction + 0x68));
            if (unitClass == 0) goto L_2013C18;
            if (MEM32(unitClass + 0x38) == 0x40) {
                f8 = (t1 * ?);
                goto L_2013908;
            }
            if (sector == 0) {
                f8 = (t1 * ?);
                x1 = MEM32(unitClass + 0x38);
                goto L_2013C18;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, MEM32(unitClass + 0x38));
            f8 = ((t1 * ?) - (float)(t2));
            L_2013908:
            t3 = Pixelfactor.IP.Engine.SectorExtensions.ContainsHostileStationsIgnoringIntel(sector, faction);
            if (MEM8(unitClass + 0x30) != 0) {
                f10 = ?;
                f8 = ((t3 & 1) != 0 ? (f8 + ?) : f8);
                x0 = t3;
                goto L_2013964;
            }
            if (sector == 0) {
                f8 = ((t3 & 1) != 0 ? (f8 + ?) : f8);
                x0 = t3;
                goto L_2013C18;
            }
            t4 = Pixelfactor.IP.Engine.Sector.IsSectorAnUncontrolledBorderSector(sector, 0);
            f10 = ?;
            f8 = ((t4 & 1) != 0 ? ((((t3 & 1) != 0 ? (f8 + ?) : f8) + (MEM32(sector + 0xC0) * ?)) + ?) : (((t3 & 1) != 0 ? (f8 + ?) : f8) + (MEM32(sector + 0xC0) * ?)));
            x0 = t4;
            L_2013964:
            if (MEM32(unitClass + 0x38) <= 0x10) {
                f9 = ?;
                x22 = MEM32(unitClass + 0x38);
                x8 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_20139A0;
            }
            if (MEM32(unitClass + 0x38) <= 0x100) {
                f9 = ?;
                x22 = MEM32(unitClass + 0x38);
                x8 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_20139BC;
            }
            if (MEM32(unitClass + 0x38) == 0x200) {
                f9 = ?;
                goto L_2013BF4;
            }
            if (MEM32(unitClass + 0x38) == 1) {
                f9 = ?;
                x8 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2013A0C;
            }
            if (MEM32(unitClass + 0x38) == 0x800) {
                f9 = ?;
                x22 = MEM32(unitClass + 0x38);
                x8 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_20139CC;
            }
            f9 = ?;
            goto L_2013B08;
            L_20139A0:
            if (x22 <= 4) goto L_20139FC;
            if (x22 == 8) goto L_20139CC;
            if (x22 == 0x10) goto L_20139CC;
            goto L_2013B08;
            L_20139BC:
            if (x22 == 0x20) goto L_20139CC;
            if (x22 != 0x100) goto L_2013B08;
            L_20139CC:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_20139DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_20139DC:
            t5 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetFactionCountOfStationPurposeInSector(faction, x22, sector);
            f0 = ((float)(t5) * f10);
            L_20139F4:
            f8 = (f8 + f0);
            goto L_2013B08;
            L_20139FC:
            if (x22 == 1) goto L_2013A4C;
            if (x22 != 4) goto L_2013B08;
            L_2013A0C:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                f8 = (MEM32(faction + 0x1B4) == 0x40 ? (f8 + ?) : f8);
                goto L_2013A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            f8 = (MEM32(faction + 0x1B4) == 0x40 ? (f8 + ?) : f8);
            L_2013A30:
            t6 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetSectorCountOfStationClass(sector, unitClass);
            f8 = (f8 - ((float)(t6) + (float)(t6)));
            goto L_2013B08;
            L_2013A4C:
            if (sector == 0) goto L_2013C18;
            t7 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, 1);
            if (MEM64(sector + 0xB8) == 0) {
                x0 = t7;
                goto L_2013C18;
            }
            t8 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sector + 0xB8));
            local_30 = local_0;
            local_38 = local_8;
            f8 = (MEM8(sector + 0x11A) == 0 ? (f8 + ((float)(t7) * f10)) : ((f8 + ((float)(t7) * f10)) + ?));
            x0 = t8;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_2013AB8:
            t9 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2013AFC;
            }
            local_20 = local_40;
            t10 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2013AB8;
            }
            if (local_40 == 0) {
                x0 = t10;
                goto L_2013C1C;
            }
            f8 = (MEM8(local_40 + 0x11A) == 0 ? f8 : (f8 + f9));
            x0 = t10;
            goto L_2013AB8;
            L_2013AFC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            L_2013B08:
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_2013C18;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(faction + 0x1A0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t11;
                goto L_2013B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t11;
            L_2013B38:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) goto L_2013BCC;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_2013C18;
            }
            t13 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(faction + 0x1A0));
            if (sector == 0) {
                x0 = t13;
                goto L_2013C18;
            }
            t14 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(sector, t13);
            if (MEM32(faction + 0x1B4) == 0x20) {
                x0 = t14;
                goto L_2013BC0;
            }
            if (MEM32(faction + 0x1B4) != 0x40) {
                x0 = t14;
                goto L_2013BBC;
            }
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t14;
                goto L_2013C18;
            }
            if (MEM64(MEM64(faction + 0x1A0) + 0xE0) == 0) {
                x0 = t14;
                goto L_2013C18;
            }
            f9 = (MEM32(MEM64(MEM64(faction + 0x1A0) + 0xE0) + 0x58) >= 0 ? ((min(MEM32(MEM64(MEM64(faction + 0x1A0) + 0xE0) + 0x58), ?) * ?) + ?) : ?);
            x0 = t14;
            goto L_2013BC0;
            L_2013BBC:
            f9 = ?;
            L_2013BC0:
            f8 = (f8 - (f9 * (float)(x0)));
            L_2013BCC:
            t15 = UnityEngine.Random.get_value();
            return x0;
            L_2013BF4:
            if (sector == 0) goto L_2013C18;
            t16 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, 0x200);
            f0 = ((float)(t16) * ?);
            goto L_20139F4;
            L_2013C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2013C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2013C28;
            L_2013C28:
            if (x1 != 1) {
                x21 = x0;
                goto L_2013C64;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (MEM64(t17) == 0) goto L_2013B08;
            il2cpp_helper_0xAF5570(MEM64(t17));
            x21 = x0;
            L_2013C64:
            x22 = 0;
            goto L_2013C70;
            L_2013C70:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x22 != 0) goto L_2013C90;
            _Unwind_Resume(x21);
            L_2013C90:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2013E84 Offset: 0x2013E84
        private static int GetFactionCountOfStationPurposeInSector(Faction faction, StationPurpose stationPurpose, Sector sector)
        {
            if ((*(0x3B0B480) & 1) != 0) {
                x0 = faction;
                x1 = stationPurpose;
                x19 = sector;
                x2 = sector;
                x20 = stationPurpose;
                x21 = faction;
                goto L_2013EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B480) = 1;
            L_2013EF8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_2014010;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_2013FE4;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2013F58:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2013FD4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = 0x3b0b000;
                goto L_2013F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = 0x3b0b000;
            L_2013F7C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2013F58;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_2014008;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                goto L_2013FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0xA8);
            L_2013FA8:
            t5 = UnityEngine.Object.op_Equality(x23, faction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2013F58;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t5;
                goto L_201400C;
            }
            x0 = t5;
            x19 = (MEM32(MEM64(x22 + 0xE0) + 0x38) == stationPurpose ? (x19 + 1) : x19);
            goto L_2013F58;
            L_2013FD4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2013FE8;
            L_2013FE4:
            x19 = 0;
            L_2013FE8:
            return x19;
            L_2014008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201400C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2014010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201402C;
            L_201402C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2014060;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2013FE8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_2014060:
            x21 = 0;
            goto L_201406C;
            L_201406C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2014084;
            _Unwind_Resume(x20);
            L_2014084:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2014090 Offset: 0x2014090
        public static WorldStationSeeder.StationBuild GetNewStationBuild(EngineASX engine, Faction faction, Nullable<int> availableCredits, Nullable<StationPurpose> stationPurposeFilter, bool considerShipRatio, int maxBuildDistanceFromHomeSector)
        {
            if ((*(0x3B0B481) & 1) != 0) {
                x1 = faction;
                x19 = maxBuildDistanceFromHomeSector;
                x2 = availableCredits;
                x20 = availableCredits;
                x21 = stationPurposeFilter;
                x22 = considerShipRatio;
                x23 = faction;
                x24 = engine;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                x3 = stationPurposeFilter;
                x4 = considerShipRatio;
                x5 = maxBuildDistanceFromHomeSector;
                goto L_2014114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<WorldStationSeeder.StationBuild, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B481) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_2014114:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2014128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2014128:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20141D8;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(MEM64(MEM64(x0 + 0xB8)));
            Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetPossibleStationsToBuild(engine, faction, stationPurposeFilter, availableCredits, MEM64(MEM64(MEM64(x25) + 0xB8)), (considerShipRatio & 1), maxBuildDistanceFromHomeSector);
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8));
                goto L_20141D8;
            }
            if (MEM32(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x28) < 1) goto L_20141BC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8));
                goto L_20141A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8));
                goto L_20141D8;
            }
            x0 = MEM64(MEM64(MEM64(x25) + 0xB8));
            L_20141A8:
            t1 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(x0);
            x0 = t1;
            goto L_20141C0;
            L_20141BC:
            x0 = 0;
            L_20141C0:
            return x0;
            L_20141D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2014834 Offset: 0x2014834
        private static int GetDefensiveTurretCountAroundUnit(Unit unit, float maxDistance = 500)
        {
            if ((*(0x3B0B482) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = maxDistance;
                x19 = unit;
                goto L_20148A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B482) = 1;
            f8 = f0;
            L_20148A0:
            if (unit == 0) goto L_2014AB4;
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_2014AB4;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20148EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20148EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_2014908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_2014908:
            if (*(0x3B07B16) != 0) goto L_2014928;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2014928:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_201493C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_201493C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2014AB4;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t2, 2, 0, x4);
            if (t3 < 1) goto L_2014A88;
            x20 = 0;
            x21 = t3;
            x26 = 0;
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_201499C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20149B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20149B0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2014AB4;
            if (x26 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_2014AB8;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20);
                goto L_2014AB4;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t4;
                goto L_20149F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t4;
            L_20149F4:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_2014A78;
            if (x22 == 0) {
                x0 = t5;
                goto L_2014AB4;
            }
            if (MEM8(x22 + 0x30) == 0) goto L_2014A78;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                x24 = MEM64(unit + 0xA8);
                goto L_2014A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = MEM64(x22 + 0xA8);
            x24 = MEM64(unit + 0xA8);
            L_2014A2C:
            t6 = UnityEngine.Object.op_Equality(x23, x24);
            if ((t6 & 1) == 0) goto L_2014A78;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_2014A50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_2014A50:
            t7 = UnityEngine.Object.op_Inequality(x22, unit);
            if ((t7 & 1) == 0) goto L_2014A78;
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t7;
                goto L_2014AB4;
            }
            x20 = (MEM32(MEM64(x22 + 0xE0) + 0x38) == 0x40 ? (x20 + 1) : x20);
            L_2014A78:
            if (x21 != (x26 + 1)) {
                x26 = (x26 + 1);
                goto L_201499C;
            }
            goto L_2014A8C;
            L_2014A88:
            x20 = 0;
            L_2014A8C:
            return x20;
            L_2014AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2014AB8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2014ABC Offset: 0x2014ABC
        public static Nullable<Vector3> GetNewStationSectorPosition(UnitClass unitClass, Sector sector, Faction faction)
        {
            if ((*(0x3B0B483) & 1) != 0) {
                x0 = unitClass;
                x1 = sector;
                x19 = sector;
                x2 = faction;
                x20 = faction;
                x21 = unitClass;
                goto L_2014B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B483) = 1;
            L_2014B24:
            if (unitClass == 0) goto L_2014D00;
            if (MEM8(unitClass + 0x30) == 0) {
                x22 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2014BF0;
            }
            if (MEM32(unitClass + 0x38) == 1) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2014C48;
            }
            if (MEM32(unitClass + 0x38) == 0x40) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2014C28;
            }
            if (MEM32(unitClass + 0x38) != 0x400) {
                x22 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2014C64;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_2014B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            L_2014B74:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_2014B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_2014B8C:
            if (*(0x3B07B16) != 0) goto L_2014BAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2014BAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2014BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2014BC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2014D00;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(sector, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3, x4);
            goto L_2014CD0;
            L_2014BF0:
            if (sector == 0) goto L_2014D00;
            if (MEM32(sector + 0xC0) <= *(0x2B421D8)) {
                x0 = MEM64(x23);
                x8 = MEM32(MEM64(x23) + 0xE0);
                goto L_2014CC0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2014C18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2014C18:
            t2 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationSectorPositionAtEdgeOfSector(sector, 0);
            x0 = t2;
            goto L_2014CB0;
            L_2014C28:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2014C38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2014C38:
            t3 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewDefensiveStationSectorPosition(sector, x20);
            x0 = t3;
            goto L_2014CB0;
            L_2014C48:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2014C58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2014C58:
            t4 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewRefinerySectorPosition(sector, x1);
            x0 = t4;
            goto L_2014CB0;
            L_2014C64:
            if (x20 == 0) goto L_2014D00;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x24 = MEM32(x20 + 0x1B4);
                goto L_2014C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x24 = MEM32(x20 + 0x1B4);
            L_2014C7C:
            if (x24 != 0x40) goto L_2014C98;
            t5 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationSectorPositionForBandits(sector, x20, x21);
            x0 = t5;
            goto L_2014CB0;
            L_2014C98:
            t6 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.TryGroupStationWithOtherStationInSector(sector, x20, x21);
            if ((t6 & 0xff) == 0) goto L_2014CB8;
            x0 = t6;
            L_2014CB0:
            local_0 = x0;
            local_8 = x1;
            goto L_2014CE0;
            L_2014CB8:
            x0 = MEM64(x23);
            x8 = MEM32(MEM64(x23) + 0xE0);
            L_2014CC0:
            if (x8 != 0) goto L_2014CC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2014CC8:
            Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetDefaultNewStationPosition(sector);
            L_2014CD0:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x22));
            L_2014CE0:
            return 0;
            L_2014D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2014F78 Offset: 0x2014F78
        public static Vector3 GetDefaultNewStationPosition(Sector sector)
        {
            if ((*(0x3B0B484) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2014FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B484) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_2014FBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2014FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2014FD4:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_2014FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_2014FEC:
            if (*(0x3B07B16) != 0) goto L_201500C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_201500C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2015020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2015020:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2015058;
            return Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(sector, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3, x4); // tail call
            L_2015058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20151D8 Offset: 0x20151D8
        private static Nullable<Vector3> GetNewRefinerySectorPosition(Sector sector, Faction faction)
        {
            if ((*(0x3B0B485) & 1) != 0) {
                x0 = sector;
                x1 = faction;
                x19 = sector;
                goto L_201524C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B485) = 1;
            L_201524C:
            if (sector == 0) goto L_2015464;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x200);
            if (t1 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_201539C;
            }
            if (MEM32(t1 + 0x20) < 1) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_201539C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2015294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2015294:
            t2 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetBestAsteroidClusterForRefinery(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_2015464;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t5 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = MEM32(t2 + 0x60);
                f8 = t5;
                f9 = f0;
                goto L_20152EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = MEM32(t2 + 0x60);
            f8 = t5;
            f9 = f0;
            L_20152EC:
            if (*(0x3B07B16) != 0) goto L_201530C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_201530C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2015320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2015320:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2015464;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + ((f13 * f15) * *(0x2B42320)));
                f11 = (f11 + ((f14 * f15) * *(0x2B42320)));
                f9 = (f9 + ((f12 * f15) * *(0x2B42320)));
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_2015374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + ((f13 * f15) * *(0x2B42320)));
            f11 = (f11 + ((f14 * f15) * *(0x2B42320)));
            f9 = (f9 + ((f12 * f15) * *(0x2B42320)));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_2015374:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, x20, 4, 0, x4);
            goto L_2015424;
            L_201539C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20153AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20153AC:
            t6 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t6;
                goto L_20153C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t6;
            L_20153C4:
            if (*(0x3B07B16) != 0) goto L_20153E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20153E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20153F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20153F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2015464;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(sector, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3, x4);
            L_2015424:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            return 0;
            L_2015464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201505C Offset: 0x201505C
        private static float get_MinDistanceBetweenStationsForDeployment()
        {
            if ((*(0x3B0B486) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_201508C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B486) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_201508C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_201509C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_201509C:
            if (*(0x3B07B16) != 0) goto L_20150BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20150BC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20150D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20150D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2015104;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2015104;
            return x0;
            L_2015104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2015938 Offset: 0x2015938
        private static Unit GetBestAsteroidClusterForRefinery(IEnumerable<Unit> asteroidClusters)
        {
            if ((*(0x3B0B487) & 1) != 0) {
                x0 = asteroidClusters;
                x19 = asteroidClusters;
                goto L_20159B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B487) = 1;
            L_20159B4:
            if (asteroidClusters == 0) goto L_2015BFC;
            if (MEM16(MEM64(asteroidClusters) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                goto L_20159F0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(asteroidClusters) + 0xB0) + 8);
            x8 = MEM64(asteroidClusters);
            x9 = MEM16(MEM64(asteroidClusters) + 0x12A);
            L_20159D8:
            if (MEM64(x10 - 0x8) == x1) goto L_2015A00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20159D8;
            }
            L_20159F0:
            il2cpp_helper_0xB00148(asteroidClusters);
            goto L_2015A0C;
            L_2015A00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2015A0C:
            t1 = INDIRECT_CALL(MEM64(x0))(asteroidClusters, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2015C00;
            }
            f10 = 0;
            f8 = 0;
            f9 = ?;
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x27 = &slot(typeof(UnityEngine.Object));
            L_2015A58:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2015A88;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2015A70:
            if (MEM64(x10 - 0x8) == x1) goto L_2015A98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2015A70;
            }
            L_2015A88:
            il2cpp_helper_0xB00148(x19);
            goto L_2015AA4;
            L_2015A98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2015AA4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2015B74;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2015AE4;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2015ACC:
            if (MEM64(x10 - 0x8) == x1) goto L_2015AF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2015ACC;
            }
            L_2015AE4:
            il2cpp_helper_0xB00148(x19);
            goto L_2015B00;
            L_2015AF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2015B00:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t3;
                goto L_2015B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t3;
            L_2015B20:
            t4 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.AsteroidClusterRefineryCount(x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t4;
                goto L_2015B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t4;
            L_2015B3C:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            f10 = (((((((float)(x22) * f9) + f8) > f10 ? 1 : 0) | t5) & 1) != 0 ? (((float)(x22) * f9) + f8) : f10);
            x0 = t5;
            x20 = (((((((float)(x22) * f9) + f8) > f10 ? 1 : 0) | t5) & 1) != 0 ? x21 : x20);
            goto L_2015A58;
            L_2015B74:
            x21 = 0;
            L_2015B78:
            if (x19 == 0) goto L_2015BD4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2015BAC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2015B94:
            if (MEM64(x10 - 0x8) == x1) goto L_2015BBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2015B94;
            }
            L_2015BAC:
            il2cpp_helper_0xB00148(x19);
            goto L_2015BC8;
            L_2015BBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2015BC8:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2015BD4:
            if (x21 != 0) goto L_2015C04;
            return x20;
            L_2015BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2015C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2015C04:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            goto L_2015C28;
            L_2015C28:
            if (x1 != 1) goto L_2015C40;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_2015B78;
            L_2015C40:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_2015CA4;
            }
            x20 = x0;
            x21 = 0;
            L_2015C4C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2015C7C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2015C64:
            if (MEM64(x10 - 0x8) == x1) goto L_2015C8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2015C64;
            }
            L_2015C7C:
            il2cpp_helper_0xB00148(x19);
            goto L_2015C98;
            L_2015C8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2015C98:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2015CA4:
            if (x21 != 0) goto L_2015CB0;
            _Unwind_Resume(x20);
            L_2015CB0:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_2015C4C;
            }
            x20 = x0;
            goto L_2015CA4;
        }

        // RVA: 0x2015CC8 Offset: 0x2015CC8
        private static int AsteroidClusterRefineryCount(Unit asteroidClusterUnit)
        {
            if ((*(0x3B0B488) & 1) != 0) {
                x0 = asteroidClusterUnit;
                x19 = asteroidClusterUnit;
                goto L_2015D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B488) = 1;
            L_2015D28:
            if (asteroidClusterUnit == 0) goto L_2015EE0;
            t1 = UnityEngine.Component.get_transform(asteroidClusterUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_2015EE0;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2015D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2015D74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                goto L_2015D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8));
            L_2015D90:
            if (*(0x3B07B16) != 0) goto L_2015DB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2015DB0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2015DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2015DC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2015EE0;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x19, t2, 1, 0, x4);
            if (t3 < 1) goto L_2015EBC;
            x19 = 0;
            x20 = t3;
            x23 = 0;
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_2015E28:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2015E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2015E3C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2015EE0;
            if (x23 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_2015EE4;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x23) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x23) + 0x20);
                goto L_2015EE0;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x23) + 0x20));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_2015E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_2015E80:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_2015EAC;
            if (x21 == 0) {
                x0 = t5;
                goto L_2015EE0;
            }
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = t5;
                goto L_2015EE0;
            }
            x19 = (MEM32(MEM64(x21 + 0xE0) + 0x38) == 1 ? (x19 + 1) : x19);
            L_2015EAC:
            if (x20 != (x23 + 1)) {
                x23 = (x23 + 1);
                goto L_2015E28;
            }
            goto L_2015EC0;
            L_2015EBC:
            x19 = 0;
            L_2015EC0:
            return x19;
            L_2015EE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2015EE4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2015108 Offset: 0x2015108
        private static Nullable<Vector3> GetNewDefensiveStationSectorPosition(Sector sector, Faction faction)
        {
            if ((*(0x3B0B489) & 1) != 0) {
                x1 = faction;
                x19 = sector;
                x20 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2015150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B489) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_2015150:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2015168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2015168:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetBestStationToDefendInSector(faction, sector);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                goto L_201518C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            L_201518C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_20151C8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x1 = 0;
                goto L_20151BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20151BC:
            t3 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewDefensiveStationSectorPosition(x19, x1);
            x0 = t3;
            L_20151C8:
            return x0;
        }

        // RVA: 0x200D6A4 Offset: 0x200D6A4
        public static Nullable<Vector3> GetNewDefensiveStationSectorPosition(Unit bestStationToDefend, float distanceMultiplier = 1)
        {
            if ((*(0x3B0B48A) & 1) != 0) {
                f8 = f0;
                x0 = bestStationToDefend;
                x1 = distanceMultiplier;
                x19 = bestStationToDefend;
                goto L_200D6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B48A) = 1;
            f8 = f0;
            L_200D6F4:
            if (bestStationToDefend == 0) goto L_200D890;
            t1 = INDIRECT_CALL(MEM64(MEM64(bestStationToDefend) + 0x1B8))(bestStationToDefend, MEM64(MEM64(bestStationToDefend) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM64(bestStationToDefend + 0xE0) == 0) {
                x0 = MEM64(bestStationToDefend + 0xE0);
                goto L_200D890;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(bestStationToDefend + 0xE0));
            local_c = t2;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f15 = f2;
                f9 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_200D754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f15 = f2;
            f9 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200D754:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_200D774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_200D774:
            if (MEM32(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(x20);
                goto L_200D788;
            }
            f14 = f11;
            x0 = MEM64(x20);
            goto L_200D794;
            L_200D788:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            f14 = f11;
            x0 = MEM64(x20);
            L_200D794:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200D890;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_200D890;
            if (MEM8(x21 + 0xB16) != 0) {
                f10 = f9;
                f11 = f10;
                f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B0);
                x19 = MEM64(bestStationToDefend + 0x20);
                goto L_200D7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f10 = f9;
            f11 = f10;
            f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B0);
            x0 = MEM64(x20);
            x19 = MEM64(bestStationToDefend + 0x20);
            L_200D7D4:
            if (MEM32(x0 + 0xE0) != 0) goto L_200D7E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_200D7E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200D890;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f14 + (((f15 * max(t2, 0x42480000)) * f9) * f8));
                f8 = (f10 + (((f12 * max(t2, 0x42480000)) * f9) * f8));
                f9 = (f11 + (((f13 * max(t2, 0x42480000)) * f9) * f8));
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_200D84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f14 + (((f15 * max(t2, 0x42480000)) * f9) * f8));
            f8 = (f10 + (((f12 * max(t2, 0x42480000)) * f9) * f8));
            f9 = (f11 + (((f13 * max(t2, 0x42480000)) * f9) * f8));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_200D84C:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x19, x20, 4, 0, x4); // tail call
            L_200D890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2015508 Offset: 0x2015508
        private static Nullable<Vector3> TryGroupStationWithOtherStationInSector(Sector sector, Faction faction, UnitClass unitClass)
        {
            if ((*(0x3B0B48B) & 1) != 0) {
                x0 = sector;
                x1 = faction;
                x19 = sector;
                x2 = unitClass;
                x20 = unitClass;
                x21 = faction;
                goto L_20155CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B48B) = 1;
            L_20155CC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_2015874;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) goto L_2015830;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_2015648:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2015824;
            }
            if (MEM32(local_b0 + 0xE0) != 0) goto L_201566C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_201566C:
            t4 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2015648;
            }
            if (faction == 0) {
                x0 = t4;
                goto L_2015870;
            }
            if (MEM8(faction + 0x30) == 0) {
                x0 = t4;
                goto L_2015648;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(faction + 0x20);
                goto L_20156A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(faction + 0x20);
            L_20156A0:
            t5 = UnityEngine.Object.op_Equality(x22, sector);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2015648;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20156C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20156C4:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(faction);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_2015648;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(faction + 0xE0);
                goto L_20156E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(faction + 0xE0);
            L_20156E8:
            t7 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.CanGroupStationsTypesTogether(unitClass, x22);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2015648;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(faction) + 0x1B8))(faction, MEM64(MEM64(faction) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_4 = f0;
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM64(faction + 0xE0) == 0) {
                x0 = MEM64(faction + 0xE0);
                goto L_2015878;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(faction + 0xE0));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = t9;
                f9 = f1;
                x0 = MEM64(x27);
                goto L_201574C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = t9;
            f9 = f1;
            L_201574C:
            t10 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            t11 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f15 = t11;
                f8 = t10;
                goto L_201576C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f15 = t11;
            f8 = t10;
            L_201576C:
            if (*(0x3B07B16) != 0) goto L_201578C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_201578C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20157A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20157A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_201587C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_20157C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_20157C0:
            t12 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, x20, 4, 0, x4);
            local_8 = 0;
            local_10 = 0;
            System.Nullable<Vector3>.ctor((sp + 8), methodof(System.Nullable<Vector3>..ctor()));
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2015838;
            L_2015824:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2015830:
            x19 = 0;
            x20 = 0;
            L_2015838:
            return x19;
            L_2015870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2015874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2015878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201587C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20158CC;
            L_20158CC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2015900;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) != 0) {
                x20 = MEM64(t13);
                goto L_2015908;
            }
            x19 = 0;
            x20 = MEM64(t13);
            goto L_2015838;
            L_2015900:
            x20 = 0;
            goto L_2015914;
            L_2015908:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2015914:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_201592C;
            _Unwind_Resume(x19);
            L_201592C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2015468 Offset: 0x2015468
        private static Nullable<Vector3> GetNewStationSectorPositionForBandits(Sector sector, Faction faction, UnitClass unitClass)
        {
            if ((*(0x3B0B48C) & 1) != 0) {
                x1 = faction;
                x19 = sector;
                x2 = unitClass;
                x20 = unitClass;
                x21 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_20154B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B48C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_20154B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20154C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20154C4:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.TryGroupStationWithOtherStationInSector(sector, faction, unitClass);
            if ((t1 & 0xff) != 0) {
                x0 = t1;
                goto L_20154F8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20154EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20154EC:
            t2 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationSectorPositionAtEdgeOfSector(sector, 0);
            x0 = t2;
            L_20154F8:
            return x0;
        }

        // RVA: 0x2014D04 Offset: 0x2014D04
        private static Nullable<Vector3> GetNewStationSectorPositionAtEdgeOfSector(Sector sector, Nullable<float> minDistanceFromOtherStations)
        {
            if ((*(0x3B0B48D) & 1) != 0) {
                x0 = sector;
                x1 = minDistanceFromOtherStations;
                x19 = minDistanceFromOtherStations;
                x20 = sector;
                goto L_2014D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B48D) = 1;
            L_2014D94:
            if (sector == 0) goto L_2014F74;
            f10 = ?;
            f14 = (minDistanceFromOtherStations >> 32);
            f8 = min((MEM32(sector + 0x98) * *(0x2B42328)), *(0x2ADDF9C));
            f9 = min((min((MEM32(sector + 0x98) * *(0x2B42328)), *(0x2ADDF9C)) * *(0x2B42328)), *(0x2ADDF9C));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x25 = 8;
            x26 = 0x3b06000;
            x27 = 1;
            x28 = 0x3b07000;
            L_2014DF8:
            t1 = UnityEngine.Random.Range(0, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f11 = t1;
                goto L_2014E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f11 = t1;
            L_2014E1C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_2014E30;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = x27;
            L_2014E30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2014E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2014E44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2014F74;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2014F74;
            if ((minDistanceFromOtherStations & 0xff) != 0) {
                f12 = f14;
                f13 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0xE8);
                goto L_2014E80;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f13 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0xE8);
                x0 = MEM64(x24);
                goto L_2014E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f13 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0xE8);
            L_2014E78:
            t2 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.get_MinDistanceBetweenStationsForDeployment();
            f12 = t2;
            L_2014E80:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2014E90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2014E90:
            if (MEM8(x28 + 0xB16) != 0) goto L_2014EA4;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0xB16) = x27;
            L_2014EA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2014EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2014EB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2014F74;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPositionFromGateDistance(sector, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_2014EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_2014EF8:
            t3 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.SectorPositionWithinAngleOfWormhole(sector, x1, x2);
            if ((t3 & 1) == 0) goto L_2014F24;
            if ((minDistanceFromOtherStations & 0xff) != 0) {
                x25 = (x25 - 1);
                goto L_2014DF8;
            }
            local_0 = 0;
            local_8 = 0;
            goto L_2014F40;
            L_2014F24:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x23));
            L_2014F40:
            return 0;
            L_2014F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016190 Offset: 0x2016190
        private static bool SectorPositionWithinAngleOfWormhole(Sector sector, Vector3 sectorLocalPosition, float maxAngle = 30)
        {
            local_10 = f3;
            if ((*(0x3B0B48E) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f9 = f2;
                x1 = sectorLocalPosition;
                x2 = maxAngle;
                x21 = sector;
                goto L_201620C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0B48E) = 1;
            f10 = f1;
            f11 = f0;
            f9 = f2;
            L_201620C:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (*(0x3B0670F) != 0) {
                x22 = 0x3b06000;
                goto L_2016234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            x22 = 0x3b06000;
            L_2016234:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x19 = &slot(typeof(System.Math));
                goto L_201624C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x19 = &slot(typeof(System.Math));
            L_201624C:
            local_14 = *(0x2ADDC54);
            if (sqrt(((f9 * f9) + ((f11 * f11) + (f10 * f10)))) <= *(0x2ADDC54)) {
                x20 = &slot(typeof(UnityEngine.Vector3));
                x23 = 0x3b06000;
                goto L_2016294;
            }
            x20 = &slot(typeof(UnityEngine.Vector3));
            x23 = 0x3b06000;
            goto L_20162C0;
            L_2016294:
            if (MEM8(x23 + 0x66F) != 0) goto L_20162B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x23 + 0x66F) = 1;
            L_20162B0:
            L_20162C0:
            t1 = UnityEngine.Quaternion.LookRotation(0);
            if (sector == 0) {
                x0 = t1;
                goto L_20164A8;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 8);
            if (t2 == 0) {
                x0 = t2;
                goto L_2016478;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_30 = local_18;
            local_40 = local_28;
            local_c = *(0x2ADDC48);
            f10 = f1;
            f11 = f2;
            f12 = f3;
            f8 = *(0x2B4290C);
            f9 = f0;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = 1;
            L_201633C:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2016458;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_20164A0;
            }
            t5 = UnityEngine.Component.get_transform(local_28);
            if (t5 == 0) {
                x0 = t5;
                goto L_20164A4;
            }
            UnityEngine.Transform.get_localPosition(t5);
            if (MEM8(x22 + 0x70F) != 0) {
                f13 = f0;
                f14 = f1;
                f15 = f2;
                goto L_2016388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x70F) = x25;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            L_2016388:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2016398;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2016398:
            if (sqrt(((f15 * f15) + ((f13 * f13) + (f14 * f14)))) <= *(0x2ADDC54)) goto L_20163CC;
            goto L_20163F0;
            L_20163CC:
            if (MEM8(x23 + 0x66F) != 0) goto L_20163E0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x66F) = x25;
            L_20163E0:
            L_20163F0:
            t6 = UnityEngine.Quaternion.LookRotation(0);
            if (min(abs(((f12 * f3) + ((f11 * f2) + ((f9 * f0) + (f10 * f1))))), ?) > f8) {
                f1 = 0;
                x0 = t6;
                goto L_201643C;
            }
            t7 = acosf(min(abs(((f12 * f3) + ((f11 * f2) + ((f9 * f0) + (f10 * f1))))), ?));
            f1 = ((t7 + t7) * *(0x2ADDC48));
            L_201643C:
            if (abs(f1) >= 0) goto L_201633C;
            x19 = 1;
            x20 = 5;
            goto L_2016460;
            L_2016458:
            x19 = 0;
            x20 = 2;
            L_2016460:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            L_201646C:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_2016478:
            return x0;
            L_20164A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20164A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20164A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20164C4;
            L_20164C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20164F8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_2016500;
            }
            x19 = 0;
            x20 = MEM64(t8);
            goto L_201646C;
            L_20164F8:
            x20 = 0;
            goto L_201650C;
            L_2016500:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_201650C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_2016524;
            _Unwind_Resume(x19);
            L_2016524:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20160E8 Offset: 0x20160E8
        private static bool CanGroupStationsTypesTogether(UnitClass unitClass1, UnitClass unitClass2)
        {
            if (unitClass1 == 0) {
                x0 = unitClass1;
                x1 = unitClass2;
                goto L_201618C;
            }
            if (MEM32(unitClass1 + 0x38) > 15) {
                x0 = 1;
                x8 = MEM32(unitClass1 + 0x38);
                goto L_2016124;
            }
            if (MEM32(unitClass1 + 0x38) == 1) {
                x0 = 1;
                goto L_2016148;
            }
            if (MEM32(unitClass1 + 0x38) == 2) {
                x0 = 1;
                goto L_2016164;
            }
            if (MEM32(unitClass1 + 0x38) != 8) {
                x0 = 1;
                goto L_2016184;
            }
            if (unitClass2 == 0) {
                x0 = 1;
                goto L_201618C;
            }
            x8 = 8;
            goto L_2016178;
            L_2016124:
            if (x8 == 0x10) goto L_2016154;
            if (x8 == 0x20) goto L_2016170;
            if (x8 != 0x800) goto L_2016184;
            if (unitClass2 == 0) goto L_201618C;
            x8 = 0x800;
            goto L_2016178;
            L_2016148:
            if (unitClass2 == 0) goto L_201618C;
            x8 = 1;
            goto L_2016178;
            L_2016154:
            if (unitClass2 == 0) goto L_201618C;
            goto L_2016180;
            L_2016164:
            if (unitClass2 == 0) goto L_201618C;
            x8 = 2;
            goto L_2016178;
            L_2016170:
            if (unitClass2 == 0) goto L_201618C;
            x8 = 0x20;
            L_2016178:
            L_2016180:
            x0 = (MEM32(unitClass2 + 0x38) != x8 ? 1 : 0);
            L_2016184:
            return x0;
            L_201618C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016530 Offset: 0x2016530
        private static Unit GetBestStationToDefend(Faction faction)
        {
            if ((*(0x3B0B48F) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20165B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Unit, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<GetBestStationToDefend>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<GetBestStationToDefend>b__24_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            *(0x3B0B48F) = 1;
            L_20165B4:
            if (faction == 0) goto L_2016738;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_2016728;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c);
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
                goto L_20165EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c);
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            L_20165EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2016654;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_2016610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_2016610:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2016738;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<GetBestStationToDefend>b__24_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2016654:
            t2 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_2016688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_2016688:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20166F4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, float>));
                goto L_20166B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<Unit, float>));
            x8 = MEM64(x22);
            L_20166B0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2016738;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<GetBestStationToDefend>b__24_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_20166F4:
            System.Linq.Enumerable.OrderBy<object, float>(x19, x20);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_2016728:
            return x0;
            L_2016738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2015EE8 Offset: 0x2015EE8
        private static Unit GetBestStationToDefendInSector(Faction faction, Sector sector)
        {
            if ((*(0x3B0B490) & 1) != 0) {
                x1 = sector;
                x19 = faction;
                x20 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass25_0));
                goto L_2015F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Unit, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<GetBestStationToDefendInSector>b__25_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass25_0.<GetBestStationToDefendInSector>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass25_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            *(0x3B0B490) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass25_0));
            L_2015F84:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20160E4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sector);
            if (faction == 0) goto L_20160E4;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_20160D4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_20160E4;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass25_0.<GetBestStationToDefendInSector>b__0()));
            t2 = System.Linq.Enumerable.Where<object>(t1, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c) + 0xE0) != 0) {
                x19 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c);
                goto L_2016034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            x19 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c);
            L_2016034:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_20160A0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, float>));
                goto L_201605C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<Unit, float>));
            x8 = MEM64(x22);
            L_201605C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20160E4;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<GetBestStationToDefendInSector>b__25_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_20160A0:
            System.Linq.Enumerable.OrderBy<object, float>(x19, x20);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_20160D4:
            return x0;
            L_20160E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016744 Offset: 0x2016744
        private static float GetStationToDefendPriority(Unit unit)
        {
            if ((*(0x3B0B491) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2016774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B491) = 1;
            L_2016774:
            if (unit == 0) goto L_20167D8;
            if (MEM64(unit + 0xE0) == 0) goto L_20167D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x20 = MEM32(MEM64(unit + 0xE0) + 0x38);
                goto L_201679C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x20 = MEM32(MEM64(unit + 0xE0) + 0x38);
            L_201679C:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetStationPurposeDefensePriority(x20);
            t2 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetDefensiveTurretCountAroundUnit(unit, x1);
            return t2;
            L_20167D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20167DC Offset: 0x20167DC
        public static float GetStationPurposeDefensePriority(StationPurpose stationPurpose)
        {
            if (stationPurpose > 0x40) {
                x0 = stationPurpose;
                goto L_2016808;
            }
            if (stationPurpose > 8) goto L_2016828;
            if ((stationPurpose - 1) >= 8) goto L_201685C;
            return stationPurpose;
            L_2016808:
            if (stationPurpose > 0x400) goto L_2016848;
            f0 = (stationPurpose == 0x400 ? ? : ?);
            f1 = ?;
            goto L_2016840;
            L_2016828:
            f0 = (stationPurpose == 0x40 ? ? : ?);
            f1 = ?;
            L_2016840:
            return stationPurpose;
            L_2016848:
            if (stationPurpose == 0x800) goto L_2016860;
            if (stationPurpose == 1) goto L_2016860;
            L_201685C:
            L_2016860:
            return stationPurpose;
        }

        // RVA: 0x2013424 Offset: 0x2013424
        public static bool CanBuildStationInSector(UnitClass unitClass, Faction faction, Sector sector)
        {
            if ((*(0x3B0B492) & 1) != 0) {
                x0 = unitClass;
                x1 = faction;
                x19 = sector;
                x2 = sector;
                x20 = faction;
                x21 = unitClass;
                goto L_20134CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<SectorNeighbour>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorNeighbour, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<CanBuildStationInSector>b__28_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B492) = 1;
            L_20134CC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_20137B0;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_20137B0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x228))(MEM64(faction + 0x1A0), sector, unitClass, MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x230), x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2013778;
            if (unitClass == 0) {
                x0 = t1;
                goto L_20137B0;
            }
            if (MEM32(unitClass + 0x38) <= 2) {
                x0 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                x8 = MEM32(unitClass + 0x38);
                goto L_2013568;
            }
            if (MEM32(unitClass + 0x38) == 0x40) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_201362C;
            }
            if (MEM32(unitClass + 0x38) != 0x400) goto L_2013624;
            if (sector == 0) {
                x0 = t1;
                goto L_20137B0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x110);
                goto L_201353C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(sector + 0x110);
            L_201353C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) != 0) goto L_2013778;
            t3 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, 0x400);
            goto L_20136C4;
            L_2013568:
            if (x8 == 1) goto L_20136A4;
            if (x8 != 2) goto L_2013624;
            if (sector == 0) goto L_20137B0;
            if (MEM8(sector + 0x118) == 0) goto L_2013778;
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t4 == 0) goto L_2013624;
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            L_20135CC:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2013794;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20135F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20135F0:
            t7 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20135CC;
            }
            if (sector == 0) {
                x0 = t7;
                goto L_20137B4;
            }
            if (MEM64(sector + 0xE0) == 0) {
                x0 = t7;
                goto L_20137B8;
            }
            if (MEM32(MEM64(sector + 0xE0) + 0x38) != 2) {
                x0 = t7;
                goto L_20135CC;
            }
            x0 = t7;
            x19 = 0x13;
            goto L_2013798;
            L_2013624:
            x0 = 1;
            goto L_201377C;
            L_201362C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) goto L_2013644;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_2013644:
            t8 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetBestStationToDefend(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                goto L_2013664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            L_2013664:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_2013778;
            if (x20 == 0) {
                x0 = t9;
                goto L_20137B0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0x20);
                goto L_2013690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x20 + 0x20);
            L_2013690:
            t10 = UnityEngine.Object.op_Equality(x20, x19);
            x0 = t10;
            goto L_201377C;
            L_20136A4:
            if (x19 == 0) goto L_20137B0;
            if (MEM8(x19 + 0x11A) == 0) goto L_20136CC;
            L_20136B0:
            t11 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(x19, 1);
            L_20136C4:
            x0 = (t11 < 4 ? 1 : 0);
            goto L_201377C;
            L_20136CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c);
                x20 = MEM64(x19 + 0xB8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
                goto L_20136EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c);
            x20 = MEM64(x19 + 0xB8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c));
            L_20136EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_2013754;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SectorNeighbour, bool>));
                goto L_2013710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SectorNeighbour, bool>));
            L_2013710:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20137B0;
            System.Func<SectorNeighbour, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c.<CanBuildStationInSector>b__28_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_2013754:
            t12 = System.Linq.Enumerable.Any<SectorNeighbour>(x20, x21);
            if ((t12 & 1) == 0) goto L_2013778;
            if (MEM8(x19 + 0x118) == 0) goto L_20136B0;
            L_2013778:
            x0 = 0;
            L_201377C:
            return (x0 & 1);
            L_2013794:
            x19 = 0x10;
            L_2013798:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20137A4:
            x0 = (x19 != 0x13 ? 1 : 0);
            goto L_201377C;
            L_20137B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20137B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20137B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20137CC;
            L_20137CC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2013800;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) != 0) {
                x20 = MEM64(t13);
                goto L_2013808;
            }
            x19 = 0;
            goto L_20137A4;
            L_2013800:
            x20 = 0;
            goto L_2013814;
            L_2013808:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2013814:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_201382C;
            _Unwind_Resume(x19);
            L_201382C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2016864 Offset: 0x2016864
        private static float GetFactionStationPriority(Faction faction, UnitClass unitClass, Sector sector)
        {
            if ((*(0x3B0B493) & 1) != 0) {
                x0 = faction;
                x1 = unitClass;
                x19 = faction;
                x2 = sector;
                x20 = unitClass;
                x21 = sector;
                goto L_20168B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B493) = 1;
            L_20168B8:
            if (unitClass == 0) goto L_2016AE8;
            if (MEM32(unitClass + 0x38) != 0x40) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_201695C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20168E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20168E8:
            t1 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetBestStationToDefendInSector(faction, sector);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_201690C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_201690C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_201695C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2016930;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2016930:
            t3 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetDefensiveTurretCountAroundUnit(x21, x1);
            t4 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetPreferredDefensiveTurretsCount(faction, x1);
            f8 = (float)(((t4 - t3) & ~ (t4 - t3)));
            x0 = t4;
            goto L_2016AC8;
            L_201695C:
            t5 = UnityEngine.Random.get_value();
            if (faction == 0) goto L_2016AE8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f8 = ?;
                f9 = (t5 * ?);
                x21 = MEM64(faction + 0x1A0);
                goto L_2016988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f8 = ?;
            f9 = (t5 * ?);
            x21 = MEM64(faction + 0x1A0);
            L_2016988:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                f9 = (f9 + f8);
                goto L_20169BC;
            }
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_2016AE8;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x1E8))(MEM64(faction + 0x1A0), x20, MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x1F0), x3, x4, x5, x6, x7);
            f9 = ((f9 + f8) + f0);
            L_20169BC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = MEM32(x20 + 0x38);
                goto L_20169D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = MEM32(x20 + 0x38);
            L_20169D8:
            t8 = Pixelfactor.IP.Engine.FactionExtensions.GetCountOfStationPurpose(faction, x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = (t8 == 0 ? (f9 + f8) : f9);
                x0 = MEM64(x22);
                x21 = MEM32(x20 + 0x38);
                x8 = t8;
                goto L_2016A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = (t8 == 0 ? (f9 + f8) : f9);
            x21 = MEM32(x20 + 0x38);
            L_2016A0C:
            if (x21 > 0x10) goto L_2016A38;
            if ((x21 - 1) < 2) goto L_2016A30;
            if (x21 == 8) goto L_2016A30;
            if (x21 != 0x10) goto L_2016AE0;
            L_2016A30:
            x23 = 1;
            goto L_2016A40;
            L_2016A38:
            x23 = (x21 == 0x800 ? 1 : 0);
            L_2016A40:
            t9 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetFactionTypeCountOfUnitClass(x0, x20, MEM32(faction + 0x1B4));
            if (MEM32(x20 + 0x38) != 4) {
                f8 = (t9 < x23 ? (f8 + 0x42c80000) : f8);
                x0 = t9;
                x21 = t9;
                goto L_2016AA0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = (t9 < x23 ? (f8 + 0x42c80000) : f8);
                x0 = MEM64(x22);
                x21 = t9;
                x22 = MEM32(faction + 0x1B4);
                goto L_2016A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = (t9 < x23 ? (f8 + 0x42c80000) : f8);
            x21 = t9;
            x22 = MEM32(faction + 0x1B4);
            L_2016A84:
            t10 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetFactionTypeCountOfUnitClass(x0, x20, x22);
            f8 = (f8 + ((float)(t10) * ?));
            x0 = t10;
            L_2016AA0:
            if (x21 != 0) goto L_2016AC8;
            if (MEM32(faction + 0x1B4) != 1) goto L_2016AC8;
            goto L_2016ACC;
            L_2016AC8:
            L_2016ACC:
            return x0;
            L_2016AE0:
            x23 = 0;
            goto L_2016A40;
            L_2016AE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016AEC Offset: 0x2016AEC
        private static int GetPreferredDefensiveTurretsCount(Faction faction, UnitClass unitClass)
        {
            if (faction == 0) {
                x0 = faction;
                x1 = unitClass;
                goto L_2016BEC;
            }
            if (MEM64(faction + 0x110) == 0) goto L_2016BEC;
            if (*(0x3B06C10) != 0) {
                f8 = ((? - MEM32(MEM64(faction + 0x110) + 0x58)) * MEM32(MEM64(faction + 0x110) + 0x60));
                f9 = ?;
                goto L_2016B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = ((? - MEM32(MEM64(faction + 0x110) + 0x58)) * MEM32(MEM64(faction + 0x110) + 0x60));
            f9 = ?;
            L_2016B3C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_2016B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_2016B58:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_2016B88;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_2016BB0;
            }
            f0 = local_8;
            f1 = ?;
            goto L_2016B9C;
            L_2016B88:
            if (f0 != ?) {
                f1 = ?;
                goto L_2016BBC;
            }
            f0 = local_8;
            f1 = ?;
            L_2016B9C:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_2016BC4;
            L_2016BB0:
            f0 = ((int)((f8 + f1)));
            goto L_2016BC4;
            L_2016BBC:
            f0 = ((int)((f8 + f1)));
            L_2016BC4:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_2016BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016CBC Offset: 0x2016CBC
        public static bool CanFactionHaveStation(Faction faction, UnitClass unitClass, Nullable<int> availableCredits, bool considerShipRatio)
        {
            local_8 = availableCredits;
            if ((*(0x3B0B494) & 1) != 0) {
                x0 = faction;
                x1 = unitClass;
                x19 = faction;
                x2 = availableCredits;
                x20 = considerShipRatio;
                x21 = unitClass;
                x22 = availableCredits;
                x3 = considerShipRatio;
                goto L_2016D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B494) = 1;
            L_2016D30:
            if (faction == 0) goto L_2016EE4;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t1 & 1) != 0) goto L_2016ECC;
            if (unitClass == 0) {
                x0 = t1;
                goto L_2016EE4;
            }
            if (MEM32(unitClass + 0x38) == 0x400) goto L_2016ECC;
            if ((availableCredits & 0xff) == 0) goto L_2016D84;
            t2 = System.Nullable<int>.get_Value((sp + 8));
            if ((t2 - MEM32(unitClass + 0x34)) < MEM32(unitClass + 0xC0)) goto L_2016ECC;
            L_2016D84:
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_2016EE4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x308))(MEM64(faction + 0x1A0), unitClass, MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x310), x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_2016ECC;
            if (MEM8(unitClass + 0x30) != 0) goto L_2016DB4;
            if (MEM8(faction + 0x1F1) == 0) goto L_2016ECC;
            L_2016DB4:
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_2016EE4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x318))(MEM64(faction + 0x1A0), unitClass, MEM64(MEM64(MEM64(faction + 0x1A0)) + 0x320), x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_2016ED0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x22 = t4;
                x23 = MEM32(unitClass + 0x38);
                goto L_2016DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x22 = t4;
            x23 = MEM32(unitClass + 0x38);
            L_2016DF4:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.GetCountOfStationPurpose(faction, x23);
            if (t5 >= x22) goto L_2016ECC;
            if (MEM32(unitClass + 0x38) != 0x40) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2016EA4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
                goto L_2016E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_2016E38:
            t6 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetBestStationToDefend(faction);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t6;
                goto L_2016E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t6;
            L_2016E58:
            t7 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t7 & 1) != 0) goto L_2016ECC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2016E7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2016E7C:
            t8 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetDefensiveTurretCountAroundUnit(x20, x1);
            t9 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetPreferredDefensiveTurretsCount(faction, x1);
            if (t8 <= t9) goto L_2016EC4;
            goto L_2016ECC;
            L_2016EA4:
            if ((x20 & 1) == 0) goto L_2016EC4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2016EB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2016EB8:
            t10 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.DoesStationTypeSatisfyShipRatio(faction);
            if ((t10 & 1) == 0) goto L_2016ECC;
            L_2016EC4:
            x0 = 1;
            goto L_2016ED0;
            L_2016ECC:
            x0 = 0;
            L_2016ED0:
            return x0;
            L_2016EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016EE8 Offset: 0x2016EE8
        private static bool DoesStationTypeSatisfyShipRatio(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_2016F70;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(faction, 1);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetValidNonMinorStationCount(faction);
            if (MEM64(faction + 0x110) == 0) {
                x0 = t2;
                goto L_2016F70;
            }
            if (t2 == 0) goto L_2016F60;
            x0 = (((MEM32(MEM64(faction + 0x110) + 0x5C) >= 0 ? ((min(MEM32(MEM64(faction + 0x110) + 0x5C), ?) * -0x3e640000) + ?) : ?) * (float)(t2)) < 0 ? 1 : 0);
            goto L_2016F64;
            L_2016F60:
            x0 = 1;
            L_2016F64:
            return x0;
            L_2016F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20141DC Offset: 0x20141DC
        private static void GetPossibleStationsToBuild(EngineASX engine, Faction faction, Nullable<StationPurpose> stationPurposeFilter, Nullable<int> availableCredits, PriorityQueue<WorldStationSeeder.StationBuild, float> stationPriorityQueue, bool considerShipRatio, int maxBuildDistanceFromHomeSector)
        {
            local_c = maxBuildDistanceFromHomeSector;
            local_0 = stationPriorityQueue;
            if ((*(0x3B0B495) & 1) != 0) {
                x1 = faction;
                x19 = stationPurposeFilter;
                x2 = stationPurposeFilter;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass34_0));
                x22 = availableCredits;
                x23 = faction;
                x24 = considerShipRatio;
                x25 = engine;
                x3 = availableCredits;
                x4 = stationPriorityQueue;
                x5 = considerShipRatio;
                x6 = maxBuildDistanceFromHomeSector;
                goto L_20142E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.StationBuild));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass34_0.<GetPossibleStationsToBuild>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass34_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B495) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass34_0));
            L_20142E0:
            local_10 = 0;
            local_18 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2014714;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = engine;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), engine);
            MEM64((x0 + 0x10) + 0x8) = stationPurposeFilter;
            if (MEM64((x0 + 0x10)) == 0) goto L_2014714;
            if (MEM64(x0 + 0x20) != 0) {
                x19 = MEM64(MEM64((x0 + 0x10)) + 0x618);
                x25 = MEM64(x0 + 0x20);
                goto L_201436C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) {
                x19 = MEM64(MEM64((x0 + 0x10)) + 0x618);
                goto L_2014714;
            }
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.<>c__DisplayClass34_0.<GetPossibleStationsToBuild>b__0()));
            MEM64(x0 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x0);
            x19 = MEM64(MEM64((x0 + 0x10)) + 0x618);
            x25 = x0;
            L_201436C:
            t1 = System.Linq.Enumerable.Where<object>(x19, x25);
            if (t1 == 0) {
                x0 = t1;
                goto L_2014714;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x19 = t1;
                goto L_20143C4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_20143AC:
            if (MEM64(x10 - 0x8) == x1) goto L_20143D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20143AC;
            }
            L_20143C4:
            il2cpp_helper_0xB00148(x19);
            goto L_20143E0;
            L_20143D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20143E0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_2014720;
            }
            f8 = *(0x2B4232C);
            x0 = t2;
            x19 = t2;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x24 = (considerShipRatio & 1);
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            L_2014420:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_2014450;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2014438:
            if (MEM64(x10 - 0x8) == x1) goto L_2014460;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2014438;
            }
            L_2014450:
            il2cpp_helper_0xB00148(x19);
            goto L_201446C;
            L_2014460:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201446C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2014680;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_20144AC;
            }
            x0 = t3;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2014494:
            if (MEM64(x10 - 0x8) == x1) goto L_20144BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2014494;
            }
            L_20144AC:
            il2cpp_helper_0xB00148(x19);
            goto L_20144C8;
            L_20144BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20144C8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x25 = t4;
                goto L_20144E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x25 = t4;
            L_20144E8:
            t5 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.CanFactionHaveStation(faction, x25, availableCredits, x24);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2014420;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2014510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2014510:
            t6 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetBestSectorForNewStation(x0, faction, x25, maxBuildDistanceFromHomeSector);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x26 = t6;
                goto L_2014534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x26 = t6;
            L_2014534:
            t7 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2014420;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2014558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2014558:
            t8 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationSectorPosition(x25, x26, faction);
            local_10 = t8;
            local_18 = x1;
            if ((t8 & 0xff) == 0) {
                x0 = t8;
                goto L_2014420;
            }
            System.Nullable<Vector3>.get_Value((sp + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_20145A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_20145A4:
            t9 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.HostileStationsWithinDistanceOfSectorPosition(faction, x26, x2, x3);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_2014420;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20145D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20145D4:
            t10 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetFactionStationPriority(faction, x25, x26);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.StationBuild));
            if (x0 == 0) goto L_2014718;
            System.Object.ctor(x0);
            MEM64(x0 + 0x30) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), faction);
            System.Nullable<Vector3>.get_Value((sp + 0x10));
            MEM64(x0 + 0x10) = x26;
            MEM64((x0 + 0x10) + 0x8) = f0;
            MEM64((x0 + 0x10) + 0x10) = f1;
            MEM32((x0 + 0x10) + 0x10) = f2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x26);
            MEM64(x0 + 0x28) = x25;
            MEM32((x0 + 0x28) + 0x10) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x25);
            if (stationPriorityQueue == 0) {
                x0 = stationPriorityQueue;
                goto L_201471C;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(stationPriorityQueue, x0, methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>.Enqueue()));
            goto L_2014420;
            L_2014680:
            x21 = 0;
            L_2014684:
            if (x19 == 0) goto L_20146E8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20146C0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20146A8:
            if (MEM64(x10 - 0x8) == x1) goto L_20146D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20146A8;
            }
            L_20146C0:
            il2cpp_helper_0xB00148(x19);
            goto L_20146DC;
            L_20146D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20146DC:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20146E8:
            if (x21 != 0) goto L_2014724;
            return;
            L_2014714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2014718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201471C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2014720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2014724:
            il2cpp_helper_0xAF5570(x21);
            goto L_2014788;
            L_2014788:
            if (x1 != 1) {
                x20 = x0;
                goto L_20147A8;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            x0 = t13;
            x21 = MEM64(t12);
            goto L_2014684;
            L_20147A8:
            if (x19 == 0) {
                x21 = 0;
                goto L_2014810;
            }
            x21 = 0;
            L_20147B0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20147E8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20147D0:
            if (MEM64(x10 - 0x8) == x1) goto L_20147F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20147D0;
            }
            L_20147E8:
            il2cpp_helper_0xB00148(x19);
            goto L_2014804;
            L_20147F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2014804:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2014810:
            if (x21 != 0) goto L_201481C;
            _Unwind_Resume(x20);
            L_201481C:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_20147B0;
            }
            x20 = x0;
            goto L_2014810;
        }

        // RVA: 0x2016F7C Offset: 0x2016F7C
        private static bool HostileStationsWithinDistanceOfSectorPosition(Faction faction, Sector sector, Vector3 sectorPosition, float distance = 1500)
        {
            if ((*(0x3B0B496) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = faction;
                x1 = sector;
                x19 = faction;
                x2 = sectorPosition;
                x20 = sector;
                x3 = distance;
                goto L_201700C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B496) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_201700C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_20171C4;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_201718C;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(typeof(System.Math));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b06000;
            x27 = 1;
            L_2017078:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_201716C;
            }
            if (0x3b0b000 == 0) {
                x0 = t3;
                goto L_20171B8;
            }
            if (*(0x3B0B030) == 0) {
                x0 = t3;
                goto L_2017078;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                x22 = *(0x3B0B0A8);
                goto L_20170AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0b000;
            x22 = *(0x3B0B0A8);
            L_20170AC:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2017078;
            }
            if (faction == 0) {
                x0 = t4;
                goto L_20171BC;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_20171C0;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(faction + 0xA0), x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2017078;
            }
            t6 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(x21, faction);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2017078;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x26 + 0x710) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = f2;
                goto L_2017124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x710) = x27;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            L_2017124:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2017134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2017134:
            if (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) >= 0) goto L_2017078;
            x19 = 1;
            x20 = 5;
            goto L_2017174;
            L_201716C:
            x19 = 0;
            x20 = 2;
            L_2017174:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_2017180:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_201718C:
            return x0;
            L_20171B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20171BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20171C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20171C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20171EC;
            L_20171EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2017220;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_2017228;
            }
            x19 = 0;
            x20 = MEM64(t8);
            goto L_2017180;
            L_2017220:
            x20 = 0;
            goto L_2017234;
            L_2017228:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2017234:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_201724C;
            _Unwind_Resume(x19);
            L_201724C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2017260 Offset: 0x2017260
        public static bool CanBuildStation(EngineASX engine, Nullable<StationPurpose> stationPurposeFilter, UnitClass unitClass)
        {
            local_8 = stationPurposeFilter;
            if ((*(0x3B0B497) & 1) != 0) {
                x0 = engine;
                x1 = stationPurposeFilter;
                x19 = unitClass;
                x2 = unitClass;
                x20 = stationPurposeFilter;
                goto L_20172A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<StationPurpose>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<StationPurpose>.get_Value()));
            *(0x3B0B497) = 1;
            L_20172A4:
            if (unitClass == 0) goto L_2017320;
            if (MEM8(unitClass + 0xA8) == 0) goto L_20172C4;
            if (MEM8(unitClass + 0xAB) == 0) goto L_20172C4;
            if (MEM32(unitClass + 0x38) != 0x400) {
                x8 = MEM32(unitClass + 0x38);
                goto L_20172D8;
            }
            L_20172C4:
            x0 = 0;
            L_20172C8:
            return x0;
            L_20172D8:
            if (x8 == 0) {
                x0 = 0;
                goto L_20172C8;
            }
            if (MEM32(unitClass + 0xE0) != 2) {
                x0 = 0;
                goto L_20172C8;
            }
            if ((stationPurposeFilter & 0xff) == 0) goto L_2017318;
            t1 = System.Nullable<Int32Enum>.get_Value((sp + 8));
            x0 = ((MEM32(unitClass + 0x38) & t1) != 0 ? 1 : 0);
            goto L_20172C8;
            L_2017318:
            x0 = 1;
            goto L_20172C8;
            L_2017320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2016C30 Offset: 0x2016C30
        private static int GetFactionTypeCountOfUnitClass(EngineASX engine, UnitClass unitClass, FactionType factionType)
        {
            if ((*(0x3B0B498) & 1) != 0) {
                x0 = engine;
                x1 = unitClass;
                x19 = factionType;
                x2 = factionType;
                x20 = unitClass;
                goto L_2016C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B498) = 1;
            L_2016C60:
            if (unitClass == 0) goto L_2016CB8;
            if (MEM32(unitClass + 0x38) != 4) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder);
                x21 = MEM32(unitClass + 0x38);
                x8 = MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0);
                goto L_2016C9C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) goto L_2016C88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            L_2016C88:
            return Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetFactionTypeCountOfUnitClass(unitClass, factionType); // tail call
            L_2016C9C:
            if (x8 != 0) goto L_2016CA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2016CA4:
            return Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetFactionTypeCountOfStationPurpose(x21, factionType); // tail call
            L_2016CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2017554 Offset: 0x2017554
        public static int GetFactionTypeCountOfUnitClass(UnitClass unitClass, FactionType factionType)
        {
            if ((*(0x3B0B499) & 1) != 0) {
                x1 = factionType;
                x19 = factionType;
                x20 = unitClass;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20175D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B499) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20175D4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20175EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20175EC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_201760C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_201760C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2017620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2017620:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_201770C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetStationsByClass(MEM64(MEM64(x0 + 0xB8) + 0x10), unitClass);
            if (t1 == 0) goto L_20176E4;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_201767C:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20176D4;
            }
            if (x25 == 0) {
                x0 = t3;
                goto L_2017704;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x25 + 0xA8);
                goto L_20176A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x25 + 0xA8);
            L_20176A8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_201767C;
            }
            if (MEM64(x25 + 0xA8) == 0) {
                x0 = t4;
                goto L_2017708;
            }
            x0 = t4;
            x20 = (MEM32(MEM64(x25 + 0xA8) + 0x1B4) == factionType ? (x20 + 1) : x20);
            goto L_201767C;
            L_20176D4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20176E8;
            L_20176E4:
            x20 = 0;
            L_20176E8:
            return x20;
            L_2017704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2017708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201770C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2017720;
            L_2017720:
            if (x1 != 1) {
                x19 = x0;
                goto L_2017754;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20176E8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2017754:
            x21 = 0;
            goto L_2017760;
            L_2017760:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2017778;
            _Unwind_Resume(x19);
            L_2017778:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2017324 Offset: 0x2017324
        public static int GetFactionTypeCountOfStationPurpose(StationPurpose stationPurpose, FactionType factionType)
        {
            if ((*(0x3B0B49A) & 1) != 0) {
                x1 = factionType;
                x19 = factionType;
                x20 = stationPurpose;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20173A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B49A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20173A4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20173BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20173BC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20173DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20173DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20173F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20173F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20174DC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitsbyStationPurpose(MEM64(MEM64(x0 + 0xB8) + 0x10), stationPurpose);
            if (t1 == 0) goto L_20174B4;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_201744C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20174A4;
            }
            if (x25 == 0) {
                x0 = t3;
                goto L_20174D4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x25 + 0xA8);
                goto L_2017478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x25 + 0xA8);
            L_2017478:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_201744C;
            }
            if (MEM64(x25 + 0xA8) == 0) {
                x0 = t4;
                goto L_20174D8;
            }
            x0 = t4;
            x20 = (MEM32(MEM64(x25 + 0xA8) + 0x1B4) == factionType ? (x20 + 1) : x20);
            goto L_201744C;
            L_20174A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20174B8;
            L_20174B4:
            x20 = 0;
            L_20174B8:
            return x20;
            L_20174D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20174D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20174DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20174F0;
            L_20174F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_2017524;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20174B8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2017524:
            x21 = 0;
            goto L_2017530;
            L_2017530:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2017548;
            _Unwind_Resume(x19);
            L_2017548:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2016BF0 Offset: 0x2016BF0
        public static int GetMinCountOfStationPurpose(EngineASX engine, StationPurpose stationPurpose)
        {
            if (stationPurpose > 0x10) {
                x1 = stationPurpose;
                goto L_2016C1C;
            }
            if ((stationPurpose - 1) < 2) goto L_2016C14;
            if (stationPurpose == 8) goto L_2016C14;
            if (stationPurpose != 0x10) goto L_2016C28;
            L_2016C14:
            return 1;
            L_2016C1C:
            return (stationPurpose == 0x800 ? 1 : 0);
            L_2016C28:
            return 0;
        }

        // RVA: 0x2017784 Offset: 0x2017784
        private static void .cctor()
        {
            if ((*(0x3B0B49B) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>));
                goto L_20177E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0B49B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationBuild, float>));
            L_20177E4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2017874;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x1e);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>));
            if (x0 == 0) goto L_2017874;
            Pixelfactor.IP.PriorityQueue<WorldStationSeeder.StationSpawnSector, float>.ctor(x0, 0x1e);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xB8) + 0x8), x0); // tail call
            return;
            L_2017874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
