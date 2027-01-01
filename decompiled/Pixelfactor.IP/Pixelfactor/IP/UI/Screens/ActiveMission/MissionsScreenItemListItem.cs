// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ActiveMission
// TypeDefIndex: 875
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ActiveMission
{
    public class MissionsScreenItemListItem : ScrollListItem<Mission>
    {
        // ---- Fields ----
        public Text FactionLabel; // 0x38
        public Graphic GuidanceActiveGraphic; // 0x40
        public TextMeshProUGUI TitleLabel; // 0x48
        public Text RewardLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x1EADAEC Offset: 0x1EADAEC
        public override void Refresh()
        {
            if ((*(0x3B0A747) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.Refresh()));
                goto L_1EADB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionsScreenItemList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("[Failed] {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Completed] {0}" /* string literal */);
            *(0x3B0A747) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.Refresh()));
            L_1EADB6C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x20) == 0) {
                x20 = MEM64(this + 0x20);
                goto L_1EADBB4;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.MissionsScreenItemList) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.UI.MissionsScreenItemList);
                x20 = MEM64(this + 0x20);
                goto L_1EADDF4;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.MissionsScreenItemList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.MissionsScreenItemList)) {
                x1 = typeof(Pixelfactor.IP.UI.MissionsScreenItemList);
                x20 = MEM64(this + 0x20);
                goto L_1EADDF4;
            }
            x1 = typeof(Pixelfactor.IP.UI.MissionsScreenItemList);
            x20 = MEM64(this + 0x20);
            L_1EADBB4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this + 0x18);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EADBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this + 0x18);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EADBD0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EADC88;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EADDF0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x268))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1EADC88;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EADDF0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x208))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_1EADDF0;
            }
            if (MEM8(MEM64(this + 0x18) + 0x54) == 0) {
                x1 = t3;
                goto L_1EADC98;
            }
            if (MEM8(MEM64(this + 0x18) + 0x2C) == 0) {
                x1 = t3;
                x21 = this.TitleLabel;
                goto L_1EADCD4;
            }
            t4 = System.String.Format("[Completed] {0}" /* string literal */, t3);
            if (this.TitleLabel == 0) {
                x0 = t4;
                goto L_1EADDF0;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.TitleLabel) + 0x558))(this.TitleLabel, t4, MEM64(MEM64(this.TitleLabel) + 0x560), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t5;
                goto L_1EADDF0;
            }
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_1EADDF0;
            }
            x0 = this.TitleLabel;
            x8 = MEM64(this.TitleLabel);
            goto L_1EADD24;
            L_1EADC88:
            return;
            L_1EADC98:
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_1EADDF0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.TitleLabel) + 0x558))(this.TitleLabel, x1, MEM64(MEM64(this.TitleLabel) + 0x560), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1EADDF0;
            }
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_1EADDF0;
            }
            x0 = this.TitleLabel;
            x8 = MEM64(this.TitleLabel);
            goto L_1EADD24;
            L_1EADCD4:
            t7 = System.String.Format("[Failed] {0}" /* string literal */, x1);
            if (x21 == 0) {
                x0 = t7;
                goto L_1EADDF0;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x558))(x21, t7, MEM64(MEM64(x21) + 0x560), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t8;
                goto L_1EADDF0;
            }
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_1EADDF0;
            }
            x0 = this.TitleLabel;
            x8 = MEM64(this.TitleLabel);
            L_1EADD24:
            t9 = INDIRECT_CALL(MEM64(x8 + 0x2A8))(x0, MEM64(x8 + 0x2B0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionsScreenItemListItem.RefreshRewardLabel(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EADDF0;
            }
            t10 = Pixelfactor.IP.Engine.Mission.IsGuidanceActive(MEM64(this + 0x18));
            if (this.GuidanceActiveGraphic == 0) {
                x0 = t10;
                x20 = this.GuidanceActiveGraphic;
                goto L_1EADDF0;
            }
            UnityEngine.Behaviour.set_enabled(this.GuidanceActiveGraphic, (t10 & 1));
            if (MEM64(this + 0x18) == 0) {
                x20 = this.GuidanceActiveGraphic;
                goto L_1EADDF0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FactionLabel;
                x21 = MEM64(MEM64(this + 0x18) + 0x40);
                goto L_1EADD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FactionLabel;
            x21 = MEM64(MEM64(this + 0x18) + 0x40);
            L_1EADD80:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1EADDB8;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t11;
                goto L_1EADDF0;
            }
            if (MEM64(MEM64(this + 0x18) + 0x40) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x40);
                goto L_1EADDF0;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(this + 0x18) + 0x40));
            if (x20 != 0) goto L_1EADDD0;
            x0 = t12;
            x1 = t12;
            goto L_1EADDF0;
            L_1EADDB8:
            if (x20 == 0) {
                x1 = MEM64(MEM64(typeof(string) + 0xB8));
                goto L_1EADDF0;
            }
            L_1EADDD0:
            goto MEM64(MEM64(x20) + 0x5E8); // indirect jump / switch
            L_1EADDF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EADDF4:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1EADDFC Offset: 0x1EADDFC
        private void RefreshRewardLabel()
        {
            if ((*(0x3B0A748) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EADE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A748) = 1;
            L_1EADE34:
            if (MEM64(this + 0x18) == 0) goto L_1EADEEC;
            if (MEM8(MEM64(this + 0x18) + 0x54) == 0) {
                x8 = &slot(typeof(string));
                x9 = MEM64(this + 0x18);
                goto L_1EADE70;
            }
            if (this.RewardLabel == 0) {
                x0 = this.RewardLabel;
                goto L_1EADEEC;
            }
            goto L_1EADEE0;
            L_1EADE70:
            if (MEM32(x9 + 0x58) < 1) {
                x19 = this.RewardLabel;
                goto L_1EADEC0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.RewardLabel;
                x20 = MEM32(x9 + 0x58);
                goto L_1EADE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.RewardLabel;
            x20 = MEM32(x9 + 0x58);
            L_1EADE98:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t1;
                goto L_1EADEEC;
            }
            goto L_1EADEDC;
            L_1EADEC0:
            if (x19 == 0) goto L_1EADEEC;
            L_1EADEDC:
            L_1EADEE0:
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1EADEEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EADEF0 Offset: 0x1EADEF0
        protected override void OnButtonClick()
        {
            if ((*(0x3B0A749) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.OnButtonClick()));
                goto L_1EADF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionsScreenItemList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.OnButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT("The mission has been aborted" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Expecting parent list to be of type MissionListUI. Actual: " /* string literal */);
            *(0x3B0A749) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>.OnButtonClick()));
            L_1EADF70:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this);
            if (MEM64(this + 0x20) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EADFAC;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.UI.MissionsScreenItemList) + 0x12C)) {
                x10 = MEM64(MEM64(this + 0x20));
                x11 = MEM8(typeof(Pixelfactor.IP.UI.MissionsScreenItemList) + 0x12C);
                x21 = &slot(typeof(UnityEngine.Object));
                x8 = MEM64(this + 0x20);
                x9 = typeof(Pixelfactor.IP.UI.MissionsScreenItemList);
                goto L_1EADFB4;
            }
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EADFAC:
            x20 = 0;
            goto L_1EADFC8;
            L_1EADFB4:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1EADFC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EADFD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EADFD8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EAE084;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1EAE000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_1EAE000:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EAE0B4;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EAE164;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x268))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1EAE0B4;
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                goto L_1EAE050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EAE050:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EAE164;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowActiveMissionScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this + 0x18)); // tail call
            return;
            L_1EAE084:
            if (x20 == 0) {
                x21 = "Expecting parent list to be of type MissionListUI. Actual: " /* string literal */;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1EAE120;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t4;
            x21 = "Expecting parent list to be of type MissionListUI. Actual: " /* string literal */;
            x22 = &slot(typeof(UnityEngine.Debug));
            goto L_1EAE124;
            L_1EAE0B4:
            if (*(0x3B067FC) != 0) goto L_1EAE0D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EAE0D4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1EAE164;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "The mission has been aborted" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1EAE120:
            x1 = 0;
            L_1EAE124:
            t5 = System.String.Concat(x21, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_1EAE148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_1EAE148:
            UnityEngine.Debug.LogError(x20, x19); // tail call
            return;
            L_1EAE164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAE168 Offset: 0x1EAE168
        public void .ctor()
        {
            if ((*(0x3B0A74A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>..ctor()));
                goto L_1EAE19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>..ctor()));
            *(0x3B0A74A) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Mission>..ctor()));
            L_1EAE19C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
