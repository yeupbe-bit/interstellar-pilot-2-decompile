// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1281
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class RepairHelper
    {
        // ---- Methods ----

        // RVA: 0x1F741D0 Offset: 0x1F741D0
        public static int GetAllComponentsRepairCost(Faction repairerFaction, Faction repairedFaction, Unit repairingUnit, Unit unit)
        {
            if ((*(0x3B0AF22) & 1) != 0) {
                x0 = repairerFaction;
                x1 = repairedFaction;
                x19 = repairingUnit;
                x2 = repairingUnit;
                x20 = repairedFaction;
                x21 = repairerFaction;
                x22 = unit;
                x23 = 0x3b0a000;
                x3 = unit;
                goto L_1F74244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF22) = 1;
            x23 = 0x3b0a000;
            L_1F74244:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1F74314;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(unit + 0x88);
                goto L_1F7426C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(unit + 0x88);
            L_1F7426C:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_1F742E4;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F74314;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1F74314;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            x0 = t2;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F742B8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F742EC;
            }
            t4 = Pixelfactor.IP.Engine.RepairHelper.GetComponentRepairCost(repairerFaction, repairedFaction, repairingUnit, 0);
            x0 = t4;
            x22 = (t4 + x22);
            goto L_1F742B8;
            L_1F742E4:
            x22 = 0;
            goto L_1F742F8;
            L_1F742EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F742F8:
            return x22;
            L_1F74314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7431C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F74350;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1F742F8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F74350:
            x19 = 0;
            goto L_1F7435C;
            L_1F7435C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F74374;
            _Unwind_Resume(x20);
            L_1F74374:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F74380 Offset: 0x1F74380
        public static int GetComponentRepairCost(Faction repairerFaction, Faction repairedFaction, Unit repairingUnit, ComponentBase component)
        {
            if ((*(0x3B0AF23) & 1) != 0) {
                x0 = repairerFaction;
                x1 = repairedFaction;
                x19 = repairedFaction;
                x2 = repairingUnit;
                x20 = repairerFaction;
                x21 = repairingUnit;
                x22 = component;
                x3 = component;
                goto L_1F743CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF23) = 1;
            L_1F743CC:
            if (component == 0) goto L_1F744CC;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_RepairCost(component);
            if (repairingUnit == 0) {
                x0 = t1;
                goto L_1F744CC;
            }
            if (MEM64(repairingUnit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F744CC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = MEM32(MEM64(repairingUnit + 0xE0) + 0x98);
                f9 = (float)(t1);
                goto L_1F7440C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = MEM32(MEM64(repairingUnit + 0xE0) + 0x98);
            f9 = (float)(t1);
            L_1F7440C:
            t2 = UnityEngine.Object.op_Equality(repairerFaction, repairedFaction);
            if ((t2 & 1) == 0) {
                f8 = (f8 * f9);
                goto L_1F7448C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = (f8 * f9);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F7443C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = (f8 * f9);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F7443C:
            if (*(0x3B07B16) != 0) goto L_1F7445C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F7445C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F74470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F74470:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F744CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F744CC;
            f8 = (f8 * MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x27C));
            L_1F7448C:
            if (f8 <= 0) goto L_1F744B4;
            return Pixelfactor.IP.Engine.RepairHelper.ApplyMarkup(repairerFaction, repairedFaction, x2); // tail call
            L_1F744B4:
            return 0;
            L_1F744CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F74660 Offset: 0x1F74660
        public static int GetHullRepairCost(Faction repairerFaction, Faction repairedFaction, Unit repairingUnit, Unit repairedUnit)
        {
            if ((*(0x3B0AF24) & 1) != 0) {
                x0 = repairerFaction;
                x1 = repairedFaction;
                x19 = repairedFaction;
                x2 = repairingUnit;
                x20 = repairerFaction;
                x21 = repairingUnit;
                x22 = repairedUnit;
                x3 = repairedUnit;
                goto L_1F746AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF24) = 1;
            L_1F746AC:
            if (repairedUnit == 0) goto L_1F747B0;
            if (MEM64(repairedUnit + 0x90) == 0) {
                x0 = MEM64(repairedUnit + 0x90);
                goto L_1F747B0;
            }
            t1 = Pixelfactor.IP.Engine.DestructableUnit.get_HullRepairCost(MEM64(repairedUnit + 0x90));
            if (repairingUnit == 0) {
                x0 = t1;
                goto L_1F747B0;
            }
            if (MEM64(repairingUnit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F747B0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = MEM32(MEM64(repairingUnit + 0xE0) + 0x98);
                f9 = (float)(t1);
                goto L_1F746F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = MEM32(MEM64(repairingUnit + 0xE0) + 0x98);
            f9 = (float)(t1);
            L_1F746F0:
            t2 = UnityEngine.Object.op_Equality(repairerFaction, repairedFaction);
            if ((t2 & 1) == 0) {
                f8 = (f8 * f9);
                goto L_1F74770;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = (f8 * f9);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F74720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = (f8 * f9);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F74720:
            if (*(0x3B07B16) != 0) goto L_1F74740;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F74740:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F74754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F74754:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F747B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F747B0;
            f8 = (f8 * MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x27C));
            L_1F74770:
            if (f8 <= 0) goto L_1F74798;
            return Pixelfactor.IP.Engine.RepairHelper.ApplyMarkup(repairerFaction, repairedFaction, x2); // tail call
            L_1F74798:
            return 0;
            L_1F747B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F747B4 Offset: 0x1F747B4
        public static int GetCostToRechargeShield(Faction repairerFaction, Faction repairedFaction, Unit repairingUnit, Unit unit)
        {
            if ((*(0x3B0AF25) & 1) != 0) {
                x0 = repairerFaction;
                x1 = repairedFaction;
                x19 = repairedFaction;
                x2 = repairingUnit;
                x20 = repairerFaction;
                x21 = repairingUnit;
                x22 = unit;
                x3 = unit;
                goto L_1F74804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF25) = 1;
            L_1F74804:
            if (unit == 0) goto L_1F74A10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(unit + 0x88);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F74824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(unit + 0x88);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F74824:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_1F7499C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F74A10;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F74854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F74854:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_1F7499C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F74A10;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F74A10;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetTotalDepletedShieldPoints(MEM64(MEM64(unit + 0x88) + 0x158));
            t3 = Pixelfactor.IP.Engine.RepairHelper.GetCostToRechargeShield(repairerFaction, repairedFaction, x2);
            if (repairingUnit == 0) {
                x0 = t3;
                goto L_1F74A10;
            }
            if (MEM64(repairingUnit + 0xE0) == 0) {
                x0 = t3;
                goto L_1F74A10;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = MEM32(MEM64(repairingUnit + 0xE0) + 0x98);
                f9 = (float)(t3);
                goto L_1F748B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = MEM32(MEM64(repairingUnit + 0xE0) + 0x98);
            f9 = (float)(t3);
            L_1F748B4:
            t4 = UnityEngine.Object.op_Equality(repairerFaction, repairedFaction);
            if ((t4 & 1) == 0) {
                f9 = (f8 * f9);
                goto L_1F74934;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F748E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f9 = (f8 * f9);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F748E4:
            if (*(0x3B07B16) != 0) goto L_1F74904;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F74904:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F74918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F74918:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F74A10;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F74A10;
            f9 = (f9 * MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x27C));
            L_1F74934:
            if (*(0x3B06C10) != 0) goto L_1F74954;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            L_1F74954:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1F7496C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F7496C:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_1F749A4;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_1F749CC;
            }
            f0 = local_18;
            f1 = ?;
            goto L_1F749B8;
            L_1F7499C:
            x0 = 0;
            goto L_1F749F8;
            L_1F749A4:
            if (f0 != ?) {
                f1 = ?;
                goto L_1F749D8;
            }
            f0 = local_18;
            f1 = ?;
            L_1F749B8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1F749E0;
            L_1F749CC:
            f0 = ((int)((f8 + f1)));
            goto L_1F749E0;
            L_1F749D8:
            f0 = ((int)((f8 + f1)));
            L_1F749E0:
            x0 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1F749F8:
            return x0;
            L_1F74A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F744D0 Offset: 0x1F744D0
        public static int ApplyMarkup(Faction repairerFaction, Faction repairedFaction, float cost)
        {
            if ((*(0x3B0AF26) & 1) != 0) {
                f8 = f0;
                x1 = repairedFaction;
                x19 = repairedFaction;
                x2 = cost;
                x20 = repairerFaction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F74514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF26) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F74514:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F74524;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F74524:
            t1 = UnityEngine.Object.op_Inequality(repairerFaction, 0);
            if ((t1 & 1) == 0) goto L_1F7458C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F74548;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F74548:
            t2 = UnityEngine.Object.op_Inequality(repairerFaction, repairedFaction);
            if ((t2 & 1) == 0) goto L_1F7458C;
            if (repairerFaction == 0) {
                x0 = t2;
                goto L_1F7465C;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(repairerFaction, -1, repairedFaction, 0, x4); // tail call
            L_1F7458C:
            if (*(0x3B06C10) != 0) goto L_1F745AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            L_1F745AC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1F745C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F745C4:
            modf((sp + 0x18));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                goto L_1F745F4;
            }
            if (f0 != ?) {
                f1 = ?;
                f9 = ((int)(f8));
                goto L_1F7461C;
            }
            f0 = local_18;
            f1 = ?;
            goto L_1F74608;
            L_1F745F4:
            if (f0 != ?) {
                f1 = ?;
                goto L_1F74628;
            }
            f0 = local_18;
            f1 = ?;
            L_1F74608:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1F74630;
            L_1F7461C:
            f0 = ((int)((f9 + f1)));
            goto L_1F74630;
            L_1F74628:
            f0 = ((int)((f9 + f1)));
            L_1F74630:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1F7465C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F74A14 Offset: 0x1F74A14
        public static int GetCostToRechargeShield(Faction repairerFaction, Faction repairedFaction, float damageShieldPoints)
        {
            if ((*(0x3B0AF27) & 1) != 0) {
                f8 = f0;
                x0 = repairerFaction;
                x1 = repairedFaction;
                x19 = repairedFaction;
                x2 = damageShieldPoints;
                x20 = repairerFaction;
                goto L_1F74A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF27) = 1;
            f8 = f0;
            L_1F74A4C:
            if (repairerFaction == 0) goto L_1F74AD4;
            if (MEM64(repairerFaction + 0x198) == 0) {
                x0 = MEM64(repairerFaction + 0x198);
                goto L_1F74AD4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(repairerFaction + 0x198));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F74AD4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f9 = MEM32(t1 + 0x278);
                goto L_1F74A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f9 = MEM32(t1 + 0x278);
            L_1F74A84:
            t2 = UnityEngine.Object.op_Equality(repairerFaction, repairedFaction);
            if ((t2 & 1) == 0) {
                f8 = (f9 * f8);
                goto L_1F74AB8;
            }
            if (MEM64(repairerFaction + 0x198) == 0) {
                x0 = MEM64(repairerFaction + 0x198);
                goto L_1F74AD4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(repairerFaction + 0x198));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F74AD4;
            }
            f8 = ((f9 * f8) * MEM32(t3 + 0x27C));
            L_1F74AB8:
            return Pixelfactor.IP.Engine.RepairHelper.ApplyMarkup(repairerFaction, repairedFaction, x2); // tail call
            L_1F74AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F74AD8 Offset: 0x1F74AD8
        public static int GetCostToRepairAllDamage(Faction repairerFaction, Faction repairedFaction, Unit repairingUnit, Unit repairedUnit)
        {
            t1 = Pixelfactor.IP.Engine.RepairHelper.GetCostToRechargeShield(repairerFaction, repairedFaction, repairingUnit, repairedUnit);
            t2 = Pixelfactor.IP.Engine.RepairHelper.GetAllComponentsRepairCost(repairerFaction, repairedFaction, repairingUnit, repairedUnit);
            t3 = Pixelfactor.IP.Engine.RepairHelper.GetHullRepairCost(repairerFaction, repairedFaction, repairingUnit, repairedUnit);
            return ((t2 + t1) + t3);
        }

        // RVA: 0x1F74B48 Offset: 0x1F74B48
        public static void RepairAll(Faction repairerFaction, Faction repairedFaction, Unit repairedUnit, Unit location)
        {
            if ((*(0x3B0AF28) & 1) != 0) {
                x19 = location;
                x20 = repairedFaction;
                x21 = repairerFaction;
                x22 = repairedUnit;
                x23 = 0x3b0a000;
                goto L_1F74BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0AF28) = 1;
            x23 = 0x3b0a000;
            L_1F74BB0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.RepairHelper.GetCostToRepairAllDamage(repairerFaction, repairedFaction, location, repairedUnit);
            if (repairedUnit == 0) {
                x0 = t1;
                goto L_1F74CAC;
            }
            if (MEM64(repairedUnit + 0x90) == 0) {
                x0 = MEM64(repairedUnit + 0x90);
                x23 = t1;
                goto L_1F74CAC;
            }
            Pixelfactor.IP.Engine.DestructableUnit.RestoreHealth(MEM64(repairedUnit + 0x90));
            if (MEM64(repairedUnit + 0x88) == 0) {
                x23 = t1;
                goto L_1F74CAC;
            }
            if (MEM64(MEM64(repairedUnit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(repairedUnit + 0x88) + 0x190);
                x23 = t1;
                goto L_1F74CAC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(repairedUnit + 0x88) + 0x190));
            x0 = t2;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F74C18:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F74C3C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F74CA8;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RestoreHealth(0);
            goto L_1F74C18;
            L_1F74C3C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F74C48:
            if (MEM64(repairedUnit + 0x88) == 0) goto L_1F74CAC;
            if (MEM64(MEM64(repairedUnit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(repairedUnit + 0x88) + 0x158);
                goto L_1F74CAC;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(MEM64(MEM64(repairedUnit + 0x88) + 0x158));
            if (repairedFaction == 0) goto L_1F74CAC;
            Pixelfactor.IP.Engine.Factions.Faction.RegisterTaxedTradeWithFaction(repairedFaction, location, repairerFaction, 1, 0, 0, 0, 0);
            return;
            L_1F74CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F74CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F74CB8;
            L_1F74CB8:
            if (x1 != 1) {
                x24 = x0;
                goto L_1F74CF4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F74C48;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x24 = x0;
            L_1F74CF4:
            x25 = 0;
            goto L_1F74D00;
            L_1F74D00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x25 != 0) goto L_1F74D20;
            _Unwind_Resume(x24);
            L_1F74D20:
            il2cpp_helper_0xAF5570(x25);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
