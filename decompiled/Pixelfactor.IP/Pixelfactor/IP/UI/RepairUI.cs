// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 201
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class RepairUI : EngineScreen
    {
        // ---- Fields ----
        public Text UnitNameText; // 0xB8
        public UnitConditionControllerUI ConditionController; // 0xC0
        public Button ShieldRechargeButton; // 0xC8
        public Text ShieldRechargeCostText; // 0xD0
        public Text ConditionLabel; // 0xD8
        private RepairItem currentRepairItem; // 0xE0
        public RepairUIItemList ItemList; // 0xE8
        public Text PartNameLabel; // 0xF0
        public Button RepairAllButton; // 0xF8
        public Text RepairAllCostLabel; // 0x100
        public Button RepairButton; // 0x108
        public Text RepairCostLabel; // 0x110
        public Unit Unit; // 0x118

        // ---- Methods ----

        // RVA: 0x1F9814C Offset: 0x1F9814C
        public RepairItem get_CurrentRepairItem()
        {
            return this.currentRepairItem;
        }

        // RVA: 0x1F98154 Offset: 0x1F98154
        public void set_CurrentRepairItem(RepairItem value)
        {
            if (this.currentRepairItem == value) goto L_1F98168;
            MEM64((this + 0xE0)) = value;
            IL2CPP_WRITE_BARRIER((this + 0xE0), value); // tail call
            return;
            L_1F98168:
            return;
        }

        // RVA: 0x1F9816C Offset: 0x1F9816C
        public bool CanAffordToRepairCurrentItem()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F981B8;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1F981B8;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t1 + 0x4B0));
            t3 = Pixelfactor.IP.UI.RepairUI.GetItemRepairCost(this, this.currentRepairItem);
            return (t2 >= t3 ? 1 : 0);
            L_1F981B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F982B8 Offset: 0x1F982B8
        public bool CanAffordRepairAll()
        {
            t1 = Pixelfactor.IP.UI.RepairUI.CalculateRepairAllCost(this, x1);
            return Pixelfactor.IP.UI.RepairUI.CanAffordCost(this, t1); // tail call
        }

        // RVA: 0x1F9842C Offset: 0x1F9842C
        public bool CanAffordCost(int cost)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F98460;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1F98460;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t1 + 0x4B0));
            return (t2 >= cost ? 1 : 0);
            L_1F98460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98464 Offset: 0x1F98464
        public string GetComponentPartName(ComponentBase component)
        {
            if ((*(0x3B0B085) & 1) != 0) {
                x1 = component;
                x19 = component;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F984A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Hull" /* string literal */);
            *(0x3B0B085) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F984A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F984B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F984B4:
            t1 = UnityEngine.Object.op_Equality(component, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F984E0;
            }
            return "Hull" /* string literal */;
            L_1F984E0:
            if (component == 0) goto L_1F9850C;
            t2 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F9850C;
            }
            goto MEM64(MEM64(t2) + 0x178); // indirect jump / switch
            L_1F9850C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98510 Offset: 0x1F98510
        public bool AreRepairsNeeded(UnitComponentHolder componentHolder)
        {
            return Pixelfactor.IP.UI.DockUI.AreRepairsNeeded(componentHolder); // tail call
        }

        // RVA: 0x1F9851C Offset: 0x1F9851C
        public bool AreRepairsNeededToCurrentItem()
        {
            t1 = Pixelfactor.IP.UI.RepairUI.GetCurrentComponentCondition(this, this.currentRepairItem);
            return (t1 < 0 ? 1 : 0);
        }

        // RVA: 0x1F9855C Offset: 0x1F9855C
        public bool IsShieldRechargeNeeded()
        {
            if ((*(0x3B0B086) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F98588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B086) = 1;
            L_1F98588:
            if (this.Unit == 0) goto L_1F98604;
            if (MEM64(this.Unit + 0x88) == 0) goto L_1F98604;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0x88) + 0x158);
                goto L_1F985B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.Unit + 0x88) + 0x158);
            L_1F985B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F985F0;
            }
            if (this.Unit == 0) {
                x0 = t1;
                goto L_1F98604;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F98604;
            }
            if (MEM64(MEM64(this.Unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(this.Unit + 0x88) + 0x158);
                goto L_1F98604;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.get_IsFullyCharged(MEM64(MEM64(this.Unit + 0x88) + 0x158));
            x0 = t2;
            x8 = (t2 ^ 1);
            goto L_1F985F4;
            L_1F985F0:
            x8 = 0;
            L_1F985F4:
            return (x8 & 1);
            L_1F98604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98608 Offset: 0x1F98608
        public bool CanRechargeShield()
        {
            t1 = Pixelfactor.IP.UI.RepairUI.IsShieldRechargeNeeded(this);
            if ((t1 & 1) == 0) goto L_1F98624;
            return Pixelfactor.IP.UI.RepairUI.CanAffordShieldRecharge(this); // tail call
            L_1F98624:
            return 0;
        }

        // RVA: 0x1F98630 Offset: 0x1F98630
        public bool CanAffordShieldRecharge()
        {
            if (this.Unit == 0) {
                x0 = this;
                goto L_1F986D4;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F986D4;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F986D4;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F986D4;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t3);
            t5 = Pixelfactor.IP.Engine.RepairHelper.GetCostToRechargeShield(MEM64(t2 + 0xA8), MEM64(this.Unit + 0xA8), t4, this.Unit);
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F986D4;
            }
            if (MEM64(t6 + 0x4B0) == 0) {
                x0 = MEM64(t6 + 0x4B0);
                goto L_1F986D4;
            }
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t6 + 0x4B0));
            if (t7 == 0) {
                x0 = t7;
                goto L_1F986D4;
            }
            return (MEM32(t7 + 0x160) >= t5 ? 1 : 0);
            L_1F986D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F986D8 Offset: 0x1F986D8
        public void RepairAll()
        {
            if ((*(0x3B0B087) & 1) != 0) {
                x19 = this;
                goto L_1F98748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RepairItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.get_ActiveItems()));
            *(0x3B0B087) = 1;
            L_1F98748:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.RepairUI.GetAllowRepairAll(this);
            if ((t1 & 1) == 0) goto L_1F9880C;
            if (this.currentRepairItem == 0) goto L_1F9880C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F98780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Unit;
            L_1F98780:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F9880C;
            t3 = Pixelfactor.IP.UI.RepairUI.CalculateRepairAllCost(this, x1);
            if (this.ItemList == 0) {
                x0 = t3;
                goto L_1F98820;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                x20 = t3;
                goto L_1F98820;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ItemList + 0x40));
            x0 = t4;
            x20 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.MoveNext()));
            L_1F987D4:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F987F4;
            }
            Pixelfactor.IP.UI.RepairUI.RepairItem(this, 0);
            goto L_1F987D4;
            L_1F987F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F98800:
            Pixelfactor.IP.UI.RepairUI.OnPurchaseRepairs(this, x20);
            L_1F9880C:
            return;
            L_1F98820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F98828:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F98864;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1F98800;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x22 = x0;
            L_1F98864:
            x21 = 0;
            goto L_1F98870;
            L_1F98870:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F98890;
            _Unwind_Resume(x22);
            L_1F98890:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F989FC Offset: 0x1F989FC
        private void OnPurchaseRepairs(int repairCost)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F98A70;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1F98A70;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterTaxedPlayerTrade(t1, t3, 1, 0, 0, 0, 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1F98A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98A74 Offset: 0x1F98A74
        public void Repair()
        {
            if ((*(0x3B0B088) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F98AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B088) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F98AA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F98ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_1F98ABC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F98B10;
            t2 = Pixelfactor.IP.UI.RepairUI.GetAllowRepairCurrentItem(this);
            if ((t2 & 1) == 0) goto L_1F98B10;
            if (this.currentRepairItem == 0) goto L_1F98B10;
            t3 = Pixelfactor.IP.UI.RepairUI.GetItemRepairCost(this, this.currentRepairItem);
            Pixelfactor.IP.UI.RepairUI.RepairItem(this, this.currentRepairItem);
            Pixelfactor.IP.UI.RepairUI.OnPurchaseRepairs(this, t3); // tail call
            return;
            L_1F98B10:
            return;
        }

        // RVA: 0x1F98BB4 Offset: 0x1F98BB4
        private void RepairCurrentItem()
        {
            Pixelfactor.IP.UI.RepairUI.RepairItem(this, this.currentRepairItem); // tail call
            return;
        }

        // RVA: 0x1F9895C Offset: 0x1F9895C
        private void RepairItem(RepairItem item)
        {
            if ((*(0x3B0B089) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                x20 = this;
                goto L_1F9898C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B089) = 1;
            L_1F9898C:
            if (item == 0) goto L_1F989F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(item + 0x10);
                goto L_1F989AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(item + 0x10);
            L_1F989AC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F989E0;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_1F989F8;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = MEM64(this.Unit + 0x90);
                goto L_1F989F8;
            }
            Pixelfactor.IP.Engine.DestructableUnit.RestoreHealth(MEM64(this.Unit + 0x90)); // tail call
            return;
            L_1F989E0:
            if (MEM64(item + 0x10) == 0) {
                x0 = MEM64(item + 0x10);
                goto L_1F989F8;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RestoreHealth(MEM64(item + 0x10)); // tail call
            return;
            L_1F989F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9853C Offset: 0x1F9853C
        public float GetCurrentComponentCondition(RepairItem item)
        {
            if (item == 0) {
                x0 = this;
                x1 = item;
                goto L_1F98558;
            }
            return Pixelfactor.IP.UI.RepairUI.GetCurrentComponentCondition(this, this.Unit, MEM64(item + 0x10)); // tail call
            L_1F98558:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F98BBC Offset: 0x1F98BBC
        public float GetCurrentComponentCondition(Unit unit, ComponentBase component)
        {
            if ((*(0x3B0B08A) & 1) != 0) {
                x1 = unit;
                x19 = component;
                x2 = component;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F98BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B08A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F98BF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F98C08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F98C08:
            t1 = UnityEngine.Object.op_Equality(component, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F98C3C;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1F98C58;
            }
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1F98C58;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90)); // tail call
            L_1F98C3C:
            if (component == 0) goto L_1F98C58;
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(component); // tail call
            L_1F98C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F982D4 Offset: 0x1F982D4
        public int CalculateRepairAllCost(Unit unit)
        {
            if ((*(0x3B0B08B) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_1F98338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RepairItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.get_ActiveItems()));
            *(0x3B0B08B) = 1;
            x20 = 0x3b0b000;
            L_1F98338:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.ItemList == 0) goto L_1F983C0;
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                goto L_1F983C0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ItemList + 0x40));
            x0 = t1;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<RepairItem>.Dispose()));
            L_1F98378:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F9839C;
            }
            t3 = Pixelfactor.IP.UI.RepairUI.GetItemRepairCost(this, 0);
            x0 = t3;
            x20 = (t3 + x20);
            goto L_1F98378;
            L_1F9839C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F983A8:
            return x20;
            L_1F983C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F983C8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F983FC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F983A8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x21 = x0;
            L_1F983FC:
            x19 = 0;
            goto L_1F98408;
            L_1F98408:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F98420;
            _Unwind_Resume(x21);
            L_1F98420:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F981BC Offset: 0x1F981BC
        public int GetItemRepairCost(RepairItem item)
        {
            if ((*(0x3B0B08C) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                x20 = this;
                goto L_1F981F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B08C) = 1;
            L_1F981F0:
            if (this.Unit == 0) goto L_1F982B4;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F982B4;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F982B4;
            }
            if (item == 0) {
                x0 = t2;
                goto L_1F982B4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.Unit + 0xA8);
                x22 = MEM64(t2 + 0xA8);
                x23 = MEM64(item + 0x10);
                goto L_1F98240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.Unit + 0xA8);
            x22 = MEM64(t2 + 0xA8);
            x23 = MEM64(item + 0x10);
            L_1F98240:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F982B4;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t4);
            if ((t3 & 1) == 0) goto L_1F98294;
            return Pixelfactor.IP.Engine.RepairHelper.GetComponentRepairCost(x22, x21, t5, MEM64(item + 0x10)); // tail call
            L_1F98294:
            return Pixelfactor.IP.Engine.RepairHelper.GetHullRepairCost(x22, x21, t5, this.Unit); // tail call
            L_1F982B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98C5C Offset: 0x1F98C5C
        protected override void start()
        {
            if ((*(0x3B0B08D) & 1) != 0) {
                x19 = this;
                goto L_1F98CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.RepairUI.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.RepairUI.RechargeShields()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.RepairUI.RepairAll()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.RepairUI.Repair()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<RepairItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B08D) = 1;
            L_1F98CE0:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            if (this.RepairButton == 0) goto L_1F98E80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F98E80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.RepairUI.Repair()));
            if (MEM64(this.RepairButton + 0xF8) == 0) goto L_1F98E80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RepairButton + 0xF8), x0);
            if (this.RepairAllButton == 0) goto L_1F98E80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F98E80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.RepairUI.RepairAll()));
            if (MEM64(this.RepairAllButton + 0xF8) == 0) goto L_1F98E80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RepairAllButton + 0xF8), x0);
            if (this.ShieldRechargeButton == 0) goto L_1F98E80;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F98E80;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.RepairUI.RechargeShields()));
            if (MEM64(this.ShieldRechargeButton + 0xF8) == 0) goto L_1F98E80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ShieldRechargeButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<RepairItem>));
            if (x0 == 0) goto L_1F98E80;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.RepairUI.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_1F98E80;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1F98E80;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) goto L_1F98E70;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1F98E80;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (this.currentRepairItem == t2) goto L_1F98E70;
            MEM64((this + 0xE0)) = t2;
            IL2CPP_WRITE_BARRIER((this + 0xE0), t2); // tail call
            return;
            L_1F98E70:
            return;
            L_1F98E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98EA0 Offset: 0x1F98EA0
        protected override void update()
        {
            if ((*(0x3B0B08E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F98ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B08E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F98ED4:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F98EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_1F98EF4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F98FD4;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_1F98FE0;
            }
            if (MEM8(this.Unit + 0x30) == 0) goto L_1F98FD4;
            Pixelfactor.IP.UI.RepairUI.RefreshCurrentRepairItemData(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.RepairButton;
                goto L_1F98F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.RepairButton;
            L_1F98F34:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F98F68;
            t3 = Pixelfactor.IP.UI.RepairUI.GetAllowRepairCurrentItem(this);
            if (this.RepairButton == 0) {
                x0 = t3;
                goto L_1F98FE0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.RepairButton, (t3 & 1));
            L_1F98F68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.RepairAllButton;
                goto L_1F98F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.RepairAllButton;
            L_1F98F7C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F98FB0;
            t5 = Pixelfactor.IP.UI.RepairUI.GetAllowRepairAll(this);
            if (this.RepairAllButton == 0) {
                x0 = t5;
                goto L_1F98FE0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.RepairAllButton, (t5 & 1));
            L_1F98FB0:
            Pixelfactor.IP.UI.RepairUI.RefreshShieldRechargeInfo(this);
            if (this.ConditionController == 0) {
                x0 = this.ConditionController;
                goto L_1F98FE0;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.ConditionController, this.Unit); // tail call
            return;
            L_1F98FD4:
            return;
            L_1F98FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99004 Offset: 0x1F99004
        private void RefreshShieldRechargeInfo()
        {
            t1 = Pixelfactor.IP.UI.RepairUI.IsShieldRechargeNeeded(this);
            t2 = Pixelfactor.IP.UI.RepairUI.CanAffordShieldRecharge(this);
            if (this.ShieldRechargeButton == 0) {
                x0 = t2;
                goto L_1F99064;
            }
            UnityEngine.UI.Selectable.set_interactable(this.ShieldRechargeButton, ((t1 & t2) & 1));
            Pixelfactor.IP.UI.RepairUI.RefreshShieldRechargeCost(this, (t1 & 1));
            Pixelfactor.IP.UI.RepairUI.SetCostLabelColor(this, this.ShieldRechargeCostText, (t2 & 1)); // tail call
            return;
            L_1F99064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99068 Offset: 0x1F99068
        private void RefreshShieldRechargeCost(bool shieldRechargeNeeded)
        {
            if ((*(0x3B0B08F) & 1) != 0) {
                x0 = this;
                x1 = shieldRechargeNeeded;
                x19 = this;
                x20 = shieldRechargeNeeded;
                goto L_1F990A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0B08F) = 1;
            L_1F990A8:
            if ((shieldRechargeNeeded & 1) == 0) goto L_1F99154;
            if (this.Unit == 0) goto L_1F99184;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F99184;
            }
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F99184;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F99184;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t3);
            t5 = Pixelfactor.IP.Engine.RepairHelper.GetCostToRechargeShield(MEM64(t2 + 0xA8), MEM64(this.Unit + 0xA8), t4, this.Unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = t5;
                x20 = this.ShieldRechargeCostText;
                goto L_1F9912C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = t5;
            x20 = this.ShieldRechargeCostText;
            L_1F9912C:
            t6 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 0);
            if (x20 == 0) {
                x0 = t6;
                goto L_1F99184;
            }
            x8 = MEM64(x20);
            goto L_1F99170;
            L_1F99154:
            if (MEM64(x19 + 0xD0) == 0) {
                x0 = MEM64(x19 + 0xD0);
                goto L_1F99184;
            }
            x8 = MEM64(MEM64(x19 + 0xD0));
            L_1F99170:
            goto MEM64(MEM64(MEM64(x19 + 0xD0)) + 0x5E8); // indirect jump / switch
            L_1F99184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99210 Offset: 0x1F99210
        protected override void refresh()
        {
            if ((*(0x3B0B090) & 1) != 0) {
                x19 = this;
                goto L_1F99254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B090) = 1;
            L_1F99254:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) goto L_1F99298;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F99348;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t2);
            this.Unit = t3;
            IL2CPP_WRITE_BARRIER((this + 0x118), t3);
            L_1F99298:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1F99348;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList);
            Pixelfactor.IP.UI.RepairUI.RefreshCurrentRepairItemData(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F992D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Unit;
            L_1F992D4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F9933C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.Unit;
                x20 = this.UnitNameText;
                goto L_1F99308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.Unit;
            x20 = this.UnitNameText;
            L_1F99308:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x19, 0);
            if (x20 == 0) {
                x0 = t5;
                goto L_1F99348;
            }
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1F9933C:
            return;
            L_1F99348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9934C Offset: 0x1F9934C
        private void RepairSlider_ValueChanged(float delta)
        {
        }

        // RVA: 0x1F98E84 Offset: 0x1F98E84
        private void ItemList_SelectedItemChanged(ScrollList<RepairItem> sender, RepairItem oldItem, RepairItem newItem)
        {
            if (this.currentRepairItem == newItem) goto L_1F98E9C;
            MEM64((this + 0xE0)) = newItem;
            IL2CPP_WRITE_BARRIER((this + 0xE0), newItem); // tail call
            return;
            L_1F98E9C:
            return;
        }

        // RVA: 0x1F99350 Offset: 0x1F99350
        private void RefreshRepairCostLabel()
        {
            if ((*(0x3B0B091) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F993A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0B091) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F993A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F993B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_1F993B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F994BC;
            t2 = Pixelfactor.IP.UI.RepairUI.CalculateRepairAllCost(this, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.RepairAllCostLabel;
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1F993F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.RepairAllCostLabel;
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1F993F4:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_1F9950C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t3, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.UI.RepairUI.CalculateRepairAllCost(this, x1);
            t6 = Pixelfactor.IP.UI.RepairUI.CanAffordCost(this, t5);
            Pixelfactor.IP.UI.RepairUI.SetCostLabelColor(this, this.RepairAllCostLabel, (t6 & 1));
            if (this.currentRepairItem == 0) {
                x1 = this.currentRepairItem;
                goto L_1F994CC;
            }
            t7 = Pixelfactor.IP.UI.RepairUI.GetItemRepairCost(this, this.currentRepairItem);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.RepairCostLabel;
                x21 = t7;
                goto L_1F99474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.RepairCostLabel;
            x21 = t7;
            L_1F99474:
            t8 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 0);
            if (x20 == 0) {
                x0 = t8;
                goto L_1F9950C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t8, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            t10 = Pixelfactor.IP.UI.RepairUI.CanAffordToRepairCurrentItem(this);
            goto L_1F994FC;
            L_1F994BC:
            return;
            L_1F994CC:
            if (this.RepairCostLabel == 0) {
                x0 = this.RepairCostLabel;
                goto L_1F9950C;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.RepairCostLabel) + 0x5E8))(this.RepairCostLabel, "-" /* string literal */, MEM64(MEM64(this.RepairCostLabel) + 0x5F0), x3, x4, x5, x6, x7);
            L_1F994FC:
            Pixelfactor.IP.UI.RepairUI.SetCostLabelColor(this, this.RepairCostLabel, 1); // tail call
            return;
            L_1F9950C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99188 Offset: 0x1F99188
        private void SetCostLabelColor(Text label, bool affordable)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F9920C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F9920C;
            }
            if ((affordable & 1) == 0) {
                x0 = t2;
                x19 = label;
                goto L_1F991CC;
            }
            if (label != 0) {
                x10 = (t2 + 0x324);
                x11 = (t2 + 0x328);
                x8 = (t2 + 0x31c);
                x9 = (t2 + 0x320);
                goto L_1F991E0;
            }
            x0 = t2;
            goto L_1F9920C;
            L_1F991CC:
            if (label == 0) goto L_1F9920C;
            x10 = (x0 + 0x540);
            x11 = (x0 + 0x544);
            x8 = (x0 + 0x538);
            x9 = (x0 + 0x53c);
            L_1F991E0:
            goto MEM64(MEM64(label) + 0x2A8); // indirect jump / switch
            L_1F9920C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99510 Offset: 0x1F99510
        private void RefreshConditionLabel()
        {
            if ((*(0x3B0B092) & 1) != 0) {
                x19 = this;
                goto L_1F99564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:P1}" /* string literal */);
            *(0x3B0B092) = 1;
            L_1F99564:
            if (this.currentRepairItem == 0) goto L_1F99614;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F99588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Unit;
            L_1F99588:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F99614;
            if (this.currentRepairItem == 0) {
                x0 = t1;
                goto L_1F99644;
            }
            t2 = Pixelfactor.IP.UI.RepairUI.GetCurrentComponentCondition(t1, this.Unit, MEM64(this.currentRepairItem + 0x10));
            local_c = t2;
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("{0:P1}" /* string literal */, x0);
            if (this.ConditionLabel == 0) {
                x0 = t3;
                goto L_1F99644;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ConditionLabel) + 0x5E8))(this.ConditionLabel, t3, MEM64(MEM64(this.ConditionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_1F99614:
            if (MEM64(x19 + 0xD8) == 0) {
                x0 = MEM64(x19 + 0xD8);
                goto L_1F99644;
            }
            goto MEM64(MEM64(MEM64(x19 + 0xD8)) + 0x5E8); // indirect jump / switch
            L_1F99644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98B1C Offset: 0x1F98B1C
        private bool GetAllowRepairCurrentItem()
        {
            if ((*(0x3B0B093) & 1) != 0) {
                x19 = this;
                goto L_1F98B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B093) = 1;
            L_1F98B48:
            if (this.currentRepairItem == 0) goto L_1F98BA4;
            t1 = Pixelfactor.IP.UI.RepairUI.GetCurrentComponentCondition(this, this.currentRepairItem);
            if (t1 >= 0) goto L_1F98BA4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F98B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Unit;
            L_1F98B80:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F98BA4;
            return Pixelfactor.IP.UI.RepairUI.CanAffordToRepairCurrentItem(this); // tail call
            L_1F98BA4:
            return 0;
        }

        // RVA: 0x1F9889C Offset: 0x1F9889C
        private bool GetAllowRepairAll()
        {
            if ((*(0x3B0B094) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F988E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RepairItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.get_ActiveItems()));
            *(0x3B0B094) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F988E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1F988FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_1F988FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F98948;
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_1F98958;
            }
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = t1;
                goto L_1F98958;
            }
            if (MEM32(MEM64(this.ItemList + 0x40) + 0x18) < 1) goto L_1F98948;
            t2 = Pixelfactor.IP.UI.RepairUI.CalculateRepairAllCost(this, x1);
            return Pixelfactor.IP.UI.RepairUI.CanAffordCost(this, t2); // tail call
            L_1F98948:
            return 0;
            L_1F98958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99648 Offset: 0x1F99648
        private void RefreshPartNameLabel()
        {
            if ((*(0x3B0B095) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F99684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0B095) = 1;
            L_1F99684:
            if (this.currentRepairItem == 0) goto L_1F99710;
            t1 = Pixelfactor.IP.UI.RepairUI.GetComponentPartName(x0, MEM64(this.currentRepairItem + 0x10));
            if (this.currentRepairItem == 0) {
                x0 = t1;
                goto L_1F9974C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.currentRepairItem + 0x10);
                goto L_1F996BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.currentRepairItem + 0x10);
            L_1F996BC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x21 = this.PartNameLabel;
                goto L_1F99724;
            }
            t3 = Pixelfactor.IP.UI.RepairUI.GetComponentType(this);
            t4 = System.String.Format("{0} ({1})" /* string literal */, x20, t3);
            if (this.PartNameLabel == 0) {
                x0 = t4;
                goto L_1F9974C;
            }
            x8 = MEM64(this.PartNameLabel);
            goto L_1F99734;
            L_1F99710:
            if (this.PartNameLabel == 0) {
                x0 = this.PartNameLabel;
                goto L_1F9974C;
            }
            x8 = MEM64(this.PartNameLabel);
            goto L_1F99734;
            L_1F99724:
            if (x21 == 0) goto L_1F9974C;
            x8 = MEM64(x21);
            L_1F99734:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_1F9974C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99750 Offset: 0x1F99750
        private string GetComponentType()
        {
            if ((*(0x3B0B096) & 1) != 0) {
                x19 = this;
                goto L_1F9977C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B096) = 1;
            L_1F9977C:
            if (this.currentRepairItem == 0) goto L_1F997EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.currentRepairItem + 0x10);
                goto L_1F997A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.currentRepairItem + 0x10);
            L_1F997A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F997F0;
            }
            if (this.currentRepairItem == 0) {
                x0 = 0;
                goto L_1F997FC;
            }
            if (MEM64(this.currentRepairItem + 0x10) == 0) {
                x0 = MEM64(this.currentRepairItem + 0x10);
                goto L_1F997FC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentRepairItem + 0x10)) + 0x178))(MEM64(this.currentRepairItem + 0x10), MEM64(MEM64(MEM64(this.currentRepairItem + 0x10)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F997FC;
            }
            if (MEM64(t2 + 0x48) == 0) {
                x0 = t2;
                goto L_1F997FC;
            }
            x0 = MEM64(MEM64(t2 + 0x48) + 0x28);
            goto L_1F997F0;
            L_1F997EC:
            x0 = 0;
            L_1F997F0:
            return x0;
            L_1F997FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98FE4 Offset: 0x1F98FE4
        private void RefreshCurrentRepairItemData()
        {
            Pixelfactor.IP.UI.RepairUI.RefreshConditionLabel(this);
            Pixelfactor.IP.UI.RepairUI.RefreshRepairCostLabel(this);
            Pixelfactor.IP.UI.RepairUI.RefreshPartNameLabel(this); // tail call
            return;
        }

        // RVA: 0x1F99800 Offset: 0x1F99800
        public void RechargeShields()
        {
            t1 = Pixelfactor.IP.UI.RepairUI.IsShieldRechargeNeeded(this);
            if ((t1 & 1) == 0) goto L_1F998B4;
            t2 = Pixelfactor.IP.UI.RepairUI.CanAffordShieldRecharge(this);
            if ((t2 & 1) == 0) goto L_1F998B4;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_1F998C0;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F998C0;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F998C0;
            }
            t5 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F998C0;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(t5);
            t7 = Pixelfactor.IP.Engine.RepairHelper.GetCostToRechargeShield(MEM64(t4 + 0xA8), MEM64(this.Unit + 0xA8), t6, this.Unit);
            if (this.Unit == 0) {
                x0 = t7;
                goto L_1F998C0;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t7;
                goto L_1F998C0;
            }
            if (MEM64(MEM64(this.Unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(this.Unit + 0x88) + 0x158);
                goto L_1F998C0;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(MEM64(MEM64(this.Unit + 0x88) + 0x158));
            Pixelfactor.IP.UI.RepairUI.OnPurchaseRepairs(this, t7); // tail call
            return;
            L_1F998B4:
            return;
            L_1F998C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F998C4 Offset: 0x1F998C4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
