// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test.EditUnit
// TypeDefIndex: 491
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test.EditUnit
{
    public class EditUnitScreen : EngineScreen
    {
        // ---- Fields ----
        public TextMeshProUGUI UnitNameLabel; // 0xB8
        private Unit unit; // 0xC0
        public Button EditUnitNameButton; // 0xC8
        public Toggle InvulnerableToggle; // 0xD0
        public Toggle AllowDestructionToggle; // 0xD8
        public TextMeshProUGUI CurrentHealthLabel; // 0xE0
        public Button EditCurrentHealthButton; // 0xE8
        public TextMeshProUGUI MaxHealthLabel; // 0xF0
        public Button EditMaxHealthButton; // 0xF8
        public Button EditMassButton; // 0x100
        public Button EditCargoCapacityButton; // 0x108
        public Button EditTurnRateButton; // 0x110
        public Button EditTurnAccelerationButton; // 0x118
        public Transform DestructableRoot; // 0x120
        public Transform ComponentsRoot; // 0x128
        public TextMeshProUGUI MassLabel; // 0x130
        public TextMeshProUGUI MaxSpeedLabel; // 0x138
        public TextMeshProUGUI IdLabel; // 0x140
        public TextMeshProUGUI OwnerLabel; // 0x148
        public TextMeshProUGUI CargoCapacityLabel; // 0x150
        public TextMeshProUGUI TurnRateLabel; // 0x158
        public TextMeshProUGUI TurnAccelerationLabel; // 0x160
        public Button EditOwnerButton; // 0x168

        // ---- Methods ----

        // RVA: 0x21AD7D8 Offset: 0x21AD7D8
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x21AD7E0 Offset: 0x21AD7E0
        public void set_Unit(Unit value)
        {
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
        }

        // RVA: 0x21AD7E8 Offset: 0x21AD7E8
        protected override void awake()
        {
            if ((*(0x3B0C2E9) & 1) != 0) {
                x19 = this;
                goto L_21AD8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.EditUnitNameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_6()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_7()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_8()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C2E9) = 1;
            L_21AD8AC:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.EditUnitNameButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.EditUnitNameButtonClick()));
            if (MEM64(this.EditUnitNameButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditUnitNameButton + 0xF8), x0);
            if (this.AllowDestructionToggle == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_0()));
            if (MEM64(this.AllowDestructionToggle + 0x110) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.AllowDestructionToggle + 0x110), x0);
            if (this.InvulnerableToggle == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_1()));
            if (MEM64(this.InvulnerableToggle + 0x110) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.InvulnerableToggle + 0x110), x0);
            if (this.EditCargoCapacityButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_2()));
            if (MEM64(this.EditCargoCapacityButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditCargoCapacityButton + 0xF8), x0);
            if (this.EditMaxHealthButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_3()));
            if (MEM64(this.EditMaxHealthButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditMaxHealthButton + 0xF8), x0);
            if (this.EditCurrentHealthButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_4()));
            if (MEM64(this.EditCurrentHealthButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditCurrentHealthButton + 0xF8), x0);
            if (this.EditMassButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_5()));
            if (MEM64(this.EditMassButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditMassButton + 0xF8), x0);
            if (this.EditTurnRateButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_6()));
            if (MEM64(this.EditTurnRateButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditTurnRateButton + 0xF8), x0);
            if (this.EditTurnAccelerationButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_7()));
            if (MEM64(this.EditTurnAccelerationButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditTurnAccelerationButton + 0xF8), x0);
            if (this.EditOwnerButton == 0) goto L_21ADBB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_8()));
            if (MEM64(this.EditOwnerButton + 0xF8) == 0) goto L_21ADBB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditOwnerButton + 0xF8), x0); // tail call
            return;
            L_21ADBB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ADBB4 Offset: 0x21ADBB4
        protected override void refresh()
        {
            if ((*(0x3B0C2EA) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21ADBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("ID: " /* string literal */);
            *(0x3B0C2EA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21ADBF8:
            local_c = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_21ADC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.unit;
            L_21ADC1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21ADDD0;
            if (this.unit == 0) {
                x0 = t1;
                goto L_21ADDE0;
            }
            local_c = MEM32(this.unit + 0xD8);
            t2 = System.Int32.ToString((sp + 12));
            t3 = System.String.Concat("ID: " /* string literal */, t2);
            if (this.IdLabel == 0) {
                x0 = t3;
                goto L_21ADDE0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.IdLabel) + 0x558))(this.IdLabel, t3, MEM64(MEM64(this.IdLabel) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshUnitNameLabel(this);
            if (this.DestructableRoot == 0) {
                x0 = this.DestructableRoot;
                goto L_21ADDE0;
            }
            t5 = UnityEngine.Component.get_gameObject(this.DestructableRoot);
            if (this.unit == 0) {
                x0 = t5;
                goto L_21ADDE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                x21 = MEM64(this.unit + 0x90);
                goto L_21ADCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            x21 = MEM64(this.unit + 0x90);
            L_21ADCC0:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t6;
                goto L_21ADDE0;
            }
            UnityEngine.GameObject.SetActive(x20, (t6 & 1));
            if (this.unit == 0) goto L_21ADDE0;
            t7 = UnityEngine.Object.op_Inequality(MEM64(this.unit + 0x90), 0);
            if ((t7 & 1) == 0) goto L_21ADD20;
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshInvulnerableToggle(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshAllowDestructionToggle(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshCurrentHealthLabel(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshMaxHealthLabel(this);
            L_21ADD20:
            if (this.ComponentsRoot == 0) {
                x0 = this.ComponentsRoot;
                goto L_21ADDE0;
            }
            t8 = UnityEngine.Component.get_gameObject(this.ComponentsRoot);
            if (this.unit == 0) {
                x0 = t8;
                goto L_21ADDE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                x21 = MEM64(this.unit + 0x88);
                goto L_21ADD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            x21 = MEM64(this.unit + 0x88);
            L_21ADD50:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t9;
                goto L_21ADDE0;
            }
            UnityEngine.GameObject.SetActive(x20, (t9 & 1));
            if (this.unit == 0) goto L_21ADDE0;
            t10 = UnityEngine.Object.op_Inequality(MEM64(this.unit + 0x88), 0);
            if ((t10 & 1) == 0) goto L_21ADDC0;
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshMassLabel(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshEditMassButton(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshMaxSpeedLabel(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshCargoCapacityLabel(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshTurnRateLabel(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshTurnAccelerationLabel(this);
            L_21ADDC0:
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshOwnerLabel(this);
            Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.RefreshEditOwnerButton(this);
            L_21ADDD0:
            return;
            L_21ADDE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE2F4 Offset: 0x21AE2F4
        private void RefreshCargoCapacityLabel()
        {
            if ((*(0x3B0C2EB) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21AE338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("N2" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C2EB) = 1;
            L_21AE338:
            if (this.unit == 0) goto L_21AE3DC;
            if (MEM64(this.unit + 0x88) == 0) goto L_21AE3DC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.CargoCapacityLabel;
                x21 = MEM64(MEM64(this.unit + 0x88) + 0xC8);
                goto L_21AE368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.CargoCapacityLabel;
            x21 = MEM64(MEM64(this.unit + 0x88) + 0xC8);
            L_21AE368:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21AE3B0;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AE3DC;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t1;
                goto L_21AE3DC;
            }
            t2 = System.Single.ToString((MEM64(this.unit + 0x88) + 0xd0), "N2" /* string literal */);
            if (x19 != 0) goto L_21AE3C0;
            x0 = t2;
            x1 = t2;
            goto L_21AE3DC;
            L_21AE3B0:
            if (x19 == 0) {
                x1 = "-" /* string literal */;
                goto L_21AE3DC;
            }
            L_21AE3C0:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_21AE3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE3E0 Offset: 0x21AE3E0
        private void RefreshTurnRateLabel()
        {
            if ((*(0x3B0C2EC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AE40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N2" /* string literal */);
            *(0x3B0C2EC) = 1;
            L_21AE40C:
            if (this.unit == 0) goto L_21AE45C;
            if (MEM64(this.unit + 0x88) == 0) goto L_21AE45C;
            t1 = System.Single.ToString((MEM64(this.unit + 0x88) + 0x1c), "N2" /* string literal */);
            if (this.TurnRateLabel == 0) {
                x0 = t1;
                goto L_21AE45C;
            }
            goto MEM64(MEM64(this.TurnRateLabel) + 0x558); // indirect jump / switch
            L_21AE45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE460 Offset: 0x21AE460
        private void RefreshTurnAccelerationLabel()
        {
            if ((*(0x3B0C2ED) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AE48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N2" /* string literal */);
            *(0x3B0C2ED) = 1;
            L_21AE48C:
            if (this.unit == 0) goto L_21AE4DC;
            if (MEM64(this.unit + 0x88) == 0) goto L_21AE4DC;
            t1 = System.Single.ToString((MEM64(this.unit + 0x88) + 0x18), "N2" /* string literal */);
            if (this.TurnAccelerationLabel == 0) {
                x0 = t1;
                goto L_21AE4DC;
            }
            goto MEM64(MEM64(this.TurnAccelerationLabel) + 0x558); // indirect jump / switch
            L_21AE4DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE5AC Offset: 0x21AE5AC
        private void RefreshEditOwnerButton()
        {
            if ((*(0x3B0C2EE) & 1) != 0) {
                x20 = this;
                goto L_21AE5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2EE) = 1;
            L_21AE5E8:
            if (this.EditOwnerButton == 0) {
                x0 = this.EditOwnerButton;
                goto L_21AE6D4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditOwnerButton);
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AE6D4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CanHaveFaction(this.unit);
            if ((t2 & 1) == 0) {
                x19 = t1;
                goto L_21AE6B0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21AE630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = this.unit;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21AE630:
            if (*(0x3B067FB) != 0) goto L_21AE650;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21AE650:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21AE664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21AE664:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21AE6D4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalPilottedUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                goto L_21AE698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            L_21AE698:
            t4 = UnityEngine.Object.op_Inequality(x20, x21);
            if (x19 != 0) {
                x0 = t4;
                goto L_21AE6B8;
            }
            x0 = t4;
            goto L_21AE6D4;
            L_21AE6B0:
            if (x19 == 0) {
                x0 = 0;
                goto L_21AE6D4;
            }
            x0 = 0;
            L_21AE6B8:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_21AE6D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE4E0 Offset: 0x21AE4E0
        private void RefreshOwnerLabel()
        {
            if ((*(0x3B0C2EF) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21AE518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C2EF) = 1;
            L_21AE518:
            if (this.unit == 0) goto L_21AE5A8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.OwnerLabel;
                x21 = MEM64(this.unit + 0xA8);
                goto L_21AE540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.OwnerLabel;
            x21 = MEM64(this.unit + 0xA8);
            L_21AE540:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21AE57C;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AE5A8;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = MEM64(this.unit + 0xA8);
                goto L_21AE5A8;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(MEM64(this.unit + 0xA8), 0);
            if (x19 != 0) goto L_21AE58C;
            x0 = t2;
            x1 = t2;
            goto L_21AE5A8;
            L_21AE57C:
            if (x19 == 0) {
                x1 = "-" /* string literal */;
                goto L_21AE5A8;
            }
            L_21AE58C:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_21AE5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE150 Offset: 0x21AE150
        private void RefreshMassLabel()
        {
            if ((*(0x3B0C2F0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AE194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("N2" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C2F0) = 1;
            L_21AE194:
            if (this.unit == 0) goto L_21AE22C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x88);
                goto L_21AE1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x88);
            L_21AE1B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = this.MassLabel;
                goto L_21AE200;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AE22C;
            }
            t2 = System.Single.ToString((this.unit + 0x38), "N2" /* string literal */);
            if (this.MassLabel == 0) {
                x0 = t2;
                goto L_21AE22C;
            }
            x20 = this.MassLabel;
            x8 = MEM64(this.MassLabel);
            goto L_21AE214;
            L_21AE200:
            if (x20 == 0) goto L_21AE22C;
            x8 = MEM64(x20);
            L_21AE214:
            goto MEM64(x8 + 0x558); // indirect jump / switch
            L_21AE22C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE230 Offset: 0x21AE230
        private void RefreshEditMassButton()
        {
            if ((*(0x3B0C2F1) & 1) != 0) {
                x19 = this;
                goto L_21AE25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2F1) = 1;
            L_21AE25C:
            if (this.EditMassButton == 0) {
                x0 = this.EditMassButton;
                goto L_21AE2C0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.EditMassButton);
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AE2C0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = MEM64(this.unit + 0x88);
                goto L_21AE294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = MEM64(this.unit + 0x88);
            L_21AE294:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_21AE2C0;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_21AE2C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE2C4 Offset: 0x21AE2C4
        private void RefreshMaxSpeedLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.GetUnitMaxSpeed(this);
            if (this.MaxSpeedLabel == 0) {
                x0 = t1;
                goto L_21AE2F0;
            }
            goto MEM64(MEM64(this.MaxSpeedLabel) + 0x558); // indirect jump / switch
            L_21AE2F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE6D8 Offset: 0x21AE6D8
        private string GetUnitMaxSpeed()
        {
            if ((*(0x3B0C2F2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AE720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("N2" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C2F2) = 1;
            L_21AE720:
            local_c = 0;
            if (this.unit == 0) goto L_21AE800;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21AE748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21AE748:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21AE7E4;
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AE800;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t1;
                goto L_21AE800;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0x88) + 0x100);
                goto L_21AE780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0x88) + 0x100);
            L_21AE780:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21AE7E4;
            if (x20 == 0) {
                x0 = t2;
                goto L_21AE800;
            }
            if (MEM64(x20 + 0x50) == 0) {
                x0 = t2;
                goto L_21AE800;
            }
            if (this.unit == 0) {
                x0 = t2;
                goto L_21AE800;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t2;
                goto L_21AE800;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(0, x1, x2);
            local_c = t3;
            t4 = System.Single.ToString((sp + 12), "N2" /* string literal */);
            x0 = t4;
            goto L_21AE7F0;
            L_21AE7E4:
            x0 = "-" /* string literal */;
            L_21AE7F0:
            return x0;
            L_21AE800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ADEC4 Offset: 0x21ADEC4
        private void RefreshCurrentHealthLabel()
        {
            if ((*(0x3B0C2F3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21ADF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} ({1})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:P0}" /* string literal */);
            *(0x3B0C2F3) = 1;
            L_21ADF1C:
            if (this.unit == 0) goto L_21AE09C;
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = MEM64(this.unit + 0x90);
                goto L_21AE09C;
            }
            t1 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(this.unit + 0x90));
            local_c = (t1 >= 0 ? min(t1, ?) : 0);
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0:P0}" /* string literal */, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = ?;
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(typeof(float));
                goto L_21ADF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = ?;
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(float));
            L_21ADF9C:
            if (*(0x3B067FB) != 0) goto L_21ADFBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21ADFBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21ADFD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21ADFD0:
            if (this.unit == 0) goto L_21AE09C;
            if (MEM64(this.unit + 0x90) == 0) goto L_21AE09C;
            t3 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(this.unit + 0x90));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21AE09C;
            Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            t4 = Pixelfactor.IP.UnityRichTextHelper.Color(x20, 0);
            if (this.unit == 0) {
                x0 = t4;
                goto L_21AE09C;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t4;
                goto L_21AE09C;
            }
            local_8 = MEM32(MEM64(this.unit + 0x90) + 0x38);
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t5 = System.String.Format("{0:N0} ({1})" /* string literal */, x0, t4);
            if (this.CurrentHealthLabel == 0) {
                x0 = t5;
                goto L_21AE09C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.CurrentHealthLabel) + 0x558))(this.CurrentHealthLabel, t5, MEM64(MEM64(this.CurrentHealthLabel) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21AE09C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE0A0 Offset: 0x21AE0A0
        private void RefreshMaxHealthLabel()
        {
            if ((*(0x3B0C2F4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AE0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0}" /* string literal */);
            *(0x3B0C2F4) = 1;
            L_21AE0D8:
            if (this.unit == 0) goto L_21AE14C;
            if (MEM64(this.unit + 0x90) == 0) goto L_21AE14C;
            local_c = MEM32(MEM64(this.unit + 0x90) + 0x3C);
            il2cpp_helper_0xB0EA88(typeof(float));
            t1 = System.String.Format("{0:N0}" /* string literal */, x0);
            if (this.MaxHealthLabel == 0) {
                x0 = t1;
                goto L_21AE14C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.MaxHealthLabel) + 0x558))(this.MaxHealthLabel, t1, MEM64(MEM64(this.MaxHealthLabel) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21AE14C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ADE94 Offset: 0x21ADE94
        private void RefreshAllowDestructionToggle()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_21ADEC0;
            }
            if (MEM64(this.unit + 0x90) == 0) goto L_21ADEC0;
            if (this.AllowDestructionToggle == 0) {
                x0 = this.AllowDestructionToggle;
                goto L_21ADEC0;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(this.AllowDestructionToggle, MEM8(MEM64(this.unit + 0x90) + 0x18)); // tail call
            return;
            L_21ADEC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ADE64 Offset: 0x21ADE64
        private void RefreshInvulnerableToggle()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_21ADE90;
            }
            if (MEM64(this.unit + 0x90) == 0) goto L_21ADE90;
            if (this.InvulnerableToggle == 0) {
                x0 = this.InvulnerableToggle;
                goto L_21ADE90;
            }
            UnityEngine.UI.Toggle.SetIsOnWithoutNotify(this.InvulnerableToggle, MEM8(MEM64(this.unit + 0x90) + 0x2C)); // tail call
            return;
            L_21ADE90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21ADDE4 Offset: 0x21ADDE4
        private void RefreshUnitNameLabel()
        {
            if ((*(0x3B0C2F5) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x20 = this;
                goto L_21ADE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C2F5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21ADE18:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.UnitNameLabel;
                x20 = this.unit;
                goto L_21ADE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.UnitNameLabel;
            x20 = this.unit;
            L_21ADE2C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_21ADE60;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_21ADE60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE804 Offset: 0x21AE804
        private void EditUnitNameButtonClick()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AE830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AE830:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AE864;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameUnitScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.unit, 0); // tail call
            return;
            L_21AE864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AE868 Offset: 0x21AE868
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_21AE894;
            }
            return;
            L_21AE894:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21AE8A8 Offset: 0x21AE8A8
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x21AE8B0 Offset: 0x21AE8B0
        private void <awake>b__26_0(bool value)
        {
            if (this.unit == 0) {
                x0 = this;
                x1 = value;
                goto L_21AE8D4;
            }
            if (MEM64(this.unit + 0x90) == 0) goto L_21AE8D4;
            MEM8(MEM64(this.unit + 0x90) + 0x18) = (value & 1);
            return;
            L_21AE8D4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21AE8D8 Offset: 0x21AE8D8
        private void <awake>b__26_1(bool value)
        {
            if (this.unit == 0) {
                x0 = this;
                x1 = value;
                goto L_21AE8FC;
            }
            if (MEM64(this.unit + 0x90) == 0) goto L_21AE8FC;
            MEM8(MEM64(this.unit + 0x90) + 0x2C) = (value & 1);
            return;
            L_21AE8FC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21AE900 Offset: 0x21AE900
        private void <awake>b__26_2()
        {
            if ((*(0x3B0C2F6) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21AE980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EnterNumberScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_9()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c.<awake>b__26_10()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Enter cargo capacity..." /* string literal */);
            *(0x3B0C2F6) = 1;
            L_21AE980:
            if (*(0x3B067FC) != 0) goto L_21AE9A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AE9A0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AEB34;
            if (this.unit == 0) goto L_21AEB34;
            if (MEM64(this.unit + 0x88) == 0) goto L_21AEB34;
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(MEM64(this.unit + 0x88) + 0xD0);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21AE9F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(MEM64(this.unit + 0x88) + 0xD0);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_21AE9F0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
                x22 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_21AEA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            x22 = &slot(methodof(System.Nullable<int>..ctor()));
            L_21AEA18:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21AEB34;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_9()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c);
                x21 = x0;
                x22 = &slot("Enter cargo capacity..." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
                goto L_21AEA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c);
            x21 = x0;
            x22 = &slot("Enter cargo capacity..." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            L_21AEA90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(x22);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21AEB00;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x22);
                x23 = &slot(typeof(System.Action<EnterNumberScreen>));
                goto L_21AEABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x20 = MEM64(x22);
            x23 = &slot(typeof(System.Action<EnterNumberScreen>));
            L_21AEABC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21AEB34;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c.<awake>b__26_10()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_21AEB00:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(x19, x22, x21, x20, x23);
            return;
            L_21AEB34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AEB38 Offset: 0x21AEB38
        private void <awake>b__26_9(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0C2F7) & 1) != 0) {
                x0 = this;
                x1 = handler;
                x19 = this;
                x2 = enteredValue;
                x20 = enteredValue;
                x21 = newValue;
                x3 = newValue;
                goto L_21AEB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0C2F7) = 1;
            L_21AEB80:
            if ((newValue & 0xff) == 0) goto L_21AEBC4;
            if ((enteredValue & 1) == 0) goto L_21AEBC4;
            if (this.unit == 0) goto L_21AEBD4;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t1;
                goto L_21AEBD4;
            }
            MEM32(MEM64(this.unit + 0x88) + 0xD0) = (float)(t1);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_21AEBC4:
            return;
            L_21AEBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AEBD8 Offset: 0x21AEBD8
        private void <awake>b__26_3()
        {
            if ((*(0x3B0C2F8) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21AEC58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EnterNumberScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_11()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c.<awake>b__26_12()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Enter max health..." /* string literal */);
            *(0x3B0C2F8) = 1;
            L_21AEC58:
            if (*(0x3B067FC) != 0) goto L_21AEC78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AEC78:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AEE0C;
            if (this.unit == 0) goto L_21AEE0C;
            if (MEM64(this.unit + 0x90) == 0) goto L_21AEE0C;
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(MEM64(this.unit + 0x90) + 0x3C);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21AECC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(MEM64(this.unit + 0x90) + 0x3C);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_21AECC8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
                x22 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_21AECF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            x22 = &slot(methodof(System.Nullable<int>..ctor()));
            L_21AECF0:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21AEE0C;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_11()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c);
                x21 = x0;
                x22 = &slot("Enter max health..." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
                goto L_21AED68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c);
            x21 = x0;
            x22 = &slot("Enter max health..." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            L_21AED68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(x22);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21AEDD8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x22);
                x23 = &slot(typeof(System.Action<EnterNumberScreen>));
                goto L_21AED94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x20 = MEM64(x22);
            x23 = &slot(typeof(System.Action<EnterNumberScreen>));
            L_21AED94:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21AEE0C;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c.<awake>b__26_12()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_21AEDD8:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(x19, x22, x21, x20, x23);
            return;
            L_21AEE0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AEE10 Offset: 0x21AEE10
        private void <awake>b__26_11(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0C2F9) & 1) != 0) {
                x0 = this;
                x1 = handler;
                x19 = this;
                x2 = enteredValue;
                x20 = enteredValue;
                x21 = newValue;
                x3 = newValue;
                goto L_21AEE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0C2F9) = 1;
            L_21AEE58:
            if ((newValue & 0xff) == 0) goto L_21AEEBC;
            if ((enteredValue & 1) == 0) goto L_21AEEBC;
            if (this.unit == 0) goto L_21AEECC;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t1;
                goto L_21AEECC;
            }
            MEM32(MEM64(this.unit + 0x90) + 0x3C) = (float)(t1);
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AEECC;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t1;
                goto L_21AEECC;
            }
            if (MEM32(MEM64(this.unit + 0x90) + 0x38) <= MEM32(MEM64(this.unit + 0x90) + 0x3C)) goto L_21AEEB0;
            MEM32(MEM64(this.unit + 0x90) + 0x38) = MEM32(MEM64(this.unit + 0x90) + 0x3C);
            L_21AEEB0:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_21AEEBC:
            return;
            L_21AEECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AEED0 Offset: 0x21AEED0
        private void <awake>b__26_4()
        {
            if ((*(0x3B0C2FA) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21AEF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<EnterNumberScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_13()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c.<awake>b__26_14()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Enter health..." /* string literal */);
            *(0x3B0C2FA) = 1;
            L_21AEF50:
            if (*(0x3B067FC) != 0) goto L_21AEF70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AEF70:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AF104;
            if (this.unit == 0) goto L_21AF104;
            if (MEM64(this.unit + 0x90) == 0) goto L_21AF104;
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(MEM64(this.unit + 0x90) + 0x38);
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21AEFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(MEM64(this.unit + 0x90) + 0x38);
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            L_21AEFC0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
                x22 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_21AEFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler));
            x22 = &slot(methodof(System.Nullable<int>..ctor()));
            L_21AEFE8:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21AF104;
            Pixelfactor.IP.UI.Screens.EnterNumber.EnterNumberScreen.EnterNumberConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_13()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c);
                x21 = x0;
                x22 = &slot("Enter health..." /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
                goto L_21AF060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c);
            x21 = x0;
            x22 = &slot("Enter health..." /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c));
            L_21AF060:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(x22);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21AF0D0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x22);
                x23 = &slot(typeof(System.Action<EnterNumberScreen>));
                goto L_21AF08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x20 = MEM64(x22);
            x23 = &slot(typeof(System.Action<EnterNumberScreen>));
            L_21AF08C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21AF104;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<>c.<awake>b__26_14()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x18), x0);
            x23 = x0;
            L_21AF0D0:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowLegacyEnterNumberScreen(x19, x22, x21, x20, x23);
            return;
            L_21AF104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF108 Offset: 0x21AF108
        private void <awake>b__26_13(EnterNumberScreen handler, bool enteredValue, Nullable<int> newValue)
        {
            local_8 = newValue;
            if ((*(0x3B0C2FB) & 1) != 0) {
                x0 = this;
                x1 = handler;
                x19 = this;
                x2 = enteredValue;
                x20 = enteredValue;
                x21 = newValue;
                x3 = newValue;
                goto L_21AF150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0C2FB) = 1;
            L_21AF150:
            if ((newValue & 0xff) == 0) goto L_21AF1A4;
            if ((enteredValue & 1) == 0) goto L_21AF1A4;
            if (this.unit == 0) goto L_21AF1B4;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t1;
                goto L_21AF1B4;
            }
            MEM32(MEM64(this.unit + 0x90) + 0x38) = (float)(t1);
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AF1B4;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t1;
                goto L_21AF1B4;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            L_21AF1A4:
            return;
            L_21AF1B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF1B8 Offset: 0x21AF1B8
        private void <awake>b__26_5()
        {
            if ((*(0x3B0C2FC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AF210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_15()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter mass..." /* string literal */);
            *(0x3B0C2FC) = 1;
            L_21AF210:
            if (*(0x3B067FC) != 0) goto L_21AF230;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AF230:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AF308;
            if (this.unit == 0) goto L_21AF308;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            local_0 = 0;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            if (x0 == 0) goto L_21AF308;
            Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_15()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEnterValueScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, 0, 0, x0, "Enter mass..." /* string literal */, 0);
            return;
            L_21AF308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF30C Offset: 0x21AF30C
        private void <awake>b__26_15(EnterValueScreen handler, bool enteredValue, string newValue)
        {
            if ((enteredValue & 1) == 0) goto L_21AF34C;
            System.Single.Parse(newValue);
            Pixelfactor.IP.Testing.UnitMassUtils.ChangeUnitMass(this.unit, 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21AF34C:
            return;
        }

        // RVA: 0x21AF350 Offset: 0x21AF350
        private void <awake>b__26_6()
        {
            if ((*(0x3B0C2FD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AF3A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_16()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter turn rate..." /* string literal */);
            *(0x3B0C2FD) = 1;
            L_21AF3A8:
            if (*(0x3B067FC) != 0) goto L_21AF3C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AF3C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AF4AC;
            if (this.unit == 0) goto L_21AF4AC;
            if (MEM64(this.unit + 0x88) == 0) goto L_21AF4AC;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            local_0 = 0;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            if (x0 == 0) goto L_21AF4AC;
            Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_16()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEnterValueScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, 0, 0, x0, "Enter turn rate..." /* string literal */, 0);
            return;
            L_21AF4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF4B0 Offset: 0x21AF4B0
        private void <awake>b__26_16(EnterValueScreen handler, bool enteredValue, string newValue)
        {
            if ((enteredValue & 1) == 0) goto L_21AF4F4;
            if (this.unit == 0) {
                x0 = this;
                x1 = handler;
                x2 = enteredValue;
                x3 = newValue;
                goto L_21AF500;
            }
            t1 = System.Single.Parse(newValue);
            if (MEM64(this.unit + 0x88) == 0) goto L_21AF500;
            MEM32(MEM64(this.unit + 0x88) + 0x1C) = t1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21AF4F4:
            return;
            L_21AF500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF504 Offset: 0x21AF504
        private void <awake>b__26_7()
        {
            if ((*(0x3B0C2FE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AF55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_17()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Enter turn acceleration..." /* string literal */);
            *(0x3B0C2FE) = 1;
            L_21AF55C:
            if (*(0x3B067FC) != 0) goto L_21AF57C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AF57C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AF660;
            if (this.unit == 0) goto L_21AF660;
            if (MEM64(this.unit + 0x88) == 0) goto L_21AF660;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            local_0 = 0;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler));
            if (x0 == 0) goto L_21AF660;
            Pixelfactor.IP.UI.Screens.EnterValue.EnterValueScreen.EnterValueConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_17()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEnterValueScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0, 0, 0, x0, "Enter turn acceleration..." /* string literal */, 0);
            return;
            L_21AF660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF664 Offset: 0x21AF664
        private void <awake>b__26_17(EnterValueScreen handler, bool enteredValue, string newValue)
        {
            if ((enteredValue & 1) == 0) goto L_21AF6A8;
            if (this.unit == 0) {
                x0 = this;
                x1 = handler;
                x2 = enteredValue;
                x3 = newValue;
                goto L_21AF6B4;
            }
            t1 = System.Single.Parse(newValue);
            if (MEM64(this.unit + 0x88) == 0) goto L_21AF6B4;
            MEM32(MEM64(this.unit + 0x88) + 0x18) = t1;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21AF6A8:
            return;
            L_21AF6B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF6B8 Offset: 0x21AF6B8
        private void <awake>b__26_8()
        {
            if ((*(0x3B0C2FF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21AF6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<FactionPickerScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_18()));
            *(0x3B0C2FF) = 1;
            L_21AF6F0:
            if (*(0x3B067FC) != 0) goto L_21AF710;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AF710:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AF774;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<FactionPickerScreen>));
            if (x0 == 0) goto L_21AF774;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_18()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFactionPickerScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_21AF774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF778 Offset: 0x21AF778
        private void <awake>b__26_18(FactionPickerScreen factionPicker)
        {
            if ((*(0x3B0C300) & 1) != 0) {
                x0 = this;
                x1 = factionPicker;
                x19 = factionPicker;
                x20 = this;
                goto L_21AF7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_19()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
            *(0x3B0C300) = 1;
            L_21AF7B4:
            if (factionPicker == 0) goto L_21AF81C;
            if (MEM64(factionPicker + 0xE0) == 0) goto L_21AF81C;
            MEM16(MEM64(factionPicker + 0xE0) + 0x28) = 0;
            Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.set_AllowNone(factionPicker, 1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler));
            if (x0 == 0) goto L_21AF81C;
            Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.FactionPickedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.EditUnit.EditUnitScreen.<awake>b__26_19()));
            Pixelfactor.IP.Screens.FactionPicker.FactionPickerScreen.add_FactionPicked(factionPicker, x0); // tail call
            return;
            L_21AF81C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AF820 Offset: 0x21AF820
        private void <awake>b__26_19(FactionPickerScreen sender, List<Faction> selectedFactions)
        {
            if ((*(0x3B0C301) & 1) != 0) {
                x19 = this;
                x2 = selectedFactions;
                x20 = selectedFactions;
                x22 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<Faction>()));
                goto L_21AF868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C301) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<Faction>()));
            L_21AF868:
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(selectedFactions);
            if (this.unit == 0) {
                x0 = t1;
                goto L_21AF958;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.unit + 0xA8);
                goto L_21AF89C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.unit + 0xA8);
            L_21AF89C:
            t2 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t2 & 1) == 0) goto L_21AF8C4;
            Pixelfactor.IP.UI.Screens.Test.ChangeFactionUtils.ChangeFaction(this.unit, x20, 0);
            L_21AF8C4:
            t3 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(this);
            if ((t3 & 1) != 0) goto L_21AF948;
            t4 = Pixelfactor.IP.UI.Screens.ScreenBase.IsInNavigationStack(this);
            if ((t4 & 1) == 0) goto L_21AF948;
            if (*(0x3B067FC) != 0) {
                x0 = t4;
                goto L_21AF904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AF904:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AF958;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_21AF958;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_21AF948:
            return;
            L_21AF958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
