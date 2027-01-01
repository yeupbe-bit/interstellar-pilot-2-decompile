// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionGenerators
// TypeDefIndex: 1775
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionGenerators
{
    public class DeliverShipMissionGenerator : MissionGenerator
    {
        // ---- Fields ----
        public DeliverShipMissionSpec MissionSpecPrefab; // 0x18

        // ---- Methods ----

        // RVA: 0x20785C0 Offset: 0x20785C0
        public override MissionManagerMissionType get_MissionType()
        {
            return 2;
        }

        // RVA: 0x20785C8 Offset: 0x20785C8
        protected override MissionSpec generateMissionSpec(Unit unit, Faction faction, EngineASX engine)
        {
            if ((*(0x3B0B73C) & 1) != 0) {
                x0 = this;
                x19 = unit;
                x2 = faction;
                x20 = this;
                x21 = faction;
                x22 = engine;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = engine;
                goto L_2078628;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<DeliverShipMissionSpec>()));
            *(0x3B0B73C) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2078628:
            t1 = Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.GetDestination(x0, faction);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                goto L_2078648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            L_2078648:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x23 = 0;
                goto L_2078724;
            }
            if (engine == 0) {
                x0 = t2;
                goto L_207873C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_207873C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(t3);
            t5 = Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.GetDeliverShipMissionUnitTypes(this, engine, unit, x21, t4);
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t5);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t6;
                goto L_20786BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t6;
            L_20786BC:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x23 = 0;
                goto L_2078724;
            }
            if (unit == 0) {
                x0 = t7;
                goto L_207873C;
            }
            t8 = UnityEngine.Component.get_transform(unit);
            t9 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.MissionSpecPrefab, t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_207873C;
            }
            MEM64(t9 + 0x60) = x21;
            IL2CPP_WRITE_BARRIER((t9 + 0x60), x21);
            MEM64(t9 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((t9 + 0x68), x22);
            x23 = t9;
            L_2078724:
            return x23;
            L_207873C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2078740 Offset: 0x2078740
        private Unit GetDestination(Faction faction)
        {
            if ((*(0x3B0B73D) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                goto L_20787A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c.<GetDestination>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
            *(0x3B0B73D) = 1;
            L_20787A0:
            if (faction == 0) goto L_2078884;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_2078874;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c);
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
                goto L_20787D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c);
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c));
            L_20787D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2078840;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_20787FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_20787FC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2078884;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c.<GetDestination>b__4_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2078840:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x0); // tail call
            L_2078874:
            return x0;
            L_2078884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2078888 Offset: 0x2078888
        private List<UnitClass> GetDeliverShipMissionUnitTypes(EngineASX engine, Unit missionsourceUnit, Unit destinationUnit, long playerNetWorth)
        {
            if ((*(0x3B0B73E) & 1) != 0) {
                x1 = engine;
                x19 = engine;
                x2 = missionsourceUnit;
                x20 = playerNetWorth;
                x21 = destinationUnit;
                x22 = missionsourceUnit;
                x24 = this;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c__DisplayClass5_0));
                x3 = destinationUnit;
                x4 = playerNetWorth;
                goto L_2078904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c__DisplayClass5_0.<GetDeliverShipMissionUnitTypes>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c__DisplayClass5_0));
            *(0x3B0B73E) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c__DisplayClass5_0));
            L_2078904:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_20789C4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = missionsourceUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), missionsourceUnit);
            MEM64(x0 + 0x20) = destinationUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), destinationUnit);
            MEM64((x0 + 0x20) + 0x8) = playerNetWorth;
            if (engine == 0) goto L_20789C4;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_20789C4;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.<>c__DisplayClass5_0.<GetDeliverShipMissionUnitTypes>b__0()));
            System.Linq.Enumerable.Where<object>(MEM64(engine + 0x618), x0);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_20789C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20789D0 Offset: 0x20789D0
        private bool UnitHasExistingDeliverShipMissionSpec(Unit missionSourceUnit, UnitClass unitClass, Unit destinationUnit)
        {
            if ((*(0x3B0B73F) & 1) != 0) {
                x1 = missionSourceUnit;
                x19 = destinationUnit;
                x2 = unitClass;
                x20 = unitClass;
                x21 = missionSourceUnit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = destinationUnit;
                goto L_2078A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B73F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2078A64:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2078A7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2078A7C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2078A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2078A9C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2078AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2078AB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2078C20;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), missionSourceUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_2078C00;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2078B10:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2078BE0;
            }
            if (local_18 == 0) goto L_2078B40;
            if (MEM8(MEM64(local_18) + 0x12C) >= MEM8(MEM64(x25) + 0x12C)) {
                x10 = MEM64(local_18);
                x11 = MEM8(MEM64(x25) + 0x12C);
                x8 = local_18;
                x9 = MEM64(x25);
                goto L_2078B48;
            }
            L_2078B40:
            x21 = 0;
            goto L_2078B5C;
            L_2078B48:
            x21 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_2078B5C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2078B6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2078B6C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2078B10;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_2078C1C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x68);
                goto L_2078B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0x68);
            L_2078B98:
            t5 = UnityEngine.Object.op_Equality(x22, unitClass);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2078B10;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x21 + 0x60);
                goto L_2078BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x21 + 0x60);
            L_2078BC0:
            t6 = UnityEngine.Object.op_Equality(x21, destinationUnit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2078B10;
            }
            x0 = t6;
            x19 = 1;
            x20 = 5;
            goto L_2078BE8;
            L_2078BE0:
            x19 = 0;
            x20 = 2;
            L_2078BE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2078BF4:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_2078C00:
            return x0;
            L_2078C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2078C20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2078C40;
            L_2078C40:
            if (x1 != 1) {
                x19 = x0;
                goto L_2078C74;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_2078C7C;
            }
            x19 = 0;
            x20 = MEM64(t7);
            goto L_2078BF4;
            L_2078C74:
            x20 = 0;
            goto L_2078C88;
            L_2078C7C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2078C88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2078CA0;
            _Unwind_Resume(x19);
            L_2078CA0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2078CAC Offset: 0x2078CAC
        private bool CanDeliverUnitClassToDestination(UnitClass unitClass, Unit missionSourceUnit, Unit destinationUnit, long playerNetWorth)
        {
            if ((*(0x3B0B740) & 1) != 0) {
                x0 = this;
                x19 = destinationUnit;
                x20 = unitClass;
                x21 = missionSourceUnit;
                x22 = playerNetWorth;
                x4 = playerNetWorth;
                goto L_2078CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B740) = 1;
            L_2078CF4:
            t1 = Pixelfactor.IP.Engine.MissionGenerators.DeliverShipMissionGenerator.UnitHasExistingDeliverShipMissionSpec(x0, missionSourceUnit, unitClass, destinationUnit);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_2078DBC;
            }
            if (unitClass == 0) {
                x0 = t1;
                goto L_2078DFC;
            }
            if (MEM32(unitClass + 0xE0) != 1) {
                x0 = t1;
                goto L_2078DBC;
            }
            if (MEM8(unitClass + 0xAB) == 0) {
                x0 = t1;
                x8 = MEM8(unitClass + 0xAB);
                goto L_2078DC0;
            }
            if (MEM64(unitClass + 0xC0) >= playerNetWorth) {
                x0 = t1;
                goto L_2078DBC;
            }
            if (MEM8(unitClass + 0xA8) == 0) {
                x0 = t1;
                x8 = MEM8(unitClass + 0xA8);
                goto L_2078DC0;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(unitClass);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_2078DBC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unitClass + 0x58);
                goto L_2078D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unitClass + 0x58);
            L_2078D60:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_2078D88;
            }
            if (MEM64(unitClass + 0x58) == 0) {
                x0 = MEM64(unitClass + 0x58);
                goto L_2078DFC;
            }
            t4 = Pixelfactor.IP.billing.IPProduct.get_IsPurchased(MEM64(unitClass + 0x58));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2078DBC;
            }
            x0 = t4;
            L_2078D88:
            if (MEM8(unitClass + 0x94) != 0) goto L_2078DBC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2078DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2078DA8:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsSellerOfUnitClass(missionSourceUnit, unitClass);
            if ((t5 & 1) == 0) goto L_2078DD4;
            x0 = t5;
            L_2078DBC:
            x8 = 0;
            L_2078DC0:
            return (x8 & 1);
            L_2078DD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2078DE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2078DE4:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsSellerOfUnitClass(destinationUnit, unitClass);
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_2078DC0;
            L_2078DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2078E00 Offset: 0x2078E00
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
