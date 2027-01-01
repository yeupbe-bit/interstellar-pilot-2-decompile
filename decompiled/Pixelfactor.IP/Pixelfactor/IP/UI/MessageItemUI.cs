// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 171
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MessageItemUI : ScrollListItem<PlayerActiveMessage>
    {
        // ---- Fields ----
        public TextMeshProUGUI FromLabel; // 0x38
        public TextMeshProUGUI SubjectText; // 0x40
        public TextMeshProUGUI DateLabel; // 0x48

        // ---- Methods ----

        // RVA: 0x1F8B93C Offset: 0x1F8B93C
        public MessagesUI get_MessagesUI()
        {
            if ((*(0x3B0B004) & 1) != 0) {
                x19 = this;
                goto L_1F8B974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MessageListUI));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.get_ParentList()));
            *(0x3B0B004) = 1;
            L_1F8B974:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1F8B9C4;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.MessageListUI) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.MessageListUI);
                goto L_1F8B9C0;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.MessageListUI) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.MessageListUI)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.MessageListUI);
                goto L_1F8B9C0;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_1F8B9C0:
            il2cpp_helper_0xB0EE7C(x0);
            L_1F8B9C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8B9C8 Offset: 0x1F8B9C8
        public override void Refresh()
        {
            if ((*(0x3B0B005) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.Refresh()));
                goto L_1F8BA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.Refresh()));
            *(0x3B0B005) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.Refresh()));
            L_1F8BA0C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1F8BB5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.DateLabel;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8BA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.DateLabel;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8BA3C:
            if (*(0x3B067FB) != 0) goto L_1F8BA5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8BA5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8BA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8BA70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8BB6C;
            if (MEM64(this + 0x18) == 0) goto L_1F8BB6C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1F8BB6C;
            }
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetFormattedEngineTimeStampFromRealElapsedSeconds(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), 0);
            if (x20 == 0) {
                x0 = t1;
                goto L_1F8BB6C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t1, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F8BB6C;
            }
            t3 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFriendlyFromText(MEM64(this + 0x18));
            if (this.FromLabel == 0) {
                x0 = t3;
                goto L_1F8BB6C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.FromLabel) + 0x558))(this.FromLabel, t3, MEM64(MEM64(this.FromLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F8BB6C;
            }
            t5 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFriendlySubjectText(MEM64(this + 0x18));
            if (this.SubjectText == 0) {
                x0 = t5;
                goto L_1F8BB6C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SubjectText) + 0x558))(this.SubjectText, t5, MEM64(MEM64(this.SubjectText) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t6;
                goto L_1F8BB6C;
            }
            if (this.SubjectText == 0) {
                x0 = this.SubjectText;
                goto L_1F8BB6C;
            }
            TMPro.TMP_Text.set_fontStyle(this.SubjectText, (MEM8(MEM64(this + 0x18) + 0x38) ^ 1));
            if (this.SubjectText == 0) goto L_1F8BB6C;
            if (this.DateLabel == 0) {
                x0 = this.DateLabel;
                goto L_1F8BB6C;
            }
            TMPro.TMP_Text.set_fontStyle(this.DateLabel, MEM32(this.SubjectText + 0x250)); // tail call
            return;
            L_1F8BB5C:
            return;
            L_1F8BB6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8BB70 Offset: 0x1F8BB70
        protected override void OnButtonClick()
        {
            if ((*(0x3B0B006) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.OnButtonClick()));
                goto L_1F8BBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MessageUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<MessageUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.OnButtonClick()));
            *(0x3B0B006) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>.OnButtonClick()));
            L_1F8BBD4:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this);
            t1 = Pixelfactor.IP.UI.MessageItemUI.get_MessagesUI(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F8BC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F8BC00:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8BC94;
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.MessageUI) + 0xB8)) = MEM64(this + 0x18);
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.MessageUI) + 0xB8), MEM64(this + 0x18));
            if (*(0x3B067FC) != 0) goto L_1F8BC58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8BC58:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8BCA4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F8BCA4;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen<object>(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1F8BC94:
            return;
            L_1F8BCA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8BCA8 Offset: 0x1F8BCA8
        public void .ctor()
        {
            if ((*(0x3B0B007) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>..ctor()));
                goto L_1F8BCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>..ctor()));
            *(0x3B0B007) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PlayerActiveMessage>..ctor()));
            L_1F8BCDC:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
