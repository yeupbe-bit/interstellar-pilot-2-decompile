// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1473
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateShipsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public bool DockShipsInHangar; // 0x18
        public CreateShipsSeederSettings CreateShipsSeederSettings; // 0x20
        public List<FactionType> SpecificFactionTypes; // 0x28
        public List<FactionType> ExcludeSpecificFactionTypes; // 0x30
        public bool AddShipEquipment; // 0x38
        private List<SeederFactionContextBase> seederFactionContexts; // 0x40

        // ---- Methods ----

        // RVA: 0x1FF1CA4 Offset: 0x1FF1CA4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3B2) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF1D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding ships..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Seeded faction [{0}] does not have the required fixed ship count ({1}). Required: {2}" /* string literal */);
            *(0x3B0B3B2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF1D5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF1D6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF1D6C:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
                goto L_1FF1DB4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding ships..." /* string literal */);
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
                goto L_1FF1DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding ships..." /* string literal */);
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
            L_1FF1DA0:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF1DB4:
            t2 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            this.seederFactionContexts = t3;
            IL2CPP_WRITE_BARRIER((this + 0x40), t3);
            if (world == 0) goto L_1FF1FB4;
            if (MEM64(world + 0x70) == 0) goto L_1FF1FB4;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF1FB4;
            this.CreateShipsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x90);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x90));
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.GetFactionsToSeedWithBuildLocations(this, world);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FF1FB4;
            }
            if (MEM32(t4 + 0x18) < 1) goto L_1FF1F94;
            x1 = MEM32(t4 + 0x18);
            x20 = t4;
            x24 = &slot(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.RemoveAt()));
            x26 = &slot(typeof(int));
            x27 = &slot("Seeded faction [{0}] does not have the required fixed ship count ({1}). Required: {2}" /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_1FF1E44:
            t5 = UnityEngine.Random.Range(0, x1);
            t6 = System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.get_Item(x20, t5);
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.GetRpMultiplier(this, t6);
            if (t6 == 0) goto L_1FF1FB4;
            Pixelfactor.IP.Engine.Factions.Faction.RecacheValidTraderTargets(t6);
            if (MEM64(t6 + 0x110) == 0) goto L_1FF1FB4;
            if (MEM64(t6 + 0x1A0) == 0) {
                x0 = MEM64(t6 + 0x1A0);
                goto L_1FF1FB4;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_ShipBuilder(MEM64(t6 + 0x1A0));
            if (x29 < 1) {
                f8 = t7;
                x0 = this;
                x1 = t8;
                x2 = x1;
                x21 = t5;
                x22 = t6;
                goto L_1FF1F5C;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.BuildShipsForFixedCountFactions(this, t8, x1);
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t6, 1);
            if (MEM64(t6 + 0x110) == 0) {
                x0 = t9;
                goto L_1FF1FB4;
            }
            if (t9 >= MEM32(MEM64(t6 + 0x110) + 0x6C)) {
                x21 = t5;
                goto L_1FF1F78;
            }
            local_c = t9;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            if (MEM64(t6 + 0x110) == 0) goto L_1FF1FB4;
            local_8 = MEM32(MEM64(t6 + 0x110) + 0x6C);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t10 = System.String.Format(MEM64(x27), t6, x0, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t5;
                x22 = t10;
                goto L_1FF1F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t5;
            x22 = t10;
            L_1FF1F4C:
            UnityEngine.Debug.LogWarning(x22);
            goto L_1FF1F78;
            L_1FF1F5C:
            t11 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.BuildShips(x0, x1, x2, x3);
            if ((t11 & 1) == 0) goto L_1FF1F78;
            t12 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x22);
            if ((t12 & 1) == 0) goto L_1FF1F88;
            L_1FF1F78:
            System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.RemoveAt(x20, x21);
            L_1FF1F88:
            if (MEM32(x20 + 0x18) >= 1) {
                x1 = MEM32(x20 + 0x18);
                goto L_1FF1E44;
            }
            L_1FF1F94:
            return;
            L_1FF1FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF3780 Offset: 0x1FF3780
        private bool IncludeFaction(Faction faction)
        {
            if ((*(0x3B0B3B3) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_1FF37E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SeederFactionContextBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SeederFactionContextBase>.get_Count()));
            *(0x3B0B3B3) = 1;
            L_1FF37E4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.seederFactionContexts == 0) {
                x0 = this.seederFactionContexts;
                goto L_1FF3888;
            }
            if (MEM32(this.seederFactionContexts + 0x18) == 0) goto L_1FF3854;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.seederFactionContexts);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.MoveNext()));
            L_1FF3820:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF385C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FF3884;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x0) + 0x178))(0, faction, MEM64(*(0x0) + 0x180), x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FF3820;
            }
            x0 = t3;
            x19 = 5;
            goto L_1FF3860;
            L_1FF3854:
            x0 = 1;
            goto L_1FF3874;
            L_1FF385C:
            x19 = 6;
            L_1FF3860:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FF386C:
            x0 = (x19 != 5 ? 1 : 0);
            L_1FF3874:
            return x0;
            L_1FF3884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF3888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3894;
            L_1FF3894:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF38D0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1FF38D8;
            }
            x19 = 0;
            goto L_1FF386C;
            L_1FF38D0:
            x20 = 0;
            goto L_1FF38E4;
            L_1FF38D8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1FF38E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FF3904;
            _Unwind_Resume(x19);
            L_1FF3904:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF1FB8 Offset: 0x1FF1FB8
        public List<CreateShipsSeeder.SeedFactionItem> GetFactionsToSeedWithBuildLocations(WorldBase world)
        {
            if ((*(0x3B0B3B4) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = 0x3b0b000;
                goto L_1FF2184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<GetFactionsToSeedWithBuildLocations>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<GetFactionsToSeedWithBuildLocations>b__8_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CreateShipsSeeder.SeedBuildLocation>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CreateShipsSeeder.SeedBuildLocation>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CreateShipsSeeder.SeedBuildLocation>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} will not be seeded with ships as there were no build locations" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} will not be seeded with ships as it doesn't have a home sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} will not be seeded with ships as it doesn't have a strategy" /* string literal */);
            *(0x3B0B3B4) = 1;
            x21 = 0x3b0b000;
            L_1FF2184:
            local_108 = 0;
            local_110 = 0;
            local_100 = 0;
            local_b8 = 0;
            local_c0 = 0;
            local_e0 = f0;
            local_e8 = f0;
            local_d0 = f0;
            local_b0 = 0;
            if (world == 0) goto L_1FF2A98;
            if (MEM64(world + 0xE0) == 0) goto L_1FF2A98;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) {
                x23 = &slot(typeof(System.Func<Faction, bool>));
                goto L_1FF2A98;
            }
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<GetFactionsToSeedWithBuildLocations>b__8_0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(world + 0xE0) + 0x458), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) {
                x21 = x0;
                x22 = &slot(methodof(System.Linq.Enumerable.Where<Faction>()));
                x23 = &slot(typeof(System.Func<Faction, bool>));
                goto L_1FF2A98;
            }
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<GetFactionsToSeedWithBuildLocations>b__8_1()));
            t2 = System.Linq.Enumerable.Where<object>(t1, x0);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                x21 = x0;
                x22 = &slot(methodof(System.Linq.Enumerable.Where<Faction>()));
                x23 = &slot(methodof(System.Linq.Enumerable.ToList<Faction>()));
                goto L_1FF2A98;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t3);
            local_100 = local_1e0;
            local_110 = local_1f0;
            x0 = t4;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = t3;
            x23 = &slot(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.Add()));
            x24 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<Faction>()));
            x25 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>..ctor()));
            x28 = &slot(typeof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>));
            L_1FF22AC:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x100));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF22D8;
            }
            if (local_1f0 == 0) {
                x0 = local_1f0;
                goto L_1FF2A80;
            }
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(local_1f0);
            goto L_1FF22AC;
            L_1FF22D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x100));
            L_1FF22EC:
            Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<object>(x22);
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) {
                x24 = MEM32(x22 + 0x18);
                goto L_1FF2A98;
            }
            local_18 = x0;
            System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.ctor(x0, MEM32(x22 + 0x18));
            t6 = System.Collections.Generic.List<object>.GetEnumerator(x22);
            local_10 = ((sp + 0x80) + 8);
            local_100 = local_1e0;
            local_110 = local_1f0;
            x0 = t6;
            x22 = ((sp + 0x120) + 8);
            x24 = 0x3b06000;
            L_1FF2350:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x100));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF2A14;
            }
            if (local_1f0 == 0) {
                x0 = t7;
                goto L_1FF2A84;
            }
            local_218 = local_1f0;
            if (MEM64(local_1f0 + 0x1A0) == 0) {
                x0 = MEM64(local_1f0 + 0x1A0);
                goto L_1FF2A88;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignStrategyIfNull(MEM64(local_1f0 + 0x1A0));
            if (MEM64(local_1f0 + 0x1A0) == 0) {
                x0 = MEM64(local_1f0 + 0x1A0);
                goto L_1FF2A8C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CacheBuildableShipUnitClasses(MEM64(local_1f0 + 0x1A0));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x25 = MEM64(local_1f0 + 0x70);
                goto L_1FF23B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x25 = MEM64(local_1f0 + 0x70);
            L_1FF23B0:
            t8 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FF240C;
            }
            t9 = System.String.Format("Faction {0} will not be seeded with ships as it doesn't have a home sector" /* string literal */, local_1f0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x25 = t9;
                goto L_1FF23F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x25 = t9;
            L_1FF23F8:
            UnityEngine.Debug.LogError(x25, local_1f0);
            goto L_1FF2350;
            L_1FF240C:
            if (MEM64(local_1f0 + 0x1A0) == 0) goto L_1FF2A90;
            if (MEM64(MEM64(local_1f0 + 0x1A0) + 0x48) == 0) goto L_1FF283C;
            t10 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_ShipBuilder(MEM64(local_1f0 + 0x1A0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) {
                x25 = t10;
                goto L_1FF2448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            x25 = t10;
            L_1FF2448:
            t11 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_DefaultBuildSettings();
            t12 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.GetShipBuildLocationCache(t11, local_1f0, x25, t11);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FF2A94;
            }
            if (MEM32(t12 + 0x18) == 0) goto L_1FF2884;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>));
            if (x0 == 0) {
                x25 = x0;
                goto L_1FF2A9C;
            }
            System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.ctor(x0, 0x14);
            t13 = System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.GetEnumerator(t12);
            local_d0 = local_80;
            local_d8 = local_88;
            local_f0 = local_a0;
            x0 = t13;
            x25 = x0;
            L_1FF24C8:
            t14 = System.Collections.Generic.List.Enumerator<CreateShipsSeeder.SeedBuildLocation>.MoveNext((sp + 0xd0));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FF28CC;
            }
            if (MEM64(local_1f0 + 0x1A0) == 0) {
                x0 = t14;
                goto L_1FF29BC;
            }
            if (MEM64(MEM64(local_1f0 + 0x1A0) + 0x58) == 0) {
                x0 = MEM64(MEM64(local_1f0 + 0x1A0) + 0x58);
                goto L_1FF29C4;
            }
            t15 = System.Collections.Generic.HashSet<int>.GetEnumerator(MEM64(MEM64(local_1f0 + 0x1A0) + 0x58));
            local_b0 = local_80;
            local_c0 = local_90;
            x0 = t15;
            x26 = t12;
            L_1FF2524:
            t16 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0xb0));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_1FF2770;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF2548;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF2548:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FF2560;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = 1;
            L_1FF2560:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FF2574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FF2574:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FF27A0;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), x28);
            if (this.CreateShipsSeederSettings == 0) {
                x0 = t17;
                goto L_1FF27A8;
            }
            if (MEM8(this.CreateShipsSeederSettings + 0x28) == 0) {
                x28 = t17;
                goto L_1FF25C4;
            }
            if (x27 == 0) {
                x0 = t17;
                x28 = t17;
                goto L_1FF27B0;
            }
            t18 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(x27);
            if (t18 == 0) {
                x0 = t18;
                x28 = t17;
                goto L_1FF27B8;
            }
            t19 = Pixelfactor.IP.Engine.UnitShipTrader.Sells(t18, t17);
            if ((t19 & 1) == 0) {
                x0 = t19;
                goto L_1FF2524;
            }
            x28 = t17;
            L_1FF25C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FF25D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF25D4:
            t20 = UnityEngine.Object.op_Inequality(x27, 0);
            if ((t20 & 1) == 0) goto L_1FF2688;
            local_120 = f0;
            local_128 = f0;
            local_140 = f0;
            local_128 = x27;
            IL2CPP_WRITE_BARRIER(x22, x27);
            local_120 = x28;
            IL2CPP_WRITE_BARRIER((sp + 0x120), x28);
            local_130 = 0;
            local_60 = 0;
            local_68 = local_138;
            local_50 = x28;
            local_150 = x28;
            local_158 = 0;
            local_170 = local_138;
            MEM32(x25 + 0x1C) = (MEM32(x25 + 0x1C) + 1);
            if (MEM64(x25 + 0x10) == 0) goto L_1FF27C0;
            if (MEM64(x25 + 0x18) >= MEM32(MEM64(x25 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF2744;
            }
            MEM32(x25 + 0x18) = (MEM64(x25 + 0x18) + 1);
            MEM64((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x30) = local_160;
            MEM64((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x38) = local_168;
            MEM64((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x20) = x28;
            IL2CPP_WRITE_BARRIER(((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x20), 0);
            goto L_1FF2524;
            L_1FF2688:
            t21 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.ShipBuildLocationItem.FromSectorPosition(x26, x28, x2, x3);
            local_20 = local_80;
            local_28 = local_88;
            local_40 = local_a0;
            local_1b0 = local_80;
            local_1b8 = local_88;
            local_1d0 = local_a0;
            MEM32(x25 + 0x1C) = (MEM32(x25 + 0x1C) + 1);
            if (MEM64(x25 + 0x10) == 0) {
                x0 = t21;
                goto L_1FF27C8;
            }
            if (MEM64(x25 + 0x18) >= MEM32(MEM64(x25 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF2718;
            }
            MEM32(x25 + 0x18) = (MEM64(x25 + 0x18) + 1);
            MEM64((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x30) = local_1c0;
            MEM64((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x38) = local_1c8;
            MEM64((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x20) = local_80;
            IL2CPP_WRITE_BARRIER(((MEM64(x25 + 0x10) + (MEM64(x25 + 0x18) * 0x30)) + 0x20), 0);
            goto L_1FF2524;
            L_1FF2718:
            local_1e0 = local_80;
            local_1e8 = local_88;
            local_200 = local_a0;
            System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.AddWithResize(x25, (sp + 0x1e0));
            goto L_1FF2524;
            L_1FF2744:
            local_180 = x28;
            local_188 = 0;
            local_1a0 = local_138;
            System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.AddWithResize(x25, (sp + 0x180));
            goto L_1FF2524;
            L_1FF2770:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0xb0));
            if (0 != 0) {
                x28 = 0;
                goto L_1FF29B0;
            }
            if (10 == 10) {
                x28 = 0;
                goto L_1FF24C8;
            }
            if (10 == 0) {
                x28 = 0;
                goto L_1FF24C8;
            }
            x26 = 10;
            goto L_1FF28D8;
            L_1FF27A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF27A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF27B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF27B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF27C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF27C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF283C:
            t22 = System.String.Format("Faction {0} will not be seeded with ships as it doesn't have a strategy" /* string literal */, local_1f0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x25 = t22;
                goto L_1FF2870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x25 = t22;
            L_1FF2870:
            UnityEngine.Debug.LogError(x25, local_1f0);
            goto L_1FF2350;
            L_1FF2884:
            t23 = System.String.Format("Faction {0} will not be seeded with ships as there were no build locations" /* string literal */, local_1f0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x25 = t23;
                goto L_1FF28B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x25 = t23;
            L_1FF28B8:
            UnityEngine.Debug.LogError(x25, local_1f0);
            goto L_1FF2350;
            L_1FF28CC:
            x26 = 0x10;
            x28 = 0;
            goto L_1FF28DC;
            L_1FF28D8:
            x28 = 0;
            L_1FF28DC:
            System.Collections.Generic.List.Enumerator<CreateShipsSeeder.SeedBuildLocation>.Dispose((sp + 0xd0));
            if (x28 != 0) goto L_1FF2AA4;
            if ((x26 | 0x10) != 0x10) goto L_1FF2A14;
            local_80 = local_1f0;
            local_88 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x80), local_1f0);
            local_88 = x25;
            IL2CPP_WRITE_BARRIER(((sp + 0x80) + 8), x25);
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) {
                x1 = local_1f0;
                x2 = x25;
                goto L_1FF2AA0;
            }
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x1 = local_1f0;
                x12 = x0;
                x2 = x25;
                x9 = methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.Add());
                goto L_1FF2978;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = local_1f0;
            MEM64(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) + 0x8) = x25;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), 0);
            goto L_1FF2350;
            L_1FF2978:
            System.Collections.Generic.List<CreateShipsSeeder.SeedFactionItem>.AddWithResize(x12, x1);
            goto L_1FF2350;
            L_1FF29B0:
            il2cpp_helper_0xAF5570(x28);
            goto L_1FF2A80;
            L_1FF29BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF29C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF2A80;
            L_1FF2A14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x100));
            L_1FF2A2C:
            return x20;
            L_1FF2A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF2AA4:
            il2cpp_helper_0xAF5570(x28);
            il2cpp_helper_0xAF5570(x28);
            goto L_1FF2B2C;
            L_1FF2B2C:
            if (x1 != 1) {
                x26 = x0;
                x27 = x1;
                goto L_1FF2B70;
            }
            t24 = __cxa_begin_catch(x0);
            t25 = __cxa_end_catch(t24);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x100));
            if (MEM64(t24) == 0) goto L_1FF2A2C;
            il2cpp_helper_0xAF5570(MEM64(t24));
            x26 = x0;
            x27 = x1;
            L_1FF2B70:
            x19 = 0;
            goto L_1FF2B7C;
            L_1FF2B7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x100));
            if (x19 != 0) goto L_1FF2B9C;
            L_1FF2B94:
            _Unwind_Resume(x26);
            L_1FF2B9C:
            il2cpp_helper_0xAF5570(x19);
            L_1FF2BA8:
            if (x1 != 1) {
                x26 = x0;
                goto L_1FF2BEC;
            }
            t26 = __cxa_begin_catch(x0);
            local_218 = MEM64(t26);
            t27 = __cxa_end_catch(t26);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x100));
            if (MEM64(t26) == 0) goto L_1FF22EC;
            il2cpp_helper_0xAF5570(MEM64(t26));
            x26 = x0;
            L_1FF2BEC:
            local_218 = 0;
            goto L_1FF2BF8;
            L_1FF2BF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x100));
            if (0 == 0) goto L_1FF2B94;
            il2cpp_helper_0xAF5570(0);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF40C4 Offset: 0x1FF40C4
        public static FactionShipBuildSettings get_DefaultBuildSettings()
        {
            if ((*(0x3B0B3B5) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FF40F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B3B5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FF40F4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FF4104;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FF4104:
            if (*(0x3B07B16) != 0) goto L_1FF4124;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FF4124:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FF4138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FF4138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FF4164;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FF4164;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_1FF4164;
            return MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x40);
            L_1FF4164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF4168 Offset: 0x1FF4168
        public void RescoreBuildLocationItems(FactionShipBuilder factionShipBuilder, FactionStrategy desiredStrategy, List<CreateShipsSeeder.ShipBuildLocationItem> items, float randomMultiplier = 1, float purposeScoreMultiplier = 1, float sizeScoreMultiplier = 1)
        {
            local_58 = MEM64(x24 + 0x28);
            if ((*(0x3B0B3B6) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = factionShipBuilder;
                x19 = items;
                x2 = desiredStrategy;
                x20 = desiredStrategy;
                x21 = factionShipBuilder;
                x3 = items;
                x4 = randomMultiplier;
                x5 = purposeScoreMultiplier;
                x6 = sizeScoreMultiplier;
                goto L_1FF41F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.set_Item()));
            *(0x3B0B3B6) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1FF41F8:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            local_48 = 0;
            if (items == 0) goto L_1FF434C;
            if (MEM32(items + 0x18) < 1) goto L_1FF4310;
            x22 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.get_Item()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            x27 = &slot(methodof(System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.set_Item()));
            x28 = (sp + 0x14);
            L_1FF4238:
            System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.get_Item(items, x22);
            local_30 = MEM64(x28);
            local_3c = MEM64(x28 + 0xC);
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FF4270;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FF4270:
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_DefaultBuildSettings();
            if (factionShipBuilder == 0) {
                x0 = t1;
                goto L_1FF434C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetShipPreference(factionShipBuilder, x23, desiredStrategy, t1, 0, x5);
            t3 = UnityEngine.Random.get_value();
            t4 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_DefaultBuildSettings();
            if (t4 == 0) {
                x0 = t4;
                goto L_1FF434C;
            }
            if (x23 == 0) {
                x0 = t4;
                goto L_1FF434C;
            }
            local_0 = x23;
            local_8 = x29;
            local_10 = (MEM32(x23 + 0x28) * (t2 + ((t3 * MEM32(t4 + 0x18)) * f10)));
            MEM64(x28 + 0xC) = MEM64(x28 + 0xC);
            MEM64(x28) = MEM64(x28);
            System.Collections.Generic.List<CreateShipsSeeder.ShipBuildLocationItem>.set_Item(items, x22, sp);
            if ((x22 + 1) < MEM32(items + 0x18)) {
                x22 = (x22 + 1);
                goto L_1FF4238;
            }
            L_1FF4310:
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_1FF4350;
            return;
            L_1FF434C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF4350:
            __stack_chk_fail(x0);
        }

        // RVA: 0x1FF2CC4 Offset: 0x1FF2CC4
        public void BuildShipsForFixedCountFactions(FactionShipBuilder factionShipBuilder, List<CreateShipsSeeder.ShipBuildLocationItem> buildLocations)
        {
            local_8 = this;
            if ((*(0x3B0B3B7) & 1) != 0) {
                x1 = factionShipBuilder;
                x19 = factionShipBuilder;
                x2 = buildLocations;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_0));
                x22 = buildLocations;
                goto L_1FF2DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CreateShipsSeeder.ShipBuildLocationItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CreateShipsSeeder.ShipBuildLocationItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CreateShipsSeeder.ShipBuildLocationItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CreateShipsSeeder.ShipBuildLocationItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c.<BuildShipsForFixedCountFactions>b__12_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_0.<BuildShipsForFixedCountFactions>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_1.<BuildShipsForFixedCountFactions>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_1));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Couldn't create a ship for faction [{0}] with a fixed ship count of {1}. Available Credits: {2}. Credits per ship: {3}" /* string literal */);
            *(0x3B0B3B7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_0));
            L_1FF2DDC:
            local_70 = f0;
            local_78 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FF32D8;
            System.Object.ctor(x0);
            if (factionShipBuilder == 0) goto L_1FF32D8;
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FF32D8;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FF32D8;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(t2);
            if (MEM64(factionShipBuilder + 0x10) == 0) {
                x0 = t3;
                goto L_1FF32D8;
            }
            if (MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) == 0) {
                x0 = t3;
                goto L_1FF32D8;
            }
            MEM32(x0 + 0x10) = ((MEM32(t1 + 0x160) - t3) / MEM32(MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) + 0x6C));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            if (x0 == 0) goto L_1FF32D8;
            System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_0.<BuildShipsForFixedCountFactions>b__0()));
            t4 = System.Linq.Enumerable.Where<CreateShipsSeeder.ShipBuildLocationItem>(buildLocations, x0);
            t5 = System.Linq.Enumerable.ToList<CreateShipsSeeder.ShipBuildLocationItem>(t4);
            if (MEM64(factionShipBuilder + 0x10) == 0) {
                x0 = t5;
                goto L_1FF32D8;
            }
            f10 = *(0x2B43638);
            f8 = ?;
            f9 = *(0x2ADDD78);
            x0 = t5;
            x20 = &slot(typeof(int));
            x21 = x0;
            x22 = t5;
            x25 = &slot(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
            x27 = ((sp + 0x40) + 0x10);
            x28 = ((sp + 0x10) + 0x10);
            x8 = MEM64(factionShipBuilder + 0x10);
            L_1FF2EE8:
            if (MEM64(x8 + 0xE0) == 0) goto L_1FF32D8;
            if (x29 >= MEM32(MEM64(x8 + 0xE0) + 0x6C)) goto L_1FF32DC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_1));
            if (x0 == 0) goto L_1FF32D8;
            System.Object.ctor(x0);
            t6 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetNextBuildItemStrategy(factionShipBuilder);
            MEM32(x0 + 0x10) = t6;
            t7 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FF32D8;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(t7);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.RescoreBuildLocationItems(t8, factionShipBuilder, MEM32(x0 + 0x10), x22, x4, x5, x6);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FF32D8;
            System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass12_1.<BuildShipsForFixedCountFactions>b__1()));
            t9 = System.Linq.Enumerable.Where<CreateShipsSeeder.ShipBuildLocationItem>(x22, x0);
            t10 = System.Linq.Enumerable.ToList<CreateShipsSeeder.ShipBuildLocationItem>(t9);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t10;
                x8 = MEM64(x26);
                goto L_1FF2FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t10;
            x8 = MEM64(x26);
            L_1FF2FD8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1FF304C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1FF2FF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x26);
            L_1FF2FF8:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>));
            if (x0 == 0) goto L_1FF32D8;
            System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c.<BuildShipsForFixedCountFactions>b__12_2()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x24 = x0;
            x25 = &slot(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            L_1FF304C:
            t11 = System.Linq.Enumerable.OrderByDescending<CreateShipsSeeder.ShipBuildLocationItem, float>(x23, x24);
            System.Linq.Enumerable.FirstOrDefault<CreateShipsSeeder.ShipBuildLocationItem>(t11);
            local_70 = MEM64(x27);
            local_78 = MEM64(x27 + 0x8);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1FF309C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1FF309C:
            t12 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t12 & 1) == 0) goto L_1FF3118;
            t13 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            local_10 = x24;
            local_18 = x23;
            MEM64(x28) = MEM64(x27);
            MEM64(x28 + 0x8) = MEM64(x27 + 0x8);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.CreateUnit(this, (sp + 0x10), t13);
            t14 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t14 == 0) {
                x0 = t14;
                goto L_1FF32D8;
            }
            if (x24 == 0) {
                x0 = t14;
                goto L_1FF32D8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(t14, (MEM32(t14 + 0x160) - MEM32(x24 + 0xC0)));
            t15 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.ImproveFixedShipFactionRelationsWithDockFaction(t15, x23);
            goto L_1FF32D0;
            L_1FF3118:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t16 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (x0 == 0) {
                x0 = t16;
                goto L_1FF32D8;
            }
            if (t16 == 0) {
                x0 = t16;
                x23 = x0;
                x24 = t16;
                goto L_1FF315C;
            }
            il2cpp_helper_0xB0EA84(t16);
            if (x0 == 0) goto L_1FF3308;
            x23 = x0;
            x24 = t16;
            L_1FF315C:
            if (MEM32(x23 + 0x18) == 0) goto L_1FF3304;
            MEM64(x23 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x24);
            if (MEM64(factionShipBuilder + 0x10) == 0) goto L_1FF32D8;
            if (MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) == 0) goto L_1FF32D8;
            local_40 = MEM32(MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) + 0x6C);
            il2cpp_helper_0xB0EA88(MEM64(x20));
            if (x0 == 0) {
                x24 = x0;
                goto L_1FF31B4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FF3308;
            x24 = x0;
            L_1FF31B4:
            if (MEM32(x23 + 0x18) <= 1) goto L_1FF3304;
            MEM64(x23 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x24);
            t17 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FF32D8;
            }
            local_9c = MEM32(t17 + 0x160);
            il2cpp_helper_0xB0EA88(MEM64(x20));
            if (x0 == 0) {
                x24 = x0;
                goto L_1FF3210;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FF3308;
            x24 = x0;
            L_1FF3210:
            if (MEM32(x23 + 0x18) <= 2) goto L_1FF3304;
            MEM64(x23 + 0x30) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x24);
            local_98 = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x20));
            if (x0 == 0) {
                x24 = x0;
                goto L_1FF325C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FF3308;
            x24 = x0;
            L_1FF325C:
            if (MEM32(x23 + 0x18) <= 3) goto L_1FF3304;
            MEM64(x23 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x24);
            t18 = System.String.Format("Couldn't create a ship for faction [{0}] with a fixed ship count of {1}. Available Credits: {2}. Credits per ship: {3}" /* string literal */, x23);
            t19 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x23 = t18;
                x24 = t19;
                goto L_1FF32C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x23 = t18;
            x24 = t19;
            L_1FF32C0:
            UnityEngine.Debug.LogWarning(x23, x24);
            L_1FF32D0:
            if (MEM64(factionShipBuilder + 0x10) != 0) {
                x8 = MEM64(factionShipBuilder + 0x10);
                goto L_1FF2EE8;
            }
            L_1FF32D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF32DC:
            return;
            L_1FF3304:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FF3308:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1FF45D8 Offset: 0x1FF45D8
        public static void ImproveFixedShipFactionRelationsWithDockFaction(Faction newFaction, Unit dock)
        {
            if ((*(0x3B0B3B8) & 1) != 0) {
                x1 = dock;
                x19 = newFaction;
                x20 = dock;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FF4620;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3B8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FF4620:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF4630;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF4630:
            t1 = UnityEngine.Object.op_Inequality(dock, 0);
            if ((t1 & 1) == 0) goto L_1FF46E8;
            if (dock == 0) {
                x0 = t1;
                goto L_1FF4734;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(dock + 0xA8);
                goto L_1FF465C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(dock + 0xA8);
            L_1FF465C:
            t2 = UnityEngine.Object.op_Inequality(x21, newFaction);
            if ((t2 & 1) == 0) goto L_1FF46E8;
            if (newFaction == 0) {
                x0 = t2;
                goto L_1FF4734;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(newFaction, MEM64(dock + 0xA8));
            if ((t3 & 1) != 0) goto L_1FF46E8;
            if (MEM64(dock + 0xA8) == 0) {
                x0 = MEM64(dock + 0xA8);
                goto L_1FF4734;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(dock + 0xA8), newFaction);
            if ((t4 & 1) != 0) goto L_1FF46E8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = MEM64(dock + 0xA8);
                goto L_1FF46BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = MEM64(dock + 0xA8);
            L_1FF46BC:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.IsNormallyOpposedTo(newFaction, x21);
            if ((t5 & 1) != 0) goto L_1FF46E8;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(newFaction, MEM64(dock + 0xA8));
            if (t6 <= 0) goto L_1FF46F8;
            L_1FF46E8:
            return;
            L_1FF46F8:
            Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWithTwoWay(newFaction, MEM64(dock + 0xA8), 0); // tail call
            return;
            L_1FF4734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF3314 Offset: 0x1FF3314
        public bool BuildShips(FactionShipBuilder factionShipBuilder, List<CreateShipsSeeder.ShipBuildLocationItem> buildLocations, float rpMultiplier)
        {
            if ((*(0x3B0B3B9) & 1) != 0) {
                f8 = f0;
                x1 = factionShipBuilder;
                x19 = factionShipBuilder;
                x2 = buildLocations;
                x20 = this;
                x21 = buildLocations;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0));
                x3 = rpMultiplier;
                goto L_1FF3400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CreateShipsSeeder.ShipBuildLocationItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CreateShipsSeeder.ShipBuildLocationItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CreateShipsSeeder.ShipBuildLocationItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c.<BuildShips>b__14_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0.<BuildShips>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0.<BuildShips>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Faction ({0}) ship seeder could not determine a type of ship to build" /* string literal */);
            *(0x3B0B3B9) = 1;
            f8 = f0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0));
            L_1FF3400:
            local_80 = 0;
            local_60 = f0;
            local_68 = f0;
            local_9c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FF377C;
            System.Object.ctor(x0);
            if (factionShipBuilder == 0) goto L_1FF377C;
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FF377C;
            }
            if (MEM64(factionShipBuilder + 0x10) == 0) {
                x0 = t1;
                goto L_1FF377C;
            }
            if (MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) == 0) {
                x0 = t1;
                goto L_1FF377C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FF377C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(t2, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) {
                x22 = x0;
                x23 = MEM64(t1 + 0x68);
                x24 = MEM32(MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) + 0x6C);
                x25 = t3;
                goto L_1FF3490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            x22 = x0;
            x23 = MEM64(t1 + 0x68);
            x24 = MEM32(MEM64(MEM64(factionShipBuilder + 0x10) + 0xE0) + 0x6C);
            x25 = t3;
            L_1FF3490:
            t4 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.ShipCountWithinCapacity(x23, x24, x25, (sp + 0x9c));
            if ((t4 & 1) == 0) goto L_1FF375C;
            if (MEM64(factionShipBuilder + 0x10) == 0) {
                x0 = MEM64(factionShipBuilder + 0x10);
                goto L_1FF377C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CalculateAvailableRp(MEM64(factionShipBuilder + 0x10), 0);
            MEM32(x22 + 0x14) = t5;
            t6 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetNextBuildItemStrategy(factionShipBuilder);
            MEM32(x22 + 0x10) = t6;
            if (t6 == 0) goto L_1FF36F4;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.RescoreBuildLocationItems(t6, factionShipBuilder, t6, buildLocations, x4, x5, x6);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            if (x0 == 0) goto L_1FF377C;
            System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0.<BuildShips>b__0()));
            t7 = System.Linq.Enumerable.Where<CreateShipsSeeder.ShipBuildLocationItem>(buildLocations, x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>));
            if (x0 == 0) goto L_1FF377C;
            System.Func<CreateShipsSeeder.ShipBuildLocationItem, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c__DisplayClass14_0.<BuildShips>b__1()));
            t8 = System.Linq.Enumerable.Where<CreateShipsSeeder.ShipBuildLocationItem>(t7, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c) + 0xE0) != 0) {
                x21 = t8;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c);
                goto L_1FF35A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
            x21 = t8;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c);
            L_1FF35A0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1FF360C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>));
                goto L_1FF35C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>));
            x8 = MEM64(x24);
            L_1FF35C8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FF377C;
            System.Func<CreateShipsSeeder.ShipBuildLocationItem, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.<>c.<BuildShips>b__14_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1FF360C:
            t9 = System.Linq.Enumerable.OrderByDescending<CreateShipsSeeder.ShipBuildLocationItem, float>(x21, x22);
            System.Linq.Enumerable.FirstOrDefault<CreateShipsSeeder.ShipBuildLocationItem>(t9);
            local_60 = local_38;
            local_68 = local_48;
            local_80 = local_58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1FF3668;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1FF3668:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_1FF375C;
            if (x21 == 0) {
                x0 = t10;
                goto L_1FF377C;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsAffordableFromCredits(factionShipBuilder, MEM32(x21 + 0xC0));
            if ((t11 & 1) == 0) goto L_1FF375C;
            t12 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            local_0 = x21;
            local_8 = local_38;
            local_18 = local_48;
            local_28 = local_58;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.CreateUnit(this, sp, t12);
            t13 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FF377C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(t13, (MEM32(t13 + 0x160) - MEM32(x21 + 0xC0)));
            x0 = 1;
            goto L_1FF3760;
            L_1FF36F4:
            t14 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            t15 = System.String.Format("Faction ({0}) ship seeder could not determine a type of ship to build" /* string literal */, t14);
            t16 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_Faction(factionShipBuilder);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t16;
                x20 = t15;
                goto L_1FF374C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t16;
            x20 = t15;
            L_1FF374C:
            UnityEngine.Debug.LogError(x20, x19);
            L_1FF375C:
            x0 = 0;
            L_1FF3760:
            return x0;
            L_1FF377C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF4364 Offset: 0x1FF4364
        public Unit CreateUnit(CreateShipsSeeder.ShipBuildLocationItem buildLocationItem, Faction faction)
        {
            if ((*(0x3B0B3BA) & 1) != 0) {
                x1 = buildLocationItem;
                x19 = buildLocationItem;
                x2 = faction;
                x20 = this;
                x21 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FF43CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B3BA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FF43CC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(buildLocationItem);
                goto L_1FF43E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(buildLocationItem);
            L_1FF43E0:
            if (*(0x3B07B16) != 0) goto L_1FF4400;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FF4400:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FF4414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FF4414:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FF45D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FF45D4;
            if (x22 == 0) goto L_1FF45D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x22 = MEM64(buildLocationItem + 0x18);
                x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                x24 = MEM64(x22 + 0xC8);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1FF4458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x22 = MEM64(buildLocationItem + 0x18);
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            x24 = MEM64(x22 + 0xC8);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FF4458:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x24, x22, 0, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t1;
                goto L_1FF4488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t1;
            L_1FF4488:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x22, x23);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF44B4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FF44A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FF44A8:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(x22, x23);
            L_1FF44B4:
            if (this.AddShipEquipment == 0) goto L_1FF44F0;
            t3 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.AddUnitEquipment(x22, x1, x2, x3, x4);
            L_1FF44F0:
            if (x22 == 0) goto L_1FF45D4;
            Pixelfactor.IP.Engine.Unit.set_Faction(x22, faction);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(buildLocationItem + 0x8);
                goto L_1FF4520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(buildLocationItem + 0x8);
            L_1FF4520:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FF458C;
            if (MEM64(buildLocationItem + 0x8) == 0) {
                x0 = t4;
                goto L_1FF45D4;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x22, MEM64(MEM64(buildLocationItem + 0x8) + 0x20));
            if (this.DockShipsInHangar == 0) goto L_1FF457C;
            if (MEM64(buildLocationItem + 0x8) == 0) goto L_1FF45D4;
            if (MEM64(MEM64(buildLocationItem + 0x8) + 0x88) == 0) goto L_1FF45D4;
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_1FF45D4;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInHangar(MEM64(x22 + 0x88), MEM64(MEM64(MEM64(buildLocationItem + 0x8) + 0x88) + 0x110));
            if ((t5 & 1) != 0) goto L_1FF45BC;
            L_1FF457C:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.PositionSeedUnitRandomlyAroundDock(MEM64(buildLocationItem + 0x8), x22);
            goto L_1FF45BC;
            L_1FF458C:
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x22, MEM64(buildLocationItem + 0x18));
            t6 = UnityEngine.Component.get_transform(x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FF45D4;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            L_1FF45BC:
            return x22;
            L_1FF45D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF4984 Offset: 0x1FF4984
        public static void AddUnitEquipment(Unit unit, float minCargoLoadoutMultiplier, float maxCargoLoadoutMultiplier, float cargoLoadoutPower, float maxEquipmentUsage)
        {
            if ((*(0x3B0B3BB) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = unit;
                x1 = minCargoLoadoutMultiplier;
                x19 = unit;
                x2 = maxCargoLoadoutMultiplier;
                x3 = cargoLoadoutPower;
                x4 = maxEquipmentUsage;
                goto L_1FF4A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoBayItems>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B3BB) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_1FF4A5C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1FF4E00;
            if (MEM64(unit + 0x88) == 0) goto L_1FF4E00;
            if (MEM64(MEM64(unit + 0x88) + 0xB8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xB8);
                goto L_1FF4E00;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xB8));
            local_40 = local_8;
            local_50 = local_18;
            f13 = ?;
            f15 = ?;
            x0 = t1;
            x20 = &slot(typeof(System.Math));
            x22 = 0x3b06000;
            x23 = 1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = -0x80000000;
            x28 = 0x7ff0000000000000;
            L_1FF4ADC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF4D6C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FF4DE4;
            }
            if (MEM64(local_18 + 0x38) == 0) goto L_1FF4B1C;
            if (MEM8(MEM64(MEM64(local_18 + 0x38)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = MEM64(MEM64(local_18 + 0x38));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = MEM64(local_18 + 0x38);
                x9 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                goto L_1FF4B24;
            }
            L_1FF4B1C:
            x21 = 0;
            goto L_1FF4B38;
            L_1FF4B24:
            x21 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1FF4B38:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FF4B48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FF4B48:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF4ADC;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1FF4DEC;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_1FF4DE8;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64(x21 + 0x88));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t4;
                goto L_1FF4B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t4;
            L_1FF4B8C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF4ADC;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1FF4DF0;
            }
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_1FF4DFC;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1FF4BD0:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF4CF4;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_1FF4BD0;
            }
            t8 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM8(x22 + 0xC10) != 0) {
                f12 = t8;
                x25 = MEM32(x21 + 0x18);
                goto L_1FF4C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xC10) = x23;
            f12 = t8;
            x25 = MEM32(x21 + 0x18);
            L_1FF4C18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FF4C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF4C28:
            t9 = modf((sp + 8));
            if ((f12 * (float)(x25)) >= 0) {
                f12 = ((int)((f12 * (float)(x25))));
                x0 = t9;
                goto L_1FF4C5C;
            }
            if (f0 != f13) {
                f12 = ((int)((f12 * (float)(x25))));
                x0 = t9;
                goto L_1FF4C80;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t9;
            goto L_1FF4C6C;
            L_1FF4C5C:
            if (f0 != f15) goto L_1FF4C8C;
            f0 = local_8;
            f1 = ?;
            L_1FF4C6C:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1FF4C94;
            L_1FF4C80:
            f0 = ((int)((f12 + f13)));
            goto L_1FF4C94;
            L_1FF4C8C:
            f0 = ((int)((f12 + f15)));
            L_1FF4C94:
            if (MEM64(unit + 0x88) == 0) goto L_1FF4D14;
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                goto L_1FF4D1C;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(MEM64(unit + 0x88) + 0xC8), MEM64(x21 + 0x10), 0);
            if ((t10 < (f0 == x28 ? x27 : ((int)(f0))) ? t10 : (f0 == x28 ? x27 : ((int)(f0)))) < 1) {
                x0 = t10;
                x2 = (t10 < (f0 == x28 ? x27 : ((int)(f0))) ? t10 : (f0 == x28 ? x27 : ((int)(f0))));
                goto L_1FF4BD0;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t10;
                x2 = (t10 < (f0 == x28 ? x27 : ((int)(f0))) ? t10 : (f0 == x28 ? x27 : ((int)(f0))));
                goto L_1FF4D24;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                x2 = (t10 < (f0 == x28 ? x27 : ((int)(f0))) ? t10 : (f0 == x28 ? x27 : ((int)(f0))));
                goto L_1FF4D2C;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(MEM64(MEM64(unit + 0x88) + 0xC8), MEM64(x21 + 0x10), (t10 < (f0 == x28 ? x27 : ((int)(f0))) ? t10 : (f0 == x28 ? x27 : ((int)(f0)))));
            x0 = t11;
            goto L_1FF4BD0;
            L_1FF4CF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1FF4ADC;
            }
            x21 = 0;
            goto L_1FF4DF4;
            L_1FF4D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF4DE4;
            L_1FF4D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF4DE4;
            L_1FF4D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF4DE4;
            L_1FF4D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF4DE4;
            L_1FF4D6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FF4D80:
            return;
            L_1FF4DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF4DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF4DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF4DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF4DF4:
            il2cpp_helper_0xAF5570(x21);
            L_1FF4DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF4E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF4E44;
            L_1FF4E44:
            if (x1 != 1) goto L_1FF4E78;
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1FF4D80;
            il2cpp_helper_0xAF5570(MEM64(t12));
            L_1FF4E78:
            x19 = 0;
            x20 = x0;
            goto L_1FF4E88;
            L_1FF4E88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FF4EA8;
            _Unwind_Resume(x20);
            L_1FF4EA8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF4EB4 Offset: 0x1FF4EB4
        private static void PositionSeedUnitRandomlyAroundDock(Unit spawnDock, Unit unit)
        {
            if ((*(0x3B0B3BC) & 1) != 0) {
                x0 = spawnDock;
                x1 = unit;
                x19 = unit;
                x20 = spawnDock;
                goto L_1FF4F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B3BC) = 1;
            L_1FF4F08:
            if (spawnDock == 0) goto L_1FF50EC;
            if (MEM64(spawnDock + 0xE0) == 0) {
                x0 = MEM64(spawnDock + 0xE0);
                goto L_1FF50EC;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(spawnDock + 0xE0));
            t2 = INDIRECT_CALL(MEM64(MEM64(spawnDock) + 0x1B8))(spawnDock, MEM64(MEM64(spawnDock) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t3 = UnityEngine.Random.Range(0, x1);
            if (unit == 0) goto L_1FF50EC;
            t4 = UnityEngine.Component.get_transform(unit);
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t4;
                goto L_1FF50EC;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = t5;
                f15 = t3;
                f8 = f0;
                f9 = f1;
                x21 = t4;
                x22 = MEM64(spawnDock + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FF4FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = t5;
            f15 = t3;
            f8 = f0;
            f9 = f1;
            x21 = t4;
            x22 = MEM64(spawnDock + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FF4FAC:
            if (*(0x3B07B16) != 0) goto L_1FF4FCC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FF4FCC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FF4FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FF4FE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FF50EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + (f13 * (f15 + 0x43480000)));
                f8 = (f8 + (f11 * (f15 + 0x43480000)));
                f9 = (f9 + (f12 * (f15 + 0x43480000)));
                x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_1FF502C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + (f13 * (f15 + 0x43480000)));
            f8 = (f8 + (f11 * (f15 + 0x43480000)));
            f9 = (f9 + (f12 * (f15 + 0x43480000)));
            x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1FF502C:
            t6 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x22, x23, 4, 0, x4);
            if (x21 == 0) {
                x0 = t6;
                goto L_1FF50EC;
            }
            UnityEngine.Transform.set_localPosition(x21, 0);
            t7 = UnityEngine.Component.get_transform(unit);
            t8 = INDIRECT_CALL(MEM64(MEM64(spawnDock) + 0x1B8))(spawnDock, MEM64(MEM64(spawnDock) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t10 = UnityEngine.Quaternion.FromToRotation(0, x1);
            if (t7 == 0) {
                x0 = t10;
                goto L_1FF50EC;
            }
            UnityEngine.Transform.set_rotation(t7, 0); // tail call
            return;
            L_1FF50EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF3910 Offset: 0x1FF3910
        public List<CreateShipsSeeder.SeedBuildLocation> GetShipBuildLocationCache(Faction faction, FactionShipBuilder shipBuilder, FactionShipBuildSettings buildSettings)
        {
            if ((*(0x3B0B3BD) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x2 = shipBuilder;
                x20 = &slot(typeof(System.Collections.Generic.List<Sector>));
                x21 = buildSettings;
                x22 = shipBuilder;
                x3 = buildSettings;
                goto L_1FF3A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3BD) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Sector>));
            L_1FF3A1C:
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FF3EE4;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>));
            if (x0 == 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>));
                goto L_1FF3EE4;
            }
            System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.ctor(x0, 8);
            if (shipBuilder == 0) {
                x20 = x0;
                goto L_1FF3EE4;
            }
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetShipBuildSectorsNonAlloc(shipBuilder, x0);
            t1 = System.Collections.Generic.List<object>.GetEnumerator(x0);
            local_70 = local_110;
            local_80 = local_120;
            f9 = 0;
            x0 = t1;
            x20 = x0;
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x27 = ((sp + 0xd0) + 8);
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_1FF3AE4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF3D94;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = x0;
                goto L_1FF3B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = x0;
            L_1FF3B08:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF3AE4;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1FF3ED4;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x23, 2);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FF3AE4;
            }
            if (MEM32(t4 + 0x20) == 0) {
                x0 = t4;
                goto L_1FF3AE4;
            }
            if (faction == 0) {
                x0 = t4;
                goto L_1FF3ED8;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetSectorPreference(x23, MEM64(faction + 0x68));
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_50 = local_b0;
            local_60 = local_c0;
            f8 = t5;
            x0 = t6;
            L_1FF3B78:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF3CF8;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FF3D18;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(faction + 0xA0), x23, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FF3B78;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsValidBuildLocation(shipBuilder, x23);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FF3B78;
            }
            if (x23 == 0) {
                x0 = t9;
                goto L_1FF3D20;
            }
            if (MEM64(x23 + 0x88) == 0) {
                x0 = MEM64(x23 + 0x88);
                goto L_1FF3D28;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockable(MEM64(x23 + 0x88));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FF3B78;
            }
            t11 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(x23);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t11;
                goto L_1FF3BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t11;
            L_1FF3BF4:
            t12 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FF3B78;
            }
            t13 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildAtDockOwnedBy(shipBuilder, MEM64(x23 + 0xA8));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1FF3B78;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = MEM64(x23 + 0xA8);
                goto L_1FF3C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = MEM64(x23 + 0xA8);
            L_1FF3C30:
            t14 = UnityEngine.Object.op_Equality(x24, faction);
            if ((t14 & 1) == 0) {
                f10 = 0;
                x0 = t14;
                goto L_1FF3C54;
            }
            if (buildSettings == 0) {
                x0 = t14;
                goto L_1FF3D30;
            }
            f10 = (MEM32(buildSettings + 0x20) + f9);
            x0 = t14;
            L_1FF3C54:
            MEM64(x27) = 0;
            MEM64(x27 + 0x8) = 0;
            MEM64(x27 + 0x10) = 0;
            local_d0 = x23;
            IL2CPP_WRITE_BARRIER((sp + 0xd0), x23);
            local_ec = (f8 + f10);
            local_30 = x23;
            local_38 = local_d8;
            local_f0 = x23;
            local_f8 = local_d8;
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_1FF3D38;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.Add());
                goto L_1FF3CD4;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x23;
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x28) = local_d8;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), 0);
            goto L_1FF3B78;
            L_1FF3CD4:
            local_110 = x23;
            local_118 = local_d8;
            System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.AddWithResize(x20, (sp + 0x110));
            goto L_1FF3B78;
            L_1FF3CF8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (0 == 0) goto L_1FF3AE4;
            x23 = 0;
            goto L_1FF3EDC;
            L_1FF3D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3ED4;
            L_1FF3D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3ED4;
            L_1FF3D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3ED4;
            L_1FF3D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3ED8;
            L_1FF3D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3ED8;
            L_1FF3D94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            L_1FF3DA8:
            if (MEM32(x20 + 0x18) != 0) goto L_1FF3E78;
            if (faction == 0) goto L_1FF3EE4;
            t15 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinGateDistance(MEM64(faction + 0x70));
            local_b0 = f0;
            local_b8 = f0;
            local_b8 = MEM64(faction + 0x70);
            IL2CPP_WRITE_BARRIER(((sp + 0xb0) | 8), MEM64(faction + 0x70));
            local_c0 = f0;
            local_c8 = f1;
            local_c8 = f2;
            local_cc = 0x3f800000;
            local_10 = f0;
            local_18 = MEM64(faction + 0x70);
            local_90 = f0;
            local_98 = MEM64(faction + 0x70);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_1FF3EE4;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.Add());
                goto L_1FF3E58;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = f0;
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x28) = MEM64(faction + 0x70);
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), 0);
            goto L_1FF3E78;
            L_1FF3E58:
            local_b0 = f0;
            local_b8 = MEM64(faction + 0x70);
            System.Collections.Generic.List<CreateShipsSeeder.SeedBuildLocation>.AddWithResize(x20, (sp + 0xb0));
            L_1FF3E78:
            return x20;
            L_1FF3ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF3ED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF3EDC:
            il2cpp_helper_0xAF5570(x23);
            L_1FF3EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF3F18;
            L_1FF3F18:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FF3F54;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (MEM64(t16) == 0) goto L_1FF3DA8;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x21 = x0;
            L_1FF3F54:
            x22 = 0;
            goto L_1FF3F60;
            L_1FF3F60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x22 != 0) goto L_1FF3F80;
            _Unwind_Resume(x21);
            L_1FF3F80:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF2C20 Offset: 0x1FF2C20
        private float GetRpMultiplier(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_1FF2CC0;
            }
            if (MEM64(faction + 0x110) == 0) {
                x0 = MEM64(faction + 0x110);
                goto L_1FF2CC0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(faction + 0x110));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x19 = faction;
                x20 = this;
                goto L_1FF2C58;
            }
            x0 = t1;
            goto L_1FF2CAC;
            L_1FF2C58:
            if (this.CreateShipsSeederSettings == 0) goto L_1FF2CC0;
            UnityEngine.Random.get_value();
            t2 = powf(f0, MEM32(this.CreateShipsSeederSettings[(MEM32(faction + 0x1B4) == 0x40 ? 0x18 : 0x24)]));
            L_1FF2CAC:
            return x0;
            L_1FF2CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF5198 Offset: 0x1FF5198
        public void .ctor()
        {
            if ((*(0x3B0B3BE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FF51DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3BE) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FF51DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FF5254;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.SpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FF5254;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.AddShipEquipment = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FF5254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF5258 Offset: 0x1FF5258
        private bool <GetFactionsToSeedWithBuildLocations>b__8_0(Faction e)
        {
            if ((*(0x3B0B3BF) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_1FF52A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<FactionType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3BF) = 1;
            L_1FF52A4:
            if (e == 0) goto L_1FF538C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(e + 0x1A0);
                goto L_1FF52C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(e + 0x1A0);
            L_1FF52C4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF536C;
            }
            if (MEM64(e + 0x1A0) == 0) {
                x0 = MEM64(e + 0x1A0);
                goto L_1FF538C;
            }
            if (MEM64(MEM64(e + 0x1A0) + 0xE0) == 0) {
                x0 = MEM64(e + 0x1A0);
                goto L_1FF538C;
            }
            if (MEM8(MEM64(MEM64(e + 0x1A0) + 0xE0) + 0x35) != 0) {
                x0 = MEM64(e + 0x1A0);
                goto L_1FF52FC;
            }
            if (MEM32(MEM64(MEM64(e + 0x1A0) + 0xE0) + 0x6C) < 1) {
                x0 = MEM64(e + 0x1A0);
                goto L_1FF536C;
            }
            x0 = MEM64(e + 0x1A0);
            L_1FF52FC:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_ShipBuilder(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FF536C;
            }
            t3 = System.Linq.Enumerable.Any<Int32Enum>(this.SpecificFactionTypes);
            if ((t3 & 1) == 0) {
                x21 = &slot(methodof(System.Collections.Generic.List<FactionType>.Contains()));
                x22 = &slot(methodof(System.Linq.Enumerable.Any<FactionType>()));
                goto L_1FF5340;
            }
            if (this.SpecificFactionTypes == 0) {
                x0 = this.SpecificFactionTypes;
                goto L_1FF538C;
            }
            t4 = System.Collections.Generic.List<Int32Enum>.Contains(this.SpecificFactionTypes, MEM32(e + 0x1B4));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF536C;
            }
            x21 = &slot(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            x22 = &slot(methodof(System.Linq.Enumerable.Any<FactionType>()));
            L_1FF5340:
            t5 = System.Linq.Enumerable.Any<Int32Enum>(this.ExcludeSpecificFactionTypes);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF5384;
            }
            if (this.ExcludeSpecificFactionTypes == 0) {
                x0 = this.ExcludeSpecificFactionTypes;
                goto L_1FF538C;
            }
            t6 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeSpecificFactionTypes, MEM32(e + 0x1B4));
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_1FF5370;
            L_1FF536C:
            x8 = 0;
            L_1FF5370:
            return (x8 & 1);
            L_1FF5384:
            x8 = 1;
            goto L_1FF5370;
            L_1FF538C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF5390 Offset: 0x1FF5390
        private bool <GetFactionsToSeedWithBuildLocations>b__8_1(Faction e)
        {
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.IncludeFaction(this, e); // tail call
        }
    }
}
