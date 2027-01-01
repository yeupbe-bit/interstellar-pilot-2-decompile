// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding
// TypeDefIndex: 1435
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding
{
    public static class WorldSeederUnitDiscovery
    {
        // ---- Methods ----

        // RVA: 0x1FE6CB4 Offset: 0x1FE6CB4
        public static void SeedFactionStaticIntel(Faction faction, Sector homeSector, FactionIntelSeederSettings intelSeederSettings, float intelMultiplier = 1, List<Unit> excludeUnits)
        {
            if ((*(0x3B0B36E) & 1) != 0) {
                f8 = f0;
                x1 = homeSector;
                x19 = faction;
                x2 = intelSeederSettings;
                x20 = intelSeederSettings;
                x21 = 0x3b0b000;
                x22 = intelMultiplier;
                x25 = homeSector;
                x3 = intelMultiplier;
                x4 = excludeUnits;
                goto L_1FE6E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<WorldSeederUnitDiscoverySectorNode, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} does not have a home sector. Cannot seed discovery" /* string literal */);
            *(0x3B0B36E) = 1;
            f8 = f0;
            x21 = 0x3b0b000;
            L_1FE6E94:
            local_98 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = 0;
            local_48 = 0;
            if (intelMultiplier == 0) {
                x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x26 = &slot(typeof(UnityEngine.Object));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                goto L_1FE6F9C;
            }
            if (MEM32(intelMultiplier + 0x18) < 1) {
                x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x26 = &slot(typeof(UnityEngine.Object));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                goto L_1FE6F9C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) {
                x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                goto L_1FE74F0;
            }
            System.Collections.Generic.HashSet<int>.ctor(x0);
            t1 = System.Collections.Generic.List<object>.GetEnumerator(intelMultiplier);
            local_90 = local_20;
            local_a0 = local_30;
            x0 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            L_1FE6F30:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE6FA4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FE6F54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FE6F54:
            t3 = UnityEngine.Object.op_Inequality(intelMultiplier, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FE6F30;
            }
            if (intelMultiplier == 0) {
                x0 = t3;
                goto L_1FE74F4;
            }
            t4 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(intelMultiplier + 0xD8));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FE6F30;
            }
            t5 = System.Collections.Generic.HashSet<int>.Add(x21, MEM32(intelMultiplier + 0xD8));
            x0 = t5;
            goto L_1FE6F30;
            L_1FE6F9C:
            x21 = 0;
            goto L_1FE6FB0;
            L_1FE6FA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1FE6FB0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FE6FC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FE6FC0:
            t6 = UnityEngine.Object.op_Inequality(homeSector, 0);
            if ((t6 & 1) == 0) goto L_1FE749C;
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetSeedBaseStaticIntelValue(faction, intelSeederSettings);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FE74F0;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x14);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            if (x0 == 0) {
                x24 = x0;
                goto L_1FE74F0;
            }
            local_18 = x0;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x14);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>));
            if (x0 == 0) {
                x24 = x0;
                goto L_1FE74F0;
            }
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.ctor(x0, 10);
            local_20 = homeSector;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), homeSector);
            local_28 = 0;
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Enqueue(x0, homeSector, 0);
            if (MEM32(x0 + 0x28) < 1) goto L_1FE74CC;
            local_10 = x0;
            f9 = (t7 * f8);
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = x0;
            x24 = x0;
            x28 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            L_1FE70C0:
            t8 = Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Dequeue(x24);
            if (homeSector == 0) {
                x0 = t8;
                goto L_1FE74F0;
            }
            t9 = System.Collections.Generic.HashSet<int>.Add(x0, MEM32(homeSector + 0x70));
            if (faction == 0) {
                x0 = t9;
                goto L_1FE74F0;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE74F0;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(MEM64(faction + 0xA0), homeSector);
            t10 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(homeSector, 0x10);
            if (t10 == 0) goto L_1FE71F4;
            t11 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetProbabilityOfDiscoveringAnyAsteroidsInSector(faction, homeSector);
            t12 = UnityEngine.Random.get_value();
            if (t12 >= 0) {
                f8 = t11;
                goto L_1FE71F4;
            }
            t13 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetProbabilityOfDiscoveringAsteroidInSector(faction, homeSector);
            t14 = System.Collections.Generic.HashSet<object>.GetEnumerator(t10);
            local_70 = homeSector;
            local_80 = local_30;
            f8 = t13;
            x0 = t14;
            L_1FE7184:
            t15 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1FE71E0;
            }
            if (x21 == 0) {
                x26 = t10;
                goto L_1FE71B4;
            }
            if (t10 == 0) {
                x0 = t15;
                goto L_1FE72E8;
            }
            t16 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(t10 + 0xD8));
            if ((t16 & 1) != 0) {
                x0 = t16;
                goto L_1FE7184;
            }
            x26 = t10;
            L_1FE71B4:
            t17 = UnityEngine.Random.get_value();
            if (t17 >= 0) goto L_1FE7184;
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE72F0;
            }
            t18 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(faction + 0xA0), x26, 1);
            x0 = t18;
            goto L_1FE7184;
            L_1FE71E0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            L_1FE71F4:
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(x23);
            if (MEM64(homeSector + 0xB8) == 0) {
                x0 = MEM64(homeSector + 0xB8);
                goto L_1FE74F0;
            }
            t19 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(homeSector + 0xB8));
            local_50 = homeSector;
            local_58 = 0;
            x0 = t19;
            L_1FE722C:
            t20 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x50));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1FE72B0;
            }
            local_40 = local_60;
            t21 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x40));
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_1FE722C;
            }
            if (x21 == 0) {
                x0 = t21;
                goto L_1FE727C;
            }
            if (0 == 0) {
                x0 = t21;
                goto L_1FE72C8;
            }
            if (*(0x68) == 0) {
                x0 = t21;
                goto L_1FE72D0;
            }
            t22 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(*(0x68) + 0xD8));
            if ((t22 & 1) != 0) {
                x0 = t22;
                goto L_1FE722C;
            }
            x0 = t22;
            L_1FE727C:
            if (0 == 0) goto L_1FE72D8;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.CalculateSectorVisitPriority(faction, *(0x18), intelSeederSettings);
            if (0 == 0) goto L_1FE72E0;
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(x23, *(0x68), MEM64(x28));
            goto L_1FE722C;
            L_1FE72B0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            goto L_1FE738C;
            L_1FE72C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE74F4;
            L_1FE72D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE74F4;
            L_1FE72D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE74F4;
            L_1FE72E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE74F4;
            L_1FE72E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE74F4;
            L_1FE72F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE74F4;
            L_1FE738C:
            if (MEM32(x23 + 0x28) <= 0) goto L_1FE73A8;
            if (intelSeederSettings == 0) goto L_1FE74F0;
            if (f9 > MEM32(intelSeederSettings + 0x2C)) goto L_1FE73BC;
            L_1FE73A8:
            if (MEM32(x24 + 0x28) >= 1) goto L_1FE70C0;
            goto L_1FE74CC;
            L_1FE73BC:
            t23 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(x23);
            if (t23 == 0) {
                x0 = t23;
                goto L_1FE74F0;
            }
            if (MEM64(t23 + 0xB8) == 0) {
                x0 = t23;
                x1 = t23;
                goto L_1FE74F0;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                x1 = t23;
                goto L_1FE74F0;
            }
            t24 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(faction + 0xA0), t23, 1);
            if (intelSeederSettings == 0) {
                x0 = t24;
                x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
                goto L_1FE74F0;
            }
            if (MEM32(intelSeederSettings + 0x18) <= x24) {
                f9 = (f9 - MEM32(intelSeederSettings + 0x2C));
                x0 = t24;
                x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
                goto L_1FE738C;
            }
            if ((f9 - MEM32(intelSeederSettings + 0x2C)) <= MEM32(intelSeederSettings + 0x30)) {
                f9 = (f9 - MEM32(intelSeederSettings + 0x2C));
                x0 = t24;
                x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
                goto L_1FE738C;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
                goto L_1FE74F0;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormhole(MEM64(faction + 0xA0), MEM64(t23 + 0xB8));
            if (MEM64(MEM64(t23 + 0xB8) + 0x18) == 0) {
                x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
                goto L_1FE74F0;
            }
            t25 = System.Collections.Generic.HashSet<int>.Contains(x0, MEM32(MEM64(MEM64(t23 + 0xB8) + 0x18) + 0x70));
            if ((t25 & 1) != 0) {
                f9 = ((f9 - MEM32(intelSeederSettings + 0x2C)) - MEM32(intelSeederSettings + 0x30));
                x0 = t25;
                x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
                goto L_1FE738C;
            }
            t26 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.CalculateSectorVisitPriority(faction, MEM64(MEM64(t23 + 0xB8) + 0x18), intelSeederSettings);
            local_20 = MEM64(MEM64(t23 + 0xB8) + 0x18);
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), MEM64(MEM64(t23 + 0xB8) + 0x18));
            local_28 = (x24 + 1);
            Pixelfactor.IP.PriorityQueue<WorldSeederUnitDiscoverySectorNode, float>.Enqueue(x0, MEM64(MEM64(t23 + 0xB8) + 0x18), (x24 + 1));
            f8 = t26;
            f9 = ((f9 - MEM32(intelSeederSettings + 0x2C)) - MEM32(intelSeederSettings + 0x30));
            x25 = MEM64(MEM64(t23 + 0xB8) + 0x18);
            goto L_1FE738C;
            L_1FE749C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Faction {0} does not have a home sector. Cannot seed discovery" /* string literal */);
                goto L_1FE74BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Faction {0} does not have a home sector. Cannot seed discovery" /* string literal */);
            L_1FE74BC:
            UnityEngine.Debug.LogWarning(MEM64(x20), faction);
            L_1FE74CC:
            return;
            L_1FE74F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE74F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x0;
            x26 = 0;
            goto L_1FE7528;
            L_1FE7528:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x70));
            if (x26 == 0) goto L_1FE7564;
            il2cpp_helper_0xAF5570(x26);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            if (x25 != 0) goto L_1FE756C;
            x22 = x0;
            L_1FE7564:
            _Unwind_Resume(x22);
            L_1FE756C:
            il2cpp_helper_0xAF5570(x25);
            goto L_1FE7584;
            L_1FE7584:
            if (x1 != 1) {
                x22 = x0;
                goto L_1FE75B8;
            }
            t27 = __cxa_begin_catch(x0);
            t28 = __cxa_end_catch(t27);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t27) == 0) goto L_1FE6FB0;
            il2cpp_helper_0xAF5570(MEM64(t27));
            x22 = x0;
            L_1FE75B8:
            x23 = 0;
            goto L_1FE75C4;
            L_1FE75C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x23 == 0) goto L_1FE7564;
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE7788 Offset: 0x1FE7788
        private static float GetProbabilityOfDiscoveringAsteroidInSector(Faction faction, Sector sector)
        {
            if ((*(0x3B0B36F) & 1) != 0) {
                x0 = faction;
                x1 = sector;
                x19 = faction;
                x20 = sector;
                goto L_1FE77B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B36F) = 1;
            L_1FE77B8:
            if (faction == 0) goto L_1FE7864;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x70);
                goto L_1FE77D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x70);
            L_1FE77D8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FE7838;
            }
            if (sector == 0) {
                x0 = t1;
                goto L_1FE7864;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(sector, MEM64(faction + 0x70));
            f0 = ((max((((float)(t2) / ?) >= 0 ? min(((float)(t2) / ?), ?) : 0), 0) * *(0x2B42998)) + ?);
            x0 = t2;
            goto L_1FE783C;
            L_1FE7838:
            f0 = ?;
            L_1FE783C:
            return x0;
            L_1FE7864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE76A0 Offset: 0x1FE76A0
        private static float GetProbabilityOfDiscoveringAnyAsteroidsInSector(Faction faction, Sector sector)
        {
            if ((*(0x3B0B370) & 1) != 0) {
                x0 = faction;
                x1 = sector;
                x19 = sector;
                x20 = faction;
                goto L_1FE76D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B370) = 1;
            L_1FE76D4:
            if (faction == 0) goto L_1FE7784;
            if (MEM32(faction + 0x1B4) != 4) goto L_1FE76EC;
            f8 = ?;
            goto L_1FE7770;
            L_1FE76EC:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x70);
                goto L_1FE7708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x70);
            L_1FE7708:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                f8 = *(0x2B421D8);
                x0 = t1;
                goto L_1FE7770;
            }
            if (sector == 0) {
                x0 = t1;
                goto L_1FE7784;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(sector, MEM64(faction + 0x70));
            if (((t2 >> 31) & 1) != 0) {
                f8 = *(0x2B421D8);
                x0 = t2;
                goto L_1FE7770;
            }
            f8 = ((max((((float)(t2) / ?) >= 0 ? min(((float)(t2) / ?), ?) : 0), 0) * *(0x2B42998)) + ?);
            x0 = t2;
            L_1FE7770:
            return x0;
            L_1FE7784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE7868 Offset: 0x1FE7868
        private static float CalculateSectorVisitPriority(Faction faction, Sector sector, FactionIntelSeederSettings intelSeederSettings)
        {
            if (faction == 0) {
                x0 = faction;
                x1 = sector;
                x2 = intelSeederSettings;
                goto L_1FE78B4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetSectorPreference(sector, MEM64(faction + 0x68));
            t2 = UnityEngine.Random.get_value();
            if (intelSeederSettings == 0) goto L_1FE78B4;
            return x0;
            L_1FE78B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE78B8 Offset: 0x1FE78B8
        public static void SeedFactionUnitIntel(Faction faction, Sector homeSector, FactionIntelSeederSettings intelSeederSettings, float intelMultiplier = 1, List<Unit> excludeUnits)
        {
            if ((*(0x3B0B371) & 1) != 0) {
                f9 = f0;
                x1 = homeSector;
                x19 = faction;
                x2 = intelSeederSettings;
                x20 = intelSeederSettings;
                x21 = 0x3b0b000;
                x22 = intelMultiplier;
                x24 = homeSector;
                x3 = intelMultiplier;
                x4 = excludeUnits;
                goto L_1FE7A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} does not have a home sector. Cannot seed discovery" /* string literal */);
            *(0x3B0B371) = 1;
            f9 = f0;
            x21 = 0x3b0b000;
            L_1FE7A40:
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = 0;
            local_38 = 0;
            if (intelMultiplier == 0) {
                x25 = &slot(methodof(System.Collections.Generic.HashSet<int>..ctor()));
                x26 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_1FE7B40;
            }
            if (MEM32(intelMultiplier + 0x18) < 1) {
                x25 = &slot(methodof(System.Collections.Generic.HashSet<int>..ctor()));
                x26 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_1FE7B40;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) {
                x25 = &slot(methodof(System.Collections.Generic.HashSet<int>..ctor()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_1FE822C;
            }
            System.Collections.Generic.HashSet<int>.ctor(x0);
            t1 = System.Collections.Generic.List<object>.GetEnumerator(intelMultiplier);
            local_80 = local_10;
            local_90 = local_20;
            x0 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            x26 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FE7AD4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE7B48;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1FE7AF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FE7AF8:
            t3 = UnityEngine.Object.op_Equality(intelMultiplier, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FE7AD4;
            }
            if (intelMultiplier == 0) {
                x0 = t3;
                goto L_1FE8230;
            }
            t4 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(intelMultiplier + 0xD8));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FE7AD4;
            }
            t5 = System.Collections.Generic.HashSet<int>.Add(x21, MEM32(intelMultiplier + 0xD8));
            x0 = t5;
            goto L_1FE7AD4;
            L_1FE7B40:
            x21 = 0;
            goto L_1FE7B5C;
            L_1FE7B48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            L_1FE7B5C:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1FE7B6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FE7B6C:
            t6 = UnityEngine.Object.op_Inequality(homeSector, 0);
            if ((t6 & 1) == 0) goto L_1FE7C38;
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetSeedBaseNonStaticIntelValue(faction, intelSeederSettings);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>));
            if (x0 == 0) goto L_1FE822C;
            System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.ctor(x0);
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1FE822C;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            local_10 = homeSector;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), homeSector);
            local_18 = 0;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) {
                x1 = homeSector;
                x2 = 0;
                x25 = &slot(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.Add()));
                goto L_1FE822C;
            }
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                f10 = t7;
                x2 = 0;
                x22 = x0;
                x23 = x0;
                x25 = &slot(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.Add()));
                x9 = methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.Add());
                goto L_1FE7C6C;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = homeSector;
            MEM64(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), 0);
            f10 = t7;
            x22 = x0;
            x23 = x0;
            x25 = &slot(methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.Add()));
            goto L_1FE7C80;
            L_1FE7C38:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Faction {0} does not have a home sector. Cannot seed discovery" /* string literal */);
                goto L_1FE7C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Faction {0} does not have a home sector. Cannot seed discovery" /* string literal */);
            L_1FE7C58:
            UnityEngine.Debug.LogWarning(MEM64(x20), faction);
            goto L_1FE8200;
            L_1FE7C6C:
            System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.AddWithResize(x22, x1);
            L_1FE7C80:
            if (MEM32(x22 + 0x18) < 1) goto L_1FE8200;
            f11 = (f10 * f9);
            f8 = *(0x2ADE7A0);
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_1FE7CA8:
            t8 = System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.get_Item(x22, 0);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FE822C;
            }
            System.Collections.Generic.HashSet<int>.Add(x23, MEM32(t8 + 0x70));
            System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.RemoveAt(x22, 0);
            t9 = powf(f8, (float)(x1));
            t10 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t8, 2);
            if (t10 == 0) {
                f9 = t9;
                x24 = x1;
                x25 = t8;
                goto L_1FE7DD8;
            }
            t11 = System.Collections.Generic.HashSet<object>.GetEnumerator(t10);
            local_60 = homeSector;
            local_70 = local_20;
            f9 = t9;
            x0 = t11;
            x24 = x1;
            x25 = t8;
            L_1FE7D44:
            t12 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FE7DC4;
            }
            if (x21 == 0) goto L_1FE7D74;
            if (x26 == 0) {
                x0 = t12;
                goto L_1FE8060;
            }
            t13 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(x26 + 0xD8));
            if ((t13 & 1) != 0) {
                x0 = t13;
                goto L_1FE7D44;
            }
            L_1FE7D74:
            t14 = UnityEngine.Random.get_value();
            if (x20 == 0) goto L_1FE8050;
            t15 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetStationDiscoveryProbabilityMultiplier(x26);
            if (t14 >= 0) goto L_1FE7D44;
            if (faction == 0) goto L_1FE8070;
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE8078;
            }
            t16 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(faction + 0xA0), x26, 1);
            x0 = t16;
            goto L_1FE7D44;
            L_1FE7DC4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            L_1FE7DD8:
            t17 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x25, 4);
            if (t17 == 0) goto L_1FE7EA4;
            t18 = System.Collections.Generic.HashSet<object>.GetEnumerator(t17);
            local_60 = homeSector;
            local_70 = local_20;
            x0 = t18;
            L_1FE7E10:
            t19 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t19 & 1) == 0) {
                x0 = t19;
                goto L_1FE7E90;
            }
            if (x21 == 0) goto L_1FE7E40;
            if (x26 == 0) {
                x0 = t19;
                goto L_1FE8068;
            }
            t20 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(x26 + 0xD8));
            if ((t20 & 1) != 0) {
                x0 = t20;
                goto L_1FE7E10;
            }
            L_1FE7E40:
            t21 = UnityEngine.Random.get_value();
            if (x20 == 0) goto L_1FE8058;
            t22 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetDiscoveryProbabilityBasedOnDistanceFromSectorOrigin(x26);
            if (t21 >= 0) goto L_1FE7E10;
            if (faction == 0) goto L_1FE8080;
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE8088;
            }
            t23 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(faction + 0xA0), x26, 1);
            x0 = t23;
            goto L_1FE7E10;
            L_1FE7E90:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            L_1FE7EA4:
            if (MEM64(x25 + 0xB8) == 0) {
                x0 = MEM64(x25 + 0xB8);
                goto L_1FE822C;
            }
            t24 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x25 + 0xB8));
            local_40 = homeSector;
            local_48 = 0;
            x0 = t24;
            x24 = (x24 + 1);
            L_1FE7ECC:
            t25 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t25 & 1) == 0) {
                x0 = t25;
                goto L_1FE8024;
            }
            local_30 = local_50;
            t26 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x30));
            if ((t26 & 1) == 0) {
                x0 = t26;
                goto L_1FE7ECC;
            }
            if (local_50 == 0) {
                x0 = t26;
                goto L_1FE8048;
            }
            t27 = System.Collections.Generic.HashSet<int>.Contains(x23, MEM32(local_50 + 0x70));
            if ((t27 & 1) != 0) {
                x0 = t27;
                goto L_1FE7ECC;
            }
            if (x21 == 0) {
                x0 = t27;
                goto L_1FE7F38;
            }
            if (0 == 0) {
                x0 = t27;
                goto L_1FE80A8;
            }
            if (*(0x68) == 0) {
                x0 = t27;
                goto L_1FE80A0;
            }
            t28 = System.Collections.Generic.HashSet<int>.Contains(x21, MEM32(*(0x68) + 0xD8));
            if ((t28 & 1) != 0) {
                x0 = t28;
                goto L_1FE7ECC;
            }
            x0 = t28;
            L_1FE7F38:
            if (faction == 0) goto L_1FE8090;
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE8098;
            }
            t29 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(faction + 0xA0), local_50);
            if ((t29 & 1) == 0) {
                x0 = t29;
                goto L_1FE7ECC;
            }
            if (0 == 0) {
                x0 = t29;
                goto L_1FE80B0;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE80C0;
            }
            t30 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(faction + 0xA0), *(0x68), 0);
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_1FE7ECC;
            }
            if (0 == 0) {
                x0 = t30;
                goto L_1FE80B8;
            }
            if (*(0x60) == 0) {
                x0 = t30;
                goto L_1FE80C8;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FE80D0;
            }
            t31 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(faction + 0xA0), MEM64(*(0x60) + 0x68), 0);
            if ((t31 & 1) == 0) {
                x0 = t31;
                goto L_1FE7ECC;
            }
            local_10 = local_50;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), local_50);
            local_18 = x24;
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x1 = local_50;
                x2 = x24;
                goto L_1FE80D8;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = local_50;
                x2 = x24;
                x9 = methodof(System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.Add());
                goto L_1FE800C;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = local_50;
            MEM64(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) + 0x8) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), 0);
            goto L_1FE7ECC;
            L_1FE800C:
            System.Collections.Generic.List<WorldSeederUnitDiscoverySectorNode>.AddWithResize(x22, x1);
            goto L_1FE7ECC;
            L_1FE8024:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (MEM32(x22 + 0x18) >= 1) goto L_1FE7CA8;
            goto L_1FE8200;
            L_1FE8048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE8098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE80A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE80A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE822C;
            L_1FE80B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE8230;
            L_1FE80B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE8230;
            L_1FE80C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE8230;
            L_1FE80C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE8230;
            L_1FE80D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE8230;
            L_1FE80D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE8230;
            L_1FE8200:
            return;
            L_1FE822C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE8230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x0;
            x26 = 0;
            goto L_1FE828C;
            L_1FE828C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (x26 == 0) goto L_1FE82C8;
            il2cpp_helper_0xAF5570(x26);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (x24 != 0) goto L_1FE82D0;
            x22 = x0;
            L_1FE82C8:
            _Unwind_Resume(x22);
            L_1FE82D0:
            il2cpp_helper_0xAF5570(x24);
            goto L_1FE82E8;
            L_1FE82E8:
            if (x1 != 1) {
                x22 = x0;
                goto L_1FE8324;
            }
            t32 = __cxa_begin_catch(x0);
            t33 = __cxa_end_catch(t32);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (MEM64(t32) == 0) goto L_1FE7B5C;
            il2cpp_helper_0xAF5570(MEM64(t32));
            x22 = x0;
            L_1FE8324:
            x23 = 0;
            goto L_1FE8330;
            L_1FE8330:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (x23 == 0) goto L_1FE82C8;
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE8414 Offset: 0x1FE8414
        private static float GetStationDiscoveryProbabilityMultiplier(Unit station)
        {
            if ((*(0x3B0B372) & 1) != 0) {
                x0 = station;
                x19 = station;
                goto L_1FE8440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B372) = 1;
            L_1FE8440:
            if (station == 0) goto L_1FE8580;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(station + 0xA8);
                goto L_1FE8460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(station + 0xA8);
            L_1FE8460:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FE84DC;
            if (MEM64(station + 0xA8) == 0) {
                x0 = t1;
                goto L_1FE8580;
            }
            if (MEM64(station + 0xE0) == 0) {
                x0 = t1;
                goto L_1FE8580;
            }
            if (MEM32(MEM64(station + 0xE0) + 0x38) <= 0x40) {
                f0 = (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x40 ? *(0x2ADDBE0) : (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x800 ? *(0x2B42588) : ?));
                x0 = t1;
                x8 = MEM32(MEM64(station + 0xE0) + 0x38);
                goto L_1FE84EC;
            }
            if (MEM32(MEM64(station + 0xE0) + 0x38) <= 0x200) {
                f0 = (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x40 ? *(0x2ADDBE0) : (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x800 ? *(0x2B42588) : ?));
                x0 = t1;
                x8 = MEM32(MEM64(station + 0xE0) + 0x38);
                goto L_1FE8518;
            }
            if (MEM32(MEM64(station + 0xE0) + 0x38) == 0x400) {
                x0 = t1;
                goto L_1FE8560;
            }
            if (MEM32(MEM64(station + 0xE0) + 0x38) == 0x800) {
                x0 = t1;
                goto L_1FE8574;
            }
            if (MEM32(MEM64(station + 0xE0) + 0x38) != 1) {
                f0 = (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x40 ? *(0x2ADDBE0) : (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x800 ? *(0x2B42588) : ?));
                x0 = t1;
                goto L_1FE8558;
            }
            x0 = t1;
            goto L_1FE8574;
            L_1FE84DC:
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.GetDiscoveryProbabilityBasedOnDistanceFromSectorOrigin(station); // tail call
            L_1FE84EC:
            if (x8 <= 8) goto L_1FE852C;
            if (x8 == 0x10) goto L_1FE8574;
            if (x8 == 0x20) goto L_1FE8574;
            if (x8 != 0x40) goto L_1FE8558;
            f1 = *(0x2ADDC50);
            goto L_1FE8570;
            L_1FE8518:
            if (x8 == 0x100) goto L_1FE8568;
            if (x8 == 0x200) goto L_1FE8560;
            goto L_1FE8558;
            L_1FE852C:
            if ((x8 - 1) > 7) goto L_1FE8558;
            goto (0x1fe8550 + MEM8(0x2b433cc[(x8 - 1)])); // indirect jump / switch
            L_1FE8558:
            f1 = ?;
            goto L_1FE8570;
            L_1FE8560:
            goto L_1FE8574;
            L_1FE8568:
            f1 = *(0x2B433C4);
            L_1FE8570:
            L_1FE8574:
            return x0;
            L_1FE8580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE8584 Offset: 0x1FE8584
        private static float GetDiscoveryProbabilityBasedOnDistanceFromSectorOrigin(Unit unit)
        {
            if ((*(0x3B0B373) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1FE85BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B373) = 1;
            L_1FE85BC:
            if (unit == 0) goto L_1FE8780;
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE8780;
            }
            UnityEngine.Transform.get_localPosition(t1);
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FE8604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FE8604:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE8624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE8624:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE8634;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE8634:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FE8654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FE8654:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE8668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE8668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FE8780;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE8780;
            }
            if (MEM64(t2 + 0x1E8) == 0) {
                x0 = MEM64(t2 + 0x1E8);
                goto L_1FE8780;
            }
            t3 = Pixelfactor.IP.Engine.UniverseBoundsSettings.get_SectorSizeOverTwo(MEM64(t2 + 0x1E8));
            if (MEM64(unit + 0x20) == 0) {
                x0 = MEM64(unit + 0x20);
                goto L_1FE8780;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(MEM64(unit + 0x20));
            if (MEM8(x21 + 0x7FB) != 0) {
                f11 = t3;
                f12 = t4;
                goto L_1FE86C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            f11 = t3;
            f12 = t4;
            L_1FE86C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE86D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE86D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FE8780;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE8780;
            }
            if (MEM64(t5 + 0x1E8) == 0) {
                x0 = MEM64(t5 + 0x1E8);
                goto L_1FE8780;
            }
            t6 = Pixelfactor.IP.Engine.UniverseBoundsSettings.get_SectorSizeOverTwo(MEM64(t5 + 0x1E8));
            if ((sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) / t6) <= *(0x2ADDBE0)) goto L_1FE8764;
            goto L_1FE8768;
            L_1FE8764:
            L_1FE8768:
            return x0;
            L_1FE8780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE75E0 Offset: 0x1FE75E0
        private static float GetSeedBaseStaticIntelValue(Faction faction, FactionIntelSeederSettings intelSeederSettings)
        {
            if ((*(0x3B0B374) & 1) != 0) {
                x0 = faction;
                x1 = intelSeederSettings;
                x19 = intelSeederSettings;
                x20 = faction;
                goto L_1FE7610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B374) = 1;
            L_1FE7610:
            if (faction == 0) goto L_1FE769C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x210);
                goto L_1FE7630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x210);
            L_1FE7630:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FE7664;
            }
            if (MEM64(faction + 0x210) == 0) {
                x0 = t1;
                goto L_1FE769C;
            }
            if (intelSeederSettings == 0) {
                x0 = t1;
                goto L_1FE769C;
            }
            t2 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            f0 = t2;
            goto L_1FE766C;
            L_1FE7664:
            if (intelSeederSettings == 0) goto L_1FE769C;
            f0 = ?;
            L_1FE766C:
            return x0;
            L_1FE769C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE8354 Offset: 0x1FE8354
        private static float GetSeedBaseNonStaticIntelValue(Faction faction, FactionIntelSeederSettings intelSeederSettings)
        {
            if ((*(0x3B0B375) & 1) != 0) {
                x0 = faction;
                x1 = intelSeederSettings;
                x19 = intelSeederSettings;
                x20 = faction;
                goto L_1FE8384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B375) = 1;
            L_1FE8384:
            if (faction == 0) goto L_1FE8410;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x210);
                goto L_1FE83A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x210);
            L_1FE83A4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FE83D8;
            }
            if (MEM64(faction + 0x210) == 0) {
                x0 = t1;
                goto L_1FE8410;
            }
            if (intelSeederSettings == 0) {
                x0 = t1;
                goto L_1FE8410;
            }
            t2 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            f0 = t2;
            goto L_1FE83E0;
            L_1FE83D8:
            if (intelSeederSettings == 0) goto L_1FE8410;
            f0 = ?;
            L_1FE83E0:
            return x0;
            L_1FE8410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
