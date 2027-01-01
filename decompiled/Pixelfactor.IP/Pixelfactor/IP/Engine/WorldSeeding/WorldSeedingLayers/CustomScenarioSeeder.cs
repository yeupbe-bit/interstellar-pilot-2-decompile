// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1477
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CustomScenarioSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CustomScenarioSeederSettings CustomScenarioSeederOptions; // 0x18

        // ---- Methods ----

        // RVA: 0x1FF5ED0 Offset: 0x1FF5ED0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3C7) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF608C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AbandonedCargoSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AbandonedShipsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AsteroidDepleterSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AsteroidSprinklerSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AsteroidYieldSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BountySeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateAsteroidsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateBarsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateEmpireFactionsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateFleetsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateGasCloudsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreatePassengersSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateShipsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateStationsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionIntelSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionOnFactionIntelSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionRelationSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStaticIntelSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MineOrderSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ModdedUnitSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<OrderFleetsSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PromotePilotsFromShipSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RandomShipDamageSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RandomizedFleetSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TraderCargoSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UnstableWormholeSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WorldTraderCargoSeeder>()));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding custom scenario..." /* string literal */);
            *(0x3B0B3C7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF608C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF609C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF609C:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF60D4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding custom scenario..." /* string literal */);
                goto L_1FF60C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding custom scenario..." /* string literal */);
            L_1FF60C0:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF60D4:
            if (world == 0) goto L_1FF7350;
            if (MEM64(world + 0x70) == 0) goto L_1FF7350;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF7350;
            this.CustomScenarioSeederOptions = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xD0);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xD0));
            if (MEM64((this + 0x18)) == 0) goto L_1FF7350;
            if (MEM8(MEM64((this + 0x18)) + 0x18) == 0) {
                x21 = (this + 0x18);
                x8 = MEM64((this + 0x18));
                goto L_1FF6150;
            }
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FF7350;
            }
            t3 = UnityEngine.Transform.get_parent(t2);
            t4 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.SeedLayer(t4, world);
            if (MEM64((this + 0x18)) == 0) goto L_1FF7350;
            MEM8(MEM64((this + 0x18)) + 0x18) = 0;
            x21 = (this + 0x18);
            x8 = MEM64((this + 0x18));
            L_1FF6150:
            if (MEM8(x8 + 0x1B) == 0) goto L_1FF6198;
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FF7350;
            }
            t6 = UnityEngine.Transform.get_parent(t5);
            t7 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.SeedLayer(t7, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x1B) = 0;
            x8 = MEM64(x21);
            L_1FF6198:
            if (MEM8(x8 + 0x1C) == 0) goto L_1FF61E4;
            t8 = UnityEngine.Component.get_transform(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FF7350;
            }
            t9 = UnityEngine.Transform.get_parent(t8);
            t10 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler.AsteroidSprinklerSeeder.SeedLayer(t10, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x1C) = 0;
            x8 = MEM64(x21);
            L_1FF61E4:
            if (MEM8(x8 + 0x1D) == 0) goto L_1FF622C;
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1FF7350;
            }
            t12 = UnityEngine.Transform.get_parent(t11);
            t13 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t12);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateGasCloudsSeeder.SeedLayer(t13, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x1D) = 0;
            x8 = MEM64(x21);
            L_1FF622C:
            if (MEM8(x8 + 0x1E) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<FactionType>.Add()));
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateShipsSeeder>()));
                x27 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateStationsSeeder>()));
                goto L_1FF63AC;
            }
            t14 = UnityEngine.Component.get_transform(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_1FF7350;
            }
            t15 = UnityEngine.Transform.get_parent(t14);
            t16 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t15);
            if (t16 == 0) {
                x0 = t16;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.SeedLayer(t16, world);
            t17 = UnityEngine.Component.get_transform(this);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FF7350;
            }
            t18 = UnityEngine.Transform.get_parent(t17);
            t19 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t18);
            if (t19 == 0) {
                x0 = t19;
                goto L_1FF7350;
            }
            if (MEM64(t19 + 0x20) == 0) {
                x0 = MEM64(t19 + 0x20);
                goto L_1FF7350;
            }
            MEM32(MEM64(t19 + 0x20) + 0x1C) = (MEM32(MEM64(t19 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(t19 + 0x20) + 0x10) == 0) {
                x0 = MEM64(t19 + 0x20);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t19 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(t19 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(t19 + 0x20);
                x22 = t19;
                x23 = &slot(methodof(System.Collections.Generic.List<FactionType>.Add()));
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateShipsSeeder>()));
                x27 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateStationsSeeder>()));
                x9 = methodof(System.Collections.Generic.List<FactionType>.Add());
                goto L_1FF62F0;
            }
            MEM32(MEM64(t19 + 0x20) + 0x18) = (MEM64(MEM64(t19 + 0x20) + 0x18) + 1);
            MEM32((MEM64(MEM64(t19 + 0x20) + 0x10) + MEM64(MEM64(t19 + 0x20) + 0x18)) + 0x20) = 0x20;
            x22 = t19;
            x23 = &slot(methodof(System.Collections.Generic.List<FactionType>.Add()));
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateShipsSeeder>()));
            x27 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CreateStationsSeeder>()));
            goto L_1FF6304;
            L_1FF62F0:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x20);
            L_1FF6304:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateStationsSeeder.SeedLayer(x22, world);
            t20 = UnityEngine.Component.get_transform(this);
            if (t20 == 0) {
                x0 = t20;
                goto L_1FF7350;
            }
            t21 = UnityEngine.Transform.get_parent(t20);
            t22 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t21);
            if (t22 == 0) {
                x0 = t22;
                goto L_1FF7350;
            }
            if (MEM64(t22 + 0x28) == 0) {
                x0 = MEM64(t22 + 0x28);
                goto L_1FF7350;
            }
            MEM32(MEM64(t22 + 0x28) + 0x1C) = (MEM32(MEM64(t22 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(t22 + 0x28) + 0x10) == 0) {
                x0 = MEM64(t22 + 0x28);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t22 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(t22 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(t22 + 0x28);
                x22 = t22;
                x9 = MEM64(x23);
                goto L_1FF6380;
            }
            MEM32(MEM64(t22 + 0x28) + 0x18) = (MEM64(MEM64(t22 + 0x28) + 0x18) + 1);
            MEM32((MEM64(MEM64(t22 + 0x28) + 0x10) + MEM64(MEM64(t22 + 0x28) + 0x18)) + 0x20) = 0x20;
            x22 = t22;
            goto L_1FF6394;
            L_1FF6380:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x20);
            L_1FF6394:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.SeedLayer(x22, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x1E) = 0;
            L_1FF63AC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF63C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF63C4:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1FF63E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1FF63E4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FF63F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FF63F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF7350;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (MEM64(x21) == 0) goto L_1FF7350;
            if (MEM8(MEM64(x21) + 0x1F) == 0) {
                x28 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStaticIntelSeeder>()));
                goto L_1FF6680;
            }
            t23 = UnityEngine.Component.get_transform(this);
            if (t23 == 0) {
                x0 = t23;
                goto L_1FF7350;
            }
            t24 = UnityEngine.Transform.get_parent(t23);
            t25 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t24);
            if (t25 == 0) {
                x0 = t25;
                goto L_1FF7350;
            }
            if (MEM64(t25 + 0x20) == 0) {
                x0 = MEM64(t25 + 0x20);
                goto L_1FF7350;
            }
            MEM32(MEM64(t25 + 0x20) + 0x1C) = (MEM32(MEM64(t25 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(t25 + 0x20) + 0x10) == 0) {
                x0 = MEM64(t25 + 0x20);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t25 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(t25 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(t25 + 0x20);
                x22 = t25;
                x28 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStaticIntelSeeder>()));
                x9 = MEM64(x23);
                goto L_1FF64A4;
            }
            MEM32(MEM64(t25 + 0x20) + 0x18) = (MEM64(MEM64(t25 + 0x20) + 0x18) + 1);
            MEM32((MEM64(MEM64(t25 + 0x20) + 0x10) + MEM64(MEM64(t25 + 0x20) + 0x18)) + 0x20) = 0x40;
            x22 = t25;
            x28 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionStaticIntelSeeder>()));
            goto L_1FF64B8;
            L_1FF64A4:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            L_1FF64B8:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SeedLayer(x22, world);
            t26 = UnityEngine.Component.get_transform(this);
            if (t26 == 0) {
                x0 = t26;
                goto L_1FF7350;
            }
            t27 = UnityEngine.Transform.get_parent(t26);
            t28 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t27);
            if (t28 == 0) {
                x0 = t28;
                goto L_1FF7350;
            }
            if (MEM64(t28 + 0x28) == 0) {
                x0 = MEM64(t28 + 0x28);
                goto L_1FF7350;
            }
            MEM32(MEM64(t28 + 0x28) + 0x1C) = (MEM32(MEM64(t28 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(t28 + 0x28) + 0x10) == 0) {
                x0 = MEM64(t28 + 0x28);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t28 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(t28 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(t28 + 0x28);
                x22 = t28;
                x9 = MEM64(x23);
                goto L_1FF6534;
            }
            MEM32(MEM64(t28 + 0x28) + 0x18) = (MEM64(MEM64(t28 + 0x28) + 0x18) + 1);
            MEM32((MEM64(MEM64(t28 + 0x28) + 0x10) + MEM64(MEM64(t28 + 0x28) + 0x18)) + 0x20) = 0x40;
            x22 = t28;
            goto L_1FF6548;
            L_1FF6534:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            L_1FF6548:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionStaticIntelSeeder.SeedLayer(x22, world);
            t29 = UnityEngine.Component.get_transform(this);
            if (t29 == 0) {
                x0 = t29;
                goto L_1FF7350;
            }
            t30 = UnityEngine.Transform.get_parent(t29);
            t31 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t30);
            if (t31 == 0) {
                x0 = t31;
                goto L_1FF7350;
            }
            if (MEM64(t31 + 0x20) == 0) {
                x0 = MEM64(t31 + 0x20);
                goto L_1FF7350;
            }
            MEM32(MEM64(t31 + 0x20) + 0x1C) = (MEM32(MEM64(t31 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(t31 + 0x20) + 0x10) == 0) {
                x0 = MEM64(t31 + 0x20);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t31 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(t31 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(t31 + 0x20);
                x22 = t31;
                x9 = MEM64(x23);
                goto L_1FF65C4;
            }
            MEM32(MEM64(t31 + 0x20) + 0x18) = (MEM64(MEM64(t31 + 0x20) + 0x18) + 1);
            MEM32((MEM64(MEM64(t31 + 0x20) + 0x10) + MEM64(MEM64(t31 + 0x20) + 0x18)) + 0x20) = 0x40;
            x22 = t31;
            goto L_1FF65D8;
            L_1FF65C4:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            L_1FF65D8:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateStationsSeeder.SeedLayer(x22, world);
            t32 = UnityEngine.Component.get_transform(this);
            if (t32 == 0) {
                x0 = t32;
                goto L_1FF7350;
            }
            t33 = UnityEngine.Transform.get_parent(t32);
            t34 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t33);
            if (t34 == 0) {
                x0 = t34;
                goto L_1FF7350;
            }
            if (MEM64(t34 + 0x28) == 0) {
                x0 = MEM64(t34 + 0x28);
                goto L_1FF7350;
            }
            MEM32(MEM64(t34 + 0x28) + 0x1C) = (MEM32(MEM64(t34 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(t34 + 0x28) + 0x10) == 0) {
                x0 = MEM64(t34 + 0x28);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t34 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(t34 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(t34 + 0x28);
                x22 = t34;
                x9 = MEM64(x23);
                goto L_1FF6654;
            }
            MEM32(MEM64(t34 + 0x28) + 0x18) = (MEM64(MEM64(t34 + 0x28) + 0x18) + 1);
            MEM32((MEM64(MEM64(t34 + 0x28) + 0x10) + MEM64(MEM64(t34 + 0x28) + 0x18)) + 0x20) = 0x40;
            x22 = t34;
            goto L_1FF6668;
            L_1FF6654:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            L_1FF6668:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.SeedLayer(x22, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x1F) = 0;
            L_1FF6680:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FF6690;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FF6690:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FF66AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1FF66AC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FF66C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FF66C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF7350;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (MEM64(x21) == 0) goto L_1FF7350;
            if (MEM8(MEM64(x21) + 0x20) == 0) {
                x8 = MEM64(x21);
                goto L_1FF6730;
            }
            t35 = UnityEngine.Component.get_transform(this);
            if (t35 == 0) {
                x0 = t35;
                goto L_1FF7350;
            }
            t36 = UnityEngine.Transform.get_parent(t35);
            t37 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t36);
            if (t37 == 0) {
                x0 = t37;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateBars.CreateBarsSeeder.SeedLayer(t37, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x20) = 0;
            x8 = MEM64(x21);
            L_1FF6730:
            if (MEM8(x8 + 0x21) == 0) goto L_1FF67A8;
            t38 = UnityEngine.Component.get_transform(this);
            if (t38 == 0) {
                x0 = t38;
                goto L_1FF7350;
            }
            t39 = UnityEngine.Transform.get_parent(t38);
            t40 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t39);
            if (t40 == 0) {
                x0 = t40;
                goto L_1FF7350;
            }
            if (MEM64(t40 + 0x28) == 0) {
                x0 = MEM64(t40 + 0x28);
                goto L_1FF7350;
            }
            MEM32(MEM64(t40 + 0x28) + 0x1C) = (MEM32(MEM64(t40 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(t40 + 0x28) + 0x10) == 0) {
                x0 = MEM64(t40 + 0x28);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t40 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(t40 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(t40 + 0x28);
                x22 = t40;
                x9 = MEM64(x23);
                goto L_1FF67B0;
            }
            MEM32(MEM64(t40 + 0x28) + 0x18) = (MEM64(MEM64(t40 + 0x28) + 0x18) + 1);
            MEM32((MEM64(MEM64(t40 + 0x28) + 0x10) + MEM64(MEM64(t40 + 0x28) + 0x18)) + 0x20) = 0x40;
            x0 = MEM64(t40 + 0x28);
            x22 = t40;
            goto L_1FF67CC;
            L_1FF67A8:
            x22 = 0;
            goto L_1FF6A14;
            L_1FF67B0:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            if (MEM64(x22 + 0x28) == 0) {
                x0 = MEM64(x22 + 0x28);
                goto L_1FF7350;
            }
            x0 = MEM64(x22 + 0x28);
            L_1FF67CC:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1FF7350;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF680C;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM32((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = 0x20;
            goto L_1FF6820;
            L_1FF680C:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x20);
            L_1FF6820:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SeedLayer(x22, world);
            t41 = UnityEngine.Component.get_transform(this);
            if (t41 == 0) {
                x0 = t41;
                goto L_1FF7350;
            }
            t42 = UnityEngine.Transform.get_parent(t41);
            t43 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t42);
            if (t43 == 0) {
                x0 = t43;
                goto L_1FF7350;
            }
            if (MEM64(t43 + 0x30) == 0) {
                x0 = MEM64(t43 + 0x30);
                goto L_1FF7350;
            }
            MEM32(MEM64(t43 + 0x30) + 0x1C) = (MEM32(MEM64(t43 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(t43 + 0x30) + 0x10) == 0) {
                x0 = MEM64(t43 + 0x30);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t43 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(t43 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(t43 + 0x30);
                x22 = t43;
                x9 = MEM64(x23);
                goto L_1FF689C;
            }
            MEM32(MEM64(t43 + 0x30) + 0x18) = (MEM64(MEM64(t43 + 0x30) + 0x18) + 1);
            MEM32((MEM64(MEM64(t43 + 0x30) + 0x10) + MEM64(MEM64(t43 + 0x30) + 0x18)) + 0x20) = 0x40;
            x0 = MEM64(t43 + 0x30);
            x22 = t43;
            goto L_1FF68B8;
            L_1FF689C:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            if (MEM64(x22 + 0x30) == 0) {
                x0 = MEM64(x22 + 0x30);
                goto L_1FF7350;
            }
            x0 = MEM64(x22 + 0x30);
            L_1FF68B8:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1FF7350;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF68F8;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM32((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = 0x20;
            goto L_1FF690C;
            L_1FF68F8:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x20);
            L_1FF690C:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionStaticIntelSeeder.SeedLayer(x22, world);
            t44 = UnityEngine.Component.get_transform(this);
            if (t44 == 0) {
                x0 = t44;
                goto L_1FF7350;
            }
            t45 = UnityEngine.Transform.get_parent(t44);
            t46 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t45);
            if (t46 == 0) {
                x0 = t46;
                goto L_1FF7350;
            }
            if (MEM64(t46 + 0x28) == 0) {
                x0 = MEM64(t46 + 0x28);
                goto L_1FF7350;
            }
            MEM32(MEM64(t46 + 0x28) + 0x1C) = (MEM32(MEM64(t46 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(t46 + 0x28) + 0x10) == 0) {
                x0 = MEM64(t46 + 0x28);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t46 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(t46 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(t46 + 0x28);
                x22 = t46;
                x9 = MEM64(x23);
                goto L_1FF6988;
            }
            MEM32(MEM64(t46 + 0x28) + 0x18) = (MEM64(MEM64(t46 + 0x28) + 0x18) + 1);
            MEM32((MEM64(MEM64(t46 + 0x28) + 0x10) + MEM64(MEM64(t46 + 0x28) + 0x18)) + 0x20) = 0x40;
            x0 = MEM64(t46 + 0x28);
            x22 = t46;
            goto L_1FF69A4;
            L_1FF6988:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            if (MEM64(x22 + 0x28) == 0) {
                x0 = MEM64(x22 + 0x28);
                goto L_1FF7350;
            }
            x0 = MEM64(x22 + 0x28);
            L_1FF69A4:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1FF7350;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF69E4;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM32((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = 0x20;
            goto L_1FF69F8;
            L_1FF69E4:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x20);
            L_1FF69F8:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateStationsSeeder.SeedLayer(x22, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x21) = 0;
            x22 = 1;
            x8 = MEM64(x21);
            L_1FF6A14:
            if (MEM8(x8 + 0x22) == 0) goto L_1FF6A54;
            t47 = UnityEngine.Component.get_transform(this);
            if (t47 == 0) {
                x0 = t47;
                goto L_1FF7350;
            }
            t48 = UnityEngine.Transform.get_parent(t47);
            t49 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t48);
            if (t49 == 0) {
                x0 = t49;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionStaticIntelSeeder.SeedLayer(t49, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x22) = 0;
            x8 = MEM64(x21);
            L_1FF6A54:
            if (MEM8(x8 + 0x24) == 0) goto L_1FF6A9C;
            t50 = UnityEngine.Component.get_transform(this);
            if (t50 == 0) {
                x0 = t50;
                goto L_1FF7350;
            }
            t51 = UnityEngine.Transform.get_parent(t50);
            t52 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t51);
            if (t52 == 0) {
                x0 = t52;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionOnFactionIntelSeeder.SeedLayer(t52, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x24) = 0;
            x8 = MEM64(x21);
            L_1FF6A9C:
            if (MEM8(x8 + 0x23) == 0) {
                x27 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionIntelSeeder>()));
                goto L_1FF6AE4;
            }
            t53 = UnityEngine.Component.get_transform(this);
            if (t53 == 0) {
                x0 = t53;
                goto L_1FF7350;
            }
            t54 = UnityEngine.Transform.get_parent(t53);
            t55 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t54);
            if (t55 == 0) {
                x0 = t55;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntelSeeder.SeedLayer(t55, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x23) = 0;
            x27 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionIntelSeeder>()));
            x8 = MEM64(x21);
            L_1FF6AE4:
            if (MEM8(x8 + 0x25) == 0) goto L_1FF6B28;
            t56 = UnityEngine.Component.get_transform(this);
            if (t56 == 0) {
                x0 = t56;
                goto L_1FF7350;
            }
            t57 = UnityEngine.Transform.get_parent(t56);
            t58 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t57);
            if (t58 == 0) {
                x0 = t58;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionRelationSeeder.SeedLayer(t58, x1);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x25) = 0;
            x8 = MEM64(x21);
            L_1FF6B28:
            if (MEM8(x8 + 0x2B) == 0) goto L_1FF6B74;
            t59 = UnityEngine.Component.get_transform(this);
            if (t59 == 0) {
                x0 = t59;
                goto L_1FF7350;
            }
            t60 = UnityEngine.Transform.get_parent(t59);
            t61 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t60);
            if (t61 == 0) {
                x0 = t61;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.SeedLayer(t61, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x2B) = 0;
            L_1FF6B74:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FF6B84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FF6B84:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FF6BA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1FF6BA0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FF6BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FF6BB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF7350;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (x22 == 0) goto L_1FF6D1C;
            t62 = UnityEngine.Component.get_transform(this);
            if (t62 == 0) {
                x0 = t62;
                goto L_1FF7350;
            }
            t63 = UnityEngine.Transform.get_parent(t62);
            t64 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t63);
            if (t64 == 0) {
                x0 = t64;
                goto L_1FF7350;
            }
            if (MEM64(t64 + 0x30) == 0) {
                x0 = MEM64(t64 + 0x30);
                goto L_1FF7350;
            }
            MEM32(MEM64(t64 + 0x30) + 0x1C) = (MEM32(MEM64(t64 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(t64 + 0x30) + 0x10) == 0) {
                x0 = MEM64(t64 + 0x30);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t64 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(t64 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(t64 + 0x30);
                x22 = t64;
                x9 = MEM64(x23);
                goto L_1FF6C44;
            }
            MEM32(MEM64(t64 + 0x30) + 0x18) = (MEM64(MEM64(t64 + 0x30) + 0x18) + 1);
            MEM32((MEM64(MEM64(t64 + 0x30) + 0x10) + MEM64(MEM64(t64 + 0x30) + 0x18)) + 0x20) = 0x40;
            x0 = MEM64(t64 + 0x30);
            x22 = t64;
            goto L_1FF6C60;
            L_1FF6C44:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x40);
            if (MEM64(x22 + 0x30) == 0) {
                x0 = MEM64(x22 + 0x30);
                goto L_1FF7350;
            }
            x0 = MEM64(x22 + 0x30);
            L_1FF6C60:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1FF7350;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF6CA0;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM32((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = 0x20;
            goto L_1FF6CB4;
            L_1FF6CA0:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x20);
            L_1FF6CB4:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.SeedLayer(x22, world);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FF6CD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FF6CD0:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FF6CEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1FF6CEC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FF6D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FF6D00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF7350;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            L_1FF6D1C:
            if (MEM64(x21) == 0) goto L_1FF7350;
            if (MEM8(MEM64(x21) + 0x22) == 0) {
                x8 = MEM64(x21);
                goto L_1FF6D64;
            }
            t65 = UnityEngine.Component.get_transform(this);
            if (t65 == 0) {
                x0 = t65;
                goto L_1FF7350;
            }
            t66 = UnityEngine.Transform.get_parent(t65);
            t67 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t66);
            if (t67 == 0) {
                x0 = t67;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntelSeeder.SeedLayer(t67, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x22) = 0;
            x8 = MEM64(x21);
            L_1FF6D64:
            if (MEM8(x8 + 0x26) == 0) goto L_1FF6DB0;
            t68 = UnityEngine.Component.get_transform(this);
            if (t68 == 0) {
                x0 = t68;
                goto L_1FF7350;
            }
            t69 = UnityEngine.Transform.get_parent(t68);
            t70 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t69);
            if (t70 == 0) {
                x0 = t70;
                goto L_1FF7350;
            }
            MEM8(t70 + 0x20) = 0;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.SeedLayer(t70, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x26) = 0;
            x8 = MEM64(x21);
            L_1FF6DB0:
            if (MEM8(x8 + 0x27) == 0) goto L_1FF6DF8;
            t71 = UnityEngine.Component.get_transform(this);
            if (t71 == 0) {
                x0 = t71;
                goto L_1FF7350;
            }
            t72 = UnityEngine.Transform.get_parent(t71);
            t73 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t72);
            if (t73 == 0) {
                x0 = t73;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.SeedLayer(t73, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x27) = 0;
            L_1FF6DF8:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeeder.PopulateFactionValidTraderTargets();
            if (MEM64(x21) == 0) goto L_1FF7350;
            if (MEM8(MEM64(x21) + 0x28) == 0) {
                x8 = MEM64(x21);
                goto L_1FF6E54;
            }
            t74 = UnityEngine.Component.get_transform(this);
            if (t74 == 0) {
                x0 = t74;
                goto L_1FF7350;
            }
            t75 = UnityEngine.Transform.get_parent(t74);
            t76 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t75);
            if (t76 == 0) {
                x0 = t76;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter.AsteroidDepleterSeeder.SeedLayer(t76, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x28) = 0;
            x8 = MEM64(x21);
            L_1FF6E54:
            if (MEM8(x8 + 0x29) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RandomizedFleetSeeder>()));
                goto L_1FF6FA8;
            }
            t77 = UnityEngine.Component.get_transform(this);
            if (t77 == 0) {
                x0 = t77;
                goto L_1FF7350;
            }
            t78 = UnityEngine.Transform.get_parent(t77);
            t79 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t78);
            if (t79 == 0) {
                x0 = t79;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateFleetsSeeder.SeedLayer(t79, x1);
            t80 = UnityEngine.Component.get_transform(this);
            if (t80 == 0) {
                x0 = t80;
                goto L_1FF7350;
            }
            t81 = UnityEngine.Transform.get_parent(t80);
            t82 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t81);
            if (t82 == 0) {
                x0 = t82;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.SeedLayer(t82, world);
            t83 = UnityEngine.Component.get_transform(this);
            if (t83 == 0) {
                x0 = t83;
                goto L_1FF7350;
            }
            t84 = UnityEngine.Transform.get_parent(t83);
            t85 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t84);
            if (t85 == 0) {
                x0 = t85;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.SeedLayer(t85, world);
            t86 = UnityEngine.Component.get_transform(this);
            if (t86 == 0) {
                x0 = t86;
                goto L_1FF7350;
            }
            t87 = UnityEngine.Transform.get_parent(t86);
            t88 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t87);
            if (t88 == 0) {
                x0 = t88;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ShipCargo.TraderCargoSeeder.SeedLayer(t88, world);
            t89 = UnityEngine.Component.get_transform(this);
            if (t89 == 0) {
                x0 = t89;
                goto L_1FF7350;
            }
            t90 = UnityEngine.Transform.get_parent(t89);
            t91 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t90);
            if (t91 == 0) {
                x0 = t91;
                goto L_1FF7350;
            }
            if (MEM64(t91 + 0x28) == 0) {
                x0 = MEM64(t91 + 0x28);
                goto L_1FF7350;
            }
            MEM32(MEM64(t91 + 0x28) + 0x1C) = (MEM32(MEM64(t91 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(t91 + 0x28) + 0x10) == 0) {
                x0 = MEM64(t91 + 0x28);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t91 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(t91 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(t91 + 0x28);
                x22 = t91;
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RandomizedFleetSeeder>()));
                x9 = MEM64(x23);
                goto L_1FF6FB0;
            }
            MEM32(MEM64(t91 + 0x28) + 0x18) = (MEM64(MEM64(t91 + 0x28) + 0x18) + 1);
            MEM32((MEM64(MEM64(t91 + 0x28) + 0x10) + MEM64(MEM64(t91 + 0x28) + 0x18)) + 0x20) = 8;
            x0 = MEM64(t91 + 0x28);
            x22 = t91;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RandomizedFleetSeeder>()));
            goto L_1FF6FCC;
            L_1FF6FA8:
            x22 = 0;
            goto L_1FF703C;
            L_1FF6FB0:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 8);
            if (MEM64(x22 + 0x28) == 0) {
                x0 = MEM64(x22 + 0x28);
                goto L_1FF7350;
            }
            x0 = MEM64(x22 + 0x28);
            L_1FF6FCC:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1FF7350;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_1FF700C;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM32((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = 0x800;
            goto L_1FF7020;
            L_1FF700C:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x800);
            L_1FF7020:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.SeedLayer(x22, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x29) = 0;
            x22 = 1;
            x8 = MEM64(x21);
            L_1FF703C:
            if (MEM8(x8 + 0x2A) == 0) goto L_1FF7088;
            t92 = UnityEngine.Component.get_transform(this);
            if (t92 == 0) {
                x0 = t92;
                goto L_1FF7350;
            }
            t93 = UnityEngine.Transform.get_parent(t92);
            t94 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t93);
            if (t94 == 0) {
                x0 = t94;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.BountySeeder.SeedLayer(t94, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x2A) = 0;
            x8 = MEM64(x21);
            L_1FF7088:
            if (x22 == 0) goto L_1FF71B4;
            t95 = UnityEngine.Component.get_transform(this);
            if (t95 == 0) {
                x0 = t95;
                goto L_1FF7350;
            }
            t96 = UnityEngine.Transform.get_parent(t95);
            t97 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t96);
            if (t97 == 0) {
                x0 = t97;
                goto L_1FF7350;
            }
            if (MEM64(t97 + 0x20) == 0) {
                x0 = MEM64(t97 + 0x20);
                goto L_1FF7350;
            }
            MEM32(MEM64(t97 + 0x20) + 0x1C) = (MEM32(MEM64(t97 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(t97 + 0x20) + 0x10) == 0) {
                x0 = MEM64(t97 + 0x20);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t97 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(t97 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(t97 + 0x20);
                x22 = t97;
                x9 = MEM64(x23);
                goto L_1FF70FC;
            }
            MEM32(MEM64(t97 + 0x20) + 0x18) = (MEM64(MEM64(t97 + 0x20) + 0x18) + 1);
            MEM32((MEM64(MEM64(t97 + 0x20) + 0x10) + MEM64(MEM64(t97 + 0x20) + 0x18)) + 0x20) = 0x800;
            x22 = t97;
            goto L_1FF7110;
            L_1FF70FC:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 0x800);
            L_1FF7110:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.SeedLayer(x22, world);
            t98 = UnityEngine.Component.get_transform(this);
            if (t98 == 0) {
                x0 = t98;
                goto L_1FF7350;
            }
            t99 = UnityEngine.Transform.get_parent(t98);
            t100 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t99);
            if (t100 == 0) {
                x0 = t100;
                goto L_1FF7350;
            }
            if (MEM64(t100 + 0x20) == 0) {
                x0 = MEM64(t100 + 0x20);
                goto L_1FF7350;
            }
            MEM32(MEM64(t100 + 0x20) + 0x1C) = (MEM32(MEM64(t100 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(t100 + 0x20) + 0x10) == 0) {
                x0 = MEM64(t100 + 0x20);
                goto L_1FF7350;
            }
            if (MEM64(MEM64(t100 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(t100 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(t100 + 0x20);
                x22 = t100;
                x9 = MEM64(x23);
                goto L_1FF718C;
            }
            MEM32(MEM64(t100 + 0x20) + 0x18) = (MEM64(MEM64(t100 + 0x20) + 0x18) + 1);
            MEM32((MEM64(MEM64(t100 + 0x20) + 0x10) + MEM64(MEM64(t100 + 0x20) + 0x18)) + 0x20) = 8;
            x22 = t100;
            goto L_1FF71A0;
            L_1FF718C:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 8);
            L_1FF71A0:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.SeedLayer(x22, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            x8 = MEM64(x21);
            L_1FF71B4:
            if (MEM8(x8 + 0x2C) == 0) goto L_1FF71FC;
            t101 = UnityEngine.Component.get_transform(this);
            if (t101 == 0) {
                x0 = t101;
                goto L_1FF7350;
            }
            t102 = UnityEngine.Transform.get_parent(t101);
            t103 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t102);
            if (t103 == 0) {
                x0 = t103;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomShipDamageSeeder.SeedLayer(t103, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x2C) = 0;
            x8 = MEM64(x21);
            L_1FF71FC:
            if (MEM8(x8 + 0x2D) == 0) goto L_1FF7248;
            t104 = UnityEngine.Component.get_transform(this);
            if (t104 == 0) {
                x0 = t104;
                goto L_1FF7350;
            }
            t105 = UnityEngine.Transform.get_parent(t104);
            t106 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t105);
            if (t106 == 0) {
                x0 = t106;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidYieldSeeder.SeedLayer(t106, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x2D) = 0;
            x8 = MEM64(x21);
            L_1FF7248:
            if (MEM8(x8 + 0x2E) == 0) goto L_1FF7294;
            t107 = UnityEngine.Component.get_transform(this);
            if (t107 == 0) {
                x0 = t107;
                goto L_1FF7350;
            }
            t108 = UnityEngine.Transform.get_parent(t107);
            t109 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t108);
            if (t109 == 0) {
                x0 = t109;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.SeedLayer(t109, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x2E) = 0;
            x8 = MEM64(x21);
            L_1FF7294:
            if (MEM8(x8 + 0x2F) == 0) goto L_1FF72E0;
            t110 = UnityEngine.Component.get_transform(this);
            if (t110 == 0) {
                x0 = t110;
                goto L_1FF7350;
            }
            t111 = UnityEngine.Transform.get_parent(t110);
            t112 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t111);
            if (t112 == 0) {
                x0 = t112;
                goto L_1FF7350;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SeedLayer(t112, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x2F) = 0;
            x8 = MEM64(x21);
            L_1FF72E0:
            if (MEM8(x8 + 0x30) == 0) goto L_1FF7334;
            t113 = UnityEngine.Component.get_transform(this);
            if (t113 == 0) {
                x0 = t113;
                goto L_1FF7350;
            }
            t114 = UnityEngine.Transform.get_parent(t113);
            t115 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t114);
            if (t115 == 0) {
                x0 = t115;
                goto L_1FF7350;
            }
            MEM16(t115 + 0x18) = 0x100;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.SeedLayer(t115, world);
            if (MEM64(x21) == 0) goto L_1FF7350;
            MEM8(MEM64(x21) + 0x30) = 0;
            L_1FF7334:
            return;
            L_1FF7350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF9808 Offset: 0x1FF9808
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
