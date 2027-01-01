// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1377
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class WorldHelper
    {
        // ---- Fields ----
        private static List<WorldNavpoint> waypoints; // 0x0

        // ---- Methods ----

        // RVA: 0x1FD1490 Offset: 0x1FD1490
        public static bool ShouldShowBountyBoard(Faction faction)
        {
            if ((*(0x3B0B2AB) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1FD14BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2AB) = 1;
            L_1FD14BC:
            if (faction == 0) goto L_1FD1518;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x108);
                goto L_1FD14DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x108);
            L_1FD14DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FD1508;
            if (MEM64(faction + 0x108) == 0) {
                x0 = MEM64(faction + 0x108);
                goto L_1FD1518;
            }
            return Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyBoard.HasAnyBounty(MEM64(faction + 0x108)); // tail call
            L_1FD1508:
            return 0;
            L_1FD1518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD151C Offset: 0x1FD151C
        public static Wormhole GetNearestWormhole(Sector sector, Vector3 sectorPosition, bool includeUnstable, out float nearestDist)
        {
            if ((*(0x3B0B2AC) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = sector;
                x1 = sectorPosition;
                x19 = sector;
                x2 = includeUnstable;
                x20 = includeUnstable;
                x21 = sectorPosition;
                x3 = nearestDist;
                goto L_1FD15AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2AC) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1FD15AC:
            local_20 = 0;
            local_28 = 0;
            local_30 = f0;
            local_38 = f0;
            MEM32(includeUnstable) = 0x7f7fffff;
            if (sector == 0) goto L_1FD1764;
            if (MEM64(sector + 0xB8) == 0) {
                x0 = MEM64(sector + 0xB8);
                goto L_1FD1764;
            }
            t1 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sector + 0xB8));
            local_30 = local_0;
            local_38 = local_8;
            x0 = t1;
            x19 = 0;
            x22 = &slot(typeof(System.Math));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = 0x3b06000;
            x28 = 1;
            L_1FD1614:
            t2 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD1720;
            }
            local_20 = local_40;
            local_28 = local_48;
            if ((sectorPosition & 1) != 0) {
                x23 = local_48;
                goto L_1FD1644;
            }
            t3 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FD1614;
            }
            x23 = local_48;
            L_1FD1644:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FD1654;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FD1654:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FD1614;
            }
            if (local_48 == 0) {
                x0 = t4;
                goto L_1FD175C;
            }
            if (MEM64(local_48 + 0x68) == 0) {
                x0 = t4;
                goto L_1FD1760;
            }
            if (MEM8(MEM64(local_48 + 0x68) + 0x30) == 0) {
                x0 = t4;
                goto L_1FD1614;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(local_48 + 0x68)) + 0x1B8))(MEM64(local_48 + 0x68), MEM64(MEM64(MEM64(local_48 + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x27 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1FD16B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0x710) = x28;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1FD16B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD16C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD16C0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FD16D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FD16D0:
            t6 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t6 & 1) != 0) {
                f0 = sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12)))));
                x0 = t6;
                goto L_1FD1714;
            }
            if (sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12))))) >= 0) {
                x0 = t6;
                goto L_1FD1614;
            }
            f0 = sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12)))));
            x0 = t6;
            L_1FD1714:
            MEM32(includeUnstable) = f0;
            goto L_1FD1614;
            L_1FD1720:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            L_1FD172C:
            return x19;
            L_1FD175C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD1760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD1764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD178C;
            L_1FD178C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FD17C0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_1FD172C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1FD17C0:
            x21 = 0;
            goto L_1FD17CC;
            L_1FD17CC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x21 != 0) goto L_1FD17E4;
            _Unwind_Resume(x20);
            L_1FD17E4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD17F0 Offset: 0x1FD17F0
        public static NpcPilot SpawnNpcFromForPerson(Person pilot, UnitComponentHolder unit)
        {
            if ((*(0x3B0B2AD) & 1) != 0) {
                x0 = pilot;
                x1 = unit;
                x19 = unit;
                x20 = pilot;
                goto L_1FD183C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2AD) = 1;
            L_1FD183C:
            if (pilot == 0) goto L_1FD1908;
            t1 = UnityEngine.Component.GetComponent<object>(pilot);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FD1874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FD1874:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD18AC;
            }
            t3 = UnityEngine.Component.get_gameObject(pilot);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FD1908;
            }
            t4 = UnityEngine.GameObject.AddComponent<object>(t3);
            x0 = t4;
            x21 = t4;
            L_1FD18AC:
            if (x21 == 0) goto L_1FD1908;
            Pixelfactor.IP.Engine.NpcPilot.Init(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD18CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD18CC:
            t5 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t5 & 1) == 0) goto L_1FD18F4;
            if (unit == 0) {
                x0 = t5;
                goto L_1FD1908;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(unit, pilot);
            L_1FD18F4:
            return x21;
            L_1FD1908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD190C Offset: 0x1FD190C
        public static NpcPilot SpawnRandomizedNpcFromPersonPrefab(Person prefab, UnitComponentHolder unit)
        {
            if ((*(0x3B0B2AE) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = prefab;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FD196C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2AE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FD196C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD197C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD197C:
            t1 = UnityEngine.Object.op_Inequality(prefab, 0);
            if ((t1 & 1) == 0) {
                x21 = 0;
                goto L_1FD1A64;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) goto L_1FD19AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD19AC:
            t2 = Pixelfactor.IP.Engine.WorldHelper.SpawnRandomizedPerson(prefab);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD1A78;
            }
            t3 = UnityEngine.Component.GetComponent<object>(t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                x21 = t3;
                goto L_1FD19E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            x21 = t3;
            L_1FD19E4:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FD1A1C;
            }
            t5 = UnityEngine.Component.get_gameObject(x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FD1A78;
            }
            t6 = UnityEngine.GameObject.AddComponent<object>(t5);
            x0 = t6;
            x21 = t6;
            L_1FD1A1C:
            if (x21 == 0) goto L_1FD1A78;
            Pixelfactor.IP.Engine.NpcPilot.Init(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD1A3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD1A3C:
            t7 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t7 & 1) == 0) goto L_1FD1A64;
            if (unit == 0) {
                x0 = t7;
                goto L_1FD1A78;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(unit, x20);
            L_1FD1A64:
            return x21;
            L_1FD1A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD1A7C Offset: 0x1FD1A7C
        public static Person SpawnRandomizedPerson(Person prefab)
        {
            if ((*(0x3B0B2AF) & 1) != 0) {
                x19 = prefab;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD1AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2AF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD1AB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD1AC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD1AC0:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnPerson(prefab);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD1AE8;
            }
            Pixelfactor.IP.Engine.Person.RandomizeNameAndPersonalityAndAssignDialog(t1);
            return t1;
            L_1FD1AE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD1AEC Offset: 0x1FD1AEC
        public static Person SpawnPerson(Person prefab)
        {
            if ((*(0x3B0B2B0) & 1) != 0) {
                x19 = prefab;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FD1B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2B0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FD1B2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(UnityEngine.Object.Instantiate<Person>()));
                goto L_1FD1B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(UnityEngine.Object.Instantiate<Person>()));
            L_1FD1B44:
            t1 = UnityEngine.Object.Instantiate<object>(prefab);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD1B78;
            }
            Pixelfactor.IP.Engine.Person.Init(t1);
            MEM8(t1 + 0x70) = 1;
            return t1;
            L_1FD1B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD1B7C Offset: 0x1FD1B7C
        public static Unit FindNearestStableWormholeUnit(Sector sector, Vector3 sectorPosition, out float nearestDistance)
        {
            if ((*(0x3B0B2B1) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = sector;
                x1 = sectorPosition;
                x19 = sector;
                x2 = nearestDistance;
                x20 = sectorPosition;
                goto L_1FD1C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2B1) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1FD1C04:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM32(sectorPosition) = 0;
            if (sector == 0) goto L_1FD1D88;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 8);
            if (t1 == 0) goto L_1FD1D50;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(typeof(System.Math));
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b06000;
            x27 = 1;
            L_1FD1C78:
            x19 = x22;
            L_1FD1C7C:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FD1D40;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1FD1D80;
            }
            if (MEM64(x22 + 0xB8) == 0) {
                x0 = t3;
                goto L_1FD1D84;
            }
            if (MEM8(MEM64(x22 + 0xB8) + 0x30) != 0) {
                x0 = t3;
                goto L_1FD1C7C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1B8))(x22, MEM64(MEM64(x22) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x26 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1FD1CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x710) = x27;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1FD1CD4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD1CE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD1CE4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FD1CF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FD1CF4:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) != 0) {
                f0 = sqrt((((f13 - f8) * (f13 - f8)) + (((f11 - f10) * (f11 - f10)) + ((f12 - f9) * (f12 - f9)))));
                x0 = t5;
                goto L_1FD1D38;
            }
            if (sqrt((((f13 - f8) * (f13 - f8)) + (((f11 - f10) * (f11 - f10)) + ((f12 - f9) * (f12 - f9))))) >= 0) {
                x0 = t5;
                goto L_1FD1C7C;
            }
            f0 = sqrt((((f13 - f8) * (f13 - f8)) + (((f11 - f10) * (f11 - f10)) + ((f12 - f9) * (f12 - f9)))));
            x0 = t5;
            L_1FD1D38:
            MEM32(sectorPosition) = f0;
            goto L_1FD1C78;
            L_1FD1D40:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1FD1D54;
            L_1FD1D50:
            x19 = 0;
            L_1FD1D54:
            return x19;
            L_1FD1D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD1D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD1D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD1DA4;
            L_1FD1DA4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FD1DD8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FD1D54;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1FD1DD8:
            x21 = 0;
            goto L_1FD1DE4;
            L_1FD1DE4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FD1DFC;
            _Unwind_Resume(x20);
            L_1FD1DFC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD1E08 Offset: 0x1FD1E08
        public static Unit SpawnUnitAndInstallComponentsAtSafePosition(Unit prefab, Sector sector, Vector3 sectorPosition, float spacingFromObjects = 0, bool addCargoLoadout = True, bool isUnderConstruction = False)
        {
            if ((*(0x3B0B2B2) & 1) != 0) {
                f10 = f0;
                f11 = f3;
                f8 = f2;
                f9 = f1;
                x0 = prefab;
                x1 = sector;
                x19 = spacingFromObjects;
                x2 = sectorPosition;
                x20 = sectorPosition;
                x21 = sector;
                x22 = prefab;
                x3 = spacingFromObjects;
                x4 = addCargoLoadout;
                x5 = isUnderConstruction;
                goto L_1FD1E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2B2) = 1;
            f10 = f0;
            f11 = f3;
            f8 = f2;
            f9 = f1;
            L_1FD1E7C:
            if (prefab == 0) goto L_1FD1FBC;
            if (MEM64(prefab + 0xE0) == 0) {
                x0 = MEM64(prefab + 0xE0);
                goto L_1FD1FBC;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(prefab + 0xE0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f12 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD1EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f12 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD1EAC:
            if (*(0x3B07B16) != 0) goto L_1FD1ECC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FD1ECC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD1EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD1EE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD1FBC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD1F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD1F10:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, x23, 4, 0, x4);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = f2;
                f8 = f1;
                f9 = f0;
                goto L_1FD1F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = f2;
            f8 = f1;
            f9 = f0;
            L_1FD1F50:
            t2 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(prefab, sector, (sectorPosition & 1), (spacingFromObjects & 1));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD1FBC;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FD1FBC;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            Pixelfactor.IP.Engine.Unit.UpdateGasCloudIfNecessary(t2);
            return t2;
            L_1FD1FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD1FC0 Offset: 0x1FD1FC0
        public static Unit SpawnUnitAndInstallComponents(Unit prefab, Sector sector, Vector3 sectorPosition, float spacingFromObjects = 0, bool addCargoLoadout = True, bool isUnderConstruction = False)
        {
            if ((*(0x3B0B2B3) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                x20 = prefab;
                x21 = spacingFromObjects;
                x22 = sectorPosition;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                x3 = spacingFromObjects;
                x4 = addCargoLoadout;
                x5 = isUnderConstruction;
                goto L_1FD201C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2B3) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD201C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FD202C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FD202C:
        }

        // RVA: 0x1FD2148 Offset: 0x1FD2148
        public static Unit SpawnUnitAtSafePosition(Unit prefab, Sector sector, Vector3 sectorPosition, float spacingFromObjects, bool installDefaultComponents, bool addCargoLoadout, bool isUnderConstruction, Nullable<LayerMask> mask)
        {
            local_8 = addCargoLoadout;
            if ((*(0x3B0B2B4) & 1) != 0) {
                f10 = f0;
                f11 = f3;
                f8 = f2;
                f9 = f1;
                x0 = prefab;
                x1 = sector;
                x19 = installDefaultComponents;
                x2 = sectorPosition;
                x20 = spacingFromObjects;
                x21 = sectorPosition;
                x22 = sector;
                x23 = prefab;
                x24 = addCargoLoadout;
                x3 = spacingFromObjects;
                x4 = installDefaultComponents;
                x5 = addCargoLoadout;
                x6 = isUnderConstruction;
                x7 = mask;
                goto L_1FD2200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2B4) = 1;
            f10 = f0;
            f11 = f3;
            f8 = f2;
            f9 = f1;
            L_1FD2200:
            if ((addCargoLoadout & 0xff) != 0) goto L_1FD2278;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD2220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD2220:
            if (*(0x3B07B16) != 0) goto L_1FD2240;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FD2240:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FD2254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FD2254:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD2384;
            System.Nullable<LayerMask>.ctor((sp + 8), MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4));
            L_1FD2278:
            if (prefab == 0) goto L_1FD2384;
            if (MEM64(prefab + 0xE0) == 0) {
                x0 = MEM64(prefab + 0xE0);
                goto L_1FD2384;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(prefab + 0xE0));
            t2 = System.Nullable<LayerMask>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f12 = t1;
                x24 = (t2 & 0xffffffff);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD22CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f12 = t1;
            x24 = (t2 & 0xffffffff);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD22CC:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(sector, x24, 4, 0, x4);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = f2;
                f8 = f1;
                f9 = f0;
                goto L_1FD230C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = f2;
            f8 = f1;
            f9 = f0;
            L_1FD230C:
            t3 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(prefab, sector, (sectorPosition & 1), (spacingFromObjects & 1), (installDefaultComponents & 1));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FD2384;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FD2384;
            }
            UnityEngine.Transform.set_localPosition(t4, 0);
            Pixelfactor.IP.Engine.Unit.UpdateGasCloudIfNecessary(t3);
            return t3;
            L_1FD2384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD2068 Offset: 0x1FD2068
        public static Unit SpawnUnit(Unit prefab, Sector sector, Vector3 sectorPosition, float spacingFromObjects, bool installDefaultComponents, bool addCargoLoadout, bool isUnderConstruction)
        {
            if ((*(0x3B0B2B5) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = installDefaultComponents;
                x2 = sectorPosition;
                x20 = spacingFromObjects;
                x21 = sector;
                x22 = sectorPosition;
                x23 = prefab;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                x3 = spacingFromObjects;
                x4 = installDefaultComponents;
                x5 = addCargoLoadout;
                x6 = isUnderConstruction;
                goto L_1FD20C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2B5) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD20C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FD20D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FD20D8:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(prefab, sector, (sectorPosition & 1), (spacingFromObjects & 1), (installDefaultComponents & 1));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD2144;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD2144;
            }
            UnityEngine.Transform.set_localPosition(t2, 0);
            Pixelfactor.IP.Engine.Unit.UpdateGasCloudIfNecessary(t1);
            return t1;
            L_1FD2144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD251C Offset: 0x1FD251C
        internal static bool FactionHasOwnedScannerWithinScanRangeRangeOf(Faction localFaction, Sector sector, Vector3 sectorPosition, out Unit nearestScanner)
        {
            if ((*(0x3B0B2B6) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = localFaction;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = localFaction;
                x21 = sector;
                x3 = nearestScanner;
                goto L_1FD25A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2B6) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1FD25A0:
            if (sector == 0) goto L_1FD28C8;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD25E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f11 = f0;
            f12 = f1;
            f13 = f2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD25E0:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FD2600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FD2600:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FD2614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FD2614:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD28C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FD28C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f14 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x5B8);
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD2648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f14 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x5B8);
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD2648:
            if (MEM8(x23 + 0xB16) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD266C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x21 = MEM64(MEM64(x0 + 0xB8));
            L_1FD266C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FD2680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FD2680:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD28C8;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2BC));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x21, t1, 2, 0, x4);
            MEM64(sectorPosition) = 0;
            IL2CPP_WRITE_BARRIER(sectorPosition, 0);
            if (t2 <= 0) {
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FD287C;
            }
            f14 = 0x7f7fffff;
            x21 = t2;
            x22 = &slot(typeof(System.Math));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = 0;
            x28 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1FD2700:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FD2714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FD2714:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FD28C8;
            if (x27 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1FD28CC;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x27) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x27) + 0x20);
                goto L_1FD28C8;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x27) + 0x20));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t3;
                goto L_1FD2758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t3;
            L_1FD2758:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_1FD2870;
            if (x23 == 0) {
                x0 = t4;
                goto L_1FD28C8;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0xA8);
                goto L_1FD2784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(x23 + 0xA8);
            L_1FD2784:
            t5 = UnityEngine.Object.op_Equality(x24, localFaction);
            if ((t5 & 1) == 0) goto L_1FD2870;
            if (MEM8(x23 + 0x30) == 0) goto L_1FD2870;
            if (MEM64(x23 + 0x88) == 0) {
                x0 = MEM64(x23 + 0x88);
                goto L_1FD28C8;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.ShouldPerformScan(MEM64(x23 + 0x88));
            if ((t6 & 1) == 0) goto L_1FD2870;
            if (MEM64(x23 + 0x88) == 0) {
                x0 = t6;
                goto L_1FD28C8;
            }
            if (MEM32(MEM64(x23 + 0x88) + 0xA8) != 0) goto L_1FD2870;
            t7 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (local_b710 != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1FD27F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b710 = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1FD27F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = (f13 - f8);
                f12 = (f12 - f9);
                f15 = (f11 - f10);
                goto L_1FD2814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = (f13 - f8);
            f12 = (f12 - f9);
            f15 = (f11 - f10);
            L_1FD2814:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f11 = sqrt(((f11 * f11) + ((f15 * f15) + (f12 * f12))));
                x24 = MEM64(sectorPosition);
                goto L_1FD2840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f11 = sqrt(((f11 * f11) + ((f15 * f15) + (f12 * f12))));
            x24 = MEM64(sectorPosition);
            L_1FD2840:
            t8 = UnityEngine.Object.op_Equality(x24, 0);
            if (f11 < 0) goto L_1FD285C;
            if ((t8 & 1) == 0) goto L_1FD2870;
            L_1FD285C:
            MEM64(sectorPosition) = x23;
            IL2CPP_WRITE_BARRIER(sectorPosition, x23);
            f14 = f11;
            L_1FD2870:
            if (x21 != (x27 + 1)) {
                x27 = (x27 + 1);
                goto L_1FD2700;
            }
            L_1FD287C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = MEM64(sectorPosition);
                goto L_1FD2890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = MEM64(sectorPosition);
            L_1FD2890:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1FD28C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD28CC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FC1E40 Offset: 0x1FC1E40
        public static Unit SpawnUnitAndInstallComponents(Unit prefab, Sector sector, bool addCargoLoadout = True, bool isUnderConstruction = False)
        {
            if ((*(0x3B0B2B7) & 1) != 0) {
                x0 = prefab;
                x1 = sector;
                x19 = addCargoLoadout;
                x2 = addCargoLoadout;
                x20 = isUnderConstruction;
                x21 = prefab;
                x22 = sector;
                x3 = isUnderConstruction;
                goto L_1FC1E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2B7) = 1;
            L_1FC1E98:
            if (prefab == 0) goto L_1FC1FC8;
            t1 = UnityEngine.Component.get_gameObject(prefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1FC1ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1FC1ED0:
            t2 = UnityEngine.Object.Instantiate<object>(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FC1FC8;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC1FC8;
            }
            Pixelfactor.IP.Engine.Unit.Init(t3, 0);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t3, sector);
            t4 = UnityEngine.Object.op_Inequality(MEM64(t3 + 0x88), 0);
            if ((t4 & 1) == 0) {
                x21 = t3;
                goto L_1FC1F74;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_1FC1FC8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(t3 + 0x88), 0);
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_1FC1FC8;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.RequiresShipName(MEM64(t3 + 0x88));
            if ((t5 & 1) == 0) {
                x21 = t3;
                goto L_1FC1F60;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_1FC1FC8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AutoAssignShipName(MEM64(t3 + 0x88));
            x21 = t3;
            L_1FC1F60:
            if ((isUnderConstruction & 1) == 0) goto L_1FC1F74;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FC1FC8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.StartConstruction(MEM64(x21 + 0x88));
            L_1FC1F74:
            if ((addCargoLoadout & 1) == 0) goto L_1FC1FB0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0x88);
                goto L_1FC1F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(x21 + 0x88);
            L_1FC1F8C:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1FC1FB0;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FC1FC8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x21 + 0x88));
            L_1FC1FB0:
            return x21;
            L_1FC1FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD2388 Offset: 0x1FD2388
        public static Unit SpawnUnit(Unit prefab, Sector sector, bool installDefaultComponents = True, bool addCargoLoadout = True, bool isUnderConstruction = False)
        {
            if ((*(0x3B0B2B8) & 1) != 0) {
                x0 = prefab;
                x1 = sector;
                x19 = addCargoLoadout;
                x2 = installDefaultComponents;
                x20 = isUnderConstruction;
                x21 = prefab;
                x22 = installDefaultComponents;
                x23 = sector;
                x3 = addCargoLoadout;
                x4 = isUnderConstruction;
                goto L_1FD23E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2B8) = 1;
            L_1FD23E4:
            if (prefab == 0) goto L_1FD2518;
            t1 = UnityEngine.Component.get_gameObject(prefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1FD241C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1FD241C:
            t2 = UnityEngine.Object.Instantiate<object>(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD2518;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FD2518;
            }
            Pixelfactor.IP.Engine.Unit.Init(t3, 0);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t3, sector);
            t4 = UnityEngine.Object.op_Inequality(MEM64(t3 + 0x88), 0);
            if ((t4 & 1) == 0) {
                x21 = t3;
                goto L_1FD24C4;
            }
            if ((installDefaultComponents & 1) == 0) {
                x21 = t3;
                goto L_1FD248C;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_1FD2518;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(t3 + 0x88), 0);
            x21 = t3;
            L_1FD248C:
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FD2518;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.RequiresShipName(MEM64(x21 + 0x88));
            if ((t5 & 1) == 0) goto L_1FD24B0;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FD2518;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AutoAssignShipName(MEM64(x21 + 0x88));
            L_1FD24B0:
            if ((isUnderConstruction & 1) == 0) goto L_1FD24C4;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FD2518;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.StartConstruction(MEM64(x21 + 0x88));
            L_1FD24C4:
            if ((addCargoLoadout & 1) == 0) goto L_1FD2500;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0x88);
                goto L_1FD24DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(x21 + 0x88);
            L_1FD24DC:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1FD2500;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FD2518;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x21 + 0x88));
            L_1FD2500:
            return x21;
            L_1FD2518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD28D0 Offset: 0x1FD28D0
        public static bool Lerp(Sector startSector, Vector3 startSectorPosition, Sector endSector, Vector3 endSectorPosition, Faction faction, bool ignoreHeatmap, float lerp, out Sector sector, out Vector3 resultSectorPosition)
        {
            if ((*(0x3B0B2B9) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f12 = f5;
                f13 = f4;
                f14 = f3;
                f8 = f6;
                f9 = f2;
                x19 = ignoreHeatmap;
                x2 = endSector;
                x20 = faction;
                x21 = startSector;
                x22 = endSector;
                x23 = startSectorPosition;
                x24 = endSectorPosition;
                x3 = endSectorPosition;
                x4 = faction;
                x5 = ignoreHeatmap;
                x6 = lerp;
                x7 = sector;
                goto L_1FD2960;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2B9) = 1;
            f10 = f1;
            f11 = f0;
            f12 = f5;
            f13 = f4;
            f14 = f3;
            f8 = f6;
            f9 = f2;
            L_1FD2960:
            MEM64(faction) = 0;
            IL2CPP_WRITE_BARRIER(faction, 0);
            if (*(0x3B0666F) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD2998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD2998:
            MEM64(ignoreHeatmap) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(ignoreHeatmap + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FD29CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FD29CC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FD2ACC;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x25 = MEM64(MEM64(x0 + 0xB8));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
                goto L_1FD2A10;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x25 = MEM64(MEM64(MEM64(x26) + 0xB8));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            L_1FD2A10:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FD2A20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FD2A20:
            t1 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.Pathfind(startSector, startSectorPosition, endSector, (endSectorPosition & 1), x25, 0, x6);
            if (((t1 >> 32) & 1) == 0) goto L_1FD2AA0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FD2A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FD2A6C:
            t2 = Pixelfactor.IP.Engine.WorldHelper.Lerp(startSector, MEM64(MEM64(x0 + 0xB8)), faction, ignoreHeatmap, x4, x5);
            if ((t2 & 1) == 0) goto L_1FD2AA0;
            x0 = 1;
            goto L_1FD2AA4;
            L_1FD2AA0:
            x0 = 0;
            L_1FD2AA4:
            return x0;
            L_1FD2ACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD2AD0 Offset: 0x1FD2AD0
        public static bool Lerp(Vector3 startSectorPosition, Sector startSector, List<WorldNavpoint> waypoints, float lerp, out Sector sector, out Vector3 sectorPosition)
        {
            local_30 = f0;
            local_38 = f1;
            local_38 = f2;
            if ((*(0x3B0B2BA) & 1) != 0) {
                f8 = f3;
                x1 = startSector;
                x19 = lerp;
                x2 = waypoints;
                x20 = startSector;
                x21 = waypoints;
                x22 = startSectorPosition;
                x3 = lerp;
                x4 = sector;
                x5 = sectorPosition;
                goto L_1FD2B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2BA) = 1;
            f8 = f3;
            L_1FD2B54:
            if (*(0x3B0666F) != 0) {
                x24 = 0x3b06000;
                goto L_1FD2B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x24 = 0x3b06000;
            L_1FD2B74:
            MEM64(lerp) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(lerp + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM64(waypoints) = 0;
            IL2CPP_WRITE_BARRIER(waypoints, 0);
            if (startSector == 0) goto L_1FD2D20;
            if (MEM32(startSector + 0x18) < 1) goto L_1FD2D20;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = (f8 >= 0 ? min(f8, ?) : 0);
                f9 = ?;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FD2BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = (f8 >= 0 ? min(f8, ?) : 0);
            f9 = ?;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = &slot(typeof(UnityEngine.Vector3));
            L_1FD2BE0:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1FD2C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1FD2C00:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD2C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD2C14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD2E10;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) goto L_1FD2E10;
            t1 = Pixelfactor.IP.Engine.StationDistanceCalculator.CalculateWaypointsDistance((sp + 0x30), startSector, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) + 0x28));
            if (MEM8(x24 + 0x66F) != 0) {
                f8 = t1;
                x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) + 0x28);
                goto L_1FD2C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x24 + 0x66F) = 1;
            f8 = t1;
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) + 0x28);
            L_1FD2C60:
            MEM64(lerp) = MEM64(MEM64(MEM64(x25) + 0xB8));
            MEM32(lerp + 0x8) = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x8);
            if (MEM32(startSector + 0x18) < 1) {
                f8 = (f10 * f8);
                x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
                goto L_1FD2D28;
            }
            if (x23 == 0) goto L_1FD2E10;
            f10 = 0;
            f8 = (f10 * f8);
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            x26 = (x23 + 0x20);
            x8 = MEM32(x23 + 0x18);
            L_1FD2CA4:
            if (x24 >= x8) goto L_1FD2E0C;
            if (f8 <= (f10 + MEM32(x26[x24]))) goto L_1FD2D30;
            System.Collections.Generic.List<WorldNavpoint>.get_Item(startSector, x24);
            local_30 = local_10;
            local_38 = local_18;
            t2 = System.Collections.Generic.List<WorldNavpoint>.get_Item(startSector, x24);
            if (x24 >= MEM32(x23 + 0x18)) {
                x0 = t2;
                goto L_1FD2E0C;
            }
            if ((x24 + 1) < MEM64(startSector + 0x18)) {
                f10 = (f10 + MEM32(x26[x24]));
                x0 = t2;
                x24 = (x24 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_1FD2CA4;
            }
            f10 = (f10 + MEM32(x26[x24]));
            x24 = (x24 + 1);
            goto L_1FD2D30;
            L_1FD2D20:
            x0 = 0;
            goto L_1FD2DE4;
            L_1FD2D28:
            f10 = 0;
            x24 = 0;
            L_1FD2D30:
            MEM64(waypoints) = startSectorPosition;
            IL2CPP_WRITE_BARRIER(waypoints, startSectorPosition);
            if (x23 == 0) goto L_1FD2E10;
            if (x24 >= MEM32(x23 + 0x18)) goto L_1FD2E0C;
            if (MEM32((x23 + x24) + 0x20) <= 0) goto L_1FD2DD0;
            t3 = System.Collections.Generic.List<WorldNavpoint>.get_Item(startSector, x24);
            if (x24 >= MEM32(x23 + 0x18)) {
                x0 = t3;
                goto L_1FD2E0C;
            }
            MEM64(lerp) = (f11 + ((local_10 - f11) * (((f8 - f10) / MEM32(((x23 + x24) + 0x20))) >= 0 ? min(((f8 - f10) / MEM32(((x23 + x24) + 0x20))), f9) : 0)));
            MEM32(lerp + 0x8) = (f12 + ((local_18 - f12) * (((f8 - f10) / MEM32(((x23 + x24) + 0x20))) >= 0 ? min(((f8 - f10) / MEM32(((x23 + x24) + 0x20))), f9) : 0)));
            goto L_1FD2DE0;
            L_1FD2DD0:
            MEM32(lerp + 0x8) = local_18;
            MEM64(lerp) = local_10;
            L_1FD2DE0:
            x0 = 1;
            L_1FD2DE4:
            return x0;
            L_1FD2E0C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FD2E10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD2E14 Offset: 0x1FD2E14
        public static Unit GetNearestSellerOfUnitClass(EngineASX engine, Sector originSector, Vector3 originSectorPosition, UnitClass unitClass)
        {
            if ((*(0x3B0B2BB) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = originSector;
                x19 = originSector;
                x2 = originSectorPosition;
                x20 = originSectorPosition;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c__DisplayClass17_0));
                x3 = unitClass;
                goto L_1FD2EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldHelper.<>c.<GetNearestSellerOfUnitClass>b__17_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldHelper.<>c__DisplayClass17_0.<GetNearestSellerOfUnitClass>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c__DisplayClass17_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
            *(0x3B0B2BB) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c__DisplayClass17_0));
            L_1FD2EB0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FD304C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = originSectorPosition;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), originSectorPosition);
            MEM64(x0 + 0x18) = originSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), originSector);
            MEM64(x0 + 0x30) = 0;
            MEM64((x0 + 0x30) - 0x10) = f10;
            MEM64((x0 + 0x30) - 0x8) = f9;
            MEM32((x0 + 0x30) - 0x8) = f8;
            MEM32((x0 + 0x30) - 0x4) = 0x7f7fffff;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = (x0 + 0x30);
                x21 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD2F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = (x0 + 0x30);
            x21 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD2F24:
            if (*(0x3B067FB) != 0) goto L_1FD2F44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD2F44:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x23 = &slot(typeof(System.Action<Unit>));
                goto L_1FD2F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x23 = &slot(typeof(System.Action<Unit>));
            L_1FD2F60:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FD304C;
            System.Action<object>.ctor(x0, x21, methodof(Pixelfactor.IP.Engine.WorldHelper.<>c__DisplayClass17_0.<GetNearestSellerOfUnitClass>b__0()));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldHelper.<>c);
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x22 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
                goto L_1FD2FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldHelper.<>c);
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x22 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper.<>c));
            L_1FD2FAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FD3014;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1FD2FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_1FD2FD0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FD304C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldHelper.<>c.<GetNearestSellerOfUnitClass>b__17_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1FD3014:
            if (x20 == 0) goto L_1FD304C;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x20, x22, x21);
            return MEM64(x19);
            L_1FD304C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD3058 Offset: 0x1FD3058
        public static Nullable<float> GetTotalDistanceBetweenSceneTargets(Sector sector1, Vector3 sectorPosition1, Sector sector2, Vector3 sectorPosition2)
        {
            if ((*(0x3B0B2BC) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = sectorPosition1;
                x19 = sectorPosition1;
                x2 = sector2;
                x20 = sector1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = sectorPosition2;
                goto L_1FD30B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B2BC) = 1;
            f10 = f3;
            f11 = f2;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD30B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD30C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD30C8:
            if (*(0x3B067FB) != 0) goto L_1FD30E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD30E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD30FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD30FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD3150;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200);
                goto L_1FD3150;
            }
            return Pixelfactor.IP.Engine.StationDistanceCalculator.CalculateDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200), sector1, sectorPosition1, 0, x4); // tail call
            L_1FD3150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD3154 Offset: 0x1FD3154
        public static bool CanTransferCargoToUnit(Unit playerUnit, Unit targetUnit)
        {
            if ((*(0x3B0B2BD) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x20 = playerUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FD31BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2BD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FD31BC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD31CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD31CC:
            t1 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t1 & 1) == 0) goto L_1FD32E8;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_1FD35AC;
            }
            if (MEM8(targetUnit + 0x30) == 0) goto L_1FD32E8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD31FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD31FC:
            t2 = UnityEngine.Object.op_Inequality(targetUnit, playerUnit);
            if ((t2 & 1) == 0) goto L_1FD32E8;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(targetUnit);
            if ((t3 & 1) == 0) goto L_1FD32E8;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(targetUnit);
            if ((t4 & 1) != 0) goto L_1FD32E8;
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(targetUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t5;
                goto L_1FD3254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t5;
            L_1FD3254:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1FD32E8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD3278;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD3278:
            t7 = UnityEngine.Object.op_Inequality(playerUnit, 0);
            if ((t7 & 1) == 0) goto L_1FD32E8;
            if (playerUnit == 0) {
                x0 = t7;
                goto L_1FD35AC;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(playerUnit);
            if ((t8 & 1) == 0) goto L_1FD32E8;
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(playerUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t9;
                goto L_1FD32C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t9;
            L_1FD32C4:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_1FD32E8;
            t11 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(playerUnit);
            if ((t11 & 1) == 0) goto L_1FD3310;
            L_1FD32E8:
            x0 = 0;
            L_1FD32EC:
            return x0;
            L_1FD3310:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD3328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD3328:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FD3348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FD3348:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD335C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD335C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD35AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FD35AC;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x299) == 0) goto L_1FD3380;
            x0 = 1;
            goto L_1FD32EC;
            L_1FD3380:
            t12 = UnityEngine.Component.get_transform(targetUnit);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FD35AC;
            }
            UnityEngine.Transform.get_position(t12);
            t13 = UnityEngine.Component.get_transform(playerUnit);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FD35AC;
            }
            UnityEngine.Transform.get_position(t13);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FD33E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FD33E8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FD3400;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FD3400:
            if (MEM64(targetUnit + 0xE0) == 0) {
                x0 = MEM64(targetUnit + 0xE0);
                goto L_1FD35AC;
            }
            t14 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(targetUnit + 0xE0));
            t15 = Pixelfactor.IP.Engine.Unit.GetRootUnit(playerUnit);
            if (t15 == 0) {
                x0 = t15;
                goto L_1FD35AC;
            }
            if (MEM64(t15 + 0xE0) == 0) {
                x0 = MEM64(t15 + 0xE0);
                goto L_1FD35AC;
            }
            t16 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t15 + 0xE0));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f14 = t14;
                f15 = t16;
                goto L_1FD3448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f14 = t14;
            f15 = t16;
            L_1FD3448:
            if (MEM8(x23 + 0xB16) != 0) goto L_1FD3464;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1FD3464:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD3478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD3478:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD35AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FD35AC;
            if (((sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) - f14) - f15) >= 0) goto L_1FD32E8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(targetUnit + 0xA8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD34E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(targetUnit + 0xA8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD34E0:
            if (*(0x3B067FB) != 0) goto L_1FD3500;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD3500:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD3514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD3514:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD35AC;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x1 = t17;
                goto L_1FD3548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x1 = t17;
            L_1FD3548:
            t18 = UnityEngine.Object.op_Equality(x20, x1);
            if ((t18 & 1) == 0) goto L_1FD32E8;
            t19 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(targetUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t19;
                goto L_1FD357C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t19;
            L_1FD357C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1FD35AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD35B0 Offset: 0x1FD35B0
        public static bool CanEnterUnit(Unit currentUnit, Unit unit, float distance)
        {
            if ((*(0x3B0B2BE) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = currentUnit;
                x2 = distance;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD360C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2BE) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD360C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD361C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD361C:
            t1 = UnityEngine.Object.op_Inequality(currentUnit, 0);
            if ((t1 & 1) == 0) goto L_1FD36D4;
            if (currentUnit == 0) {
                x0 = t1;
                goto L_1FD3750;
            }
            if (MEM8(currentUnit + 0x30) == 0) goto L_1FD36D4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD364C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD364C:
            t2 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t2 & 1) == 0) goto L_1FD36D4;
            if (unit == 0) {
                x0 = t2;
                goto L_1FD3750;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(unit);
            if ((t3 & 1) != 0) goto L_1FD36D4;
            if (MEM8(unit + 0x30) == 0) goto L_1FD36D4;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t4 & 1) == 0) goto L_1FD36D4;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t5 & 1) != 0) goto L_1FD36D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FD36B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FD36B4:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t6 & 1) == 0) goto L_1FD36D4;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_1FD3750;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0xA0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_1FD36EC;
            }
            L_1FD36D4:
            return 0;
            L_1FD36EC:
            t7 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(x0);
            t8 = Pixelfactor.IP.Engine.Unit.GetRootUnit(currentUnit);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FD3750;
            }
            if (MEM64(t8 + 0xE0) == 0) {
                x0 = MEM64(t8 + 0xE0);
                goto L_1FD3750;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t8 + 0xE0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f8 = ((f8 - t7) - t9);
                goto L_1FD3738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f8 = ((f8 - t7) - t9);
            L_1FD3738:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitAtDistance(x0); // tail call
            L_1FD3750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD3754 Offset: 0x1FD3754
        public static bool CanEnterUnitAtDistance(float distance)
        {
            if ((*(0x3B0B2BF) & 1) != 0) {
                f8 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD3798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B2BF) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD3798:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FD37A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FD37A8:
            if (*(0x3B067FB) != 0) goto L_1FD37C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD37C8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FD37DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FD37DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD387C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1FD387C;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_CanEnterShipFromAnyDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if ((t1 & 1) == 0) goto L_1FD3800;
            x0 = 1;
            goto L_1FD386C;
            L_1FD3800:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FD3818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FD3818:
            if (*(0x3B07B16) != 0) goto L_1FD3838;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FD3838:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FD384C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FD384C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD387C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FD387C;
            x0 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2A0) > f8 ? 1 : 0);
            L_1FD386C:
            return x0;
            L_1FD387C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD3880 Offset: 0x1FD3880
        public static bool CanEnterUnitFromCurrentUnit(Unit unit)
        {
            if ((*(0x3B0B2C0) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD38DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2C0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD38DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD38EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD38EC:
            if (*(0x3B067FB) != 0) goto L_1FD390C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD390C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD3920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD3920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD3A9C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD3954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD3954:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD3988;
            }
            return 0;
            L_1FD3988:
            if (unit == 0) goto L_1FD3A9C;
            if (x20 == 0) goto L_1FD3A9C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                x22 = MEM64(x20 + 0x20);
                goto L_1FD39A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(x20 + 0x20);
            L_1FD39A8:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD3A5C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD3A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD3A1C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1FD3A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1FD3A40:
            f8 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            goto L_1FD3A64;
            L_1FD3A5C:
            f8 = *(0x2B42E24);
            L_1FD3A64:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FD3A74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FD3A74:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnit(x20, unit, x2); // tail call
            L_1FD3A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD3AA0 Offset: 0x1FD3AA0
        public static bool CanEnterUnitAtPosition(Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B2C1) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD3B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2C1) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD3B08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD3B18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD3B18:
            if (*(0x3B067FB) != 0) goto L_1FD3B38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD3B38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD3B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD3B4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD3C9C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD3B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD3B80:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD3BB4;
            }
            return 0;
            L_1FD3BB4:
            if (x20 == 0) goto L_1FD3C9C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                goto L_1FD3BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x20);
            L_1FD3BCC:
            t3 = UnityEngine.Object.op_Equality(sector, x21);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD3C64;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_1FD3C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1FD3C24:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f11);
                f8 = (f8 - f13);
                f9 = (f9 - f12);
                goto L_1FD3C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f11);
            f8 = (f8 - f13);
            f9 = (f9 - f12);
            L_1FD3C48:
            f8 = sqrt(((f8 * f8) + ((f10 * f10) + (f9 * f9))));
            goto L_1FD3C6C;
            L_1FD3C64:
            f8 = *(0x2B42E24);
            L_1FD3C6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD3C7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD3C7C:
            return Pixelfactor.IP.Engine.WorldHelper.CanEnterUnitAtDistance(x0); // tail call
            L_1FD3C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD3CA0 Offset: 0x1FD3CA0
        public static Unit FindNearestStationOrWormhole(Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B2C2) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = sector;
                x1 = sectorPosition;
                x19 = 0x3b0b000;
                x20 = sector;
                goto L_1FD3D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2C2) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x19 = 0x3b0b000;
            L_1FD3D4C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (sector == 0) goto L_1FD4044;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD3DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f11 = f0;
            f12 = f1;
            f13 = f2;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD3DA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD3DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x0 + 0xB8));
            L_1FD3DBC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FD3DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FD3DDC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD3DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD3DF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD4044;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2DC));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x19, t1, 0, x3);
            if (t2 < 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FD3EE8;
            }
            x21 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1FD3E48:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FD3E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FD3E5C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FD4044;
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) == 0) goto L_1FD404C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20);
                goto L_1FD4044;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t3;
                goto L_1FD3E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t3;
            L_1FD3E98:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1FD3EE0;
            if (x19 == 0) {
                x0 = t4;
                goto L_1FD4044;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x20);
                goto L_1FD3EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0x20);
            L_1FD3EC4:
            t5 = UnityEngine.Object.op_Equality(x22, sector);
            if ((t5 & 1) == 0) goto L_1FD3EE0;
            if (MEM8(x19 + 0x30) != 0) goto L_1FD4014;
            L_1FD3EE0:
            if (t2 != 1) {
                x21 = (x21 - 1);
                goto L_1FD3E48;
            }
            L_1FD3EE8:
            t6 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 8);
            if (t6 == 0) goto L_1FD4010;
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(t6);
            local_20 = local_8;
            local_30 = local_18;
            f14 = 0;
            x0 = t7;
            x19 = 0;
            x20 = &slot(typeof(System.Math));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = 0x3b06000;
            x26 = 1;
            L_1FD3F48:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FD4000;
            }
            if ((x21 - 1) == 0) {
                x0 = t8;
                goto L_1FD4048;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64((x21 - 1)) + 0x1B8))((x21 - 1), MEM64(MEM64((x21 - 1)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                x21 = (x21 - 1);
                goto L_1FD3F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x710) = x26;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            x21 = (x21 - 1);
            L_1FD3F90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD3FA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD3FA0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FD3FB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FD3FB0:
            t10 = UnityEngine.Object.op_Equality(x19, 0);
            f14 = ((((sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12))))) < 0 ? 1 : 0) | t10) & 1) != 0 ? sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12))))) : f14);
            x0 = t10;
            x19 = ((((sqrt((((f8 - f13) * (f8 - f13)) + (((f10 - f11) * (f10 - f11)) + ((f9 - f12) * (f9 - f12))))) < 0 ? 1 : 0) | t10) & 1) != 0 ? x21 : x19);
            goto L_1FD3F48;
            L_1FD4000:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1FD4014;
            L_1FD4010:
            x19 = 0;
            L_1FD4014:
            return x19;
            L_1FD4044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD4048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD404C:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_1FD4064;
            L_1FD4064:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FD4098;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_1FD4014;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x20 = x0;
            L_1FD4098:
            x21 = 0;
            goto L_1FD40A4;
            L_1FD40A4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FD40BC;
            _Unwind_Resume(x20);
            L_1FD40BC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD40C8 Offset: 0x1FD40C8
        public static bool AnyOverlappingStationOrWormhole(Sector sector, Vector3 sectorPosition, float checkRadius = 1500)
        {
            if ((*(0x3B0B2C3) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = sector;
                x1 = sectorPosition;
                x19 = sector;
                x2 = checkRadius;
                goto L_1FD4134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2C3) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_1FD4134:
            if (sector == 0) goto L_1FD42C0;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD4180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD4180:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD419C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8));
            L_1FD419C:
            if (*(0x3B07B16) != 0) goto L_1FD41BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FD41BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD41D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD41D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FD42C0;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2DC));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x19, t1, 0, x3);
            if (t2 < 1) goto L_1FD429C;
            x19 = t2;
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FD4224:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD4238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD4238:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FD42C0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) == 0) goto L_1FD42C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20);
                goto L_1FD42C0;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_1FD4274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_1FD4274:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FD4294;
            if (x20 == 0) {
                x0 = t4;
                goto L_1FD42C0;
            }
            if (MEM8(x20 + 0x30) != 0) goto L_1FD42A4;
            L_1FD4294:
            if (t2 != 1) {
                x19 = (x19 - 1);
                goto L_1FD4224;
            }
            L_1FD429C:
            x0 = 0;
            goto L_1FD42A8;
            L_1FD42A4:
            x0 = 1;
            L_1FD42A8:
            return x0;
            L_1FD42C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD42C4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FD42C8 Offset: 0x1FD42C8
        public static void SimpleSectorSearch(Sector startSector, int maxJumpDistance, Action<Sector> action, bool includeUnstable = False)
        {
            if ((*(0x3B0B2C4) & 1) != 0) {
                x1 = maxJumpDistance;
                x19 = includeUnstable;
                x2 = action;
                x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                x21 = maxJumpDistance;
                x24 = startSector;
                x28 = action;
                x3 = includeUnstable;
                goto L_1FD43C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<Sector, int>..ctor()));
            *(0x3B0B2C4) = 1;
            x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_1FD43C4:
            local_20 = f0;
            local_28 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FD4680;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>));
            if (x0 == 0) goto L_1FD4680;
            System.Collections.Generic.Queue<ValueTuple<object, int>>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = x0;
                x23 = x0;
                goto L_1FD442C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = x0;
            x23 = x0;
            L_1FD442C:
            if (*(0x3B067FB) != 0) goto L_1FD444C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD444C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD4460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD4460:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD4680;
            local_0 = 0;
            local_8 = 0;
            System.ValueTuple<object, int>.ctor(sp, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0);
            System.Collections.Generic.Queue<ValueTuple<object, int>>.Enqueue(x23, 0);
            if (startSector == 0) goto L_1FD4680;
            System.Collections.Generic.HashSet<int>.Add(x22, MEM32(startSector + 0x70));
            if (MEM32(x23 + 0x20) < 1) goto L_1FD4660;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_1FD44DC:
            t1 = System.Collections.Generic.Queue<ValueTuple<object, int>>.Dequeue(x23);
            if (action == 0) {
                x0 = t1;
                goto L_1FD4680;
            }
            t2 = INDIRECT_CALL(MEM64(action + 0x18))(MEM64(action + 0x40), t1, MEM64(action + 0x28), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t2;
                x24 = x1;
                goto L_1FD4680;
            }
            if (MEM64(t1 + 0xB8) == 0) {
                x0 = MEM64(t1 + 0xB8);
                x24 = x1;
                goto L_1FD4680;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(t1 + 0xB8));
            local_20 = 0;
            local_28 = 0;
            x0 = t3;
            x24 = x1;
            x25 = (x1 + 1);
            L_1FD453C:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FD45DC;
            }
            if ((includeUnstable & 1) == 0) {
                x0 = t4;
                goto L_1FD4560;
            }
            if (x24 >= maxJumpDistance) {
                x0 = t4;
                goto L_1FD453C;
            }
            x0 = t4;
            goto L_1FD4578;
            L_1FD4560:
            if (local_38 == 0) goto L_1FD4608;
            if (x24 >= maxJumpDistance) goto L_1FD453C;
            if (MEM8(local_38 + 0x30) != 0) goto L_1FD453C;
            L_1FD4578:
            if (x26 == 0) goto L_1FD4600;
            t5 = System.Collections.Generic.HashSet<int>.Contains(x22, MEM32(x26 + 0x70));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1FD453C;
            }
            System.Collections.Generic.HashSet<int>.Add(x22, MEM32(x26 + 0x70));
            local_0 = 0;
            local_8 = 0;
            System.ValueTuple<object, int>.ctor(sp, x26, x25);
            System.Collections.Generic.Queue<ValueTuple<object, int>>.Enqueue(x23, 0);
            goto L_1FD453C;
            L_1FD45DC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM32(x23 + 0x20) >= 1) goto L_1FD44DC;
            goto L_1FD4660;
            L_1FD4600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD4680;
            L_1FD4608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD4680;
            L_1FD4660:
            return;
            L_1FD4680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x25 = 0;
            goto L_1FD4690;
            L_1FD4690:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x25 != 0) goto L_1FD46B0;
            _Unwind_Resume(x24);
            L_1FD46B0:
            il2cpp_helper_0xAF5570(x25);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD46BC Offset: 0x1FD46BC
        public static bool AllowSetWaypointToUnit(Unit unit)
        {
            if ((*(0x3B0B2C5) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FD470C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B2C5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FD470C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD471C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD471C:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_1FD4850;
            if (unit == 0) {
                x0 = t1;
                goto L_1FD48B8;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1FD4850;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD4754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD4754:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1FD4774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1FD4774:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD4788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD4788:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD48B8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FD47B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1FD47B4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_1FD4850;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD47D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD47D8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FD47F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FD47F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD4808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD4808:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD48B8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t4;
                goto L_1FD483C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t4;
            L_1FD483C:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(x20, unit);
            if ((t5 & 1) == 0) goto L_1FD4864;
            L_1FD4850:
            x0 = 0;
            L_1FD4854:
            return x0;
            L_1FD4864:
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t6 <= 4) {
                x0 = t6;
                goto L_1FD4898;
            }
            if ((t6 - 8) >= 0x39) goto L_1FD4850;
            x0 = ((0x100 >> (t6 - 8)) & 1);
            goto L_1FD4854;
            L_1FD4898:
            if ((x0 - 1) >= 4) goto L_1FD4850;
            x0 = ((11 >> ((x0 - 1) & 15)) & 1);
            goto L_1FD4854;
            L_1FD48B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD48BC Offset: 0x1FD48BC
        public static bool AllowToggleWaypoint(Unit unit)
        {
            if ((*(0x3B0B2C6) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FD490C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B2C6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FD490C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD491C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD491C:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_1FD4A50;
            if (unit == 0) {
                x0 = t1;
                goto L_1FD4B04;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1FD4A50;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD4954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD4954:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1FD4974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1FD4974:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD4988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD4988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD4B04;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FD49B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1FD49B4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_1FD4A50;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD49D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD49D8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1FD49F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1FD49F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD4A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD4A08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD4B04;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t4;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FD4A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t4;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FD4A3C:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(x20, unit);
            if ((t5 & 1) == 0) goto L_1FD4A64;
            L_1FD4A50:
            x0 = 0;
            L_1FD4A54:
            return x0;
            L_1FD4A64:
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t6 <= 8) {
                x0 = t6;
                x8 = t6;
                goto L_1FD4AC0;
            }
            if (t6 == 0x10) {
                x0 = 1;
                goto L_1FD4A54;
            }
            if (t6 == 0x40) {
                x0 = 1;
                goto L_1FD4A54;
            }
            if (t6 != 0x800) goto L_1FD4A50;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD4AA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD4AA8:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTarget(unit);
            if ((t7 & 1) == 0) goto L_1FD4ADC;
            x0 = 1;
            goto L_1FD4A54;
            L_1FD4AC0:
            if ((x8 - 1) >= 8) goto L_1FD4A50;
            x0 = ((0x8b >> (x8 - 1)) & 1);
            goto L_1FD4A54;
            L_1FD4ADC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD4AEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD4AEC:
            return Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathMarker(unit); // tail call
            L_1FD4B04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD4B08 Offset: 0x1FD4B08
        public static void EnterUnit(Unit unit)
        {
            if ((*(0x3B0B2C7) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD4B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B2C7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD4B3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD4B4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD4B4C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FD4B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FD4B6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD4B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD4B80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD4BE4;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), unit);
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FD4BB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FD4BB4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD4BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD4BC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD4BE4;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayChangeShipAudio(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1FD4BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD4BE8 Offset: 0x1FD4BE8
        public static bool CanPlayerViewCargo(Unit unit)
        {
            if ((*(0x3B0B2C8) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FD4C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2C8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FD4C1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD4C2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD4C2C:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1FD4C90;
            if (unit == 0) {
                x0 = t1;
                goto L_1FD4CA0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FD4C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1FD4C68:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FD4C90;
            return Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit); // tail call
            L_1FD4C90:
            return 0;
            L_1FD4CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD4CA4 Offset: 0x1FD4CA4
        public static bool CanShowUnitContext(Unit unit)
        {
            if ((*(0x3B0B2C9) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD4CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2C9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD4CD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD4CE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD4CE8:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_1FD4D20;
            if (unit == 0) {
                x0 = t1;
                goto L_1FD4D30;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1FD4D20;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            x0 = (t2 != 0x800 ? 1 : 0);
            goto L_1FD4D24;
            L_1FD4D20:
            x0 = 0;
            L_1FD4D24:
            return x0;
            L_1FD4D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD4D34 Offset: 0x1FD4D34
        public static bool ShouldShowCommsButton(Unit unit, out ICommsHandler commsHandler)
        {
            if ((*(0x3B0B2CA) & 1) != 0) {
                x19 = commsHandler;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD4D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2CA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD4D7C:
            MEM64(commsHandler) = 0;
            IL2CPP_WRITE_BARRIER(commsHandler, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD4D9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD4D9C:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1FD4E10;
            if (unit == 0) {
                x0 = t1;
                goto L_1FD4E24;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                goto L_1FD4DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unit + 0x88);
            L_1FD4DC8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FD4E10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) goto L_1FD4DF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            L_1FD4DF4:
            return Pixelfactor.IP.Engine.Comms.CommsHelper.TryGetCommsHandlerFromUnit(unit, commsHandler); // tail call
            L_1FD4E10:
            return 0;
            L_1FD4E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD4E28 Offset: 0x1FD4E28
        public static bool CanPlayerScanUnit(Unit unit, out Unit scanner)
        {
            if ((*(0x3B0B2CB) & 1) != 0) {
                x19 = scanner;
                x20 = unit;
                goto L_1FD4E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2CB) = 1;
            L_1FD4E70:
            MEM64(scanner) = 0;
            IL2CPP_WRITE_BARRIER(scanner, 0);
            t1 = Pixelfactor.IP.Engine.TargetScanning.TargetScanUtils.CanPlayerScan(unit);
            if ((t1 & 1) == 0) goto L_1FD4F60;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD4EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD4EA8:
            if (*(0x3B067FB) != 0) goto L_1FD4EC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD4EC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FD4EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FD4EDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FD4F7C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (unit == 0) {
                x0 = t2;
                goto L_1FD4F7C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = t2;
                x22 = MEM64(unit + 0x20);
                goto L_1FD4F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = t2;
            x22 = MEM64(unit + 0x20);
            L_1FD4F30:
            return Pixelfactor.IP.Engine.WorldHelper.FactionHasOwnedScannerWithinScanRangeRangeOf(x21, x22, scanner, x3); // tail call
            L_1FD4F60:
            return 0;
            L_1FD4F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD4F80 Offset: 0x1FD4F80
        public static bool CanShowUnitInfo(Unit unit)
        {
            if ((*(0x3B0B2CC) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD4FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B2CC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD4FC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD4FD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD4FD0:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1FD501C;
            if (unit == 0) {
                x0 = t1;
                goto L_1FD502C;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1FD501C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FD5008;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FD5008:
            return Pixelfactor.IP.Engine.UnitExtensions.CanShowUnitInfo(unit); // tail call
            L_1FD501C:
            return 0;
            L_1FD502C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD5030 Offset: 0x1FD5030
        public static bool CanUpgradeStation(Unit unit)
        {
            if ((*(0x3B0B2CD) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FD5064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2CD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FD5064:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD5074;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD5074:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FD50A4;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1FD50CC;
            }
            if (MEM8(unit + 0x30) == 0) {
                x0 = t1;
                x8 = MEM8(unit + 0x30);
                goto L_1FD50A8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t2 & 1) == 0) goto L_1FD50B8;
            x0 = t2;
            L_1FD50A4:
            x8 = 0;
            L_1FD50A8:
            return (x8 & 1);
            L_1FD50B8:
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_1FD50A8;
            L_1FD50CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD50D0 Offset: 0x1FD50D0
        public static bool ShouldUpgradeComponentsOverTime(Unit unit)
        {
            if ((*(0x3B0B2CE) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FD5104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B2CE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FD5104:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FD5114;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FD5114:
            return Pixelfactor.IP.Engine.UnitExtensions.IsStation(unit); // tail call
        }

        // RVA: 0x1FD5128 Offset: 0x1FD5128
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x1FD5130 Offset: 0x1FD5130
        private static void .cctor()
        {
            if ((*(0x3B0B2CF) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
                goto L_1FD5178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<WorldNavpoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B2CF) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
            L_1FD5178:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FD51C8;
            System.Collections.Generic.List<WorldNavpoint>.ctor(x0, 0x20);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xB8), x0); // tail call
            return;
            L_1FD51C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
