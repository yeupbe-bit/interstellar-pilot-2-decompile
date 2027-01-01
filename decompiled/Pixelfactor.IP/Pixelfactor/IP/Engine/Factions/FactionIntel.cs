// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1979
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionIntel : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<int, double> sectorHostileShipDetectionTimes; // 0x18
        private Dictionary<int, double> sectorHostileStationDetectionTimes; // 0x20
        private HashSet<int> discoveredTraderIds; // 0x28
        private Faction faction; // 0x30
        public HashSet<int> DiscoveredSectorIds; // 0x38
        public HashSet<int> EnteredWormholeIds; // 0x40
        private Dictionary<ulong, FactionIntel.CachedUniversePath> cachedUniversePaths; // 0x48
        private Dictionary<int, FactionIntel.DiscoveredUnitData> discoveredUnits; // 0x50
        private Dictionary<UnitType, HashSet<int>> discoveredUnitsByType; // 0x58
        private Dictionary<int, HashSet<int>> discoveredUnitsBySector; // 0x60

        // ---- Methods ----

        // RVA: 0x20F2664 Offset: 0x20F2664
        public void DiscoverEverythingInSector(Sector sector)
        {
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnitsOfTypeInSector(this, sector, 1);
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnitsOfTypeInSector(this, sector, 2);
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnitsOfTypeInSector(this, sector, 4);
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnitsOfTypeInSector(this, sector, 0x10);
        }

        // RVA: 0x20F26C4 Offset: 0x20F26C4
        public void DiscoverAllUnitsOfTypeInSector(Sector sector, UnitType unitType)
        {
            if ((*(0x3B0BBE0) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x2 = unitType;
                x20 = unitType;
                x21 = sector;
                goto L_20F2724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BBE0) = 1;
            L_20F2724:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_20F27C0;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, unitType);
            if (t1 == 0) goto L_20F27A8;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            L_20F2768:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F279C;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_20F27BC;
            }
            if (*(0x30) == 0) {
                x0 = t3;
                goto L_20F2768;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, 0, 1);
            x0 = t4;
            goto L_20F2768;
            L_20F279C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20F27A8:
            return;
            L_20F27BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F27C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F27CC;
            L_20F27CC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F2800;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_20F27A8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20F2800:
            x20 = 0;
            goto L_20F280C;
            L_20F280C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20F2824;
            _Unwind_Resume(x19);
            L_20F2824:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F2E74 Offset: 0x20F2E74
        public void Clear()
        {
            if ((*(0x3B0BBE1) & 1) != 0) {
                x19 = this;
                goto L_20F2ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0BBE1) = 1;
            L_20F2ED0:
            if (this.discoveredTraderIds == 0) {
                x0 = this.discoveredTraderIds;
                goto L_20F2F70;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.discoveredTraderIds);
            if (this.DiscoveredSectorIds == 0) {
                x0 = this.DiscoveredSectorIds;
                goto L_20F2F70;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.DiscoveredSectorIds);
            if (this.EnteredWormholeIds == 0) {
                x0 = this.EnteredWormholeIds;
                goto L_20F2F70;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.EnteredWormholeIds);
            if (this.cachedUniversePaths == 0) {
                x0 = this.cachedUniversePaths;
                goto L_20F2F70;
            }
            System.Collections.Generic.Dictionary<ulong, object>.Clear(this.cachedUniversePaths);
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F2F70;
            }
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Clear(this.discoveredUnits);
            if (this.discoveredUnitsByType == 0) {
                x0 = this.discoveredUnitsByType;
                goto L_20F2F70;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.Clear(this.discoveredUnitsByType);
            if (this.discoveredUnitsBySector == 0) {
                x0 = this.discoveredUnitsBySector;
                goto L_20F2F70;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.discoveredUnitsBySector); // tail call
            return;
            L_20F2F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F2F74 Offset: 0x20F2F74
        public void DiscoverAllOfFaction(Faction localFaction)
        {
            if ((*(0x3B0BBE2) & 1) != 0) {
                x0 = this;
                x1 = localFaction;
                x19 = this;
                x20 = localFaction;
                x21 = 0x3b0b000;
                goto L_20F2FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBE2) = 1;
            x21 = 0x3b0b000;
            L_20F2FDC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (localFaction == 0) goto L_20F30B8;
            if (MEM64(localFaction + 0x1F8) == 0) {
                x0 = MEM64(localFaction + 0x1F8);
                goto L_20F30B8;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(localFaction + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20F302C:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F3094;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20F3050;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20F3050:
            t3 = UnityEngine.Object.op_Inequality(localFaction, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F302C;
            }
            if (localFaction == 0) {
                x0 = t3;
                goto L_20F30B4;
            }
            if (MEM8(localFaction + 0x30) == 0) {
                x0 = t3;
                goto L_20F302C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(localFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F302C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, localFaction, 1);
            x0 = t5;
            goto L_20F302C;
            L_20F3094:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20F30A0:
            return;
            L_20F30B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F30B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F30D0;
            L_20F30D0:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F3104;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20F30A0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20F3104:
            x20 = 0;
            goto L_20F3110;
            L_20F3110:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20F3128;
            _Unwind_Resume(x19);
            L_20F3128:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F3134 Offset: 0x20F3134
        internal bool HasDiscoveredAnyWormholes()
        {
            if ((*(0x3B0BBE3) & 1) != 0) {
                x19 = this;
                goto L_20F31B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBE3) = 1;
            L_20F31B4:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            if (this.discoveredUnitsByType == 0) {
                x0 = this.discoveredUnitsByType;
                goto L_20F3320;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.discoveredUnitsByType, 8, (sp + 0x38));
            if ((t1 & 1) == 0) goto L_20F32D8;
            if (0 == 0) {
                x0 = 0;
                goto L_20F3320;
            }
            t2 = System.Collections.Generic.HashSet<int>.GetEnumerator(0);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0x3b06000;
            x25 = 1;
            L_20F3234:
            t3 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F32E0;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20F3258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = 0x3b0b000;
            L_20F3258:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20F326C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x25;
            L_20F326C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20F3280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20F3280:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F3318;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_20F32AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_20F32AC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20F3234;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_20F331C;
            }
            if (MEM8(x20 + 0x30) == 0) {
                x0 = t5;
                goto L_20F3234;
            }
            x0 = t5;
            x19 = 1;
            x20 = 5;
            goto L_20F32E8;
            L_20F32D8:
            x0 = 0;
            goto L_20F3300;
            L_20F32E0:
            x19 = 0;
            x20 = 2;
            L_20F32E8:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            L_20F32F4:
            x0 = (x19 & (x20 == 5 ? 1 : 0));
            L_20F3300:
            return x0;
            L_20F3318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F331C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F3320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F3340;
            L_20F3340:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F3374;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_20F337C;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_20F32F4;
            L_20F3374:
            x20 = 0;
            goto L_20F3388;
            L_20F337C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20F3388:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20F33A0;
            _Unwind_Resume(x19);
            L_20F33A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F33AC Offset: 0x20F33AC
        public HashSet<int> GetDiscoveredUnitIdsInSectorIgnoringTimeOfDiscovery(Sector sector)
        {
            if ((*(0x3B0BBE4) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_20F33E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>.TryGetValue()));
            *(0x3B0BBE4) = 1;
            L_20F33E0:
            local_8 = 0;
            if (sector == 0) goto L_20F3424;
            if (this.discoveredUnitsBySector == 0) {
                x0 = this.discoveredUnitsBySector;
                goto L_20F3424;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.discoveredUnitsBySector, MEM32(sector + 0x70), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_20F3424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F3428 Offset: 0x20F3428
        public void GetDiscoveredUnitIdsInSectorNonAlloc(Sector sector, List<Unit> targetCache, Nullable<float> maxAgeOfDiscovery)
        {
            if ((*(0x3B0BBE5) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = maxAgeOfDiscovery;
                x2 = targetCache;
                x20 = targetCache;
                x21 = this;
                x22 = sector;
                x3 = maxAgeOfDiscovery;
                goto L_20F34C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            *(0x3B0BBE5) = 1;
            L_20F34C0:
            local_90 = 0;
            local_98 = 0;
            local_80 = 0;
            local_88 = 0;
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            if (sector == 0) goto L_20F3630;
            if (this.discoveredUnitsBySector == 0) {
                x0 = this.discoveredUnitsBySector;
                goto L_20F3630;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.discoveredUnitsBySector, MEM32(sector + 0x70), (sp + 0x98));
            if ((t1 & 1) == 0) goto L_20F3610;
            if (0 == 0) {
                x0 = 0;
                goto L_20F3630;
            }
            t2 = System.Collections.Generic.HashSet<int>.GetEnumerator(0);
            local_80 = local_8;
            local_90 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            x24 = &slot(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_20F354C:
            t3 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x80));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F3604;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(this, local_18, maxAgeOfDiscovery);
            local_40 = local_8;
            local_48 = local_18;
            local_60 = local_28;
            local_70 = local_38;
            if (local_8 == 0) {
                x0 = t4;
                goto L_20F354C;
            }
            t5 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x40));
            if (targetCache == 0) {
                x0 = t5;
                goto L_20F3628;
            }
            MEM32(targetCache + 0x1C) = (MEM32(targetCache + 0x1C) + 1);
            if (MEM64(targetCache + 0x10) == 0) {
                x0 = t5;
                x1 = local_30;
                goto L_20F362C;
            }
            if (MEM64(targetCache + 0x18) >= MEM32(MEM64(targetCache + 0x10) + 0x18)) {
                x1 = local_30;
                x9 = MEM64(x25);
                goto L_20F35EC;
            }
            MEM32(targetCache + 0x18) = (MEM64(targetCache + 0x18) + 1);
            MEM64((MEM64(targetCache + 0x10) + MEM64(targetCache + 0x18)) + 0x20) = local_30;
            IL2CPP_WRITE_BARRIER(((MEM64(targetCache + 0x10) + MEM64(targetCache + 0x18)) + 0x20), local_30);
            goto L_20F354C;
            L_20F35EC:
            System.Collections.Generic.List<object>.AddWithResize(targetCache, x1);
            goto L_20F354C;
            L_20F3604:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x80));
            L_20F3610:
            return;
            L_20F3628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F362C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F3630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F3644;
            L_20F3644:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F367C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x80));
            if (MEM64(t6) == 0) goto L_20F3610;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20F367C:
            x20 = 0;
            goto L_20F3688;
            L_20F3688:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x80));
            if (x20 != 0) goto L_20F36A0;
            _Unwind_Resume(x19);
            L_20F36A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F39B0 Offset: 0x20F39B0
        public List<Sector> GetCopyOfDiscoveredSectors()
        {
            if ((*(0x3B0BBE6) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Sector>));
                x20 = this;
                goto L_20F3A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBE6) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Sector>));
            L_20F3A54:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_20F3BF8;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.DiscoveredSectorIds == 0) {
                x0 = this.DiscoveredSectorIds;
                x19 = x0;
                goto L_20F3BF8;
            }
            t1 = System.Collections.Generic.HashSet<int>.GetEnumerator(this.DiscoveredSectorIds);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
            x26 = 0x3b06000;
            x27 = 1;
            L_20F3AD8:
            t2 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F3BC4;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_20F3AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = 0x3b0b000;
            L_20F3AFC:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20F3B10;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x27;
            L_20F3B10:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20F3B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20F3B24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F3BF0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(MEM64(MEM64(x0 + 0xB8) + 0x10), x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                goto L_20F3B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            L_20F3B50:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F3AD8;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t4;
                goto L_20F3BF4;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_20F3BA8;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x21);
            goto L_20F3AD8;
            L_20F3BA8:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_20F3AD8;
            L_20F3BC4:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            L_20F3BD0:
            return x19;
            L_20F3BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F3BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F3BF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F3C1C;
            L_20F3C1C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20F3C50;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20F3BD0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_20F3C50:
            x21 = 0;
            goto L_20F3C5C;
            L_20F3C5C:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20F3C74;
            _Unwind_Resume(x20);
            L_20F3C74:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F3C80 Offset: 0x20F3C80
        public void Init(Faction faction)
        {
            this.faction = faction;
            IL2CPP_WRITE_BARRIER((this + 0x30), faction); // tail call
            return;
        }

        // RVA: 0x20F3C88 Offset: 0x20F3C88
        public void DiscoverAllOccupiedScenes()
        {
            if ((*(0x3B0BBE7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20F3CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBE7) = 1;
            L_20F3CF0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20F3DE0;
            if (MEM64(this.faction + 0x1F8) == 0) {
                x0 = MEM64(this.faction + 0x1F8);
                goto L_20F3DE0;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(this.faction + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20F3D44:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F3DB8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20F3D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0b000;
            L_20F3D68:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F3D44;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20F3DDC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                goto L_20F3D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x20);
            L_20F3D94:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F3D44;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(this, MEM64(x20 + 0x20));
            x0 = t5;
            goto L_20F3D44;
            L_20F3DB8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20F3DC4:
            return;
            L_20F3DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F3DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F3DFC;
            L_20F3DFC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F3E30;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20F3DC4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20F3E30:
            x20 = 0;
            goto L_20F3E3C;
            L_20F3E3C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20F3E54;
            _Unwind_Resume(x19);
            L_20F3E54:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F3EBC Offset: 0x20F3EBC
        public Nullable<double> GetScenarioTimeOfDiscovery(Unit unit)
        {
            if ((*(0x3B0BBE8) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20F3EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0BBE8) = 1;
            L_20F3EFC:
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            if (unit == 0) goto L_20F3F68;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F3F68;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue(this.discoveredUnits, MEM32(unit + 0xD8), sp);
            if ((t1 & 1) == 0) goto L_20F3F50;
            local_30 = 0;
            local_38 = 0;
            System.Nullable<double>.ctor((sp + 0x30), methodof(System.Nullable<double>..ctor()));
            goto L_20F3F54;
            L_20F3F50:
            local_30 = 0;
            local_38 = 0;
            L_20F3F54:
            return 0;
            L_20F3F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F3F6C Offset: 0x20F3F6C
        public Nullable<FactionIntel.DiscoveredUnitData> GetDiscoveryData(Unit unit, Nullable<float> maxAgeOfDiscoveredUnit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = maxAgeOfDiscoveredUnit;
                goto L_20F3FB0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(this, MEM32(unit + 0xD8), maxAgeOfDiscoveredUnit);
            MEM64(x8 + 0x30) = local_38;
            MEM64(x8) = local_8;
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8 + 0x18) = local_28;
            return t1;
            L_20F3FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F36AC Offset: 0x20F36AC
        public Nullable<FactionIntel.DiscoveredUnitData> GetDiscoveryData(int unitId, Nullable<float> maxAgeOfDiscoveredUnit)
        {
            local_38 = maxAgeOfDiscoveredUnit;
            if ((*(0x3B0BBE9) & 1) != 0) {
                x1 = unitId;
                x19 = x8;
                x2 = maxAgeOfDiscoveredUnit;
                x20 = this;
                x21 = unitId;
                goto L_20F3750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BBE9) = 1;
            x19 = x8;
            L_20F3750:
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F39AC;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue(this.discoveredUnits, unitId, sp);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20F3984;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = 0x3b0b000;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20F379C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = 0x3b0b000;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20F379C:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) == 0) goto L_20F37E0;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F39AC;
            }
            t3 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Remove(this.discoveredUnits, unitId);
            MEM64(x19) = f0;
            MEM64(x19 + 0x8) = f0;
            MEM64(x19 + 0x20) = f0;
            MEM64(x19 + 0x30) = 0;
            x0 = t3;
            goto L_20F3994;
            L_20F37E0:
            if ((local_20 & 1) != 0) {
                x22 = &slot(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>..ctor()));
                goto L_20F3950;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = &slot(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>..ctor()));
                goto L_20F3804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = &slot(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>..ctor()));
            L_20F3804:
            t4 = UnityEngine.Object.op_Inequality(unitId, 0);
            if ((t4 & 1) == 0) goto L_20F384C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_20F3838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.faction;
            L_20F3838:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsOwnedByFactionOrAlliedTo(unitId, x20);
            if ((t5 & 1) != 0) goto L_20F3950;
            L_20F384C:
            if (maxAgeOfDiscoveredUnit != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b06000;
                goto L_20F38D8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b06000;
                goto L_20F3870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = 0x3b06000;
            L_20F3870:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20F388C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20F388C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20F38A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20F38A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F39AC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_20F39AC;
            }
            if (MEM64(t6 + 0x120) == 0) {
                x0 = t6;
                goto L_20F39AC;
            }
            System.Nullable<float>.ctor((sp + 0x38), methodof(System.Nullable<float>..ctor()));
            L_20F38D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20F38E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20F38E8:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20F3904;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20F3904:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20F3918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20F3918:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F39AC;
            t7 = System.Nullable<float>.get_Value((sp + 0x38));
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - f9) >= 0) goto L_20F3984;
            L_20F3950:
            MEM64(x19 + 0x30) = 0;
            MEM64(x19 + 0x10) = ((int)(t7));
            MEM64(x19 + 0x18) = ((int)(t7));
            MEM64(x19) = ((int)(t7));
            local_40 = f0;
            local_48 = local_8;
            local_60 = local_20;
            System.Nullable<FactionIntel.DiscoveredUnitData>.ctor(x19, (sp + 0x40));
            goto L_20F3994;
            L_20F3984:
            MEM64(x19 + 0x30) = 0;
            MEM64(x19 + 0x10) = f0;
            MEM64(x19 + 0x18) = f0;
            MEM64(x19) = f0;
            L_20F3994:
            return x0;
            L_20F39AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F3FB4 Offset: 0x20F3FB4
        public int get_DiscoveredScenesCount()
        {
            if ((*(0x3B0BBEA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20F3FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0BBEA) = 1;
            L_20F3FE0:
            if (this.DiscoveredSectorIds == 0) goto L_20F3FF8;
            return MEM32(this.DiscoveredSectorIds + 0x20);
            L_20F3FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F3FFC Offset: 0x20F3FFC
        public bool HasWormholeBeenEntered(Wormhole wormhole)
        {
            if ((*(0x3B0BBEB) & 1) != 0) {
                x0 = this;
                x1 = wormhole;
                x19 = this;
                x20 = wormhole;
                goto L_20F402C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BBEB) = 1;
            L_20F402C:
            if (wormhole == 0) goto L_20F405C;
            if (MEM64(wormhole + 0x68) == 0) goto L_20F405C;
            if (this.EnteredWormholeIds == 0) {
                x0 = this.EnteredWormholeIds;
                goto L_20F405C;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.EnteredWormholeIds, MEM32(MEM64(wormhole + 0x68) + 0xD8)); // tail call
            L_20F405C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EFFFC Offset: 0x20EFFFC
        public bool IsSectorDiscovered(Sector sector)
        {
            if ((*(0x3B0BBEC) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_20F002C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BBEC) = 1;
            L_20F002C:
            if (sector == 0) goto L_20F0054;
            if (this.DiscoveredSectorIds == 0) {
                x0 = this.DiscoveredSectorIds;
                goto L_20F0054;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.DiscoveredSectorIds, MEM32(sector + 0x70)); // tail call
            L_20F0054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F3E60 Offset: 0x20F3E60
        public bool DiscoverSector(Sector sector)
        {
            if ((*(0x3B0BBED) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_20F3E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            *(0x3B0BBED) = 1;
            L_20F3E90:
            if (sector == 0) goto L_20F3EB8;
            if (this.DiscoveredSectorIds == 0) {
                x0 = this.DiscoveredSectorIds;
                goto L_20F3EB8;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.DiscoveredSectorIds, MEM32(sector + 0x70)); // tail call
            L_20F3EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4060 Offset: 0x20F4060
        public bool HasUndiscoveredUnitsInScene(Sector sector)
        {
            if ((*(0x3B0BBEE) & 1) != 0) {
                x19 = sector;
                x20 = this;
                x21 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
                goto L_20F409C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            *(0x3B0BBEE) = 1;
            x21 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
            L_20F409C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUndiscoveredUnitsInScene(this, sector);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            return (t2 > 0 ? 1 : 0);
        }

        // RVA: 0x20F4168 Offset: 0x20F4168
        public bool HasDiscoveredUnitsInSceneWhichOtherFactionHasnt(Sector sector, Faction otherFaction)
        {
            if ((*(0x3B0BBEF) & 1) != 0) {
                x19 = otherFaction;
                x20 = sector;
                x21 = this;
                goto L_20F41A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            *(0x3B0BBEF) = 1;
            L_20F41A0:
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitsInSceneWhichOtherFactionHasnt(this, sector, otherFaction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20F41D0;
            }
            return (MEM32(t1 + 0x18) > 0 ? 1 : 0);
            L_20F41D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F41D4 Offset: 0x20F41D4
        public List<Unit> GetDiscoveredUnitsInSceneWhichOtherFactionHasnt(Sector sector, Faction otherFaction)
        {
            if ((*(0x3B0BBF0) & 1) != 0) {
                x1 = sector;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = sector;
                x21 = this;
                x23 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_20F4220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0BBF0) = 1;
            x23 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_20F4220:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20F4260;
            System.Collections.Generic.List<object>.ctor(x0);
            return Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitsInSceneWhichOtherFactionHasntNonAlloc(this, sector, otherFaction, x0); // tail call
            L_20F4260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4264 Offset: 0x20F4264
        public List<Unit> GetDiscoveredUnitsInSceneWhichOtherFactionHasntNonAlloc(Sector sector, Faction otherFaction, List<Unit> list)
        {
            if ((*(0x3B0BBF1) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = list;
                x2 = otherFaction;
                x20 = sector;
                x21 = this;
                x22 = otherFaction;
                x23 = 0x3b0b000;
                x3 = list;
                goto L_20F42D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            *(0x3B0BBF1) = 1;
            x23 = 0x3b0b000;
            L_20F42D8:
            if (otherFaction == 0) goto L_20F4534;
            if (MEM64(otherFaction + 0xA0) == 0) {
                x0 = MEM64(otherFaction + 0xA0);
                goto L_20F4534;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUndiscoveredUnitsInScene(MEM64(otherFaction + 0xA0), sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_20F4534;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x20 = t1;
                goto L_20F432C;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_20F4314:
            if (MEM64(x10 - 0x8) == x1) goto L_20F433C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F4314;
            }
            L_20F432C:
            il2cpp_helper_0xB00148(x20);
            goto L_20F4348;
            L_20F433C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F4348:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_20F4538;
            }
            x0 = t2;
            x20 = t2;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x26 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_20F437C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20F43AC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20F4394:
            if (MEM64(x10 - 0x8) == x1) goto L_20F43BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F4394;
            }
            L_20F43AC:
            il2cpp_helper_0xB00148(x20);
            goto L_20F43C8;
            L_20F43BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F43C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F44AC;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20F4408;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20F43F0:
            if (MEM64(x10 - 0x8) == x1) goto L_20F4418;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F43F0;
            }
            L_20F4408:
            il2cpp_helper_0xB00148(x20);
            goto L_20F4424;
            L_20F4418:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F4424:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(this, t4, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20F437C;
            }
            if (list == 0) {
                x0 = t5;
                goto L_20F452C;
            }
            MEM32(list + 0x1C) = (MEM32(list + 0x1C) + 1);
            if (MEM64(list + 0x10) == 0) {
                x0 = t5;
                goto L_20F4530;
            }
            if (MEM64(list + 0x18) >= MEM32(MEM64(list + 0x10) + 0x18)) {
                x22 = t4;
                x9 = MEM64(x26);
                goto L_20F4490;
            }
            MEM32(list + 0x18) = (MEM64(list + 0x18) + 1);
            MEM64((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20), t4);
            goto L_20F437C;
            L_20F4490:
            System.Collections.Generic.List<object>.AddWithResize(list, x22);
            goto L_20F437C;
            L_20F44AC:
            x21 = 0;
            L_20F44B0:
            if (x20 == 0) goto L_20F450C;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20F44E4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20F44CC:
            if (MEM64(x10 - 0x8) == x1) goto L_20F44F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F44CC;
            }
            L_20F44E4:
            il2cpp_helper_0xB00148(x20);
            goto L_20F4500;
            L_20F44F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F4500:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20F450C:
            if (x21 != 0) goto L_20F453C;
            return list;
            L_20F452C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F4530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F4534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F4538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F453C:
            il2cpp_helper_0xAF5570(x21);
            goto L_20F4558;
            L_20F4558:
            if (x1 != 1) goto L_20F4570;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_20F44B0;
            L_20F4570:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_20F45D4;
            }
            x19 = x0;
            x21 = 0;
            L_20F457C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20F45AC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20F4594:
            if (MEM64(x10 - 0x8) == x1) goto L_20F45BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20F4594;
            }
            L_20F45AC:
            il2cpp_helper_0xB00148(x20);
            goto L_20F45C8;
            L_20F45BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20F45C8:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20F45D4:
            if (x21 != 0) goto L_20F45E0;
            _Unwind_Resume(x19);
            L_20F45E0:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_20F457C;
            }
            x19 = x0;
            goto L_20F45D4;
        }

        // RVA: 0x20EF784 Offset: 0x20EF784
        public bool CanTraverseIntoNeighbour(SectorNeighbour neighbour, bool considerExcluded = True)
        {
            if ((*(0x3B0BBF2) & 1) != 0) {
                x0 = this;
                x1 = neighbour;
                x19 = neighbour;
                x2 = considerExcluded;
                x20 = this;
                x21 = considerExcluded;
                x22 = x3;
                goto L_20EF7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBF2) = 1;
            x22 = x3;
            L_20EF7CC:
            if ((x22 & 1) == 0) goto L_20EF7FC;
            if (this.faction == 0) goto L_20EF888;
            if (neighbour == 0) goto L_20EF888;
            if (MEM64(this.faction + 0xF0) == 0) {
                x0 = MEM64(this.faction + 0xF0);
                goto L_20EF888;
            }
            t1 = System.Collections.Generic.HashSet<int>.Contains(MEM64(this.faction + 0xF0), MEM32(neighbour + 0x70));
            if ((t1 & 1) != 0) goto L_20EF874;
            L_20EF7FC:
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(this, considerExcluded);
            if ((t2 & 1) == 0) goto L_20EF874;
            if (this.faction == 0) {
                x0 = t2;
                goto L_20EF888;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x1A0);
                goto L_20EF830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.faction + 0x1A0);
            L_20EF830:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20EF86C;
            if (this.faction == 0) {
                x0 = t3;
                goto L_20EF888;
            }
            if (MEM64(this.faction + 0x1A0) == 0) {
                x0 = MEM64(this.faction + 0x1A0);
                goto L_20EF888;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.faction + 0x1A0)) + 0x248))(MEM64(this.faction + 0x1A0), neighbour, MEM64(MEM64(MEM64(this.faction + 0x1A0)) + 0x250), x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_20EF874;
            L_20EF86C:
            x0 = 1;
            goto L_20EF878;
            L_20EF874:
            x0 = 0;
            L_20EF878:
            return x0;
            L_20EF888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F40C8 Offset: 0x20F40C8
        public IEnumerable<Unit> GetUndiscoveredUnitsInScene(Sector sector)
        {
            if ((*(0x3B0BBF3) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35));
                goto L_20F4104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35));
            *(0x3B0BBF3) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<GetUndiscoveredUnitsInScene>d__35));
            L_20F4104:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F4164;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), sector);
            return x0;
            L_20F4164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F46D0 Offset: 0x20F46D0
        public void DiscoverUnitsInSector(Sector sector)
        {
            if ((*(0x3B0BBF4) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F4748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BBF4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F4748:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F4760;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F4760:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20F4780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20F4780:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F4794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F4794:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F48D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8) == 0) goto L_20F48D8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8) + 0x18) < 1) goto L_20F48B8;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8);
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8) + 0x18) & 0xffffffff);
            L_20F47D4:
            if (x24 >= x8) goto L_20F48D4;
            t1 = Pixelfactor.IP.Engine.Unit.UnitTypeIsDiscoverable(MEM32((x23 + x24) + 0x20));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20F4868;
            }
            if (sector == 0) {
                x0 = t1;
                goto L_20F48D8;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, MEM32((x23 + x24) + 0x20));
            if (t2 == 0) {
                x0 = t2;
                goto L_20F4868;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_20F4828:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F485C;
            }
            if (local_18 == 0) {
                x0 = t4;
                goto L_20F487C;
            }
            if (MEM8(local_18 + 0x30) != 0) {
                x0 = t4;
                goto L_20F4828;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, local_18, 1);
            x0 = t5;
            goto L_20F4828;
            L_20F485C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20F4868:
            if ((x24 + 1) < MEM32(x23 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_20F47D4;
            }
            goto L_20F48B8;
            L_20F487C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F48D4;
            L_20F48B8:
            return;
            L_20F48D4:
            il2cpp_helper_0xB0EBC8(x0);
            L_20F48D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            x21 = 0;
            goto L_20F48EC;
            L_20F48EC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20F4904;
            _Unwind_Resume(x19);
            L_20F4904:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F4910 Offset: 0x20F4910
        public void EnterWormhole(Wormhole wormhole)
        {
            if ((*(0x3B0BBF5) & 1) != 0) {
                x19 = this;
                x20 = wormhole;
                goto L_20F4944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBF5) = 1;
            L_20F4944:
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormholeInternal(this, wormhole);
            if (wormhole == 0) {
                x0 = t1;
                goto L_20F4A34;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(wormhole + 0x18);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20F4970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(wormhole + 0x18);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20F4970:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20F49C4;
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(this, MEM64(wormhole + 0x18));
            t3 = Pixelfactor.IP.Engine.Wormhole.get_Sector(wormhole);
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedPathsBetweenSectors(this, t3, MEM64(wormhole + 0x18));
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedPathsBetweenSectors(this, MEM64(wormhole + 0x18), t3);
            L_20F49C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(wormhole + 0x60);
                goto L_20F49D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(wormhole + 0x60);
            L_20F49D8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20F4A18;
            if (MEM64(wormhole + 0x60) == 0) {
                x0 = t4;
                goto L_20F4A34;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, MEM64(MEM64(wormhole + 0x60) + 0x68), 1);
            if (MEM8(wormhole + 0x30) != 0) goto L_20F4A18;
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormholeInternal(this, MEM64(wormhole + 0x60));
            L_20F4A18:
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, MEM64(wormhole + 0x68), 1); // tail call
            L_20F4A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4A38 Offset: 0x20F4A38
        private bool EnterWormholeInternal(Wormhole wormhole)
        {
            if ((*(0x3B0BBF6) & 1) != 0) {
                x0 = this;
                x1 = wormhole;
                x19 = this;
                x20 = wormhole;
                goto L_20F4A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            *(0x3B0BBF6) = 1;
            L_20F4A68:
            if (wormhole == 0) goto L_20F4A98;
            if (MEM64(wormhole + 0x68) == 0) goto L_20F4A98;
            if (this.EnteredWormholeIds == 0) {
                x0 = this.EnteredWormholeIds;
                goto L_20F4A98;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.EnteredWormholeIds, MEM32(MEM64(wormhole + 0x68) + 0xD8)); // tail call
            L_20F4A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4ACC Offset: 0x20F4ACC
        public void OverrideTimeOfDiscovery(Unit unit, double timeOfDiscovery)
        {
            if ((*(0x3B0BBF7) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x19 = unit;
                x2 = timeOfDiscovery;
                x20 = this;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20F4B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            *(0x3B0BBF7) = 1;
            f8 = f0;
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_20F4B38:
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            local_30 = f0;
            local_38 = f0;
            local_90 = 0;
            local_50 = 0;
            local_a0 = 0;
            System.Nullable<float>.ctor((sp + 0xa0), MEM64(x21));
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(this, unit, 0);
            if (f0 == 0) goto L_20F4C00;
            t2 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x60));
            local_30 = MEM64((sp + 0xa0) + 0x8);
            local_38 = MEM64((sp + 0xa0) + 0x18);
            local_50 = local_c8;
            if (unit == 0) {
                x0 = t2;
                goto L_20F4C18;
            }
            local_0 = MEM64((sp + 0xa0) + 0x8);
            local_8 = MEM64((sp + 0xa0) + 0x18);
            local_20 = local_c8;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                x1 = MEM32(unit + 0xD8);
                goto L_20F4C18;
            }
            local_a0 = f8;
            MEM64((sp + 0xa0) + 0x8) = MEM64((sp + 0xa0) + 0x8);
            MEM64((sp + 0xa0) + 0x18) = MEM64((sp + 0xa0) + 0x18);
            local_c8 = local_c8;
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0xa0));
            L_20F4C00:
            return;
            L_20F4C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4C1C Offset: 0x20F4C1C
        public void ChangeTimeOfDiscovery(Unit unit, double delta)
        {
            if ((*(0x3B0BBF8) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x19 = unit;
                x2 = delta;
                x20 = this;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20F4C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            *(0x3B0BBF8) = 1;
            f8 = f0;
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_20F4C88:
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            local_30 = f0;
            local_38 = f0;
            local_90 = 0;
            local_50 = 0;
            local_a0 = 0;
            System.Nullable<float>.ctor((sp + 0xa0), MEM64(x21));
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(this, unit, 0);
            if (f0 == 0) goto L_20F4D58;
            t2 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x60));
            local_30 = MEM64((sp + 0xa0) + 0x8);
            local_38 = MEM64((sp + 0xa0) + 0x18);
            local_50 = local_c8;
            if (unit == 0) {
                x0 = t2;
                goto L_20F4D70;
            }
            local_0 = MEM64((sp + 0xa0) + 0x8);
            local_8 = MEM64((sp + 0xa0) + 0x18);
            local_20 = local_c8;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                x1 = MEM32(unit + 0xD8);
                goto L_20F4D70;
            }
            local_a0 = (0 + f8);
            MEM64((sp + 0xa0) + 0x8) = MEM64((sp + 0xa0) + 0x8);
            MEM64((sp + 0xa0) + 0x18) = MEM64((sp + 0xa0) + 0x18);
            local_c8 = local_c8;
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0xa0));
            L_20F4D58:
            return;
            L_20F4D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4D74 Offset: 0x20F4D74
        private bool UpdateSectorWithPotentialHostile(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_20F4DD8;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t1 - 1) > 1) goto L_20F4DC8;
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(unit, this.faction);
            if ((t2 & 1) == 0) goto L_20F4DC8;
            Pixelfactor.IP.Engine.Factions.FactionIntel.UpdateSectorWithHostileTarget(this, unit);
            x0 = 1;
            goto L_20F4DCC;
            L_20F4DC8:
            x0 = 0;
            L_20F4DCC:
            return x0;
            L_20F4DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4EF8 Offset: 0x20F4EF8
        public void ManualSetDiscoveryData(Unit unit, FactionIntel.DiscoveredUnitData discoveredUnitData)
        {
            if ((*(0x3B0BBF9) & 1) != 0) {
                x19 = unit;
                x2 = discoveredUnitData;
                x20 = this;
                x21 = discoveredUnitData;
                goto L_20F4F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBF9) = 1;
            L_20F4F5C:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.UpdateSectorWithPotentialHostile(this, unit);
            if (unit == 0) {
                x0 = t1;
                goto L_20F50F4;
            }
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F50F4;
            }
            t2 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x1 = MEM32(unit + 0xD8);
                x22 = t1;
                x8 = this.discoveredUnits;
                goto L_20F508C;
            }
            local_10 = MEM64(discoveredUnitData + 0x10);
            local_18 = MEM64(discoveredUnitData + 0x18);
            local_0 = MEM64(discoveredUnitData);
            if (this.discoveredUnits == 0) {
                x0 = t2;
                x1 = MEM32(unit + 0xD8);
                goto L_20F50F4;
            }
            local_60 = MEM64(discoveredUnitData);
            local_68 = MEM64(discoveredUnitData + 0x10);
            local_80 = MEM64(discoveredUnitData + 0x18);
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0x60));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = MEM64(discoveredUnitData + 0x8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20F5004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = MEM64(discoveredUnitData + 0x8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20F5004:
            t3 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t3 & 1) == 0) goto L_20F50DC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20F502C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20F502C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_20F5050;
            Pixelfactor.IP.Engine.Factions.FactionIntel.RemoveFromDiscoveredUnitsBySector(this, MEM32(unit + 0xD8), local_38);
            L_20F5050:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(discoveredUnitData + 0x8);
                goto L_20F5064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(discoveredUnitData + 0x8);
            L_20F5064:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_20F50DC;
            Pixelfactor.IP.Engine.Factions.FactionIntel.AddToDiscoveredUnitsBySector(this, unit, MEM64(discoveredUnitData + 0x8));
            goto L_20F50DC;
            L_20F508C:
            local_10 = MEM64(discoveredUnitData + 0x10);
            local_18 = MEM64(discoveredUnitData + 0x18);
            local_0 = MEM64(discoveredUnitData);
            if (x8 == 0) goto L_20F50F4;
            local_60 = MEM64(discoveredUnitData);
            local_68 = MEM64(discoveredUnitData + 0x10);
            local_80 = MEM64(discoveredUnitData + 0x18);
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Add(x8, x1, (sp + 0x60));
            Pixelfactor.IP.Engine.Factions.FactionIntel.OnNewUnitDiscovered(this, unit, MEM64(discoveredUnitData + 0x8), (x22 & 1));
            L_20F50DC:
            return;
            L_20F50F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F2830 Offset: 0x20F2830
        public DiscoverUnitResult DiscoverUnit(Unit unit, bool setTimeOfDiscovery = True)
        {
            if ((*(0x3B0BBFA) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x2 = setTimeOfDiscovery;
                x20 = this;
                x22 = setTimeOfDiscovery;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_20F28C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBFA) = 1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_20F28C0:
            local_80 = f0;
            local_88 = f0;
            local_60 = f0;
            local_68 = f0;
            local_40 = f0;
            local_48 = f0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20F28E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20F28E0:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_20F2D14;
            if (unit == 0) {
                x0 = t1;
                goto L_20F2E70;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                goto L_20F290C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(unit + 0x20);
            L_20F290C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20F2D14;
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(this, MEM64(unit + 0x20));
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.UpdateSectorWithPotentialHostile(this, unit);
            if (this.discoveredUnits == 0) {
                x0 = t3;
                goto L_20F2E70;
            }
            t4 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0x70));
            if ((t4 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = t3;
                x26 = 0x3b06000;
                goto L_20F2D3C;
            }
            if (((setTimeOfDiscovery & ~ local_90) & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = t3;
                x26 = 0x3b06000;
                x28 = (sp + 0x70);
                goto L_20F29D8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = t3;
                x26 = 0x3b06000;
                x28 = (sp + 0x70);
                goto L_20F2994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = t3;
            x26 = 0x3b06000;
            x28 = (sp + 0x70);
            L_20F2994:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20F29B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_20F29B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F29C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F29C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F2E70;
            local_70 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_20F29D8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(unit + 0x20);
                goto L_20F29F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(unit + 0x20);
            L_20F29F0:
            t5 = UnityEngine.Object.op_Inequality(setTimeOfDiscovery, x24);
            if ((t5 & 1) == 0) {
                x22 = t5;
                goto L_20F2A8C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t5;
                goto L_20F2A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t5;
            L_20F2A1C:
            t6 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t6 & 1) == 0) goto L_20F2A40;
            Pixelfactor.IP.Engine.Factions.FactionIntel.RemoveFromDiscoveredUnitsBySector(this, MEM32(unit + 0xD8), local_78);
            L_20F2A40:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = (x28 | 8);
                x25 = MEM64(unit + 0x20);
                goto L_20F2A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = (x28 | 8);
            x25 = MEM64(unit + 0x20);
            L_20F2A58:
            t7 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t7 & 1) == 0) goto L_20F2A7C;
            Pixelfactor.IP.Engine.Factions.FactionIntel.AddToDiscoveredUnitsBySector(this, unit, MEM64(unit + 0x20));
            L_20F2A7C:
            local_78 = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER(x24, MEM64(unit + 0x20));
            L_20F2A8C:
            t8 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_80 = f0;
            local_88 = f1;
            local_88 = f2;
            local_30 = f2;
            local_10 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            local_18 = f0;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                x1 = MEM32(unit + 0xD8);
                goto L_20F2E70;
            }
            local_c0 = local_28;
            local_a0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            local_a8 = local_20;
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.set_Item(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0xa0));
            if ((x23 & 1) == 0) goto L_20F2CA8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20F2B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F2B00:
            if (*(0x3B07B16) != 0) goto L_20F2B20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20F2B20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F2B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F2B34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F2E70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F2E70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20F2E70;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x29) == 0) goto L_20F2CA8;
            if (this.faction == 0) goto L_20F2E70;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(this.faction + 0xA8);
                goto L_20F2B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(this.faction + 0xA8);
            L_20F2B74:
            t9 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t9 & 1) == 0) goto L_20F2CA8;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(unit + 0xA8);
                goto L_20F2B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(unit + 0xA8);
            L_20F2B9C:
            t10 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t10 & 1) == 0) goto L_20F2CA8;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(unit + 0x20);
                goto L_20F2BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(unit + 0x20);
            L_20F2BC4:
            t11 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t11 & 1) == 0) goto L_20F2CA8;
            if ((x22 & 1) != 0) {
                x0 = t11;
                goto L_20F2C8C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F2BEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F2BEC:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20F2C08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_20F2C08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F2C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F2C1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F2E70;
            if (MEM8(x26 + 0x7FB) != 0) {
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_20F2C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = 1;
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x0 = MEM64(x21);
            L_20F2C48:
            if (MEM32(x0 + 0xE0) != 0) goto L_20F2C58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_20F2C58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F2E70;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t12 == 0) {
                x0 = t12;
                goto L_20F2E70;
            }
            if (MEM64(t12 + 0xF8) == 0) {
                x0 = t12;
                goto L_20F2E70;
            }
            if ((f9 - f8) <= ((int)(MEM32(MEM64(t12 + 0xF8) + 0x28)))) goto L_20F2CAC;
            x0 = t12;
            L_20F2C8C:
            if (this.faction == 0) goto L_20F2E70;
            if (MEM64(this.faction + 0xA8) == 0) {
                x0 = MEM64(this.faction + 0xA8);
                goto L_20F2E70;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.UpdateHeatmapWithHostileUnit(MEM64(this.faction + 0xA8), unit);
            L_20F2CA8:
            if ((x22 & 1) != 0) goto L_20F2D0C;
            L_20F2CAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F2CBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F2CBC:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20F2CD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_20F2CD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F2CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F2CEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F2E70;
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - f8) <= ?) goto L_20F2E68;
            L_20F2D0C:
            x0 = 2;
            goto L_20F2D18;
            L_20F2D14:
            x0 = 3;
            L_20F2D18:
            return x0;
            L_20F2D3C:
            if ((x22 & 1) == 0) goto L_20F2D94;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F2D50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F2D50:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20F2D6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_20F2D6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F2D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F2D80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F2E70;
            f0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            goto L_20F2D9C;
            L_20F2D94:
            f0 = -0x10000000000001;
            L_20F2D9C:
            local_40 = f0;
            local_50 = f1;
            local_58 = f1;
            t13 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_50 = f0;
            local_58 = f1;
            local_58 = f2;
            local_48 = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER(((sp + 0x40) | 8), MEM64(unit + 0x20));
            t14 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            local_5c = t14;
            t15 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsStaticOrTreatAsStatic(unit);
            local_60 = (t15 & 1);
            local_68 = unit;
            IL2CPP_WRITE_BARRIER(((sp + 0x40) + 0x28), unit);
            local_10 = f0;
            local_18 = MEM64(unit + 0x20);
            local_30 = (t15 & 1);
            if (this.discoveredUnits == 0) goto L_20F2E70;
            local_a0 = f0;
            local_a8 = local_20;
            local_c0 = local_28;
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Add(this.discoveredUnits, MEM32(unit + 0xD8), (sp + 0xa0));
            Pixelfactor.IP.Engine.Factions.FactionIntel.OnNewUnitDiscovered(this, unit, MEM64(unit + 0x20), (x23 & 1));
            x0 = 0;
            goto L_20F2D18;
            L_20F2E68:
            x0 = 1;
            goto L_20F2D18;
            L_20F2E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F50F8 Offset: 0x20F50F8
        private void OnNewUnitDiscovered(Unit unit, Sector sector, bool isHostileToTarget)
        {
            if ((*(0x3B0BBFB) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x2 = sector;
                x20 = unit;
                x21 = isHostileToTarget;
                x22 = sector;
                x3 = isHostileToTarget;
                goto L_20F5184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBFB) = 1;
            L_20F5184:
            local_8 = 0;
            if (unit == 0) goto L_20F5568;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.discoveredUnitsByType == 0) {
                x0 = t1;
                goto L_20F5568;
            }
            t2 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.discoveredUnitsByType, t1, (sp + 8));
            if ((t2 & 1) != 0) goto L_20F5270;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 > 3) {
                x0 = t3;
                x23 = 0x80;
                x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_20F51F4;
            }
            if (t3 == 1) {
                x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_20F520C;
            }
            if (t3 == 2) {
                x23 = 0x80;
                x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_20F5218;
            }
            x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            goto L_20F5204;
            L_20F51F4:
            if (x0 == 4) goto L_20F5214;
            if (x0 == 0x10) goto L_20F5218;
            L_20F5204:
            x23 = 0x10;
            goto L_20F5218;
            L_20F520C:
            x23 = 0x100;
            goto L_20F5218;
            L_20F5214:
            x23 = 0x20;
            L_20F5218:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_20F5568;
            System.Collections.Generic.HashSet<int>.ctor(x0, x23);
            local_8 = x0;
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.discoveredUnitsByType == 0) {
                x0 = t4;
                goto L_20F5568;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.Add(this.discoveredUnitsByType, t4, x0);
            L_20F5270:
            if (x0 == 0) goto L_20F5568;
            System.Collections.Generic.HashSet<int>.Add(x0, MEM32(unit + 0xD8));
            Pixelfactor.IP.Engine.Factions.FactionIntel.AddToDiscoveredUnitsBySector(this, unit, sector);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x24 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
                goto L_20F52B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0xA8);
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_20F52B8:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_20F530C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x23 = this.faction;
                goto L_20F52E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(unit + 0xA8);
            x23 = this.faction;
            L_20F52E4:
            t6 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t6 & 1) == 0) goto L_20F530C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20F5568;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAttitudeIfNone(this.faction, MEM64(unit + 0xA8));
            L_20F530C:
            if ((isHostileToTarget & 1) == 0) goto L_20F53CC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20F5328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F5328:
            if (*(0x3B07B16) != 0) goto L_20F5348;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20F5348:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F535C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F535C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F5568;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F5568;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20F5568;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x29) == 0) goto L_20F53CC;
            if (this.faction == 0) goto L_20F5568;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0xA8);
                goto L_20F539C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(this.faction + 0xA8);
            L_20F539C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_20F53CC;
            if (this.faction == 0) {
                x0 = t7;
                goto L_20F5568;
            }
            if (MEM64(this.faction + 0xA8) == 0) {
                x0 = MEM64(this.faction + 0xA8);
                goto L_20F5568;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.UpdateHeatmapWithHostileUnit(MEM64(this.faction + 0xA8), unit);
            L_20F53CC:
            t8 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t8 - 1) < 2) goto L_20F54E4;
            if (t8 != 8) goto L_20F5550;
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t8;
                goto L_20F5568;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0xB8) + 0x60);
                goto L_20F5408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(unit + 0xB8) + 0x60);
            L_20F5408:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_20F5550;
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t9;
                goto L_20F5568;
            }
            if (MEM64(MEM64(unit + 0xB8) + 0x60) == 0) {
                x0 = t9;
                goto L_20F5568;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xB8);
                x22 = MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x60);
                goto L_20F5440;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(unit + 0xB8);
            x22 = MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x60);
            L_20F5440:
            t10 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t10 & 1) == 0) goto L_20F5550;
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t10;
                goto L_20F5568;
            }
            if (MEM64(MEM64(unit + 0xB8) + 0x60) == 0) {
                x0 = t10;
                goto L_20F5568;
            }
            if (MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x68) == 0) {
                x0 = t10;
                goto L_20F5568;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(this, MEM32(MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x68) + 0xD8), 0);
            if ((t11 & 1) == 0) goto L_20F5550;
            t12 = Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormholeInternal(this, MEM64(unit + 0xB8));
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t12;
                goto L_20F5568;
            }
            t13 = Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormholeInternal(this, MEM64(MEM64(unit + 0xB8) + 0x60));
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t13;
                goto L_20F5568;
            }
            if (MEM64(MEM64(unit + 0xB8) + 0x60) == 0) {
                x0 = t13;
                goto L_20F5568;
            }
            if (MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x68) == 0) {
                x0 = t13;
                goto L_20F5568;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedPathsBetweenSectors(this, MEM64(unit + 0x20), MEM64(MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x68) + 0x20));
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedPathsBetweenSectors(this, MEM64(MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x68) + 0x20), MEM64(unit + 0x20));
            goto L_20F5550;
            L_20F54E4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_20F54F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x88);
            L_20F54F8:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) goto L_20F5550;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t14;
                goto L_20F5568;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0x198);
                goto L_20F5528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(x20 + 0x88) + 0x198);
            L_20F5528:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_20F5550;
            if (this.discoveredTraderIds == 0) {
                x0 = this.discoveredTraderIds;
                goto L_20F5568;
            }
            System.Collections.Generic.HashSet<int>.Add(this.discoveredTraderIds, MEM32(x20 + 0xD8));
            L_20F5550:
            return;
            L_20F5568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5768 Offset: 0x20F5768
        private int GetDiscoveredUnitsByTypeListCapacity(UnitType unitType)
        {
            if (unitType > 3) {
                x0 = 0x80;
                x1 = unitType;
                goto L_20F5788;
            }
            if (unitType == 1) goto L_20F57A0;
            if (unitType != 2) goto L_20F5798;
            x0 = 0x80;
            L_20F5784:
            return x0;
            L_20F5788:
            if (unitType == 4) goto L_20F57A8;
            if (unitType == 0x10) goto L_20F5784;
            L_20F5798:
            return 0x10;
            L_20F57A0:
            return 0x100;
            L_20F57A8:
            return 0x20;
        }

        // RVA: 0x20F4DDC Offset: 0x20F4DDC
        private void UpdateSectorWithHostileTarget(Unit unit)
        {
            if ((*(0x3B0BBFC) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_20F4E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BBFC) = 1;
            L_20F4E1C:
            if (unit == 0) goto L_20F4EF4;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x0 = t1;
                x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, double>.set_Item()));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F4E60;
            }
            if (t1 != 2) goto L_20F4EE4;
            if (MEM64(unit + 0x20) == 0) {
                x0 = t1;
                goto L_20F4EF4;
            }
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x19 = this.sectorHostileStationDetectionTimes;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, double>.set_Item()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x8 = MEM64(unit + 0x20);
            goto L_20F4E70;
            L_20F4E60:
            if (MEM64(unit + 0x20) == 0) goto L_20F4EF4;
            x0 = MEM64(x22);
            x19 = MEM64(x19 + 0x18);
            x8 = MEM64(unit + 0x20);
            L_20F4E70:
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM32(x8 + 0x70);
                goto L_20F4E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = MEM32(x8 + 0x70);
            L_20F4E80:
            if (*(0x3B067FB) != 0) goto L_20F4EA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F4EA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20F4EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20F4EB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F4EF4;
            if (x19 == 0) goto L_20F4EF4;
            System.Collections.Generic.Dictionary<int, double>.set_Item(x19, x20, MEM64(x21)); // tail call
            return;
            L_20F4EE4:
            return;
            L_20F4EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F57C8 Offset: 0x20F57C8
        public bool SectorHasRecentHostiles(Sector sector, double maxAgeInSeconds = 30)
        {
            if ((*(0x3B0BBFD) & 1) != 0) {
                f8 = f0;
                x1 = sector;
                x19 = sector;
                x2 = maxAgeInSeconds;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20F5828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBFD) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20F5828:
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F5840;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F5840:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) != 0) goto L_20F5964;
            if (sector == 0) {
                x0 = t1;
                goto L_20F5988;
            }
            if (this.sectorHostileStationDetectionTimes == 0) {
                x0 = this.sectorHostileStationDetectionTimes;
                goto L_20F5988;
            }
            t2 = System.Collections.Generic.Dictionary<int, double>.TryGetValue(this.sectorHostileStationDetectionTimes, MEM32(sector + 0x70), (sp + 0x18));
            if ((t2 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
                goto L_20F58E8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
                goto L_20F5898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
            L_20F5898:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20F58B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20F58B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F58C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F58C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F5988;
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - 0) < 0) goto L_20F596C;
            L_20F58E8:
            if (this.sectorHostileShipDetectionTimes == 0) {
                x0 = this.sectorHostileShipDetectionTimes;
                goto L_20F5988;
            }
            t3 = System.Collections.Generic.Dictionary<int, double>.TryGetValue(this.sectorHostileShipDetectionTimes, MEM32(sector + 0x70), (sp + 8));
            if ((t3 & 1) == 0) goto L_20F5964;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F5914;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F5914:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20F5930;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20F5930:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F5944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F5944:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F5988;
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - 0) < 0) goto L_20F596C;
            L_20F5964:
            x0 = 0;
            goto L_20F5970;
            L_20F596C:
            x0 = 1;
            L_20F5970:
            return x0;
            L_20F5988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F598C Offset: 0x20F598C
        public bool SectorHasRecentHostileShips(Sector sector, double maxAgeInSeconds = 30)
        {
            if ((*(0x3B0BBFE) & 1) != 0) {
                f8 = f0;
                x1 = sector;
                x19 = sector;
                x2 = maxAgeInSeconds;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20F59EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBFE) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20F59EC:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F5A00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F5A00:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) != 0) goto L_20F5AA8;
            if (sector == 0) {
                x0 = t1;
                goto L_20F5ACC;
            }
            if (this.sectorHostileShipDetectionTimes == 0) {
                x0 = this.sectorHostileShipDetectionTimes;
                goto L_20F5ACC;
            }
            t2 = System.Collections.Generic.Dictionary<int, double>.TryGetValue(this.sectorHostileShipDetectionTimes, MEM32(sector + 0x70), (sp + 8));
            if ((t2 & 1) == 0) goto L_20F5AA8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F5A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F5A54:
            if (*(0x3B067FB) != 0) goto L_20F5A74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F5A74:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20F5A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20F5A88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F5ACC;
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - 0) < 0) goto L_20F5AC4;
            L_20F5AA8:
            x0 = 0;
            L_20F5AAC:
            return x0;
            L_20F5AC4:
            x0 = 1;
            goto L_20F5AAC;
            L_20F5ACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5AD0 Offset: 0x20F5AD0
        public bool SectorHasRecentHostileStations(Sector sector)
        {
            if ((*(0x3B0BBFF) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20F5B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBFF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20F5B18:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F5B2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F5B2C:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20F5B48;
            }
            x0 = 0;
            goto L_20F5B6C;
            L_20F5B48:
            if (sector == 0) goto L_20F5B80;
            if (this.sectorHostileStationDetectionTimes == 0) {
                x0 = this.sectorHostileStationDetectionTimes;
                goto L_20F5B80;
            }
            t2 = System.Collections.Generic.Dictionary<int, double>.TryGetValue(this.sectorHostileStationDetectionTimes, MEM32(sector + 0x70), (sp + 8));
            x0 = t2;
            L_20F5B6C:
            return (x0 & 1);
            L_20F5B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5724 Offset: 0x20F5724
        public static bool IsStaticOrTreatAsStatic(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_20F5764;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x19 = unit;
                goto L_20F5748;
            }
            x0 = 1;
            goto L_20F575C;
            L_20F5748:
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            x0 = (t2 == 4 ? 1 : 0);
            L_20F575C:
            return x0;
            L_20F5764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5B84 Offset: 0x20F5B84
        public void RemoveWormholeEntry(Wormhole wormhole)
        {
            if ((*(0x3B0BC00) & 1) != 0) {
                x0 = this;
                x1 = wormhole;
                x19 = this;
                x20 = wormhole;
                goto L_20F5BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            *(0x3B0BC00) = 1;
            L_20F5BB4:
            if (wormhole == 0) goto L_20F5BE4;
            if (MEM64(wormhole + 0x68) == 0) goto L_20F5BE4;
            if (this.EnteredWormholeIds == 0) {
                x0 = this.EnteredWormholeIds;
                goto L_20F5BE4;
            }
            return System.Collections.Generic.HashSet<int>.Remove(this.EnteredWormholeIds, MEM32(MEM64(wormhole + 0x68) + 0xD8)); // tail call
            L_20F5BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5BE8 Offset: 0x20F5BE8
        public void RemoveUnit(Unit unit)
        {
            if ((*(0x3B0BC01) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20F5C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC01) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20F5C24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F5C34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20F5C34:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_20F5C64;
            if (unit == 0) {
                x0 = t1;
                goto L_20F5C74;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.RemoveUnit(this, MEM32(unit + 0xD8)); // tail call
            return;
            L_20F5C64:
            return;
            L_20F5C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5C78 Offset: 0x20F5C78
        public void RemoveUnit(int unitId)
        {
            if ((*(0x3B0BC02) & 1) != 0) {
                x1 = unitId;
                x19 = unitId;
                x20 = this;
                goto L_20F5CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC02) = 1;
            L_20F5CDC:
            local_20 = f0;
            local_28 = f0;
            local_10 = f0;
            local_8 = 0;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F5DD0;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.TryGetValue(this.discoveredUnits, unitId, (sp + 0x10));
            if ((t1 & 1) == 0) goto L_20F5DC0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_20F5D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = 0x3b0b000;
            L_20F5D2C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20F5D50;
            Pixelfactor.IP.Engine.Factions.FactionIntel.RemoveFromDiscoveredUnitsBySector(this, unitId, local_18);
            L_20F5D50:
            if (this.discoveredUnitsByType == 0) {
                x0 = this.discoveredUnitsByType;
                goto L_20F5DD0;
            }
            t3 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.discoveredUnitsByType, local_2c, (sp + 8));
            if ((t3 & 1) != 0) {
                x21 = &slot(methodof(System.Collections.Generic.HashSet<int>.Remove()));
                goto L_20F5D90;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_20F5DD0;
            }
            System.Collections.Generic.HashSet<int>.Remove(0, unitId);
            x21 = &slot(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            L_20F5D90:
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F5DD0;
            }
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Remove(this.discoveredUnits, unitId);
            if (this.discoveredTraderIds == 0) {
                x0 = this.discoveredTraderIds;
                goto L_20F5DD0;
            }
            System.Collections.Generic.HashSet<int>.Remove(this.discoveredTraderIds, unitId);
            L_20F5DC0:
            return;
            L_20F5DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F560C Offset: 0x20F560C
        private void AddToDiscoveredUnitsBySector(Unit unit, Sector sector)
        {
            if ((*(0x3B0BC03) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = sector;
                x20 = sector;
                x21 = this;
                goto L_20F5674;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0BC03) = 1;
            L_20F5674:
            local_8 = 0;
            if (sector == 0) goto L_20F5720;
            if (this.discoveredUnitsBySector == 0) {
                x0 = this.discoveredUnitsBySector;
                goto L_20F5720;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.discoveredUnitsBySector, MEM32(sector + 0x70), (sp + 8));
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_20F56F0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20F5720;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x40);
            local_8 = x0;
            if (this.discoveredUnitsBySector == 0) {
                x0 = this.discoveredUnitsBySector;
                goto L_20F5720;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.discoveredUnitsBySector, MEM32(sector + 0x70), x0);
            L_20F56F0:
            if (unit == 0) goto L_20F5720;
            if (x0 == 0) goto L_20F5720;
            System.Collections.Generic.HashSet<int>.Add(x0, MEM32(unit + 0xD8));
            return;
            L_20F5720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F556C Offset: 0x20F556C
        private void RemoveFromDiscoveredUnitsBySector(int uniqueId, Sector sector)
        {
            if ((*(0x3B0BC04) & 1) != 0) {
                x0 = this;
                x1 = uniqueId;
                x19 = uniqueId;
                x2 = sector;
                x20 = sector;
                x21 = this;
                goto L_20F55B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            *(0x3B0BC04) = 1;
            L_20F55B0:
            local_8 = 0;
            if (sector == 0) goto L_20F5608;
            if (this.discoveredUnitsBySector == 0) {
                x0 = this.discoveredUnitsBySector;
                goto L_20F5608;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.discoveredUnitsBySector, MEM32(sector + 0x70), (sp + 8));
            if ((t1 & 1) == 0) goto L_20F55F8;
            if (0 == 0) {
                x0 = 0;
                goto L_20F5608;
            }
            System.Collections.Generic.HashSet<int>.Remove(0, uniqueId);
            L_20F55F8:
            return;
            L_20F5608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5DD4 Offset: 0x20F5DD4
        public void DiscoverAllSectors()
        {
            if ((*(0x3B0BC05) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F5E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0BC05) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F5E3C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20F5E54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20F5E54:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20F5E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20F5E74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20F5E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20F5E88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F5EFC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_20F5EFC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_20F5EC0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F5EE0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(this, 0);
            x0 = t3;
            goto L_20F5EC0;
            L_20F5EE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20F5EEC:
            return;
            L_20F5EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F5F04:
            if (x1 != 1) {
                x20 = x0;
                goto L_20F5F38;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20F5EEC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20F5F38:
            x19 = 0;
            goto L_20F5F44;
            L_20F5F44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20F5F5C;
            _Unwind_Resume(x20);
            L_20F5F5C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F5F68 Offset: 0x20F5F68
        public void DiscoverEverything()
        {
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllSectors(this);
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnits(this, 0);
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterAllWormholes(this, 1); // tail call
            return;
        }

        // RVA: 0x20F6200 Offset: 0x20F6200
        public IEnumerable<Unit> get_AllDiscoveredUnits()
        {
            if ((*(0x3B0BC06) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59));
                goto L_20F6234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59));
            *(0x3B0BC06) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnits>d__59));
            L_20F6234:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F6280;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_20F6280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F62B8 Offset: 0x20F62B8
        public IEnumerable<Unit> get_AllDiscoveredUnitsExcludingOwned()
        {
            if ((*(0x3B0BC07) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61));
                goto L_20F62EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61));
            *(0x3B0BC07) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<get_AllDiscoveredUnitsExcludingOwned>d__61));
            L_20F62EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F6338;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_20F6338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F6370 Offset: 0x20F6370
        public IEnumerable<int> GetAllDiscoveredUnitIdsOfType(UnitType unitType)
        {
            if ((*(0x3B0BC08) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_20F63A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.TryGetValue()));
            *(0x3B0BC08) = 1;
            L_20F63A4:
            local_8 = 0;
            if (this.discoveredUnitsByType == 0) {
                x0 = this.discoveredUnitsByType;
                goto L_20F63E4;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.discoveredUnitsByType, unitType, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_20F63E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F63E8 Offset: 0x20F63E8
        public int GetCountOfDiscoveredUnitsByType(UnitType unitType)
        {
            if ((*(0x3B0BC09) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_20F6428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0BC09) = 1;
            L_20F6428:
            local_8 = 0;
            if (this.discoveredUnitsByType == 0) {
                x0 = this.discoveredUnitsByType;
                goto L_20F6474;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.discoveredUnitsByType, unitType, (sp + 8));
            if ((t1 & 1) == 0) goto L_20F6460;
            if (0 == 0) {
                x0 = t1;
                goto L_20F6474;
            }
            x0 = *(0x20);
            goto L_20F6464;
            L_20F6460:
            x0 = 0;
            L_20F6464:
            return x0;
            L_20F6474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F6478 Offset: 0x20F6478
        public IEnumerable<int> get_DiscoveredUnitIds()
        {
            if ((*(0x3B0BC0A) & 1) != 0) {
                x19 = this;
                goto L_20F64A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.get_Keys()));
            *(0x3B0BC0A) = 1;
            L_20F64A4:
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                goto L_20F64C4;
            }
            return System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.get_Keys(this.discoveredUnits); // tail call
            L_20F64C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F64C8 Offset: 0x20F64C8
        public void DiscoverAllWormholes()
        {
            if ((*(0x3B0BC0B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F6514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<DiscoverAllWormholes>b__66_0()));
            *(0x3B0BC0B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F6514:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20F6524;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20F6524:
            if (*(0x3B067FB) != 0) goto L_20F6544;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F6544:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_20F6560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_20F6560:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F65AC;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<DiscoverAllWormholes>b__66_0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F65AC;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_20F65AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F65B0 Offset: 0x20F65B0
        public void DiscoverAllNormalWormholes(Func<Unit, bool> predicate)
        {
            if ((*(0x3B0BC0C) & 1) != 0) {
                x1 = predicate;
                x20 = this;
                x21 = predicate;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass67_0));
                goto L_20F6610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass67_0.<DiscoverAllNormalWormholes>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass67_0));
            *(0x3B0BC0C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass67_0));
            L_20F6610:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F66EC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = predicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), predicate);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F6660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F6660:
            if (*(0x3B067FB) != 0) goto L_20F6680;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F6680:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_20F669C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x21 = &slot(typeof(System.Action<Unit>));
            L_20F669C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F66EC;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass67_0.<DiscoverAllNormalWormholes>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F66EC;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_20F66EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F5F90 Offset: 0x20F5F90
        public void DiscoverAllUnits(bool staticOnly)
        {
            if ((*(0x3B0BC0D) & 1) != 0) {
                x1 = staticOnly;
                x20 = this;
                x21 = staticOnly;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass68_0));
                goto L_20F5FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass68_0.<DiscoverAllUnits>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass68_0));
            *(0x3B0BC0D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass68_0));
            L_20F5FF0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F60C4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            MEM8((x0 + 0x18) - 0x8) = (staticOnly & 1);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F6038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F6038:
            if (*(0x3B067FB) != 0) goto L_20F6058;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F6058:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(System.Action<Unit>));
                goto L_20F6074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(System.Action<Unit>));
            L_20F6074:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F60C4;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass68_0.<DiscoverAllUnits>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F60C4;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_20F60C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F60C8 Offset: 0x20F60C8
        public void EnterAllWormholes(bool includeUnstable)
        {
            if ((*(0x3B0BC0E) & 1) != 0) {
                x1 = includeUnstable;
                x20 = this;
                x21 = includeUnstable;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass69_0));
                goto L_20F6128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass69_0.<EnterAllWormholes>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass69_0));
            *(0x3B0BC0E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass69_0));
            L_20F6128:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F61FC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            MEM8((x0 + 0x18) - 0x8) = (includeUnstable & 1);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F6170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F6170:
            if (*(0x3B067FB) != 0) goto L_20F6190;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F6190:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(System.Action<Unit>));
                goto L_20F61AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(System.Action<Unit>));
            L_20F61AC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F61FC;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.Factions.FactionIntel.<>c__DisplayClass69_0.<EnterAllWormholes>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F61FC;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_20F61FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F6708 Offset: 0x20F6708
        public void DiscoverStationsInSector(Sector sector)
        {
            if ((*(0x3B0BC0F) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                x21 = 0x3b0b000;
                goto L_20F6764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0BC0F) = 1;
            x21 = 0x3b0b000;
            L_20F6764:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_20F6808;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_20F67F0;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20F67A8:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F67E4;
            }
            if (sector == 0) {
                x0 = t3;
                goto L_20F6804;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(sector);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F67A8;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, sector, 1);
            x0 = t5;
            goto L_20F67A8;
            L_20F67E4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20F67F0:
            return;
            L_20F6804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F6808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F6818;
            L_20F6818:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F684C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_20F67F0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20F684C:
            x20 = 0;
            goto L_20F6858;
            L_20F6858:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20F6870;
            _Unwind_Resume(x19);
            L_20F6870:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F687C Offset: 0x20F687C
        public void DiscoverAsteroidsInSector(Sector sector)
        {
            if ((*(0x3B0BC10) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                x21 = 0x3b0b000;
                goto L_20F68E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC10) = 1;
            x21 = 0x3b0b000;
            L_20F68E4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_20F69C4;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x10);
            if (t1 == 0) goto L_20F69AC;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20F6940:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F69A0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20F6964;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20F6964:
            t4 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F6940;
            }
            if (sector == 0) {
                x0 = t4;
                goto L_20F69C0;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(sector);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20F6940;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, sector, 1);
            x0 = t6;
            goto L_20F6940;
            L_20F69A0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20F69AC:
            return;
            L_20F69C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F69C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F69DC;
            L_20F69DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F6A10;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20F69AC;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_20F6A10:
            x20 = 0;
            goto L_20F6A1C;
            L_20F6A1C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20F6A34;
            _Unwind_Resume(x19);
            L_20F6A34:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F45F8 Offset: 0x20F45F8
        public bool IsUnitDiscoveredOrOwned(Unit unit, Nullable<float> maxAgeOfDiscoveredUnit)
        {
            if ((*(0x3B0BC11) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = maxAgeOfDiscoveredUnit;
                x2 = maxAgeOfDiscoveredUnit;
                x20 = unit;
                x21 = this;
                goto L_20F4630;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC11) = 1;
            L_20F4630:
            if (unit == 0) goto L_20F4698;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x23 = this.faction;
                goto L_20F4654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0xA8);
            x23 = this.faction;
            L_20F4654:
            t1 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t1 & 1) == 0) goto L_20F467C;
            return 1;
            L_20F467C:
            return Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(this, MEM32(unit + 0xD8), maxAgeOfDiscoveredUnit); // tail call
            L_20F4698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F6AB0 Offset: 0x20F6AB0
        public bool IsUnitDiscoveredUsingDefaultDiscoveryAge(Unit unit)
        {
            if ((*(0x3B0BC12) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20F6AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BC12) = 1;
            L_20F6AF4:
            if (unit == 0) goto L_20F6BB8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = MEM8(unit + 0x18);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20F6B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = MEM8(unit + 0x18);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F6B14:
            if (*(0x3B07B16) != 0) goto L_20F6B34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20F6B34:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20F6B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20F6B48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F6BB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F6BB8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_20F6BB8;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(this, MEM32(unit + 0xD8), 0);
            return (t1 & 1);
            L_20F6BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F57B0 Offset: 0x20F57B0
        public bool IsUnitDiscovered(Unit unit, Nullable<float> maxAgeOfDiscoveredUnit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = maxAgeOfDiscoveredUnit;
                goto L_20F57C4;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(this, MEM32(unit + 0xD8), maxAgeOfDiscoveredUnit); // tail call
            L_20F57C4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20F6A40 Offset: 0x20F6A40
        public bool IsUnitDiscovered(int unitId, Nullable<float> maxAgeOfDiscoveredUnit)
        {
            if ((*(0x3B0BC13) & 1) != 0) {
                x19 = maxAgeOfDiscoveredUnit;
                x20 = unitId;
                x21 = this;
                x8 = *(0x3B0BC13);
                goto L_20F6A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            *(0x3B0BC13) = 1;
            x8 = 1;
            L_20F6A7C:
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(this, unitId, maxAgeOfDiscoveredUnit);
            return (local_8 != 0 ? 1 : 0);
        }

        // RVA: 0x20F6BBC Offset: 0x20F6BBC
        public Nullable<WorldNavpoint> GetLastKnownPosition(Unit unit, float maxAge, out double ageOfData)
        {
            if ((*(0x3B0BC14) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = x8;
                x2 = maxAge;
                x20 = unit;
                x21 = maxAge;
                x22 = this;
                x27 = &slot(typeof(UnityEngine.Object));
                x3 = ageOfData;
                goto L_20F6C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BC14) = 1;
            f8 = f0;
            x19 = x8;
            x27 = &slot(typeof(UnityEngine.Object));
            L_20F6C80:
            local_160 = 0;
            local_140 = f0;
            local_148 = f0;
            local_120 = f0;
            local_128 = f0;
            local_110 = f0;
            MEM64(maxAge) = -0x4010000000000000;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20F6CAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20F6CAC:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_20F7028;
            }
            local_108 = 0;
            System.Nullable<float>.ctor((sp + 0x108), methodof(System.Nullable<float>..ctor()));
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(this, unit, 0);
            local_130 = local_d0;
            local_138 = local_d8;
            local_150 = local_f0;
            local_160 = local_100;
            if (local_d0 == 0) {
                x0 = t2;
                goto L_20F7028;
            }
            System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x130));
            if ((local_f0 & 1) != 0) {
                x26 = &slot(methodof(System.Nullable<WorldNavpoint>..ctor()));
                x8 = local_f0;
                goto L_20F6D80;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = 0x3b0b000;
                x25 = this.faction;
                x26 = &slot(methodof(System.Nullable<WorldNavpoint>..ctor()));
                goto L_20F6D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = 0x3b0b000;
            x25 = this.faction;
            x26 = &slot(methodof(System.Nullable<WorldNavpoint>..ctor()));
            L_20F6D6C:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsOwnedByFactionOrAlliedTo(x24, x25);
            if ((t3 & 1) == 0) goto L_20F6DCC;
            L_20F6D80:
            Pixelfactor.IP.Engine.WorldNavpoint.FromUnit(unit);
            MEM64(x19 + 0x10) = f2;
            MEM64(x19 + 0x18) = f2;
            local_a0 = local_d0;
            local_a8 = local_d8;
            MEM64(x19) = f2;
            local_c0 = local_f0;
            f0 = local_d0;
            f1 = local_d8;
            x8 = local_f0;
            L_20F6DB0:
            local_d0 = f0;
            local_d8 = f1;
            local_f0 = x8;
            x2 = MEM64(x26);
            L_20F6DBC:
            System.Nullable<WorldNavpoint>.ctor(x19, (sp + 0xd0));
            goto L_20F7034;
            L_20F6DCC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F6DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F6DE4:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_20F6E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_20F6E04:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20F6E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20F6E18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F70A0;
            MEM64(maxAge) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - f12);
            if (MEM8(x25 + 0x7FB) != 0) goto L_20F6E4C;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x25 + 0x7FB) = 1;
            x0 = MEM64(x24);
            L_20F6E4C:
            if (MEM32(x0 + 0xE0) != 0) goto L_20F6E5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_20F6E5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F70A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x150) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x150);
                goto L_20F70A0;
            }
            t4 = Pixelfactor.IP.Engine.Core.RecentWormholeEntries.GetRecentEnteredWormhole(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x150), unit, 0);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t4;
                goto L_20F6E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t4;
            L_20F6E9C:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) goto L_20F6F20;
            if (x24 == 0) {
                x0 = t5;
                goto L_20F70A0;
            }
            if (MEM64(x24 + 0x68) == 0) {
                x0 = t5;
                goto L_20F70A0;
            }
            if (this.EnteredWormholeIds == 0) {
                x0 = this.EnteredWormholeIds;
                goto L_20F70A0;
            }
            t6 = System.Collections.Generic.HashSet<int>.Contains(this.EnteredWormholeIds, MEM32(MEM64(x24 + 0x68) + 0xD8));
            if ((t6 & 1) == 0) goto L_20F6FD0;
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(x24);
            Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(MEM64(x24 + 0x18), 0);
            MEM64(x19 + 0x10) = f2;
            MEM64(x19 + 0x18) = f2;
            local_70 = f0;
            local_78 = f1;
            MEM64(x19) = f2;
            local_90 = x8;
            goto L_20F6DB0;
            L_20F6F20:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f12 = MEM64(maxAge);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20F6F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f12 = MEM64(maxAge);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F6F3C:
            if (*(0x3B07B16) != 0) goto L_20F6F5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20F6F5C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20F6F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20F6F70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F70A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F70A0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_20F70A0;
            if (f12 >= 0) {
                x8 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120);
                goto L_20F7018;
            }
            Pixelfactor.IP.Engine.WorldNavpoint.FromUnit(x20);
            MEM64(x19 + 0x10) = f2;
            MEM64(x19 + 0x18) = f2;
            local_40 = f0;
            local_48 = f1;
            MEM64(x19) = f2;
            local_60 = x8;
            goto L_20F6DB0;
            L_20F6FD0:
            Pixelfactor.IP.Engine.WorldNavpoint.FromUnit(MEM64(x24 + 0x68));
            local_110 = f0;
            local_118 = f1;
            MEM64(x19 + 0x10) = f2;
            MEM64(x19 + 0x18) = f2;
            MEM64(x19) = f2;
            local_d0 = f0;
            local_f0 = 2;
            local_f4 = local_f4;
            local_e0 = f0;
            x2 = MEM64(x26);
            goto L_20F6DBC;
            L_20F7018:
            if (MEM64(maxAge) <= ((int)(f8))) goto L_20F7060;
            L_20F7028:
            MEM64(x19 + 0x10) = MEM64(maxAge);
            MEM64(x19 + 0x18) = MEM64(maxAge);
            MEM64(x19) = MEM64(maxAge);
            L_20F7034:
            return x0;
            L_20F7060:
            Pixelfactor.IP.Engine.WorldNavpoint.FromSectorPosition(x23, 0);
            MEM64(x19 + 0x10) = f2;
            MEM64(x19 + 0x18) = f2;
            local_10 = f0;
            local_18 = f1;
            MEM64(x19) = f2;
            local_30 = 2;
            x8 = 2;
            goto L_20F6DB0;
            L_20F70A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F70A4 Offset: 0x20F70A4
        public void TrimInvalidDiscoveredUnits()
        {
            if ((*(0x3B0BC15) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.ToArray<KeyValuePair<int, FactionIntel.DiscoveredUnitData>>()));
                goto L_20F7144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<KeyValuePair<int, FactionIntel.DiscoveredUnitData>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, FactionIntel.DiscoveredUnitData>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, FactionIntel.DiscoveredUnitData>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC15) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToArray<KeyValuePair<int, FactionIntel.DiscoveredUnitData>>()));
            L_20F7144:
            t1 = System.Linq.Enumerable.ToArray<KeyValuePair<int, FactionIntel.DiscoveredUnitData>>(this.discoveredUnits);
            if (this.discoveredUnits == 0) {
                x0 = t1;
                goto L_20F73C4;
            }
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Clear(this.discoveredUnits);
            if (t1 == 0) goto L_20F73C4;
            if (MEM64(t1 + 0x18) < 1) goto L_20F739C;
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = 0;
            x27 = &slot(typeof(UnityEngine.Object));
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_20F71A8:
            if (x26 >= x8) goto L_20F73C0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = local_b0;
                goto L_20F71C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = local_b0;
            L_20F71C4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20F71DC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x22 + 0x7FB) = 1;
            L_20F71DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F71F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F71F0:
            if (x26 >= MEM32(x20 + 0x18)) goto L_20F73C0;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F73C4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), local_b8);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t2;
                goto L_20F722C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t2;
            L_20F722C:
            t3 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_20F7388;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_20F73C4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = this.faction;
                x28 = MEM64(x23 + 0xA8);
                goto L_20F725C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = this.faction;
            x28 = MEM64(x23 + 0xA8);
            L_20F725C:
            t4 = UnityEngine.Object.op_Inequality(x28, x25);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F733C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsStaticOrTreatAsStatic(x23);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20F733C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20F728C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20F728C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20F72A4;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x22 + 0x7FB) = 1;
            L_20F72A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F72B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F72B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20F73C4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_20F72D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_20F72D8:
            if (*(0x3B07B16) != 0) goto L_20F72F8;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            *(0x3B07B16) = 1;
            L_20F72F8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20F730C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20F730C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F73C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F73C4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_20F73C4;
            if ((f9 - f8) > ((int)(MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x1C)))) goto L_20F7388;
            L_20F733C:
            if (x26 >= MEM32(x20 + 0x18)) goto L_20F73C0;
            local_10 = local_b10;
            local_18 = local_b18;
            local_0 = local_b0;
            if (this.discoveredUnits == 0) {
                x0 = this.discoveredUnits;
                x1 = MEM32(x23 + 0xD8);
                goto L_20F73C4;
            }
            local_30 = local_b0;
            local_38 = local_8;
            local_50 = local_20;
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.Add(this.discoveredUnits, MEM32(x23 + 0xD8), (sp + 0x30));
            L_20F7388:
            if ((x26 + 1) < MEM32(x20 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_20F71A8;
            }
            L_20F739C:
            return;
            L_20F73C0:
            il2cpp_helper_0xB0EBC8(x0);
            L_20F73C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F73C8 Offset: 0x20F73C8
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x20F73D0 Offset: 0x20F73D0
        public void set_Faction(Faction value)
        {
            this.faction = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x20F73D8 Offset: 0x20F73D8
        public IEnumerable<int> get_DiscoveredTraderIds()
        {
            return this.discoveredTraderIds;
        }

        // RVA: 0x20F73E0 Offset: 0x20F73E0
        public void PerformScan(Sector sector, Vector3 sectorPosition, float range, Unit scanner)
        {
            if ((*(0x3B0BC16) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = this;
                x21 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = range;
                x4 = scanner;
                goto L_20F7458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BC16) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F7458:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F7468;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20F7468:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_20F7488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_20F7488:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20F749C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20F749C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7678;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F7678;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20F7678;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x31) == 0) goto L_20F7658;
            if (sector == 0) goto L_20F7678;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_20F74F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_20F74F8:
            if (MEM8(x24 + 0xB16) != 0) goto L_20F7514;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20F7514:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20F7528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20F7528:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7678;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F7678;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_20F7678;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x30);
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F7564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x30);
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F7564:
            if (MEM8(x24 + 0xB16) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_20F7588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            x21 = MEM64(MEM64(x0 + 0xB8));
            L_20F7588:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20F759C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20F759C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7678;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C8));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x21, t1, 2, 0, x4);
            if (t2 < 1) goto L_20F7658;
            x21 = t2;
            x22 = 0;
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_20F75F0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F7604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F7604:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20F7678;
            if (x22 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20F767C;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x22) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x22) + 0x20);
                goto L_20F7678;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x22) + 0x20));
            if (this.faction == 0) {
                x0 = t3;
                goto L_20F7678;
            }
            if (MEM64(this.faction + 0x30) == 0) {
                x0 = MEM64(this.faction + 0x30);
                x1 = t3;
                goto L_20F7678;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.QueueUnitForProcessing(MEM64(this.faction + 0x30), t3, sectorPosition);
            if (x21 != (x22 + 1)) {
                x22 = (x22 + 1);
                goto L_20F75F0;
            }
            L_20F7658:
            return;
            L_20F7678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F767C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20F7840 Offset: 0x20F7840
        public void PerformScanImmediate(Sector sector, Vector3 sectorPosition, float range, Unit scanner, bool callOnNewUnitScanned = True)
        {
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            if ((*(0x3B0BC17) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = this;
                x21 = range;
                x22 = sector;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = range;
                x4 = scanner;
                x5 = callOnNewUnitScanned;
                goto L_20F78CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BC17) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F78CC:
            local_8 = 0;
            local_0 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20F78E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20F78E4:
            if (*(0x3B07B16) != 0) {
                x25 = 0x3b07000;
                goto L_20F7904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x25 = 0x3b07000;
            L_20F7904:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F7918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F7918:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7B30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F7B30;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20F7B30;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x31) == 0) goto L_20F7B08;
            if (sector == 0) goto L_20F7B30;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_20F7974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_20F7974:
            if (MEM8(x25 + 0xB16) != 0) goto L_20F7990;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_20F7990:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F79A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F79A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7B30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F7B30;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_20F7B30;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x30);
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F79E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) + 0x30);
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F79E0:
            if (MEM8(x25 + 0xB16) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_20F7A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_20F7A04:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F7A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F7A18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7B30;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C8));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x22, t1, 2, 0, x4);
            if (t2 < 1) goto L_20F7B08;
            x21 = (range & 1);
            x22 = t2;
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_20F7A70:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20F7A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20F7A84:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20F7B30;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20F7B34;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_20F7B30;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_20F7B30;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x1B8))(t3, MEM64(MEM64(t3) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            Pixelfactor.Maths.GetDistanceIgnoreY(sp, (sp + 0x10));
            if (this.faction == 0) goto L_20F7B30;
            if (MEM64(this.faction + 0x30) == 0) {
                x0 = MEM64(this.faction + 0x30);
                goto L_20F7B30;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ProcessScannedItem(MEM64(this.faction + 0x30), t3, sectorPosition, x21, x4);
            if (x22 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_20F7A70;
            }
            L_20F7B08:
            return;
            L_20F7B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F7B34:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20F7E08 Offset: 0x20F7E08
        public bool IsUnitDetectable(Unit unit)
        {
            if ((*(0x3B0BC18) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20F7E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BC18) = 1;
            L_20F7E54:
            if (unit == 0) goto L_20F8000;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t1 & 1) == 0) goto L_20F7EE0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_20F7E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.faction;
            L_20F7E84:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsOwnedByFactionOrAlliedTo(unit, x20);
            if ((t2 & 1) == 0) goto L_20F7EA0;
            x0 = 1;
            goto L_20F7EE4;
            L_20F7EA0:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_20F7EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA8);
            L_20F7EBC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20F7EF4;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t3;
                goto L_20F8000;
            }
            if (MEM8(MEM64(unit + 0xA8) + 0x60) == 0) goto L_20F7EF4;
            L_20F7EE0:
            x0 = 0;
            L_20F7EE4:
            return x0;
            L_20F7EF4:
            t4 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(unit);
            if ((t4 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20F7F90;
            }
            t5 = UnityEngine.Time.get_time();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t5;
                f9 = MEM32(unit + 0x40);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20F7F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t5;
            f9 = MEM32(unit + 0x40);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20F7F2C:
            if (*(0x3B07B16) != 0) goto L_20F7F4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20F7F4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20F7F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20F7F60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F8000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F8000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20F8000;
            x0 = (f8 > (f9 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x84)) ? 1 : 0);
            goto L_20F7EE4;
            L_20F7F90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20F7FA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20F7FA0:
            if (*(0x3B07B16) != 0) goto L_20F7FC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20F7FC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20F7FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20F7FD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F8000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F8000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20F8000;
            x0 = (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x47) != 0 ? 1 : 0);
            goto L_20F7EE4;
            L_20F8000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F8004 Offset: 0x20F8004
        public int GetMinSectorJumpCount(Sector sector1, Sector sector2)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(this, sector1, sector2);
            if (t1 == 0) goto L_20F8018;
            x0 = MEM32(t1 + 0x10);
            goto L_20F801C;
            L_20F8018:
            x0 = -1;
            L_20F801C:
            return x0;
        }

        // RVA: 0x20F8240 Offset: 0x20F8240
        public void ClearCachedUniversePaths()
        {
            if ((*(0x3B0BC19) & 1) != 0) {
                x19 = this;
                goto L_20F826C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.Clear()));
            *(0x3B0BC19) = 1;
            L_20F826C:
            if (this.cachedUniversePaths == 0) {
                x0 = this.cachedUniversePaths;
                goto L_20F828C;
            }
            System.Collections.Generic.Dictionary<ulong, object>.Clear(this.cachedUniversePaths); // tail call
            return;
            L_20F828C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F4A9C Offset: 0x20F4A9C
        public void ClearCachedPathsBetweenSectorsTwoWay(Sector s1, Sector s2)
        {
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedPathsBetweenSectors(this, s1, s2);
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedPathsBetweenSectors(this, s2, s1); // tail call
            return;
        }

        // RVA: 0x20F8290 Offset: 0x20F8290
        private void ClearCachedPathsBetweenSectors(Sector s1, Sector s2)
        {
            if ((*(0x3B0BC1A) & 1) != 0) {
                x0 = this;
                x1 = s1;
                x19 = this;
                x2 = s2;
                x20 = s2;
                x21 = s1;
                goto L_20F82D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0BC1A) = 1;
            L_20F82D4:
            if (s1 == 0) goto L_20F8338;
            if (s2 == 0) goto L_20F8338;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM32(s2 + 0x70);
                x21 = MEM32(s1 + 0x70);
                goto L_20F82FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM32(s2 + 0x70);
            x21 = MEM32(s1 + 0x70);
            L_20F82FC:
            t1 = Pixelfactor.IP.Helper.OrderedPairId(x21, x20);
            if (this.cachedUniversePaths == 0) {
                x0 = t1;
                goto L_20F8338;
            }
            return System.Collections.Generic.Dictionary<ulong, object>.Remove(this.cachedUniversePaths, t1); // tail call
            L_20F8338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F8024 Offset: 0x20F8024
        public UniversePath GetUniversePath(Sector s1, Sector s2)
        {
            if ((*(0x3B0BC1B) & 1) != 0) {
                x1 = s1;
                x19 = this;
                x2 = s2;
                x20 = s2;
                x21 = s1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20F80A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.CachedUniversePath));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC1B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20F80A4:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F80B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20F80B8:
            t1 = UnityEngine.Object.op_Equality(s1, 0);
            if ((t1 & 1) != 0) {
                x23 = 0;
                goto L_20F8224;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F80E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20F80E0:
            t2 = UnityEngine.Object.op_Equality(s2, 0);
            if ((t2 & 1) != 0) {
                x23 = 0;
                goto L_20F8224;
            }
            if (s1 == 0) {
                x0 = t2;
                goto L_20F823C;
            }
            if (s2 == 0) {
                x0 = t2;
                goto L_20F823C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x22 = MEM32(s1 + 0x70);
                x23 = MEM32(s2 + 0x70);
                goto L_20F8120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x22 = MEM32(s1 + 0x70);
            x23 = MEM32(s2 + 0x70);
            L_20F8120:
            t3 = Pixelfactor.IP.Helper.OrderedPairId(x22, x23);
            if (this.cachedUniversePaths == 0) {
                x0 = t3;
                goto L_20F823C;
            }
            t4 = System.Collections.Generic.Dictionary<ulong, object>.TryGetValue(this.cachedUniversePaths, t3, (sp + 8));
            if ((t4 & 1) == 0) {
                x22 = t3;
                goto L_20F818C;
            }
            t5 = UnityEngine.Time.get_time();
            if (0 == 0) goto L_20F823C;
            if ((t5 - *(0x18)) >= 0) {
                x22 = t3;
                goto L_20F818C;
            }
            x23 = *(0x10);
            goto L_20F8224;
            L_20F818C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.CachedUniversePath));
                goto L_20F81AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionIntel.CachedUniversePath));
            L_20F81AC:
            t6 = Pixelfactor.IP.Engine.Factions.Intel.IntelUniversePathCalculator.Calculate(this, s1, s2, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20F823C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            t7 = UnityEngine.Time.get_time();
            MEM32((x0 + 0x10) + 0x8) = t7;
            if (this.cachedUniversePaths == 0) {
                x0 = this.cachedUniversePaths;
                goto L_20F823C;
            }
            System.Collections.Generic.Dictionary<ulong, object>.set_Item(this.cachedUniversePaths, x22, x0);
            x23 = t6;
            L_20F8224:
            return x23;
            L_20F823C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F8344 Offset: 0x20F8344
        public bool HasPathFromToSector(Sector s1, Sector s2)
        {
            if ((*(0x3B0BC1C) & 1) != 0) {
                x0 = this;
                x1 = s1;
                x19 = s2;
                x2 = s2;
                x20 = s1;
                x21 = this;
                goto L_20F8388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0BC1C) = 1;
            L_20F8388:
            local_8 = 0;
            if (s1 == 0) goto L_20F8408;
            if (s2 == 0) goto L_20F8408;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x19 = MEM32(s2 + 0x70);
                x20 = MEM32(s1 + 0x70);
                x21 = this.cachedUniversePaths;
                goto L_20F83B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x19 = MEM32(s2 + 0x70);
            x20 = MEM32(s1 + 0x70);
            x21 = this.cachedUniversePaths;
            L_20F83B8:
            t1 = Pixelfactor.IP.Helper.OrderedPairId(x20, x19);
            if (x21 == 0) {
                x0 = t1;
                goto L_20F8408;
            }
            t2 = System.Collections.Generic.Dictionary<ulong, object>.TryGetValue(x21, t1, (sp + 8));
            return (t2 & (0 != 0 ? 1 : 0));
            L_20F8408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F840C Offset: 0x20F840C
        public bool AreSectorsConnected(Sector s1, Sector s2)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(this, s1, s2);
            if (t1 == 0) {
                x0 = t1;
                goto L_20F8424;
            }
            L_20F8424:
            return x0;
        }

        // RVA: 0x20F842C Offset: 0x20F842C
        public void InvalidateCachedPaths()
        {
            if ((*(0x3B0BC1D) & 1) != 0) {
                x19 = this;
                goto L_20F8458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>.Clear()));
            *(0x3B0BC1D) = 1;
            L_20F8458:
            if (this.cachedUniversePaths == 0) {
                x0 = this.cachedUniversePaths;
                goto L_20F8478;
            }
            System.Collections.Generic.Dictionary<ulong, object>.Clear(this.cachedUniversePaths); // tail call
            return;
            L_20F8478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F847C Offset: 0x20F847C
        public bool TrySharePathWithFaction(Sector s1, Sector s2, Faction otherFaction)
        {
            if ((*(0x3B0BC1E) & 1) != 0) {
                x19 = s2;
                x20 = otherFaction;
                x21 = s1;
                x22 = this;
                x3 = otherFaction;
                goto L_20F84F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniversePathNode>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniversePathNode>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniversePathNode>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC1E) = 1;
            L_20F84F0:
            local_20 = f0;
            local_28 = f0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(this, s1, s2);
            if (t1 == 0) {
                x19 = t1;
                goto L_20F85B4;
            }
            if (MEM64(t1 + 0x18) == 0) {
                x0 = MEM64(t1 + 0x18);
                x19 = t1;
                goto L_20F85E0;
            }
            t2 = System.Collections.Generic.List<UniversePathNode>.GetEnumerator(MEM64(t1 + 0x18));
            local_20 = local_0;
            local_28 = local_8;
            x0 = t2;
            x19 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniversePathNode>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniversePathNode>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20F854C:
            t3 = System.Collections.Generic.List.Enumerator<UniversePathNode>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F85A8;
            }
            if (otherFaction == 0) {
                x0 = t3;
                goto L_20F85D4;
            }
            if (MEM64(otherFaction + 0xA0) == 0) {
                x0 = MEM64(otherFaction + 0xA0);
                goto L_20F85D8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(MEM64(otherFaction + 0xA0), local_38);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = local_30;
                goto L_20F8580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = local_30;
            L_20F8580:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F854C;
            }
            if (MEM64(otherFaction + 0xA0) == 0) {
                x0 = MEM64(otherFaction + 0xA0);
                goto L_20F85DC;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormhole(MEM64(otherFaction + 0xA0), x21);
            goto L_20F854C;
            L_20F85A8:
            System.Collections.Generic.List.Enumerator<UniversePathNode>.Dispose((sp + 0x20));
            L_20F85B4:
            return (x19 != 0 ? 1 : 0);
            L_20F85D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F85D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F85DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F85E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F8600;
            L_20F8600:
            if (x1 != 1) {
                x20 = x0;
                goto L_20F8634;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<UniversePathNode>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20F85B4;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_20F8634:
            x21 = 0;
            goto L_20F8640;
            L_20F8640:
            System.Collections.Generic.List.Enumerator<UniversePathNode>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20F8658;
            _Unwind_Resume(x20);
            L_20F8658:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F8664 Offset: 0x20F8664
        public void .ctor()
        {
            if ((*(0x3B0BC1F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, double>));
                goto L_20F8720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HashSet<int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, HashSet<int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, double>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0BC1F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, double>));
            L_20F8720:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.Dictionary<int, double>.ctor(x0, 8);
            this.sectorHostileShipDetectionTimes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.Dictionary<int, double>.ctor(x0, 8);
            this.sectorHostileStationDetectionTimes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.discoveredTraderIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.DiscoveredSectorIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.EnteredWormholeIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<ulong, FactionIntel.CachedUniversePath>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.Dictionary<ulong, object>.ctor(x0);
            this.cachedUniversePaths = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.Dictionary<int, FactionIntel.DiscoveredUnitData>.ctor(x0, 0xc8);
            this.discoveredUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<UnitType, HashSet<int>>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.discoveredUnitsByType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, HashSet<int>>));
            if (x0 == 0) goto L_20F8904;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.discoveredUnitsBySector = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20F8904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F8908 Offset: 0x20F8908
        private void <DiscoverAllWormholes>b__66_0(Unit unit)
        {
            if ((*(0x3B0BC20) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20F8944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC20) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20F8944:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20F8954;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20F8954:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_20F89AC;
            if (unit == 0) {
                x0 = t1;
                goto L_20F89BC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t2 & 1) == 0) goto L_20F89AC;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 8) goto L_20F89AC;
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(this, unit, 1); // tail call
            L_20F89AC:
            return;
            L_20F89BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
