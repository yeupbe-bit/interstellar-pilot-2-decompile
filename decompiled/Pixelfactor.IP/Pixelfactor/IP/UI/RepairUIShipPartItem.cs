// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 203
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class RepairUIShipPartItem : ScrollListItem<RepairItem>
    {
        // ---- Fields ----
        public Graphic ConditionGraphic; // 0x38
        public Slider ConditionSlider; // 0x40
        public Text Label; // 0x48
        public RepairUI RepairUI; // 0x50

        // ---- Methods ----

        // RVA: 0x1F99C70 Offset: 0x1F99C70
        public override void Refresh()
        {
            if ((*(0x3B0B09A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<RepairItem>.Refresh()));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F99CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<RepairItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<RepairUI>()));
            *(0x3B0B09A) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<RepairItem>.Refresh()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F99CC8:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = this.RepairUI;
                goto L_1F99CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x50);
            x21 = this.RepairUI;
            L_1F99CEC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F99D2C;
            t2 = UnityEngine.Component.get_gameObject(this);
            t3 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t2);
            this.RepairUI = t3;
            IL2CPP_WRITE_BARRIER(x20, t3);
            L_1F99D2C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.ConditionSlider;
                goto L_1F99D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.ConditionSlider;
            L_1F99D40:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F99EBC;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F99ECC;
            }
            t5 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(MEM64(x20));
            if (t5 == 0) {
                x0 = t5;
                goto L_1F99ECC;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t5);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t6;
                goto L_1F99D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t6;
            L_1F99D88:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F99EBC;
            if (MEM64(this + 0x18) == 0) {
                x0 = t7;
                goto L_1F99ECC;
            }
            if (MEM64(x20) == 0) {
                x0 = t7;
                goto L_1F99ECC;
            }
            t8 = Pixelfactor.IP.UI.RepairUI.GetComponentPartName(t7, MEM64(MEM64(this + 0x18) + 0x10));
            if (this.Label == 0) {
                x0 = t8;
                goto L_1F99ECC;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.Label) + 0x5E8))(this.Label, t8, MEM64(MEM64(this.Label) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.RepairUI == 0) {
                x0 = this.RepairUI;
                goto L_1F99ECC;
            }
            t10 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this.RepairUI);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F99ECC;
            }
            t11 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t10);
            if (MEM64(this + 0x18) == 0) {
                x0 = t11;
                goto L_1F99ECC;
            }
            Pixelfactor.IP.UI.RepairUI.GetCurrentComponentCondition(t11, t11, MEM64(MEM64(this + 0x18) + 0x10));
            if (this.ConditionSlider == 0) goto L_1F99ECC;
            t12 = INDIRECT_CALL(MEM64(MEM64(this.ConditionSlider) + 0x428))(this.ConditionSlider, MEM64(MEM64(this.ConditionSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ConditionGraphic;
                goto L_1F99E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ConditionGraphic;
            L_1F99E34:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1F99EBC;
            if (this.RepairUI == 0) {
                x0 = this.RepairUI;
                goto L_1F99ECC;
            }
            t14 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this.RepairUI);
            if (t14 == 0) {
                x0 = t14;
                goto L_1F99ECC;
            }
            t15 = Pixelfactor.IP.UI.DockUI.get_Engine(t14);
            if (this.ConditionSlider == 0) {
                x0 = t15;
                goto L_1F99ECC;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(this.ConditionSlider) + 0x418))(this.ConditionSlider, MEM64(MEM64(this.ConditionSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            if (t15 == 0) {
                x0 = t16;
                goto L_1F99ECC;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.GetHullColor(t15, 0);
            if (this.ConditionGraphic == 0) {
                x0 = t17;
                goto L_1F99ECC;
            }
            goto MEM64(MEM64(this.ConditionGraphic) + 0x2A8); // indirect jump / switch
            L_1F99EBC:
            return;
            L_1F99ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F99ED0 Offset: 0x1F99ED0
        public void .ctor()
        {
            if ((*(0x3B0B09B) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<RepairItem>..ctor()));
                goto L_1F99F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<RepairItem>..ctor()));
            *(0x3B0B09B) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<RepairItem>..ctor()));
            L_1F99F04:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
