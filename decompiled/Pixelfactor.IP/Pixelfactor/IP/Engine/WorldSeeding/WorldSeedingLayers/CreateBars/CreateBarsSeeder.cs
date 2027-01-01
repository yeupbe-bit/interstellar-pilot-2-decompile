// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars
// TypeDefIndex: 1545
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars
{
    public class CreateBarsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreateBarsSeederSettings CreateBarsSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x200DD74 Offset: 0x200DD74
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B456) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = world;
                x20 = this;
                goto L_200DDF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CreateBarCustomName>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Couldn't find home sector for new bar owner faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Seeding bars..." /* string literal */);
            *(0x3B0B456) = 1;
            L_200DDF4:
            if (world == 0) goto L_200E03C;
            if (MEM64(world + 0x70) == 0) goto L_200E03C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200E03C;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) goto L_200E03C;
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x18) == 0) goto L_200E01C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200DE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200DE30:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200DE68;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding bars..." /* string literal */);
                goto L_200DE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding bars..." /* string literal */);
            L_200DE54:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200DE68:
            if (MEM64(world + 0x70) == 0) goto L_200E03C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200E03C;
            this.CreateBarsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xF8);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xF8));
            if (MEM64((this + 0x18)) == 0) goto L_200E03C;
            t2 = Pixelfactor.IP.Scenarios.FactionSpawner.GetRequiredFactionCountOfType(MEM64(MEM64((this + 0x18)) + 0x20));
            if (MEM64((this + 0x18)) == 0) {
                x0 = t2;
                goto L_200E03C;
            }
            if (MEM64(MEM64((this + 0x18)) + 0x20) == 0) {
                x0 = t2;
                goto L_200E03C;
            }
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(MEM64(MEM64((this + 0x18)) + 0x20) + 0x2C);
                f9 = (float)(t2);
                x21 = (this + 0x18);
                goto L_200DED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(MEM64(MEM64((this + 0x18)) + 0x20) + 0x2C);
            f9 = (float)(t2);
            x21 = (this + 0x18);
            L_200DED8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_200DEF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_200DEF4:
            if (MEM64(x21) == 0) goto L_200E03C;
            t3 = System.Linq.Enumerable.ToList<object>(MEM64(MEM64(x21) + 0x18));
            if ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x10) < 1) goto L_200E01C;
            f8 = ?;
            x0 = t3;
            x22 = t3;
            x25 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x10);
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(typeof(UnityEngine.Debug));
            x28 = &slot("Couldn't find home sector for new bar owner faction" /* string literal */);
            L_200DF54:
            if (MEM64(x21) == 0) goto L_200E03C;
            if (MEM64(MEM64(x21) + 0x20) == 0) {
                x0 = MEM64(MEM64(x21) + 0x20);
                goto L_200E03C;
            }
            t4 = Pixelfactor.IP.Scenarios.FactionSpawnerSpawnType.get_IsFreelancer(MEM64(MEM64(x21) + 0x20));
            t5 = Pixelfactor.IP.Scenarios.FactionSpawner.GetBestHomeSectorForNewFactionType(MEM64(MEM64(MEM64(x21) + 0x20) + 0x78), ((-t4) & 1));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t5;
                goto L_200DF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t5;
            L_200DF9C:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) goto L_200DFF4;
            if (MEM64(x21) == 0) {
                x0 = t6;
                goto L_200E03C;
            }
            if (MEM64(world + 0x70) == 0) {
                x0 = t6;
                goto L_200E03C;
            }
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) {
                x0 = t6;
                goto L_200E03C;
            }
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) {
                x0 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8);
                goto L_200E03C;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeederSettings.GetNonBanditCreditsPower(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8), 0);
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.SeedFaction(x0, MEM64(MEM64(x21) + 0x20), x23, x22, x4);
            x0 = t7;
            goto L_200E014;
            L_200DFF4:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_200E004;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_200E004:
            UnityEngine.Debug.LogError(MEM64(x28), this);
            L_200E014:
            if ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x10) != 1) {
                x25 = (x25 - 1);
                goto L_200DF54;
            }
            L_200E01C:
            return;
            L_200E03C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200E040 Offset: 0x200E040
        private Faction SeedFaction(FactionSpawnerSpawnType spawnType, Sector homeSector, float wealthPower, List<CreateBarCustomName> specialNames)
        {
            if ((*(0x3B0B457) & 1) != 0) {
                f8 = f0;
                x2 = homeSector;
                x21 = spawnType;
                x22 = homeSector;
                x23 = wealthPower;
                x26 = &slot(typeof(UnityEngine.Object));
                x3 = wealthPower;
                x4 = specialNames;
                goto L_200E15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateBarCustomName>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateBarCustomName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateBarCustomName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c.<SeedFaction>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Couldn't create custom unit for new bar faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Couldn't create bar for new faction" /* string literal */);
            *(0x3B0B457) = 1;
            f8 = f0;
            x26 = &slot(typeof(UnityEngine.Object));
            L_200E15C:
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAI(spawnType);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = t1;
                goto L_200E180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = t1;
            L_200E180:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_200E6A0;
            if (wealthPower == 0) {
                x0 = t2;
                goto L_200E6E4;
            }
            if (MEM32(wealthPower + 0x18) < 1) goto L_200E230;
            t3 = UnityEngine.Random.get_value();
            if (t3 >= 0) goto L_200E230;
            t4 = UnityEngine.Random.Range(0, MEM32(wealthPower + 0x18));
            t5 = System.Collections.Generic.List<object>.get_Item(wealthPower, t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_200E6E4;
            }
            if (x19 == 0) {
                x0 = t5;
                goto L_200E6E4;
            }
            MEM64(x19 + 0x1C0) = MEM64(t5 + 0x10);
            IL2CPP_WRITE_BARRIER((x19 + 0x1c0), MEM64(t5 + 0x10));
            MEM64(x19 + 0x1E8) = MEM64(t5 + 0x10);
            IL2CPP_WRITE_BARRIER((x19 + 0x1e8), MEM64(t5 + 0x10));
            System.Collections.Generic.List<object>.RemoveAt(wealthPower, t4);
            x20 = t5;
            goto L_200E248;
            L_200E230:
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignNewFactionName(spawnType, x19);
            if (x19 == 0) goto L_200E6E4;
            x20 = 0;
            L_200E248:
            MEM8(x19 + 0x40) = 1;
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(x19, homeSector);
            MEM64(x19 + 0x210) = spawnType;
            IL2CPP_WRITE_BARRIER((x19 + 0x210), spawnType);
            if (spawnType == 0) goto L_200E6E4;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SetFactionCredits(x19, spawnType, MEM32(spawnType + 0x44), MEM32(spawnType + 0x48), 0);
            if (MEM64(x19 + 0x1A0) == 0) {
                x0 = MEM64(x19 + 0x1A0);
                goto L_200E6E4;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_StationBuilder(MEM64(x19 + 0x1A0));
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(x19 + 0x160));
            if (t6 == 0) goto L_200E6E4;
            t7 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.GetNextStationBuild(t6, 0, 0);
            if (t7 == 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_200E664;
            }
            if (MEM64(x19 + 0x1A0) == 0) {
                x0 = MEM64(x19 + 0x1A0);
                goto L_200E6E4;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetLastBuiltUnitTimeToCurrent(MEM64(x19 + 0x1A0));
            t8 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.BuildStation(t7, 1, 0);
            if (t8 == 0) {
                x0 = t8;
                goto L_200E6E4;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t8, x19);
            if (MEM64(x19 + 0x1A0) == 0) goto L_200E6E4;
            t9 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(MEM64(x19 + 0x1A0));
            t10 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnAndInitialisePerson(MEM64(x19 + 0x1A0), t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_200E6E4;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(t10, t8);
            if (x20 == 0) {
                x22 = t10;
                goto L_200E690;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = t8;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_200E370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t8;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = &slot(typeof(UnityEngine.Debug));
            L_200E370:
            if (*(0x3B067FB) != 0) goto L_200E390;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_200E390:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_200E3A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_200E3A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200E6E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c);
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
                goto L_200E3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c));
            L_200E3D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_200E438;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_200E3F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            x23 = &slot(typeof(System.Func<UnitClass, bool>));
            L_200E3F4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_200E6E4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.<>c.<SeedFaction>b__2_0()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_200E438:
            t11 = System.Linq.Enumerable.Where<object>(x22, x23);
            t12 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t11);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t12;
                goto L_200E478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t12;
            L_200E478:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_200E6CC;
            t14 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t15 = UnityEngine.Random.Range(0, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = t15;
                f8 = f0;
                f9 = f1;
                x23 = MEM64(x19 + 0x70);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_200E4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = t15;
            f8 = f0;
            f9 = f1;
            x23 = MEM64(x19 + 0x70);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200E4F4:
            if (*(0x3B07B16) != 0) goto L_200E514;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_200E514:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_200E528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_200E528:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200E6E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + (f13 * f14));
                f8 = (f8 + (f11 * f14));
                f9 = (f9 + (f12 * f14));
                x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_200E568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + (f13 * f14));
            f8 = (f8 + (f11 * f14));
            f9 = (f9 + (f12 * f14));
            x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_200E568:
            t16 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x23, x24, 4, 0, x4);
            if (x22 == 0) {
                x0 = t16;
                goto L_200E6E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = MEM64(x21 + 0x20);
                x22 = MEM64(x22 + 0xC8);
                goto L_200E5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = MEM64(x21 + 0x20);
            x22 = MEM64(x22 + 0xC8);
            L_200E5C0:
            t17 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x22, x21, 1, 0, 0, x5);
            if (t17 == 0) {
                x0 = t17;
                goto L_200E6E4;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t17, x19);
            if (MEM64(x19 + 0x1A0) == 0) goto L_200E6E4;
            t18 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(MEM64(x19 + 0x1A0));
            t19 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnAndInitialiseNpcPilot(MEM64(x19 + 0x1A0), t18, t17);
            if (t19 == 0) {
                x0 = t19;
                goto L_200E6E4;
            }
            if (MEM64(t19 + 0x58) == 0) {
                x0 = MEM64(t19 + 0x58);
                goto L_200E6E4;
            }
            MEM8(MEM64(t19 + 0x58) + 0x91) = MEM8(x20 + 0x20);
            MEM64(MEM64(t19 + 0x58) + 0xA0) = MEM64(x20 + 0x18);
            IL2CPP_WRITE_BARRIER((MEM64(t19 + 0x58) + 0xA0), MEM64(x20 + 0x18));
            if (MEM64(t19 + 0x58) == 0) {
                x0 = MEM64(t19 + 0x58);
                goto L_200E6E4;
            }
            Pixelfactor.IP.Engine.Person.RefreshName(MEM64(t19 + 0x58));
            x0 = x19;
            x1 = MEM64(t19 + 0x58);
            goto L_200E698;
            L_200E664:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = &slot("Couldn't create bar for new faction" /* string literal */);
                goto L_200E67C;
            }
            x0 = MEM64(x25);
            x20 = &slot("Couldn't create bar for new faction" /* string literal */);
            L_200E678:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_200E67C:
            UnityEngine.Debug.LogError(MEM64(x20), x19);
            goto L_200E6A0;
            L_200E690:
            x0 = x19;
            x1 = x22;
            L_200E698:
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(x0, x1);
            L_200E6A0:
            return x19;
            L_200E6CC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = &slot("Couldn't create custom unit for new bar faction" /* string literal */);
                goto L_200E67C;
            }
            x0 = MEM64(x25);
            x20 = &slot("Couldn't create custom unit for new bar faction" /* string literal */);
            goto L_200E678;
            L_200E6E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200E6E8 Offset: 0x200E6E8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
