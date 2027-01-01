// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 233
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class OrdersScreenShipItem : ScrollListItem<Unit>
    {
        // ---- Fields ----
        public CloakImageComponent CloakImageComponent; // 0x38
        public CargoUsageSlider CargoUsageSlider; // 0x40
        public UnitConditionControllerUI UnitConditionController; // 0x48
        public TextMeshProUGUI NameLabel; // 0x50
        public TextMeshProUGUI PilotNameLabel; // 0x58
        public Graphic UnderAttackGraphic; // 0x60
        public Graphic BountyGraphic; // 0x68

        // ---- Methods ----

        // RVA: 0x20A3DE0 Offset: 0x20A3DE0
        protected override void awake()
        {
            if ((*(0x3B0B911) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.awake()));
                goto L_20A3E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.awake()));
            *(0x3B0B911) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.awake()));
            L_20A3E14:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            if (this.UnderAttackGraphic == 0) {
                x0 = this.UnderAttackGraphic;
                goto L_20A3E3C;
            }
            UnityEngine.Behaviour.set_enabled(this.UnderAttackGraphic, 0); // tail call
            return;
            L_20A3E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A3E40 Offset: 0x20A3E40
        public override void Refresh()
        {
            if ((*(0x3B0B912) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
                goto L_20A3E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B912) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Refresh()));
            L_20A3E80:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A3F80;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, MEM64(this + 0x18));
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A3F80;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(this + 0x18));
            if (this.CargoUsageSlider == 0) {
                x0 = t1;
                goto L_20A3F80;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoUsageSlider, t1);
            Pixelfactor.IP.UI.OrdersScreenShipItem.RefreshNameLabel(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A3F80;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CloakComponent(MEM64(this + 0x18));
            if (this.CloakImageComponent == 0) {
                x0 = t2;
                goto L_20A3F80;
            }
            MEM64(this.CloakImageComponent + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((this.CloakImageComponent + 0x18), t2);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A3F80;
            }
            t3 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(MEM64(this + 0x18), 0);
            if (this.UnderAttackGraphic == 0) {
                x0 = t3;
                goto L_20A3F80;
            }
            UnityEngine.Behaviour.set_enabled(this.UnderAttackGraphic, (t3 & 1));
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A3F80;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                x20 = this.BountyGraphic;
                goto L_20A3F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = MEM64(this + 0x18);
            x20 = this.BountyGraphic;
            L_20A3F58:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.UnitPilotHasBounty(x19);
            if (x20 == 0) {
                x0 = t5;
                goto L_20A3F80;
            }
            UnityEngine.Behaviour.set_enabled(x20, (t5 & 1)); // tail call
            return;
            L_20A3F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A3F84 Offset: 0x20A3F84
        private void RefreshNameLabel()
        {
            if ((*(0x3B0B913) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20A3FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B913) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20A3FE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20A3FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_20A3FF4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 1);
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_20A414C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, t1, MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.NameLabel;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A4040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.NameLabel;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A4040:
            if (*(0x3B067FB) != 0) goto L_20A4060;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A4060:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A4074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A4074:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A414C;
            if (x20 == 0) goto L_20A414C;
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(MEM64(this + 0x18));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t4;
                goto L_20A40D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t4;
            L_20A40D4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x19 = this.PilotNameLabel;
                goto L_20A4114;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_20A414C;
            }
            t6 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x20);
            if (this.PilotNameLabel == 0) {
                x0 = t6;
                goto L_20A414C;
            }
            x19 = this.PilotNameLabel;
            goto L_20A4138;
            L_20A4114:
            if (x19 == 0) goto L_20A414C;
            L_20A4138:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_20A414C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A4150 Offset: 0x20A4150
        public override void Tick()
        {
            if ((*(0x3B0B914) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Tick()));
                goto L_20A4184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Tick()));
            *(0x3B0B914) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>.Tick()));
            L_20A4184:
            Pixelfactor.IP.UI.ScrollListItem<object>.Tick(this);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A41BC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.CloakImageComponent == 0) {
                x0 = this.CloakImageComponent;
                goto L_20A41BC;
            }
            Pixelfactor.IP.UI.Components.CloakImageComponent.Tick(this.CloakImageComponent); // tail call
            return;
            L_20A41BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A41C0 Offset: 0x20A41C0
        public override void CleanupOnDisable()
        {
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_20A41D8;
            }
            Pixelfactor.IP.UnitConditionControllerUI.CleanupOnDisable(this.UnitConditionController); // tail call
            return;
            L_20A41D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A41DC Offset: 0x20A41DC
        public void .ctor()
        {
            if ((*(0x3B0B915) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
                goto L_20A4210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            *(0x3B0B915) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Unit>..ctor()));
            L_20A4210:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
