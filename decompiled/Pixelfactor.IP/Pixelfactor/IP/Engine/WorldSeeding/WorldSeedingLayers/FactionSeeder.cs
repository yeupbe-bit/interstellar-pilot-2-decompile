// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1489
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public FactionSeederSettings FactionSeederSettings; // 0x18
        public List<FactionType> SpecificFactionTypes; // 0x20
        public List<FactionType> ExcludeSpecificFactionTypes; // 0x28

        // ---- Methods ----

        // RVA: 0x1FF7354 Offset: 0x1FF7354
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3D9) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF744C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<FactionType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<FactionSpawnerSpawnType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<FactionSpawnerSpawnType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionSpawnerSpawnType>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionSpawnerSpawnType>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionSpawnerSpawnType>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionSpawnerSpawnType>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c.<SeedLayer>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding factions..." /* string literal */);
            *(0x3B0B3D9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF744C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF7464;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF7464:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF749C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding factions..." /* string literal */);
                goto L_1FF7488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding factions..." /* string literal */);
            L_1FF7488:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF749C:
            if (world == 0) goto L_1FF789C;
            if (MEM64(world + 0x70) == 0) goto L_1FF789C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF789C;
            this.FactionSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF74D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF74D8:
            if (*(0x3B067FB) != 0) goto L_1FF74F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FF74F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FF750C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FF750C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF789C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_1FF789C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) == 0) goto L_1FF789C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c);
                x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
                goto L_1FF7548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c);
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c));
            L_1FF7548:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FF75B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
                goto L_1FF756C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            L_1FF756C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FF789C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.<>c.<SeedLayer>b__3_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1FF75B0:
            t2 = System.Linq.Enumerable.Where<object>(x21, x22);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FF789C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x21 = &slot(typeof(System.Math));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionSpawnerSpawnType>.MoveNext()));
            x26 = &slot(methodof(System.Linq.Enumerable.Any<FactionType>()));
            x27 = &slot(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FF762C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF7834;
            }
            t6 = System.Linq.Enumerable.Any<Int32Enum>(this.SpecificFactionTypes);
            if ((t6 & 1) == 0) goto L_1FF7674;
            if (x22 == 0) {
                x0 = t6;
                goto L_1FF786C;
            }
            if (MEM64(x22 + 0x78) == 0) {
                x0 = t6;
                goto L_1FF7870;
            }
            if (this.SpecificFactionTypes == 0) {
                x0 = this.SpecificFactionTypes;
                goto L_1FF7874;
            }
            t7 = System.Collections.Generic.List<Int32Enum>.Contains(this.SpecificFactionTypes, MEM32(MEM64(x22 + 0x78) + 0x28));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF762C;
            }
            L_1FF7674:
            t8 = System.Linq.Enumerable.Any<Int32Enum>(this.ExcludeSpecificFactionTypes);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FF76AC;
            }
            if (x22 == 0) {
                x0 = t8;
                goto L_1FF7880;
            }
            if (MEM64(x22 + 0x78) == 0) {
                x0 = t8;
                goto L_1FF7884;
            }
            if (this.ExcludeSpecificFactionTypes == 0) {
                x0 = this.ExcludeSpecificFactionTypes;
                goto L_1FF7888;
            }
            t9 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeSpecificFactionTypes, MEM32(MEM64(x22 + 0x78) + 0x28));
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_1FF762C;
            }
            goto L_1FF76B0;
            L_1FF76AC:
            if (x22 == 0) goto L_1FF787C;
            L_1FF76B0:
            t10 = Pixelfactor.IP.Scenarios.FactionSpawnerSpawnType.get_IsFreelancer(x22);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FF76E0;
            }
            if (MEM64(world + 0x70) == 0) {
                x0 = t10;
                goto L_1FF7890;
            }
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) {
                x0 = t10;
                goto L_1FF7894;
            }
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) {
                x0 = t10;
                goto L_1FF7898;
            }
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x1A) == 0) {
                x0 = t10;
                goto L_1FF762C;
            }
            x0 = t10;
            L_1FF76E0:
            if (MEM64(x22 + 0x78) == 0) goto L_1FF7878;
            if (MEM32(MEM64(x22 + 0x78) + 0x28) == 0x40) goto L_1FF7724;
            t11 = Pixelfactor.IP.Scenarios.FactionSpawnerSpawnType.get_IsFreelancer(x22);
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_1FF7724;
            }
            if (MEM64(world + 0x70) == 0) {
                x0 = t11;
                goto L_1FF78B4;
            }
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) {
                x0 = t11;
                goto L_1FF78B0;
            }
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) {
                x0 = t11;
                goto L_1FF78AC;
            }
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x18) == 0) {
                x0 = t11;
                goto L_1FF762C;
            }
            x0 = t11;
            L_1FF7724:
            if (MEM64(x22 + 0x78) == 0) goto L_1FF788C;
            if (MEM32(MEM64(x22 + 0x78) + 0x28) != 0x40) goto L_1FF7758;
            if (MEM64(world + 0x70) == 0) goto L_1FF78A8;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF78A0;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) goto L_1FF78A4;
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x19) == 0) goto L_1FF762C;
            L_1FF7758:
            t12 = Pixelfactor.IP.Scenarios.FactionSpawner.GetRequiredFactionCountOfType(x22);
            t13 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.GetSeedCountMultiplier(this, x22);
            if (local_b29d != 0) {
                f8 = t13;
                x23 = t12;
                goto L_1FF7790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_b29d = 1;
            f8 = t13;
            x23 = t12;
            L_1FF7790:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FF77A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF77A0:
            if ((((int)((f8 * (float)(x23)))) == 0x7f800000 ? -0x80000000 : x8) < 1) goto L_1FF762C;
            x24 = (((int)((f8 * (float)(x23)))) == 0x7f800000 ? -0x80000000 : x8);
            L_1FF77CC:
            t14 = Pixelfactor.IP.Scenarios.FactionSpawnerSpawnType.get_IsFreelancer(x22);
            t15 = Pixelfactor.IP.Scenarios.FactionSpawner.GetBestHomeSectorForNewFactionType(MEM64(x22 + 0x78), ((-t14) & 1));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t15;
                goto L_1FF7804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t15;
            L_1FF7804:
            t16 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_1FF7828;
            }
            t17 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SeedFaction(this, x22, x23);
            x0 = t17;
            L_1FF7828:
            if ((((int)((f8 * (float)(x23)))) == 0x7f800000 ? -0x80000000 : x8) != 1) {
                x24 = (x24 - 1);
                goto L_1FF77CC;
            }
            goto L_1FF762C;
            L_1FF7834:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF7848:
            return;
            L_1FF786C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF787C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF788C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF789C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF78A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF78A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF78A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF78AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF78B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF78B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF7938;
            L_1FF7938:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF7974;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t18) == 0) goto L_1FF7848;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x19 = x0;
            L_1FF7974:
            x20 = 0;
            goto L_1FF7980;
            L_1FF7980:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF79A0;
            _Unwind_Resume(x19);
            L_1FF79A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFB1C4 Offset: 0x1FFB1C4
        private float GetSeedCountMultiplier(FactionSpawnerSpawnType spawnType)
        {
            if (spawnType == 0) {
                x0 = this;
                x1 = spawnType;
                goto L_1FFB230;
            }
            if (MEM32(spawnType + 0x2C) >= 0) goto L_1FFB21C;
            if (MEM64(spawnType + 0x78) == 0) goto L_1FFB230;
            if (MEM32(MEM64(spawnType + 0x78) + 0x28) != 0x40) goto L_1FFB224;
            if (this.FactionSeederSettings == 0) goto L_1FFB230;
            L_1FFB21C:
            return this;
            L_1FFB224:
            return UnityEngine.Random.Range(0, spawnType); // tail call
            L_1FFB230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB234 Offset: 0x1FFB234
        private Faction SeedFaction(FactionSpawnerSpawnType spawnType, Sector homeSector)
        {
            if ((*(0x3B0B3DA) & 1) != 0) {
                x1 = spawnType;
                x19 = spawnType;
                x2 = homeSector;
                x20 = this;
                x21 = homeSector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFB280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3DA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFB280:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FFB290;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FFB290:
            if (*(0x3B067FB) != 0) goto L_1FFB2B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFB2B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FFB2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FFB2C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFB368;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_1FFB368;
            }
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.Spawn(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180), spawnType);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_1FFB304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_1FFB304:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FFB354;
            if (x22 == 0) {
                x0 = t2;
                goto L_1FFB368;
            }
            MEM8(x22 + 0x40) = 1;
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(x22, homeSector);
            MEM64(x22 + 0x210) = spawnType;
            IL2CPP_WRITE_BARRIER((x22 + 0x210), spawnType);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SetSeededFactionCredits(spawnType, x22, this.FactionSeederSettings);
            L_1FFB354:
            return x22;
            L_1FFB368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB36C Offset: 0x1FFB36C
        public void SetSeededFactionCredits(FactionSpawnerSpawnType spawnType, Faction faction)
        {
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SetSeededFactionCredits(spawnType, faction, this.FactionSeederSettings); // tail call
            return;
        }

        // RVA: 0x1FEF744 Offset: 0x1FEF744
        public static void SetSeededFactionCredits(FactionSpawnerSpawnType spawnType, Faction faction, FactionSeederSettings factionSeederSettings)
        {
            if (faction == 0) {
                x0 = spawnType;
                x1 = faction;
                x2 = factionSeederSettings;
                goto L_1FEF7B4;
            }
            if (spawnType == 0) goto L_1FEF7B4;
            if (factionSeederSettings == 0) goto L_1FEF7B4;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SetFactionCredits(faction, spawnType, MEM32(spawnType + 0x44), MEM32(spawnType + 0x48), x4); // tail call
            return;
            L_1FEF7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB58C Offset: 0x1FFB58C
        public static void SetSeededFactionCredits(FactionSpawnerSpawnType spawnType, Faction faction, float creditsPower)
        {
            if (spawnType == 0) {
                x0 = spawnType;
                x1 = faction;
                x2 = creditsPower;
                goto L_1FFB5AC;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SetFactionCredits(faction, spawnType, MEM32(spawnType + 0x44), MEM32(spawnType + 0x48), x4); // tail call
            return;
            L_1FFB5AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB3E8 Offset: 0x1FFB3E8
        public static void SetFactionCredits(Faction faction, FactionSpawnerSpawnType spawnType, float power, int min, int max)
        {
            if ((*(0x3B0B3DB) & 1) != 0) {
                f8 = f0;
                x1 = spawnType;
                x19 = faction;
                x2 = power;
                x20 = spawnType;
                x21 = min;
                x22 = power;
                x3 = min;
                x4 = max;
                goto L_1FFB430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3DB) = 1;
            f8 = f0;
            L_1FFB430:
            UnityEngine.Random.get_value();
            t1 = powf(f0, f8);
            if (*(0x3B0729D) != 0) {
                f10 = (((float)(min) - (float)(power)) * (t1 >= 0 ? min(t1, ?) : 0));
                f9 = (float)(power);
                goto L_1FFB484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f10 = (((float)(min) - (float)(power)) * (t1 >= 0 ? min(t1, ?) : 0));
            f9 = (float)(power);
            L_1FFB484:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f10 + f9);
                x0 = typeof(System.Math);
                goto L_1FFB4A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f10 + f9);
            L_1FFB4A0:
            if (spawnType == 0) goto L_1FFB588;
            if (MEM32(spawnType + 0x60) < 1) {
                x21 = (((int)(f9)) == 0x7f800000 ? -0x80000000 : x9);
                goto L_1FFB560;
            }
            if (faction == 0) goto L_1FFB588;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = (((int)(f9)) == 0x7f800000 ? -0x80000000 : x9);
                x22 = MEM64(faction + 0x70);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FFB4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = (((int)(f9)) == 0x7f800000 ? -0x80000000 : x9);
            x22 = MEM64(faction + 0x70);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FFB4EC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FFB564;
            if (MEM64(faction + 0x70) == 0) {
                x0 = t2;
                goto L_1FFB588;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(faction + 0x70) + 0x110);
                goto L_1FFB51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(faction + 0x70) + 0x110);
            L_1FFB51C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1FFB564;
            t4 = Pixelfactor.Maths.RandomIntWithPower(MEM32(spawnType + 0x5C), MEM32(spawnType + 0x5C), 0);
            if (x22 == 0) {
                x0 = t4;
                goto L_1FFB588;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_ControlledSectorCount(x22);
            x21 = (x21 + (t5 * t4));
            goto L_1FFB564;
            L_1FFB560:
            if (faction == 0) goto L_1FFB588;
            L_1FFB564:
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(faction, x21); // tail call
            return;
            L_1FFB588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB5B0 Offset: 0x1FFB5B0
        public void .ctor()
        {
            if ((*(0x3B0B3DC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FFB5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3DC) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FFB5F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFB664;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.SpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFB664;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FFB664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
