// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1970
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionHomeScenePicker
    {
        // ---- Methods ----

        // RVA: 0x20F0C20 Offset: 0x20F0C20
        public static Sector PickFromOwnedUnits(EngineASX engine, Faction faction)
        {
            if ((*(0x3B0BBD8) & 1) != 0) {
                x0 = engine;
                x19 = faction;
                goto L_20F0C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<FactionHomeScenePicker.HomeSectorScore>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<FactionHomeScenePicker.HomeSectorScore, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionHomeScenePicker.HomeSectorScore, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionHomeScenePicker.HomeSectorScore>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c.<PickFromOwnedUnits>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
            *(0x3B0BBD8) = 1;
            L_20F0C8C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetItems(x0, faction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20F0D70;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_20F0D5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c);
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
                goto L_20F0CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c);
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
            L_20F0CC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20F0D2C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<FactionHomeScenePicker.HomeSectorScore, float>));
                goto L_20F0CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<FactionHomeScenePicker.HomeSectorScore, float>));
            L_20F0CE8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20F0D70;
            System.Func<FactionHomeScenePicker.HomeSectorScore, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c.<PickFromOwnedUnits>b__1_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_20F0D2C:
            t2 = System.Linq.Enumerable.OrderByDescending<FactionHomeScenePicker.HomeSectorScore, float>(x19, x20);
            System.Linq.Enumerable.FirstOrDefault<FactionHomeScenePicker.HomeSectorScore>(t2);
            x0 = x1;
            goto L_20F0D60;
            L_20F0D5C:
            x0 = 0;
            L_20F0D60:
            return x0;
            L_20F0D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F0D74 Offset: 0x20F0D74
        private static List<FactionHomeScenePicker.HomeSectorScore> GetItems(EngineASX engine, Faction faction)
        {
            if ((*(0x3B0BBD9) & 1) != 0) {
                x1 = faction;
                x19 = &slot(typeof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>));
                x20 = faction;
                x21 = 0x3b0b000;
                goto L_20F0E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionHomeScenePicker.HomeSectorScore>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBD9) = 1;
            x19 = &slot(typeof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>));
            x21 = 0x3b0b000;
            L_20F0E44:
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_20F117C;
            System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.ctor(x0);
            if (faction == 0) {
                x19 = x0;
                goto L_20F117C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.FindFactionTypeInfo(faction);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t2 == 0) {
                x19 = x0;
                x21 = t1;
                x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
                x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
                x27 = &slot(typeof(UnityEngine.Object));
                x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.TryGetValue()));
                goto L_20F0FE0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_50 = local_8;
            local_60 = local_18;
            x0 = t3;
            x19 = x0;
            x21 = t1;
            x22 = ((sp + 0x30) + 8);
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.TryGetValue()));
            L_20F0EEC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F0FCC;
            }
            if (x23 == 0) {
                x0 = t4;
                goto L_20F1164;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x20);
                goto L_20F0F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(x23 + 0x20);
            L_20F0F18:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20F0EEC;
            }
            if (MEM64(x23 + 0x20) == 0) {
                x0 = t5;
                goto L_20F116C;
            }
            t6 = System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.TryGetValue(x19, MEM32(MEM64(x23 + 0x20) + 0x70), (sp + 0x40));
            if ((t6 & 1) != 0) goto L_20F0F94;
            local_30 = 0;
            local_38 = 0;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            t8 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetHomeSectorScore(MEM64(x23 + 0x20), x21, ((-t7) & 1), faction);
            local_30 = t8;
            local_38 = MEM64(x23 + 0x20);
            IL2CPP_WRITE_BARRIER(x22, MEM64(x23 + 0x20));
            local_40 = t8;
            L_20F0F94:
            t9 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.ScoreStationAsHomeBase(x23, faction);
            local_40 = (f8 + t9);
            if (MEM64(x23 + 0x20) == 0) goto L_20F1168;
            System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.set_Item(x19, MEM32(MEM64(x23 + 0x20) + 0x70), (f8 + t9));
            goto L_20F0EEC;
            L_20F0FCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20F0FE0:
            t10 = System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.get_Count(x19);
            if (t10 != 0) goto L_20F111C;
            t11 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 1);
            if (t11 == 0) goto L_20F111C;
            t12 = System.Collections.Generic.List<object>.GetEnumerator(t11);
            local_50 = local_8;
            local_60 = local_18;
            f8 = ?;
            x0 = t12;
            x22 = ((sp + 0x30) + 8);
            L_20F1034:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20F1108;
            }
            if (MEM64(x23 + 0x20) == 0) {
                x0 = t13;
                goto L_20F1170;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x23 + 0x20) + 0x20);
                x24 = MEM64(x23 + 0x20);
                goto L_20F1060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(MEM64(x23 + 0x20) + 0x20);
            x24 = MEM64(x23 + 0x20);
            L_20F1060:
            t14 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20F1034;
            }
            if (MEM64(x24 + 0x20) == 0) {
                x0 = t14;
                goto L_20F1174;
            }
            t15 = System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.TryGetValue(x19, MEM32(MEM64(x24 + 0x20) + 0x70), (sp + 0x20));
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_20F10DC;
            }
            local_30 = 0;
            local_38 = 0;
            t16 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            t17 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetHomeSectorScore(MEM64(x24 + 0x20), x21, ((-t16) & 1), faction);
            local_30 = t17;
            local_38 = MEM64(x24 + 0x20);
            IL2CPP_WRITE_BARRIER(x22, MEM64(x24 + 0x20));
            local_20 = t17;
            x23 = MEM64(x24 + 0x20);
            L_20F10DC:
            local_20 = (t17 + f8);
            if (MEM64(x24 + 0x20) == 0) goto L_20F1178;
            System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.set_Item(x19, MEM32(MEM64(x24 + 0x20) + 0x70), (t17 + f8));
            goto L_20F1034;
            L_20F1108:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20F111C:
            t18 = System.Collections.Generic.Dictionary<int, FactionHomeScenePicker.HomeSectorScore>.get_Values(x19);
            t19 = System.Linq.Enumerable.ToList<FactionHomeScenePicker.HomeSectorScore>(t18);
            return t19;
            L_20F1164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1168:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F116C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F117C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F11C4;
            L_20F11C4:
            if (x1 != 1) {
                x22 = x0;
                goto L_20F1200;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t20) == 0) goto L_20F111C;
            il2cpp_helper_0xAF5570(MEM64(t20));
            x22 = x0;
            L_20F1200:
            x20 = 0;
            goto L_20F120C;
            L_20F120C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 == 0) goto L_20F129C;
            il2cpp_helper_0xAF5570(x20);
            goto L_20F123C;
            L_20F123C:
            if (x1 != 1) {
                x22 = x0;
                goto L_20F1278;
            }
            t22 = __cxa_begin_catch(x0);
            t23 = __cxa_end_catch(t22);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t22) == 0) {
                x22 = x0;
                x23 = MEM64(t22);
                goto L_20F0FE0;
            }
            il2cpp_helper_0xAF5570(MEM64(t22));
            x22 = x0;
            L_20F1278:
            x23 = 0;
            goto L_20F1284;
            L_20F1284:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x23 != 0) goto L_20F12A4;
            L_20F129C:
            _Unwind_Resume(x22);
            L_20F12A4:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F1A4C Offset: 0x20F1A4C
        private static float ScoreStationAsHomeBase(Unit station, Faction faction)
        {
            if ((*(0x3B0BBDA) & 1) != 0) {
                x0 = station;
                x1 = faction;
                x19 = station;
                x20 = faction;
                goto L_20F1A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BBDA) = 1;
            L_20F1A80:
            if (station == 0) goto L_20F1BC0;
            if (MEM64(station + 0xE0) == 0) goto L_20F1BC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f8 = (MEM32(MEM64(station + 0xE0) + 0x38) == 2 ? 0x42ca0000 : ?);
                goto L_20F1ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f8 = (MEM32(MEM64(station + 0xE0) + 0x38) == 2 ? 0x42ca0000 : ?);
            L_20F1ABC:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(station);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_20F1BAC;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_20F1BC0;
            }
            if (MEM32(faction + 0x1B4) > 3) {
                f8 = (f8 + ?);
                x0 = t1;
                x8 = MEM32(faction + 0x1B4);
                goto L_20F1B18;
            }
            if (MEM32(faction + 0x1B4) == 1) {
                f8 = (f8 + ?);
                x0 = t1;
                goto L_20F1B50;
            }
            if (MEM32(faction + 0x1B4) != 2) {
                f8 = (f8 + ?);
                x0 = t1;
                goto L_20F1BAC;
            }
            if (MEM64(station + 0xE0) == 0) {
                x0 = t1;
                goto L_20F1BC0;
            }
            x0 = t1;
            goto L_20F1BB0;
            L_20F1B18:
            if (x8 == 4) goto L_20F1B70;
            if (x8 != 0x20) goto L_20F1BAC;
            if (MEM64(station + 0xE0) == 0) goto L_20F1BC0;
            if (MEM32(MEM64(station + 0xE0) + 0x38) == 0x10) goto L_20F1B90;
            if (MEM32(MEM64(station + 0xE0) + 0x38) != 8) {
                x8 = MEM32(MEM64(station + 0xE0) + 0x38);
                goto L_20F1B9C;
            }
            f0 = 0x42480000;
            goto L_20F1B94;
            L_20F1B50:
            if (MEM64(station + 0xE0) == 0) goto L_20F1BC0;
            f0 = (f8 + 0x42480000);
            goto L_20F1BA8;
            L_20F1B70:
            if (MEM64(station + 0xE0) == 0) goto L_20F1BC0;
            f0 = (f8 + 0x42c80000);
            goto L_20F1BA8;
            L_20F1B90:
            f0 = ?;
            L_20F1B94:
            f8 = (f8 + f0);
            goto L_20F1BAC;
            L_20F1B9C:
            f0 = (f8 + ?);
            L_20F1BA8:
            f8 = (x8 == 0x20 ? f0 : f8);
            L_20F1BAC:
            L_20F1BB0:
            return x0;
            L_20F1BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F12B0 Offset: 0x20F12B0
        public static bool IsValidSectorForFaction(Sector sector, FactionTypeInfo factionTypeInfo)
        {
            return 1;
        }

        // RVA: 0x20F12B8 Offset: 0x20F12B8
        public static float GetHomeSectorScore(Sector sector, FactionTypeInfo factionTypeInfo, bool isMajorFaction, Faction faction)
        {
            if ((*(0x3B0BBDB) & 1) != 0) {
                x0 = sector;
                x1 = factionTypeInfo;
                x19 = faction;
                x2 = isMajorFaction;
                x20 = sector;
                x21 = 0x3b0b000;
                x22 = isMajorFaction;
                x23 = factionTypeInfo;
                x3 = faction;
                goto L_20F13A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c.<GetHomeSectorScore>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
            *(0x3B0BBDB) = 1;
            x21 = 0x3b0b000;
            L_20F13A0:
            local_20 = f0;
            local_28 = f0;
            if (factionTypeInfo == 0) goto L_20F194C;
            t1 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetSectorPreference(sector, factionTypeInfo);
            t2 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetScoreBasedOnAdjustedSecurityType(sector, factionTypeInfo);
            if (MEM32(factionTypeInfo + 0x7C) <= 0) {
                f8 = (t1 + (t2 * 0x42480000));
                f9 = ?;
                x21 = MEM32(factionTypeInfo + 0x28);
                goto L_20F1440;
            }
            if (sector == 0) {
                f8 = (t1 + (t2 * 0x42480000));
                x21 = MEM32(factionTypeInfo + 0x28);
                goto L_20F194C;
            }
            t3 = Pixelfactor.IP.Engine.Sector.IsSectorAnUncontrolledBorderSector(sector, 0);
            if ((t3 & 1) == 0) {
                f8 = (t1 + (t2 * 0x42480000));
                f9 = ?;
                x0 = t3;
                x21 = MEM32(factionTypeInfo + 0x28);
                goto L_20F1418;
            }
            f8 = ((t1 + (t2 * 0x42480000)) + (MEM32(factionTypeInfo + 0x7C) * 0x428c0000));
            f9 = ?;
            x0 = t3;
            x21 = MEM32(factionTypeInfo + 0x28);
            L_20F1418:
            if (MEM32(factionTypeInfo + 0x28) == 0x40) goto L_20F1440;
            t4 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfNonFreelancerFactionTypeInSector(0x40, sector, faction);
            f8 = (f8 + ((float)(t4) * f9));
            x0 = t4;
            L_20F1440:
            if ((isMajorFaction & 1) == 0) goto L_20F19DC;
            if (x21 <= 0x40) goto L_20F146C;
            if (x21 == 0x80) goto L_20F18A0;
            if (x21 == 0x800) goto L_20F19BC;
            if (x21 != 2) goto L_20F19DC;
            x0 = 0x2000;
            goto L_20F1888;
            L_20F146C:
            if (x21 > 3) {
                f9 = ?;
                goto L_20F1490;
            }
            if (x21 == 1) {
                f9 = ?;
                goto L_20F1884;
            }
            if (x21 != 2) goto L_20F19DC;
            x0 = 2;
            goto L_20F19C0;
            L_20F1490:
            if (x21 == 4) goto L_20F1884;
            if (x21 != 0x40) goto L_20F19DC;
            t5 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfNonFreelancerFactionTypeInSector(0x40, sector, faction);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x22 = t5;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_20F14D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x22 = t5;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_20F14D0:
            Pixelfactor.IP.Engine.SectorFinder.FindSectorsWithinJumpDistanceOfSimple(sector, 3, 0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_20F194C;
            }
            t6 = System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator(MEM64(MEM64(MEM64(x23) + 0xB8)));
            local_20 = local_0;
            local_28 = local_8;
            f10 = ?;
            f11 = ?;
            f8 = (f8 + ((float)(x22) * -0x3de00000));
            x0 = t6;
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            L_20F154C:
            t7 = System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20F18BC;
            }
            if (x23 == 0) {
                x0 = t7;
                goto L_20F1950;
            }
            if (MEM64(x23 + 0x40) == 0) {
                x0 = t7;
                goto L_20F1954;
            }
            if (MEM16(MEM64(MEM64(x23 + 0x40)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x22 = MEM64(x23 + 0x40);
                goto L_20F15A8;
            }
            x0 = t7;
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(MEM64(x23 + 0x40)) + 0xB0) + 8);
            x22 = MEM64(x23 + 0x40);
            x8 = MEM64(MEM64(x23 + 0x40));
            x9 = MEM16(MEM64(MEM64(x23 + 0x40)) + 0x12A);
            L_20F1590:
            if (MEM64(x10 - 0x8) == x1) goto L_20F15B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F1590;
            }
            L_20F15A8:
            il2cpp_helper_0xB00148(x22);
            goto L_20F15C4;
            L_20F15B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F15C4:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_20F1828;
            }
            f12 = (((float)(x24) / f10) + f11);
            x0 = t8;
            x22 = t8;
            L_20F15E4:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_20F1614;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20F15FC:
            if (MEM64(x10 - 0x8) == x1) goto L_20F1624;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F15FC;
            }
            L_20F1614:
            il2cpp_helper_0xB00148(x22);
            goto L_20F1630;
            L_20F1624:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F1630:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20F1798;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20F1670;
            }
            x0 = t9;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20F1658:
            if (MEM64(x10 - 0x8) == x1) goto L_20F1680;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F1658;
            }
            L_20F1670:
            il2cpp_helper_0xB00148(x22);
            goto L_20F168C;
            L_20F1680:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F168C:
            t10 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t10 == 0) {
                x0 = t10;
                x24 = t10;
                goto L_20F1818;
            }
            if (MEM32(t10 + 0x1B4) != 0x40) {
                x0 = t10;
                goto L_20F15E4;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t10;
                goto L_20F16BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t10;
            L_20F16BC:
            t11 = UnityEngine.Object.op_Inequality(x24, faction);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20F15E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c);
                goto L_20F16F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c);
            L_20F16F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F1770;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_20F1718;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c);
            L_20F1718:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) {
                x24 = x0;
                goto L_20F1820;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c.<GetHomeSectorScore>b__5_0()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.<>c) + 0xB8) + 0x10), x0);
            x24 = x0;
            L_20F1770:
            t12 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfFactionTypeInSector(0x40, x23, faction, x24);
            f8 = (f8 + (f12 * ((float)(t12) * f9)));
            x0 = t12;
            goto L_20F15E4;
            L_20F1798:
            if (x22 == 0) {
                x23 = 13;
                x24 = 0;
                goto L_20F1804;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x23 = 13;
                x24 = 0;
                goto L_20F17DC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x23 = 13;
            x24 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_20F17C4:
            if (MEM64(x10 - 0x8) == x1) goto L_20F17EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F17C4;
            }
            L_20F17DC:
            il2cpp_helper_0xB00148(x22);
            goto L_20F17F8;
            L_20F17EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F17F8:
            t13 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t13;
            L_20F1804:
            if (x24 != 0) goto L_20F1958;
            if (x23 == 13) goto L_20F154C;
            if (x23 == 0) goto L_20F154C;
            goto L_20F18BC;
            L_20F1818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F194C;
            L_20F1820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F1950;
            L_20F1828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F1958;
            L_20F1884:
            x0 = x21;
            L_20F1888:
            t14 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfNonFreelancerFactionTypeInSector(x0, sector, faction);
            f0 = ((float)(t14) * f9);
            x0 = t14;
            goto L_20F19D8;
            L_20F18A0:
            t15 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfNonFreelancerFactionTypeInSector(0x80, sector, faction);
            f0 = (float)(t15);
            f1 = ?;
            x0 = t15;
            goto L_20F19D4;
            L_20F18BC:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x20));
            goto L_20F19DC;
            L_20F194C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F1958:
            il2cpp_helper_0xAF5570(x24);
            goto L_20F1984;
            L_20F1984:
            if (x1 != 1) {
                x25 = x0;
                goto L_20F1A0C;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x20));
            if (MEM64(t16) != 0) {
                x22 = MEM64(t16);
                goto L_20F1A14;
            }
            L_20F19BC:
            x0 = x21;
            L_20F19C0:
            t18 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfNonFreelancerFactionTypeInSector(x0, sector, faction);
            f0 = (float)(t18);
            f1 = ?;
            x0 = t18;
            L_20F19D4:
            f0 = (f0 * f1);
            L_20F19D8:
            f8 = (f8 + f0);
            L_20F19DC:
            return x0;
            L_20F1A0C:
            x22 = 0;
            goto L_20F1A20;
            L_20F1A14:
            il2cpp_helper_0xAF5570(x22);
            x25 = x0;
            L_20F1A20:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_20F1A40;
            _Unwind_Resume(x25);
            L_20F1A40:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F1BC4 Offset: 0x20F1BC4
        public static float GetSectorPreference(Sector sector, FactionTypeInfo factionTypeInfo)
        {
            if ((*(0x3B0BBDC) & 1) != 0) {
                x0 = sector;
                x1 = factionTypeInfo;
                x19 = sector;
                x20 = factionTypeInfo;
                goto L_20F1BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBDC) = 1;
            L_20F1BF8:
            if (factionTypeInfo == 0) goto L_20F1D88;
            t1 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetScoreBasedOnAdjustedSecurityType(sector, factionTypeInfo);
            if (MEM32(factionTypeInfo + 0x28) <= 0x40) {
                f8 = ((t1 * 0x42480000) + ?);
                f9 = ?;
                x21 = MEM32(factionTypeInfo + 0x28);
                goto L_20F1C6C;
            }
            if (MEM32(factionTypeInfo + 0x28) == 0x80) {
                f8 = ((t1 * 0x42480000) + ?);
                goto L_20F1D28;
            }
            if (MEM32(factionTypeInfo + 0x28) == 0x400) {
                f8 = ((t1 * 0x42480000) + ?);
                f9 = ?;
                goto L_20F1D44;
            }
            if (MEM32(factionTypeInfo + 0x28) != 0x800) {
                f8 = ((t1 * 0x42480000) + ?);
                goto L_20F1D74;
            }
            if (sector == 0) goto L_20F1D88;
            goto L_20F1D78;
            L_20F1C6C:
            if (x21 > 0x1f) goto L_20F1CA4;
            if (x21 == 2) goto L_20F1D5C;
            if (x21 != 4) goto L_20F1D74;
            if (sector == 0) goto L_20F1D88;
            goto L_20F1D78;
            L_20F1CA4:
            if (x21 == 0x20) goto L_20F1D28;
            if (x21 != 0x40) goto L_20F1D74;
            if (sector == 0) goto L_20F1D88;
            t2 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(sector);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = (f8 + (t2 * f9));
                x20 = MEM64(sector + 0x110);
                goto L_20F1CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = (f8 + (t2 * f9));
            x20 = MEM64(sector + 0x110);
            L_20F1CE8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            t4 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetCountOfNonFreelancerFactionTypeInSector(0x40, sector, 0);
            f8 = (((t3 & 1) != 0 ? (f8 + ?) : f8) + ((float)(t4) * ?));
            x0 = t4;
            goto L_20F1D74;
            L_20F1D28:
            if (sector == 0) goto L_20F1D88;
            f0 = ?;
            x8 = MEM8(sector + 0x118);
            L_20F1D34:
            f8 = (x8 == 0 ? f8 : (f8 + f0));
            goto L_20F1D74;
            L_20F1D44:
            if (sector == 0) goto L_20F1D88;
            if (MEM8(sector + 0x118) != 0) goto L_20F1D70;
            f0 = ?;
            x8 = MEM8(sector + 0x11A);
            goto L_20F1D34;
            L_20F1D5C:
            if (sector == 0) goto L_20F1D88;
            if (MEM8(sector + 0x118) != 0) goto L_20F1D70;
            if (MEM8(sector + 0x11A) == 0) goto L_20F1D74;
            L_20F1D70:
            f8 = (f8 + f9);
            L_20F1D74:
            L_20F1D78:
            return x0;
            L_20F1D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F2174 Offset: 0x20F2174
        public static int GetCountOfFactionTypeInSector(FactionType factionType, Sector sector, Faction excludeFaction, Func<Faction, bool> predicate)
        {
            if ((*(0x3B0BBDD) & 1) != 0) {
                x0 = factionType;
                x1 = sector;
                x19 = sector;
                x2 = excludeFaction;
                x21 = predicate;
                x22 = excludeFaction;
                x23 = factionType;
                x3 = predicate;
                goto L_20F21EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBDD) = 1;
            L_20F21EC:
            if (sector == 0) goto L_20F2440;
            if (MEM64(sector + 0x40) == 0) {
                x19 = MEM64(sector + 0x40);
                goto L_20F2440;
            }
            if (MEM16(MEM64(MEM64(sector + 0x40)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x19 = MEM64(sector + 0x40);
                goto L_20F2230;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(MEM64(sector + 0x40)) + 0xB0) + 8);
            x19 = MEM64(sector + 0x40);
            x8 = MEM64(MEM64(sector + 0x40));
            x9 = MEM16(MEM64(MEM64(sector + 0x40)) + 0x12A);
            L_20F2218:
            if (MEM64(x10 - 0x8) == x1) goto L_20F2240;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F2218;
            }
            L_20F2230:
            il2cpp_helper_0xB00148(x19);
            goto L_20F224C;
            L_20F2240:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F224C:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x25 = &slot(typeof(System.IDisposable));
                goto L_20F2448;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x28 = &slot(typeof(UnityEngine.Object));
            L_20F2284:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_20F22B4;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F229C:
            if (MEM64(x10 - 0x8) == x1) goto L_20F22C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F229C;
            }
            L_20F22B4:
            il2cpp_helper_0xB00148(x19);
            goto L_20F22D0;
            L_20F22C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F22D0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F23B8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20F2310;
            }
            x0 = t2;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F22F8:
            if (MEM64(x10 - 0x8) == x1) goto L_20F2320;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F22F8;
            }
            L_20F2310:
            il2cpp_helper_0xB00148(x19);
            goto L_20F232C;
            L_20F2320:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F232C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t3;
                goto L_20F234C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t3;
            L_20F234C:
            t4 = UnityEngine.Object.op_Inequality(excludeFaction, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F2384;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20F2370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20F2370:
            t5 = UnityEngine.Object.op_Equality(x24, excludeFaction);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20F2284;
            }
            x0 = t5;
            L_20F2384:
            if (x24 == 0) goto L_20F243C;
            if (MEM32(x24 + 0x1B4) != factionType) goto L_20F2284;
            if (predicate == 0) goto L_20F2444;
            t6 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), x24, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            x0 = t6;
            x20 = (x20 + (t6 & 1));
            goto L_20F2284;
            L_20F23B8:
            x21 = 0;
            L_20F23BC:
            if (x19 == 0) goto L_20F2418;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20F23F0;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F23D8:
            if (MEM64(x10 - 0x8) == x1) goto L_20F2400;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F23D8;
            }
            L_20F23F0:
            il2cpp_helper_0xB00148(x19);
            goto L_20F240C;
            L_20F2400:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F240C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20F2418:
            if (x21 != 0) goto L_20F244C;
            return x20;
            L_20F243C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F2440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F2444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F2448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F244C:
            il2cpp_helper_0xAF5570(x21);
            L_20F2458:
            x20 = 0;
            x22 = x0;
            goto L_20F2484;
            L_20F2484:
            if (x1 != 1) goto L_20F24A0;
            t8 = __cxa_begin_catch(x22);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_20F23BC;
            L_20F24A0:
            if (x19 == 0) {
                x21 = 0;
                goto L_20F2500;
            }
            x21 = 0;
            L_20F24A8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20F24D8;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F24C0:
            if (MEM64(x10 - 0x8) == x1) goto L_20F24E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F24C0;
            }
            L_20F24D8:
            il2cpp_helper_0xB00148(x19);
            goto L_20F24F4;
            L_20F24E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F24F4:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20F2500:
            if (x21 != 0) goto L_20F250C;
            _Unwind_Resume(x22);
            L_20F250C:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x22 = x0;
                goto L_20F24A8;
            }
            x22 = x0;
            goto L_20F2500;
        }

        // RVA: 0x20F1DE0 Offset: 0x20F1DE0
        public static int GetCountOfNonFreelancerFactionTypeInSector(FactionType factionType, Sector sector, Faction excludeFaction)
        {
            if ((*(0x3B0BBDE) & 1) != 0) {
                x0 = factionType;
                x1 = sector;
                x19 = sector;
                x2 = excludeFaction;
                x21 = excludeFaction;
                x22 = factionType;
                goto L_20F1E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBDE) = 1;
            L_20F1E50:
            if (sector == 0) goto L_20F2098;
            if (MEM64(sector + 0x40) == 0) {
                x19 = MEM64(sector + 0x40);
                goto L_20F2098;
            }
            if (MEM16(MEM64(MEM64(sector + 0x40)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x19 = MEM64(sector + 0x40);
                goto L_20F1E94;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(MEM64(sector + 0x40)) + 0xB0) + 8);
            x19 = MEM64(sector + 0x40);
            x8 = MEM64(MEM64(sector + 0x40));
            x9 = MEM16(MEM64(MEM64(sector + 0x40)) + 0x12A);
            L_20F1E7C:
            if (MEM64(x10 - 0x8) == x1) goto L_20F1EA4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F1E7C;
            }
            L_20F1E94:
            il2cpp_helper_0xB00148(x19);
            goto L_20F1EB0;
            L_20F1EA4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F1EB0:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x24 = &slot(typeof(System.IDisposable));
                goto L_20F209C;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x27 = &slot(typeof(UnityEngine.Object));
            L_20F1EE8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20F1F18;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F1F00:
            if (MEM64(x10 - 0x8) == x1) goto L_20F1F28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F1F00;
            }
            L_20F1F18:
            il2cpp_helper_0xB00148(x19);
            goto L_20F1F34;
            L_20F1F28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F1F34:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F2014;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_20F1F74;
            }
            x0 = t2;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F1F5C:
            if (MEM64(x10 - 0x8) == x1) goto L_20F1F84;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F1F5C;
            }
            L_20F1F74:
            il2cpp_helper_0xB00148(x19);
            goto L_20F1F90;
            L_20F1F84:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F1F90:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t3;
                goto L_20F1FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t3;
            L_20F1FB0:
            t4 = UnityEngine.Object.op_Inequality(excludeFaction, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F1FE8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20F1FD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20F1FD4:
            t5 = UnityEngine.Object.op_Equality(x23, excludeFaction);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20F1EE8;
            }
            x0 = t5;
            L_20F1FE8:
            if (x23 == 0) goto L_20F2094;
            if (MEM32(x23 + 0x1B4) != factionType) goto L_20F1EE8;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x23);
            x0 = t6;
            x20 = (x20 + ((-t6) & 1));
            goto L_20F1EE8;
            L_20F2014:
            x21 = 0;
            L_20F2018:
            if (x19 == 0) goto L_20F2074;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20F204C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F2034:
            if (MEM64(x10 - 0x8) == x1) goto L_20F205C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F2034;
            }
            L_20F204C:
            il2cpp_helper_0xB00148(x19);
            goto L_20F2068;
            L_20F205C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F2068:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20F2074:
            if (x21 != 0) goto L_20F20A0;
            return x20;
            L_20F2094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F2098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F209C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F20A0:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            x22 = x0;
            goto L_20F20D4;
            L_20F20D4:
            if (x1 != 1) goto L_20F20F0;
            t8 = __cxa_begin_catch(x22);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_20F2018;
            L_20F20F0:
            if (x19 == 0) {
                x21 = 0;
                goto L_20F2150;
            }
            x21 = 0;
            L_20F20F8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20F2128;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20F2110:
            if (MEM64(x10 - 0x8) == x1) goto L_20F2138;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F2110;
            }
            L_20F2128:
            il2cpp_helper_0xB00148(x19);
            goto L_20F2144;
            L_20F2138:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F2144:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20F2150:
            if (x21 != 0) goto L_20F215C;
            _Unwind_Resume(x22);
            L_20F215C:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x22 = x0;
                goto L_20F20F8;
            }
            x22 = x0;
            goto L_20F2150;
        }

        // RVA: 0x20F2524 Offset: 0x20F2524
        public static float GetScoreBasedOnSecurityType(Sector sector, FactionTypeInfo factionTypeInfo)
        {
            if (factionTypeInfo == 0) {
                x0 = sector;
                x1 = factionTypeInfo;
                goto L_20F2574;
            }
            if (MEM32(factionTypeInfo + 0x74) == 2) goto L_20F2554;
            if (MEM32(factionTypeInfo + 0x74) != 1) goto L_20F256C;
            if (sector == 0) goto L_20F2574;
            f0 = MEM32(sector + 0xC0);
            f1 = MEM32(factionTypeInfo + 0x78);
            goto L_20F2568;
            L_20F2554:
            if (sector == 0) goto L_20F2574;
            f0 = (? - MEM32(sector + 0xC0));
            f1 = MEM32(factionTypeInfo + 0x78);
            L_20F2568:
            L_20F256C:
            return sector;
            L_20F2574:
            IL2CPP_THROW_NULL_REFERENCE(sector);
        }

        // RVA: 0x20F1D8C Offset: 0x20F1D8C
        public static float GetScoreBasedOnAdjustedSecurityType(Sector sector, FactionTypeInfo factionTypeInfo)
        {
            if (sector == 0) {
                x0 = sector;
                x1 = factionTypeInfo;
                goto L_20F1DDC;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_AdjustedSecurityLevel(sector);
            if (factionTypeInfo == 0) goto L_20F1DDC;
            if (MEM32(factionTypeInfo + 0x74) == 2) {
                f0 = t1;
                x19 = factionTypeInfo;
                goto L_20F1DC8;
            }
            if (MEM32(factionTypeInfo + 0x74) != 1) {
                f1 = 0;
                goto L_20F1DD0;
            }
            f1 = (t1 * MEM32(factionTypeInfo + 0x78));
            goto L_20F1DD0;
            L_20F1DC8:
            f1 = MEM32(factionTypeInfo + 0x78);
            L_20F1DD0:
            return x0;
            L_20F1DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
