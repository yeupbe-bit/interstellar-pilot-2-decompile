// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1011
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class NewDerilectShip : RandomUniverseEvent
    {
        // ---- Fields ----
        public float MinRandomCargoPercentage; // 0x28
        public float MaxRandomCargoPercentage; // 0x2C
        public float NewShipSizePower; // 0x30
        public bool SpawnInActiveScene; // 0x34
        public float MinShieldHealth; // 0x38
        public float MaxShieldHealth; // 0x3C
        public float MaxShipHealth; // 0x40
        public float MinShipHealth; // 0x44
        public float MinComponentHealth; // 0x48
        public float MaxComponentHealth; // 0x4C
        public List<UnitClass> PossibleUnitClasses; // 0x50
        public string MessageText; // 0x58
        public string SubjectText; // 0x60
        private List<NewDerilectShip.NewDerilectShipItem> weightedClasses; // 0x68
        private float maxShipMoneyValue; // 0x70

        // ---- Methods ----

        // RVA: 0x1EE1F60 Offset: 0x1EE1F60
        private List<NewDerilectShip.NewDerilectShipItem> GetWeightedClasses()
        {
            if ((*(0x3B0A920) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>));
                x20 = this;
                goto L_1EE202C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Max<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.NewDerilectShipItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c.<GetWeightedClasses>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
            *(0x3B0A920) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>));
            L_1EE202C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1EE2268;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c);
                x19 = x0;
                x21 = this.PossibleUnitClasses;
                x24 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
                goto L_1EE2074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c);
            x19 = x0;
            x21 = this.PossibleUnitClasses;
            x24 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c));
            L_1EE2074:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EE20DC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<UnitClass, int>));
                goto L_1EE2098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<UnitClass, int>));
            L_1EE2098:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) {
                x23 = MEM64(MEM64(x0 + 0xB8));
                goto L_1EE2268;
            }
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<>c.<GetWeightedClasses>b__16_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            x23 = MEM64(MEM64(x0 + 0xB8));
            L_1EE20DC:
            t1 = System.Linq.Enumerable.Max<object>(x21, x22);
            this.maxShipMoneyValue = (float)(t1);
            if (this.PossibleUnitClasses == 0) {
                x0 = t1;
                goto L_1EE2268;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.PossibleUnitClasses);
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            f9 = ?;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.NewDerilectShipItem));
            x26 = &slot(methodof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>.Add()));
            x27 = 0x447a0000;
            L_1EE2158:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EE222C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1EE2260;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x22;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x22);
            if (x22 == 0) goto L_1EE2264;
            t4 = powf(((((float)(MEM32(x22 + 0xC0)) / x27) / ((this.maxShipMoneyValue * f8) / x27)) + f9), this.NewShipSizePower);
            MEM32(x0 + 0x18) = t4;
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_1EE225C;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x21 = x0;
                x9 = MEM64(x26);
                goto L_1EE2210;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_1EE2158;
            L_1EE2210:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_1EE2158;
            L_1EE222C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EE2238:
            return x19;
            L_1EE225C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE2260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE2264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE2268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EE2284;
            L_1EE2284:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EE22B8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1EE2238;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1EE22B8:
            x21 = 0;
            goto L_1EE22C4;
            L_1EE22C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1EE22DC;
            _Unwind_Resume(x20);
            L_1EE22DC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EE22F0 Offset: 0x1EE22F0
        private float GetUnitClassWeight(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_1EE2334;
            }
            return powf(((((float)(MEM32(unitClass + 0xC0)) / 0x447a0000) / ((this.maxShipMoneyValue * ?) / 0x447a0000)) + ?), this.NewShipSizePower); // tail call
            L_1EE2334:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1EE2338 Offset: 0x1EE2338
        public override void Generate(bool silent = False)
        {
            if ((*(0x3B0A921) & 1) != 0) {
                x19 = this;
                x20 = silent;
                goto L_1EE23E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<NewDerilectShip.NewDerilectShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<Generate>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A921) = 1;
            L_1EE23E0:
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEvent.Generate(this, 0);
            if (this.weightedClasses == 0) {
                x0 = this.weightedClasses;
                goto L_1EE26CC;
            }
            if (MEM32(this.weightedClasses + 0x18) != 0) {
                x0 = this.weightedClasses;
                goto L_1EE2434;
            }
            if (this.PossibleUnitClasses == 0) {
                x0 = this.weightedClasses;
                goto L_1EE26CC;
            }
            if (MEM32(this.PossibleUnitClasses + 0x18) < 1) {
                x0 = this.weightedClasses;
                goto L_1EE2434;
            }
            t1 = Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.GetWeightedClasses(this);
            this.weightedClasses = t1;
            IL2CPP_WRITE_BARRIER((this + 0x68), t1);
            x0 = this.weightedClasses;
            L_1EE2434:
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(x0, -1);
            if (t2 == 0) goto L_1EE26B4;
            if (MEM64(this + 0x20) == 0) {
                x0 = t2;
                goto L_1EE26CC;
            }
            if (MEM64(MEM64(this + 0x20) + 0xE0) == 0) {
                x0 = t2;
                goto L_1EE26CC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_1EE26CC;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.<Generate>b__18_0()));
            t3 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(this + 0x20) + 0xE0) + 0x5A8), x0);
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t4;
                x22 = MEM64(t2 + 0x10);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1EE24DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t4;
            x22 = MEM64(t2 + 0x10);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1EE24DC:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1EE26B4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EE2508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EE2508:
            if (*(0x3B07B16) != 0) goto L_1EE2528;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EE2528:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EE253C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EE253C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EE26CC;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x21, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4), 0, x3, x4);
            t6 = Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.CreateAndSetupUnit(this, x22, x21, x3);
            Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.RandomizeComponentHealth(this, t6);
            Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.RandomizeShieldHealth(this, t6);
            if ((silent & 1) != 0) goto L_1EE26B4;
            Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShip.GenerateMessage(this, MEM64(this + 0x20), t6);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EE25C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EE25C0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EE25E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EE25E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EE25F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EE25F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EE26CC;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t7;
                goto L_1EE2620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t7;
            L_1EE2620:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_1EE26B4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EE2644;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EE2644:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EE2660;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EE2660:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EE2674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EE2674:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EE26CC;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_1EE26CC;
            }
            if (MEM64(t9 + 0xA0) == 0) {
                x0 = MEM64(t9 + 0xA0);
                goto L_1EE26CC;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(MEM64(t9 + 0xA0), x21); // tail call
            L_1EE26B4:
            return;
            L_1EE26CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE2B04 Offset: 0x1EE2B04
        private void RandomizeShieldHealth(Unit unit)
        {
            if ((*(0x3B0A922) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1EE2B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A922) = 1;
            L_1EE2B34:
            if (unit == 0) goto L_1EE2BAC;
            if (MEM64(unit + 0x88) == 0) goto L_1EE2BAC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1EE2B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1EE2B5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EE2BA0;
            x21 = 0;
            L_1EE2B74:
            UnityEngine.Random.Range(0, x1);
            if (x20 == 0) goto L_1EE2BAC;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(x20, x21, 0);
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_1EE2B74;
            }
            L_1EE2BA0:
            return;
            L_1EE2BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE26D0 Offset: 0x1EE26D0
        private Unit CreateAndSetupUnit(UnitClass unitClass, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0A923) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = unitClass;
                x19 = this;
                x2 = sector;
                x21 = sector;
                x22 = unitClass;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = sectorPosition;
                goto L_1EE2744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A923) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EE2744:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1EE2754;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1EE2754:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_1EE2774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_1EE2774:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EE2788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EE2788:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EE295C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EE295C;
            if (unitClass == 0) goto L_1EE295C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                x22 = MEM64(unitClass + 0xC8);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1EE27C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            x22 = MEM64(unitClass + 0xC8);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1EE27C8:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x22, sector, 0, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t1;
                goto L_1EE27F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t1;
            L_1EE27F8:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x21, x20);
            if (x21 == 0) {
                x0 = t2;
                goto L_1EE295C;
            }
            t3 = UnityEngine.Component.get_transform(x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EE295C;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            t4 = UnityEngine.Random.get_value();
            if (MEM64(x21 + 0x90) == 0) goto L_1EE295C;
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(x21 + 0x90), 0);
            t5 = UnityEngine.Component.get_transform(x21);
            Pixelfactor.IP.TransformExtensions.SetRandomLocalYRotation(t5);
            if ((t2 & 1) == 0) goto L_1EE2904;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1EE289C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1EE289C:
            if (MEM8(x26 + 0xB16) != 0) goto L_1EE28B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1EE28B8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EE28CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EE28CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EE295C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EE295C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                goto L_1EE28F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            L_1EE28F4:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(x21, x22);
            L_1EE2904:
            t6 = UnityEngine.Random.Range(0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t6;
                goto L_1EE2924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t6;
            L_1EE2924:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.AddUnitEquipment(x21, x20, 0);
            return x21;
            L_1EE295C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE2BB0 Offset: 0x1EE2BB0
        private void GenerateMessage(WorldBase world, Unit unit)
        {
            if ((*(0x3B0A924) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = unit;
                x2 = unit;
                x20 = world;
                x21 = this;
                goto L_1EE2C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("{0} in the {1} sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("# Unknown #" /* string literal */);
            *(0x3B0A924) = 1;
            L_1EE2C0C:
            if (world == 0) goto L_1EE2D10;
            if (MEM64(world + 0xE0) == 0) goto L_1EE2D10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(world + 0xE0) + 0x4B0);
                goto L_1EE2C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(world + 0xE0) + 0x4B0);
            L_1EE2C34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EE2D00;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EE2D10;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x30) = this.MessageText;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this.MessageText);
            if (unit == 0) goto L_1EE2D10;
            if (MEM64(unit + 0x20) == 0) goto L_1EE2D10;
            t2 = System.String.Format("{0} in the {1} sector" /* string literal */, this.SubjectText, MEM64(MEM64(unit + 0x20) + 0xB0));
            MEM64(x0 + 0x60) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t2);
            MEM64(x0 + 0x20) = "# Unknown #" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "# Unknown #" /* string literal */);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x0, unit);
            if (x20 == 0) goto L_1EE2D10;
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(x20, x0, 1, 0); // tail call
            return;
            L_1EE2D00:
            return;
            L_1EE2D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE2960 Offset: 0x1EE2960
        private void RandomizeComponentHealth(Unit unit)
        {
            if ((*(0x3B0A925) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = 0x3b0a000;
                goto L_1EE29C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A925) = 1;
            x21 = 0x3b0a000;
            L_1EE29C8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1EE2A90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                goto L_1EE29F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            L_1EE29F0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EE2A78;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1EE2A90;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1EE2A90;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1EE2A38:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EE2A6C;
            }
            UnityEngine.Random.Range(0, x1);
            if (unit == 0) goto L_1EE2A8C;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(unit, 0);
            goto L_1EE2A38;
            L_1EE2A6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EE2A78:
            return;
            L_1EE2A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE2A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EE2AA0;
            L_1EE2AA0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EE2AD4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1EE2A78;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1EE2AD4:
            x20 = 0;
            goto L_1EE2AE0;
            L_1EE2AE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EE2AF8;
            _Unwind_Resume(x19);
            L_1EE2AF8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EE2D14 Offset: 0x1EE2D14
        public void .ctor()
        {
            if ((*(0x3B0A926) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UnitClass>));
                goto L_1EE2D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT("An unmanned ship has been sighted" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Derelict ship" /* string literal */);
            *(0x3B0A926) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitClass>));
            L_1EE2D88:
            this.MaxRandomCargoPercentage = *(0x2B42368);
            this.MaxShieldHealth = *(0x2B423E0);
            this.MaxComponentHealth = 0x3ecc;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EE2E5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.PossibleUnitClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            this.MessageText = "Derelict ship" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x58), "Derelict ship" /* string literal */);
            this.SubjectText = "An unmanned ship has been sighted" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x60), "An unmanned ship has been sighted" /* string literal */);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<NewDerilectShip.NewDerilectShipItem>));
            if (x0 == 0) goto L_1EE2E5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.weightedClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEvent.ctor(this); // tail call
            return;
            L_1EE2E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE2E60 Offset: 0x1EE2E60
        private bool <Generate>b__18_0(Sector e)
        {
            if (this.SpawnInActiveScene == 0) {
                x0 = this;
                x1 = e;
                goto L_1EE2E74;
            }
            x8 = 1;
            goto L_1EE2E88;
            L_1EE2E74:
            if (e == 0) goto L_1EE2E94;
            t1 = Pixelfactor.IP.Engine.Sector.get_IsActive(e);
            x0 = t1;
            x8 = (t1 ^ 1);
            L_1EE2E88:
            return (x8 & 1);
            L_1EE2E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
