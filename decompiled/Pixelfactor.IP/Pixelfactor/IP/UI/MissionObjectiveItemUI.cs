// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 185
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissionObjectiveItemUI : ScrollListItem<MissionObjective>
    {
        // ---- Fields ----
        public Graphic CompletedToggleGraphic; // 0x38
        public Text DescriptionLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x1F8FB9C Offset: 0x1F8FB9C
        public override void Refresh()
        {
            if ((*(0x3B0B033) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>.Refresh()));
                goto L_1F8FC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT("[Optional] {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Failed] {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Completed] {0}" /* string literal */);
            *(0x3B0B033) = 1;
            x20 = 0x3b0b000;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>.Refresh()));
            L_1F8FC1C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1F8FED4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x50);
                goto L_1F8FC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x50);
            L_1F8FC4C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F8FDA0;
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1F8FED4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x50) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x50);
                goto L_1F8FED4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x50)) + 0x268))(MEM64(MEM64(this + 0x18) + 0x50), MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x50)) + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1F8FDA0;
            if (MEM64(this + 0x20) == 0) {
                x20 = MEM64(this + 0x20);
                goto L_1F8FCC0;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.UI.MissionObjectivesGrid);
                x20 = MEM64(this + 0x20);
                goto L_1F8FED8;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.MissionObjectivesGrid)) {
                x1 = typeof(Pixelfactor.IP.UI.MissionObjectivesGrid);
                x20 = MEM64(this + 0x20);
                goto L_1F8FED8;
            }
            x1 = typeof(Pixelfactor.IP.UI.MissionObjectivesGrid);
            x20 = MEM64(this + 0x20);
            L_1F8FCC0:
            if (this.CompletedToggleGraphic == 0) {
                x0 = this.CompletedToggleGraphic;
                goto L_1F8FED4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.CompletedToggleGraphic);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_1F8FED4;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8FED4;
            }
            UnityEngine.GameObject.SetActive(t3, MEM8(MEM64(this + 0x18) + 0x48));
            if (MEM64(this + 0x18) == 0) {
                x1 = MEM64(this + 0x18);
                goto L_1F8FED4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x50) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x50);
                x1 = MEM64(this + 0x18);
                goto L_1F8FED4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x50)) + 0x238))(MEM64(MEM64(this + 0x18) + 0x50), MEM64(this + 0x18), MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x50)) + 0x240), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1F8FED4;
            }
            if (MEM8(MEM64(this + 0x18) + 0x48) == 0) {
                x0 = t4;
                x21 = t4;
                goto L_1F8FDB0;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F8FED4;
            }
            if (MEM8(MEM64(this + 0x18) + 0x5D) == 0) {
                x0 = this.CompletedToggleGraphic;
                x21 = t4;
                goto L_1F8FE1C;
            }
            if (this.CompletedToggleGraphic == 0) {
                x0 = this.CompletedToggleGraphic;
                goto L_1F8FED4;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.CompletedToggleGraphic) + 0x2A8))(this.CompletedToggleGraphic, MEM64(MEM64(this.CompletedToggleGraphic) + 0x2B0), x2, x3, x4, x5, x6, x7);
            t6 = System.String.Format("[Completed] {0}" /* string literal */, t4);
            if (this.DescriptionLabel == 0) {
                x0 = t6;
                goto L_1F8FED4;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.DescriptionLabel) + 0x5E8))(this.DescriptionLabel, t6, MEM64(MEM64(this.DescriptionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.DescriptionLabel == 0) {
                x0 = this.DescriptionLabel;
                goto L_1F8FED4;
            }
            x8 = MEM64(this.DescriptionLabel);
            goto L_1F8FE94;
            L_1F8FDA0:
            return;
            L_1F8FDB0:
            if (x20 == 0) goto L_1F8FED4;
            if (this.DescriptionLabel == 0) {
                x0 = this.DescriptionLabel;
                goto L_1F8FED4;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.DescriptionLabel) + 0x2A8))(this.DescriptionLabel, MEM64(MEM64(this.DescriptionLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t8;
                goto L_1F8FED4;
            }
            if (MEM8(MEM64(this + 0x18) + 0x28) == 0) {
                x0 = t8;
                x19 = this.DescriptionLabel;
                goto L_1F8FEAC;
            }
            t9 = System.String.Format("[Optional] {0}" /* string literal */, x21);
            if (this.DescriptionLabel == 0) {
                x0 = t9;
                goto L_1F8FED4;
            }
            x8 = MEM64(this.DescriptionLabel);
            goto L_1F8FEBC;
            L_1F8FE1C:
            if (x0 == 0) goto L_1F8FED4;
            t10 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x2A8))(x0, MEM64(MEM64(x0) + 0x2B0), x2, x3, x4, x5, x6, x7);
            t11 = System.String.Format("[Failed] {0}" /* string literal */, x21);
            if (MEM64(x19 + 0x40) == 0) {
                x0 = t11;
                goto L_1F8FED4;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x40)) + 0x5E8))(MEM64(x19 + 0x40), t11, MEM64(MEM64(MEM64(x19 + 0x40)) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x40) == 0) {
                x0 = MEM64(x19 + 0x40);
                goto L_1F8FED4;
            }
            x8 = MEM64(MEM64(x19 + 0x40));
            L_1F8FE94:
            goto MEM64(x8 + 0x2A8); // indirect jump / switch
            L_1F8FEAC:
            if (x19 == 0) goto L_1F8FED4;
            x8 = MEM64(x19);
            L_1F8FEBC:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_1F8FED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8FED8:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1F8FEE0 Offset: 0x1F8FEE0
        public void .ctor()
        {
            if ((*(0x3B0B034) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>..ctor()));
                goto L_1F8FF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>..ctor()));
            *(0x3B0B034) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MissionObjective>..ctor()));
            L_1F8FF14:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
