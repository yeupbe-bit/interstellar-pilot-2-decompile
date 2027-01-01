// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionGenerators
// TypeDefIndex: 1772
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionGenerators
{
    public class CourierMissionGenerator : MissionGenerator
    {
        // ---- Fields ----
        public float CargoAmountMinPower; // 0x18
        public float CargoAmountMaxPower; // 0x1C
        public List<CargoClass> CargoClasses; // 0x20
        public float MaxCargoLoad; // 0x28
        public int MaxJumpDistance; // 0x2C
        public float MaxJumpDistancePower; // 0x30
        public float MinCargoLoad; // 0x34
        public CourierMissionSpec MissionSpecPrefab; // 0x38

        // ---- Methods ----

        // RVA: 0x2077C84 Offset: 0x2077C84
        public override MissionManagerMissionType get_MissionType()
        {
            return 1;
        }

        // RVA: 0x2077C8C Offset: 0x2077C8C
        private Unit FindRandomTargetStation(Faction missionGiverFaction, Unit currentUnit)
        {
            if ((*(0x3B0B736) & 1) != 0) {
                x1 = missionGiverFaction;
                x2 = currentUnit;
                x20 = missionGiverFaction;
                x21 = this;
                x22 = currentUnit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.<>c__DisplayClass10_0));
                goto L_2077D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.<>c__DisplayClass10_0.<FindRandomTargetStation>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.<>c__DisplayClass10_0));
            *(0x3B0B736) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.<>c__DisplayClass10_0));
            L_2077D3C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2077EEC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = currentUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), currentUnit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2077D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2077D7C:
            if (*(0x3B067FB) != 0) goto L_2077D9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2077D9C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2077DAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2077DAC:
            t1 = Pixelfactor.Maths.RandomIntWithPower(0, this.MaxJumpDistance, 0);
            MEM32(x19 + 0x18) = t1;
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t1;
                goto L_2077EEC;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x19 + 0x10) + 0x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_2077E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x21 = MEM64(MEM64(x19 + 0x10) + 0x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_2077E04:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x21, 0, missionGiverFaction, 0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(x22);
                goto L_2077EEC;
            }
            if (MEM32(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x18) < 1) goto L_2077ED4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
                goto L_2077E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
            L_2077E50:
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>(MEM64(MEM64(x0 + 0xB8)));
            if (t2 == 0) {
                x0 = t2;
                goto L_2077EEC;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t2, 2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2077ED8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_2077EEC;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.<>c__DisplayClass10_0.<FindRandomTargetStation>b__0()));
            t4 = System.Linq.Enumerable.Where<object>(t3, x0);
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t4);
            x0 = t5;
            goto L_2077ED8;
            L_2077ED4:
            x0 = 0;
            L_2077ED8:
            return x0;
            L_2077EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2077EF8 Offset: 0x2077EF8
        protected override MissionSpec generateMissionSpec(Unit unit, Faction faction, EngineASX engine)
        {
            if ((*(0x3B0B737) & 1) != 0) {
                x19 = this;
                x20 = faction;
                x21 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = engine;
                goto L_2077F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<CourierMissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot generate courier mission for faction: {0}. No destination unit found." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot generate courier mission for faction: {0}. No delivered cargo types found." /* string literal */);
            *(0x3B0B737) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2077F78:
            t1 = Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.FindRandomTargetStation(this, faction, unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_2077FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_2077FA0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2078028;
            t3 = Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.GetDeliverableCargoType(this, x1);
            if (t3 == 0) goto L_2078098;
            if (unit == 0) {
                x0 = t3;
                goto L_20780FC;
            }
            t4 = UnityEngine.Component.get_transform(unit);
            t5 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.MissionSpecPrefab, t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20780FC;
            }
            MEM64(t5 + 0x70) = unit;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), unit);
            MEM64(t5 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((t5 + 0x68), x22);
            MEM64(t5 + 0x60) = t3;
            IL2CPP_WRITE_BARRIER((t5 + 0x60), t3);
            x24 = t5;
            goto L_20780E4;
            L_2078028:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2078040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2078040:
            t6 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t6 & 1) == 0) {
                x24 = 0;
                goto L_20780E4;
            }
            t7 = System.String.Format("Cannot generate courier mission for faction: {0}. No destination unit found." /* string literal */, x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_2078080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_2078080:
            Pixelfactor.IP.LogWrapper.Log(x20, x19, 2);
            goto L_20780E0;
            L_2078098:
            t8 = System.String.Format("Cannot generate courier mission for faction: {0}. No delivered cargo types found." /* string literal */, x20);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t8;
                goto L_20780D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t8;
            L_20780D0:
            UnityEngine.Debug.LogWarning(x20, x19);
            L_20780E0:
            x24 = 0;
            L_20780E4:
            return x24;
            L_20780FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2078100 Offset: 0x2078100
        private CargoBayItem GetDeliverableCargoType(Unit destination)
        {
            if ((*(0x3B0B738) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
                goto L_2078158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B738) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
            L_2078158:
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.CargoClasses);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_207817C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_207817C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x21 = 0;
                goto L_20781E8;
            }
            t3 = Pixelfactor.IP.Engine.MissionGenerators.CourierMissionGenerator.DetermineCargoQuantity(this, x20);
            if (t3 < 1) goto L_20781E4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_20781FC;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x20);
            MEM32(x0 + 0x18) = t3;
            x21 = x0;
            goto L_20781E8;
            L_20781E4:
            x21 = 0;
            L_20781E8:
            return x21;
            L_20781FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2078200 Offset: 0x2078200
        private int DetermineCargoQuantity(CargoClass cargoClass)
        {
            if ((*(0x3B0B739) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_2078258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot determine cargo quantity. Cargo volume is not greater than zero" /* string literal */);
            *(0x3B0B739) = 1;
            L_2078258:
            if (cargoClass == 0) goto L_2078400;
            if (MEM32(cargoClass + 0x64) <= 0) goto L_20783B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2078280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2078280:
            if (*(0x3B067FB) != 0) goto L_20782A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20782A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20782B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20782B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2078400;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2078400;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t1 == 0) {
                x0 = t1;
                goto L_2078400;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(t1);
            UnityEngine.Random.get_value();
            t3 = powf(f0, (this.CargoAmountMinPower + ((this.CargoAmountMaxPower - this.CargoAmountMinPower) * ((((float)(t2) / *(0x2B44140)) >= 0 ? (? - min(((float)(t2) / *(0x2B44140)), ?)) : ?) >= 0 ? min((((float)(t2) / *(0x2B44140)) >= 0 ? (? - min(((float)(t2) / *(0x2B44140)), ?)) : ?), ?) : 0))));
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(cargoClass + 0x64);
                f9 = (this.MinCargoLoad + ((this.MaxCargoLoad - this.MinCargoLoad) * (t3 >= 0 ? min(t3, ?) : 0)));
                goto L_2078374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(cargoClass + 0x64);
            f9 = (this.MinCargoLoad + ((this.MaxCargoLoad - this.MinCargoLoad) * (t3 >= 0 ? min(t3, ?) : 0)));
            L_2078374:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 / f8);
                goto L_2078390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 / f8);
            L_2078390:
            x0 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            goto L_20783E4;
            L_20783B0:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot determine cargo quantity. Cargo volume is not greater than zero" /* string literal */);
                goto L_20783D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot determine cargo quantity. Cargo volume is not greater than zero" /* string literal */);
            L_20783D0:
            UnityEngine.Debug.LogError(MEM64(x19), x20);
            x0 = 0;
            L_20783E4:
            return x0;
            L_2078400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2078404 Offset: 0x2078404
        public void .ctor()
        {
            if ((*(0x3B0B73A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_2078444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0B73A) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_2078444:
            this.CargoAmountMinPower = *(0x2B44150);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20784AC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.CargoClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.MaxCargoLoad = 0x42f00008;
            this.MaxJumpDistancePower = *(0x2B44158);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20784AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
