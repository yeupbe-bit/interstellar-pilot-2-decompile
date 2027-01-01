// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding
// TypeDefIndex: 1433
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding
{
    public class WorldSeeder : MonoBehaviour
    {
        // ---- Fields ----
        private WorldSeedSettings settings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FE6018 Offset: 0x1FE6018
        public WorldSeedSettings get_Settings()
        {
            return this.settings;
        }

        // RVA: 0x1FE6020 Offset: 0x1FE6020
        public void set_Settings(WorldSeedSettings value)
        {
            this.settings = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1FE6028 Offset: 0x1FE6028
        public void SeedWorld(WorldBase world)
        {
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.SeedSpecialLayers(this, world);
            if (world == 0) goto L_1FE605C;
            Pixelfactor.IP.Engine.WorldBase.CacheAllFactionValidTraders(world);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.SetupFactions(world);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.PopulateFactionValidTraderTargets();
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.SeperateOverlappingUnitsInAllSectors(world); // tail call
            return;
            L_1FE605C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE61C0 Offset: 0x1FE61C0
        private static void SetupFactions(WorldBase world)
        {
            if ((*(0x3B0B366) & 1) != 0) {
                x0 = world;
                x19 = world;
                x20 = 0x3b0b000;
                goto L_1FE6248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c.<SetupFactions>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
            *(0x3B0B366) = 1;
            x20 = 0x3b0b000;
            L_1FE6248:
            if (world == 0) goto L_1FE650C;
            if (MEM64(world + 0xE0) == 0) goto L_1FE650C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c);
                x19 = MEM64(MEM64(world + 0xE0) + 0x458);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
                goto L_1FE6274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c);
            x19 = MEM64(MEM64(world + 0xE0) + 0x458);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
            L_1FE6274:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FE62DC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Faction, bool>));
                goto L_1FE6298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Faction, bool>));
            L_1FE6298:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FE650C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c.<SetupFactions>b__5_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            x21 = MEM64(MEM64(x0 + 0xB8));
            L_1FE62DC:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE650C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x19 = t1;
                goto L_1FE6334;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1FE631C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE6344;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE631C;
            }
            L_1FE6334:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE6350;
            L_1FE6344:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE6350:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1FE6510;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            L_1FE637C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FE63AC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE6394:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE63BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE6394;
            }
            L_1FE63AC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE63C8;
            L_1FE63BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE63C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FE6488;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FE6408;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE63F0:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE6418;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE63F0;
            }
            L_1FE6408:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE6424;
            L_1FE6418:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE6424:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x20 = t4;
                goto L_1FE6500;
            }
            if (MEM64(t4 + 0x1A0) == 0) {
                x0 = MEM64(t4 + 0x1A0);
                x20 = t4;
                goto L_1FE6504;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreatePilotsAndHandleSurplusShips(MEM64(t4 + 0x1A0), 1);
            if (MEM64(t4 + 0x1A0) == 0) {
                x0 = MEM64(t4 + 0x1A0);
                x20 = t4;
                goto L_1FE6508;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleets(MEM64(t4 + 0x1A0), 1);
            Pixelfactor.IP.Engine.Factions.Faction.CalculateNetWorth(t4);
            Pixelfactor.IP.Engine.Factions.Faction.UpdateHighestEverNetWorth(t4);
            Pixelfactor.IP.Engine.Factions.Faction.RecordStartingStats(t4);
            goto L_1FE637C;
            L_1FE6488:
            x20 = 0;
            L_1FE648C:
            if (x19 == 0) goto L_1FE64E8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FE64C0;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE64A8:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE64D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE64A8;
            }
            L_1FE64C0:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE64DC;
            L_1FE64D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE64DC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FE64E8:
            if (x20 != 0) goto L_1FE6514;
            return;
            L_1FE6500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE6504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE6508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE650C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE6510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE6514:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FE6540;
            L_1FE6540:
            if (x1 != 1) goto L_1FE6558;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_1FE648C;
            L_1FE6558:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1FE65BC;
            }
            x20 = 0;
            L_1FE6564:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FE6594;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE657C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE65A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE657C;
            }
            L_1FE6594:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE65B0;
            L_1FE65A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE65B0:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FE65BC:
            if (x20 != 0) goto L_1FE65C8;
            _Unwind_Resume(x0);
            L_1FE65C8:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1FE6564;
            goto L_1FE65BC;
        }

        // RVA: 0x1FE65E0 Offset: 0x1FE65E0
        public static void PopulateFactionValidTraderTargets()
        {
            if ((*(0x3B0B367) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE6644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            *(0x3B0B367) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE6644:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FE665C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FE665C:
            if (*(0x3B067FB) != 0) goto L_1FE667C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE667C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FE6690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FE6690:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FE670C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FE670C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_1FE66C8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE66EC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FE6708;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTraderTargets(0);
            goto L_1FE66C8;
            L_1FE66EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FE66F8:
            return;
            L_1FE6708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE670C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE6718;
            L_1FE6718:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FE6754;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FE66F8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FE6754:
            x20 = 0;
            goto L_1FE6760;
            L_1FE6760:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FE6780;
            _Unwind_Resume(x19);
            L_1FE6780:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE6060 Offset: 0x1FE6060
        private void SeedSpecialLayers(WorldBase world)
        {
            if ((*(0x3B0B368) & 1) != 0) {
                x19 = world;
                x20 = this;
                x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<WorldSeederLayer>()));
                goto L_1FE60BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<WorldSeederLayer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding layer " /* string literal */);
            *(0x3B0B368) = 1;
            x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<WorldSeederLayer>()));
            L_1FE60BC:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE61B8;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1FE61A0;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x25 = &slot("Seeding layer " /* string literal */);
            x26 = (t1 + 0x20);
            x8 = MEM32(t1 + 0x18);
            L_1FE60F4:
            if (x23 >= x8) goto L_1FE61BC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x26[x23]);
                goto L_1FE6110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x26[x23]);
            L_1FE6110:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE617C;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_1FE61B8;
            }
            t3 = UnityEngine.Component.get_gameObject(x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FE61B8;
            }
            t4 = UnityEngine.Object.get_name(t3);
            t5 = System.String.Concat(MEM64(x25), t4);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                goto L_1FE6164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            L_1FE6164:
            Pixelfactor.IP.LogWrapper.Log(x22, x21, 1);
            goto L_1FE6180;
            L_1FE617C:
            if (x21 == 0) goto L_1FE61B8;
            L_1FE6180:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldSeederLayer.Seed(x21, world);
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FE60F4;
            }
            L_1FE61A0:
            return;
            L_1FE61B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE61BC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FE678C Offset: 0x1FE678C
        private static void SeperateOverlappingUnitsInAllSectors(WorldBase world)
        {
            if ((*(0x3B0B369) & 1) != 0) {
                x0 = world;
                x19 = world;
                goto L_1FE67E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B369) = 1;
            L_1FE67E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (world == 0) goto L_1FE6864;
            if (MEM64(world + 0xE0) == 0) goto L_1FE6864;
            if (MEM64(MEM64(world + 0xE0) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x5A8);
                goto L_1FE6864;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x5A8));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_1FE6820:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE6844;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FE6860;
            }
            Pixelfactor.IP.Engine.Sector.SeparateOverlappingShips(0);
            goto L_1FE6820;
            L_1FE6844:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FE6850:
            return;
            L_1FE6860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE6864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE6870;
            L_1FE6870:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FE68AC;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FE6850;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FE68AC:
            x20 = 0;
            goto L_1FE68B8;
            L_1FE68B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FE68D8;
            _Unwind_Resume(x19);
            L_1FE68D8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE68E4 Offset: 0x1FE68E4
        private static void AutoNameAllEngineUnits(WorldBase world)
        {
            if ((*(0x3B0B36A) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE693C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c.<AutoNameAllEngineUnits>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
            *(0x3B0B36A) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE693C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FE694C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FE694C:
            if (*(0x3B067FB) != 0) goto L_1FE696C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE696C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
                x8 = MEM64(x19);
                goto L_1FE698C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c));
            x8 = MEM64(x19);
            L_1FE698C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1FE69A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            L_1FE69A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FE6A10;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Action<Unit>));
                goto L_1FE69CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Action<Unit>));
            L_1FE69CC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FE6A30;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.<>c.<AutoNameAllEngineUnits>b__9_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1FE6A10:
            if (x19 == 0) goto L_1FE6A30;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(x19, x20); // tail call
            return;
            L_1FE6A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE6A34 Offset: 0x1FE6A34
        private void FactionSetSpawnTime(WorldBase world)
        {
            if ((*(0x3B0B36B) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = world;
                goto L_1FE6A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            *(0x3B0B36B) = 1;
            L_1FE6A88:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (world == 0) goto L_1FE6B0C;
            if (MEM64(world + 0xE0) == 0) goto L_1FE6B0C;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FE6B0C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_1FE6AC8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE6AEC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FE6B08;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetSpawnTimeToCurrent(0);
            goto L_1FE6AC8;
            L_1FE6AEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FE6AF8:
            return;
            L_1FE6B08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE6B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE6B18;
            L_1FE6B18:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FE6B54;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FE6AF8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FE6B54:
            x20 = 0;
            goto L_1FE6B60;
            L_1FE6B60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FE6B80;
            _Unwind_Resume(x19);
            L_1FE6B80:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE6B8C Offset: 0x1FE6B8C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
