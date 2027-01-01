// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 234
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PassengersScreen : EngineScreen
    {
        // ---- Fields ----
        public UnitContextButton PassengerUnitContextButton; // 0xB8
        private Unit dockUnit; // 0xC0
        private Unit currentUnit; // 0xC8
        public Button EjectButton; // 0xD0
        public Text FreeSpaceLabel; // 0xD8
        public PassengersScreenItemList ItemList; // 0xE0
        public Image PassengerCountPrefab; // 0xE8
        public Button PickupButton; // 0xF0
        public GameObject SelectedItemRoot; // 0xF8
        private float lastRefreshTime; // 0x100

        // ---- Methods ----

        // RVA: 0x20A4224 Offset: 0x20A4224
        public Unit get_CurrentUnit()
        {
            return this.currentUnit;
        }

        // RVA: 0x20A422C Offset: 0x20A422C
        public void set_CurrentUnit(Unit value)
        {
            if ((*(0x3B0B916) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A4268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B916) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A4268:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xC8);
                x21 = this.currentUnit;
                goto L_20A427C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xC8);
            x21 = this.currentUnit;
            L_20A427C:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_20A42AC;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_20A42AC:
            return;
        }

        // RVA: 0x20A42BC Offset: 0x20A42BC
        public Unit get_DockUnit()
        {
            return this.dockUnit;
        }

        // RVA: 0x20A42C4 Offset: 0x20A42C4
        public void set_DockUnit(Unit value)
        {
            if ((*(0x3B0B917) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A4300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B917) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A4300:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xC0);
                x21 = this.dockUnit;
                goto L_20A4314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xC0);
            x21 = this.dockUnit;
            L_20A4314:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_20A4344;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_20A4344:
            return;
        }

        // RVA: 0x20A4354 Offset: 0x20A4354
        protected override void awake()
        {
            if ((*(0x3B0B918) & 1) != 0) {
                x19 = this;
                goto L_20A43C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PassengersScreen.EjectButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PassengersScreen.ItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.PassengersScreen.PickupButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<PassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B918) = 1;
            L_20A43C0:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.PickupButton == 0) goto L_20A44D8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20A44D8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PassengersScreen.PickupButton_Activated()));
            if (MEM64(this.PickupButton + 0xF8) == 0) goto L_20A44D8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PickupButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<PassengerGroup>));
            if (x0 == 0) goto L_20A44D8;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.PassengersScreen.ItemList_SelectedItemChanged()));
            if (this.ItemList == 0) goto L_20A44D8;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ItemList, x0);
            if (this.EjectButton == 0) goto L_20A44D8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20A44D8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.PassengersScreen.EjectButton_Activated()));
            if (MEM64(this.EjectButton + 0xF8) == 0) goto L_20A44D8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EjectButton + 0xF8), x0);
            Pixelfactor.IP.UI.PassengersScreen.RefreshSelectedItemActive(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshPickupButton(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshEjectButton(this); // tail call
            return;
            L_20A44D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A47BC Offset: 0x20A47BC
        protected override void onDestroy()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            Pixelfactor.IP.UI.PassengersScreen.set_CurrentUnit(this, 0);
            Pixelfactor.IP.UI.PassengersScreen.set_DockUnit(this, 0); // tail call
            return;
        }

        // RVA: 0x20A47E8 Offset: 0x20A47E8
        protected override void refresh()
        {
            if ((*(0x3B0B919) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20A4844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.ClearActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.Refresh()));
            *(0x3B0B919) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20A4844:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_20A4864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_20A4864:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A495C;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_20A4990;
            }
            if (MEM8(this.currentUnit + 0x30) == 0) goto L_20A495C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x20 = this.currentUnit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
                goto L_20A48A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x20 = this.currentUnit;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            L_20A48A0:
            Pixelfactor.IP.Engine.PassengerManager.RemoveInvalidOrExpiredPassengerGroupsAtUnit(x20);
            if (this.currentUnit == 0) goto L_20A4990;
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.currentUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                x21 = t2;
                goto L_20A48D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            x21 = t2;
            L_20A48D8:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_20A4920;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_20A4990;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.currentUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_20A4914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_20A4914:
            Pixelfactor.IP.Engine.PassengerManager.RemoveInvalidOrExpiredPassengerGroupsAtUnit(x20);
            L_20A4920:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A4990;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList);
            Pixelfactor.IP.UI.PassengersScreen.DiscoverPassengerGroupDestinations(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshFreespaceLabel(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshPickupButton(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshEjectButton(this);
            goto L_20A4974;
            L_20A495C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A4990;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(this.ItemList);
            L_20A4974:
            t5 = UnityEngine.Time.get_time();
            this.lastRefreshTime = t5;
            return;
            L_20A4990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A4CA4 Offset: 0x20A4CA4
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.PassengersScreen.DiscoverPassengerGroupDestinations(this);
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastRefreshTime + ?)) goto L_20A4CE8;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_20A4CE8:
            return;
        }

        // RVA: 0x20A4994 Offset: 0x20A4994
        private void DiscoverPassengerGroupDestinations()
        {
            if ((*(0x3B0B91A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20A4A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_ActiveItems()));
            *(0x3B0B91A) = 1;
            L_20A4A08:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.ItemList == 0) goto L_20A4B28;
            if (MEM64(this.ItemList + 0x40) == 0) {
                x0 = MEM64(this.ItemList + 0x40);
                goto L_20A4B28;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ItemList + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            x23 = 0x3b06000;
            x24 = 1;
            L_20A4A64:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A4AF8;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_20A4A64;
            }
            t3 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(0x3b0b000);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A4A64;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20A4A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = 0x3b0b000;
            L_20A4A9C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20A4AB0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x24;
            L_20A4AB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20A4AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20A4AC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A4B1C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_20A4B20;
            }
            if (MEM64(t4 + 0xA0) == 0) {
                x0 = MEM64(t4 + 0xA0);
                goto L_20A4B24;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t4 + 0xA0), MEM64(x20 + 0x20), 1);
            x0 = t5;
            goto L_20A4A64;
            L_20A4AF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20A4B04:
            return;
            L_20A4B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A4B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A4B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A4B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A4B4C;
            L_20A4B4C:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A4B80;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20A4B04;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20A4B80:
            x20 = 0;
            goto L_20A4B8C;
            L_20A4B8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20A4BA4;
            _Unwind_Resume(x19);
            L_20A4BA4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A4BB0 Offset: 0x20A4BB0
        private void RefreshFreespaceLabel()
        {
            if ((*(0x3B0B91B) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_20A4BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            *(0x3B0B91B) = 1;
            L_20A4BEC:
            if (this.currentUnit == 0) goto L_20A4CA0;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_20A4CA0;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCount(MEM64(this.currentUnit + 0x88));
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.currentUnit == 0) goto L_20A4CA0;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_20A4CA0;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(this.currentUnit + 0x88));
            local_8 = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("{0} / {1}" /* string literal */, x0, x0);
            if (this.FreeSpaceLabel == 0) {
                x0 = t3;
                goto L_20A4CA0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.FreeSpaceLabel) + 0x5E8))(this.FreeSpaceLabel, t3, MEM64(MEM64(this.FreeSpaceLabel) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_20A4CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A4CF0 Offset: 0x20A4CF0
        private void EjectButton_Activated()
        {
            if ((*(0x3B0B91C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A4D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<AudioSource>()));
            *(0x3B0B91C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A4D70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.dockUnit;
                goto L_20A4D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.dockUnit;
            L_20A4D84:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
                goto L_20A4E28;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A501C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_20A501C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t2 + 0x40);
                x21 = this.dockUnit;
                x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
                goto L_20A4DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t2 + 0x40);
            x21 = this.dockUnit;
            x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            L_20A4DD0:
            t3 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t3 & 1) == 0) goto L_20A4E28;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A501C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (this.ItemList == 0) {
                x0 = t4;
                goto L_20A501C;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t5 == 0) {
                x0 = t5;
                goto L_20A501C;
            }
            if (t4 == 0) {
                x0 = t5;
                goto L_20A501C;
            }
            Pixelfactor.IP.Engine.PassengerGroup.set_CurrentUnit(t4, MEM64(t5 + 0x40));
            goto L_20A4FF8;
            L_20A4E28:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A501C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_20A501C;
            }
            if (this.ItemList == 0) {
                x0 = t6;
                goto L_20A501C;
            }
            t7 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t7 == 0) {
                x0 = t7;
                goto L_20A501C;
            }
            Pixelfactor.IP.Engine.PassengerGroup.SafeDestroy(t7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.dockUnit;
                x23 = MEM32(t6 + 0x3C);
                goto L_20A4E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.dockUnit;
            x23 = MEM32(t6 + 0x3C);
            L_20A4E74:
            t8 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t8 & 1) == 0) goto L_20A4F90;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_20A501C;
            }
            Pixelfactor.IP.Engine.Unit.PlayEjectCargoAudioSource(this.currentUnit);
            t9 = UnityEngine.Random.get_value();
            if (t9 >= 0) goto L_20A4F90;
            if (x23 < 1) goto L_20A4F90;
            f8 = ?;
            f9 = ?;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<AudioSource>()));
            x25 = 0x3b07000;
            x26 = 1;
            L_20A4ED4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A4EE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A4EE4:
            if (MEM8(x25 + 0xB16) != 0) goto L_20A4EF8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = x26;
            L_20A4EF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A4F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A4F0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20A501C;
            t10 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xE0), 0);
            if (t10 == 0) {
                x0 = t10;
                goto L_20A501C;
            }
            t11 = UnityEngine.Component.get_transform(t10);
            if (this.currentUnit == 0) {
                x0 = t11;
                goto L_20A501C;
            }
            t12 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t12 == 0) {
                x0 = t12;
                goto L_20A501C;
            }
            t13 = UnityEngine.Transform.get_position(t12);
            if (t11 == 0) {
                x0 = t13;
                goto L_20A501C;
            }
            UnityEngine.Transform.set_position(t11, 0);
            UnityEngine.Random.Range(0, x1);
            UnityEngine.AudioSource.PlayDelayed(t10, 0);
            if (x23 != 1) {
                x23 = (x23 - 1);
                goto L_20A4ED4;
            }
            L_20A4F90:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_20A4FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.currentUnit;
            L_20A4FAC:
            t14 = Pixelfactor.IP.Engine.UnitExtensions.GetActiveFleetOrder(x20);
            if (t14 == 0) goto L_20A4FF8;
            if (MEM8(MEM64(t14) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder) + 0x12C)) goto L_20A4FF8;
            if (MEM64((MEM64(MEM64(t14) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder)) goto L_20A4FF8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder.ValidateAndClearIfInvalid(t14);
            L_20A4FF8:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_20A501C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5020 Offset: 0x20A5020
        public void SetWaypointToItem(PassengerGroup item)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A5058;
            }
            if (item == 0) {
                x0 = t1;
                goto L_20A5058;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_20A5058;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToUnit(MEM64(t1 + 0x4B0), MEM64(item + 0x20), 1, 1); // tail call
            return;
            L_20A5058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A505C Offset: 0x20A505C
        private void ItemList_SelectedItemChanged(ScrollList<PassengerGroup> sender, PassengerGroup oldItem, PassengerGroup newItem)
        {
            Pixelfactor.IP.UI.PassengersScreen.RefreshSelectedItemActive(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshPickupButton(this);
            Pixelfactor.IP.UI.PassengersScreen.RefreshEjectButton(this); // tail call
            return;
        }

        // RVA: 0x20A44DC Offset: 0x20A44DC
        private void RefreshSelectedItemActive()
        {
            if ((*(0x3B0B91D) & 1) != 0) {
                x19 = this;
                goto L_20A4514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            *(0x3B0B91D) = 1;
            L_20A4514:
            if (this.SelectedItemRoot == 0) {
                x0 = this.SelectedItemRoot;
                goto L_20A461C;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.SelectedItemRoot);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20A461C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t2;
                goto L_20A461C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 != 0 ? 1 : 0));
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A461C;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) goto L_20A4600;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A461C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_20A461C;
            }
            t5 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(t4);
            if ((t5 & 1) == 0) goto L_20A4600;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A461C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_20A461C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t6 + 0x20);
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
                goto L_20A45C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t6 + 0x20);
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            L_20A45C4:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_20A4600;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A461C;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t8 == 0) {
                x0 = t8;
                goto L_20A461C;
            }
            if (this.PassengerUnitContextButton == 0) {
                x0 = t8;
                goto L_20A461C;
            }
            goto L_20A460C;
            L_20A4600:
            if (MEM64(x19 + 0xB8) == 0) {
                x0 = MEM64(x19 + 0xB8);
                goto L_20A461C;
            }
            L_20A460C:
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(MEM64(x19 + 0xB8), 0); // tail call
            return;
            L_20A461C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A507C Offset: 0x20A507C
        private void PickupButton_Activated()
        {
            if ((*(0x3B0B91E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20A50D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("Player has no owned ship" /* string literal */);
            *(0x3B0B91E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20A50D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_20A50E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentUnit;
            L_20A50E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A5150;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A5194;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            t3 = Pixelfactor.IP.UI.PassengersScreen.TryPickupPassengers(this);
            if ((t3 & 1) == 0) goto L_20A5188;
            Pixelfactor.IP.UI.PassengersScreen.SetWaypointToItem(this, t2);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20A5194;
            }
            Pixelfactor.IP.UI.DockUI.NavigateToInitialScreen(t4); // tail call
            return;
            L_20A5150:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Player has no owned ship" /* string literal */);
                goto L_20A5170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Player has no owned ship" /* string literal */);
            L_20A5170:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_20A5188:
            return;
            L_20A5194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5198 Offset: 0x20A5198
        private bool TryPickupPassengers()
        {
            if ((*(0x3B0B91F) & 1) != 0) {
                x19 = this;
                goto L_20A51E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("Passengers cannot be picked up. Insufficient Space" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Passengers cannot be picked up. Passenger Module not installed on current ship" /* string literal */);
            *(0x3B0B91F) = 1;
            L_20A51E8:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A534C;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A5330;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A534C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_20A534C;
            }
            t3 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(t2);
            if ((t3 & 1) == 0) goto L_20A532C;
            if (this.currentUnit == 0) {
                x0 = t3;
                goto L_20A534C;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = t3;
                goto L_20A534C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x138);
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
                goto L_20A5250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x138);
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            L_20A5250:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20A52CC;
            if (this.currentUnit == 0) {
                x0 = t4;
                goto L_20A534C;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_20A534C;
            }
            if (MEM64(MEM64(this.currentUnit + 0x88) + 0x138) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_20A534C;
            }
            if (MEM64(MEM64(MEM64(this.currentUnit + 0x88) + 0x138) + 0x50) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_20A534C;
            }
            if (MEM32(MEM64(MEM64(MEM64(this.currentUnit + 0x88) + 0x138) + 0x50) + 0x88) < 1) goto L_20A52CC;
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_FreePassengerSpace(MEM64(this.currentUnit + 0x88));
            if (this.ItemList == 0) {
                x0 = t5;
                goto L_20A534C;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t6 == 0) {
                x0 = t6;
                goto L_20A534C;
            }
            if (t5 >= MEM32(t6 + 0x3C)) goto L_20A533C;
            x8 = &slot("Passengers cannot be picked up. Insufficient Space" /* string literal */);
            goto L_20A52D4;
            L_20A52CC:
            x8 = &slot("Passengers cannot be picked up. Passenger Module not installed on current ship" /* string literal */);
            L_20A52D4:
            if (*(0x3B067FC) != 0) {
                x19 = MEM64(x8);
                goto L_20A52F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = MEM64(x8);
            L_20A52F8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_20A534C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 1, 0, 0x202);
            L_20A532C:
            x0 = 0;
            L_20A5330:
            return x0;
            L_20A533C:
            Pixelfactor.IP.UI.PassengersScreen.PickupPassengers(x19);
            x0 = 1;
            goto L_20A5330;
            L_20A534C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5350 Offset: 0x20A5350
        private void PickupPassengers()
        {
            if ((*(0x3B0B920) & 1) != 0) {
                x19 = this;
                goto L_20A53A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("{0} passengers added" /* string literal */);
            *(0x3B0B920) = 1;
            L_20A53A4:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A54E4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A54E4;
            }
            local_c = MEM32(t1 + 0x3C);
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("{0} passengers added" /* string literal */, x0);
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x20 = t2;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
                goto L_20A541C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t2;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            L_20A541C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20A54E4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_20A54E4;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x20, 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A5468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A5468:
            if (*(0x3B067FB) != 0) goto L_20A5488;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A5488:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20A549C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20A549C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A54E4;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A54E4;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x198) == 0) {
                x0 = t3;
                goto L_20A54E4;
            }
            Pixelfactor.IP.Engine.PassengerManager.PickupPassengers(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x198), t3, this.currentUnit);
            return;
            L_20A54E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A4620 Offset: 0x20A4620
        private void RefreshPickupButton()
        {
            if ((*(0x3B0B921) & 1) != 0) {
                x20 = this;
                goto L_20A464C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            *(0x3B0B921) = 1;
            L_20A464C:
            if (this.PickupButton == 0) {
                x0 = this.PickupButton;
                goto L_20A46E4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PickupButton);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20A46E4;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                x19 = t1;
                goto L_20A46C8;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20A46E4;
            }
            t4 = Pixelfactor.IP.UI.DockUI.CanUnitTrade(t3, this.currentUnit);
            if ((t4 & 1) == 0) {
                x19 = t1;
                goto L_20A46C4;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A46E4;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t5 == 0) {
                x0 = t5;
                goto L_20A46E4;
            }
            t6 = Pixelfactor.IP.Engine.PassengerGroup.get_IsWaitingForPickup(t5);
            if (t1 != 0) {
                x0 = t6;
                x19 = t1;
                goto L_20A46CC;
            }
            x0 = t6;
            goto L_20A46E4;
            L_20A46C4:
            x0 = 0;
            L_20A46C8:
            if (x19 == 0) goto L_20A46E4;
            L_20A46CC:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_20A46E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A46E8 Offset: 0x20A46E8
        private void RefreshEjectButton()
        {
            if ((*(0x3B0B922) & 1) != 0) {
                x20 = this;
                goto L_20A4720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.get_FirstSelectedItem()));
            *(0x3B0B922) = 1;
            L_20A4720:
            if (this.EjectButton == 0) {
                x0 = this.EjectButton;
                goto L_20A47B8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EjectButton);
            if (this.ItemList == 0) {
                x0 = t1;
                goto L_20A47B8;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t2 == 0) {
                x0 = t2;
                x19 = t1;
                goto L_20A479C;
            }
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_20A47B8;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.ItemList);
            if (t3 == 0) {
                x0 = t3;
                goto L_20A47B8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.currentUnit;
                x21 = MEM64(t3 + 0x18);
                goto L_20A478C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = this.currentUnit;
            x21 = MEM64(t3 + 0x18);
            L_20A478C:
            t4 = UnityEngine.Object.op_Equality(x21, x20);
            x0 = t4;
            L_20A479C:
            if (x19 == 0) goto L_20A47B8;
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_20A47B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A56D4 Offset: 0x20A56D4
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
