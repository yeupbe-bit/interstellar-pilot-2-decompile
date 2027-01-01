// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 178
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MessageUI : EngineScreen
    {
        // ---- Fields ----
        public UnitContextButton SenderContextButton; // 0xB8
        public UnitContextButton SubjectContextButton; // 0xC0
        public static PlayerActiveMessage ShowMessage; // 0x0
        public Button DeleteMessageButton; // 0xC8
        public PlayerActiveMessage Message; // 0xD0
        public Text MessageFromLabel; // 0xD8
        public TextMeshProUGUI MessageSubjectLabel; // 0xE0
        public MessagesUI MessagesUI; // 0xE8
        public Text MessageTextLabel; // 0xF0
        public Text MessageToLabel; // 0xF8
        public Text DateLabel; // 0x100
        public Button NextMessageButton; // 0x108
        public Button PreviousMessageButton; // 0x110
        public Button TargetSenderButton; // 0x118
        public Button TargetSubjectButton; // 0x120
        public Button ViewSenderButton; // 0x128
        public Button ViewSubjectButton; // 0x130

        // ---- Methods ----

        // RVA: 0x1F8CBB4 Offset: 0x1F8CBB4
        protected override void awake()
        {
            if ((*(0x3B0B017) & 1) != 0) {
                x19 = this;
                goto L_1F8CC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.DeleteMessageButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.NextMessageButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.PreviousMessageButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.TargetSenderButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.TargetSubjectButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.ViewSenderButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessageUI.ViewSubjectButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B017) = 1;
            L_1F8CC44:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.TargetSenderButton == 0) goto L_1F8CEB4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.TargetSenderButton_Activated()));
            if (MEM64(this.TargetSenderButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TargetSenderButton + 0xF8), x0);
            if (this.TargetSubjectButton == 0) goto L_1F8CEB4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.TargetSubjectButton_Activated()));
            if (MEM64(this.TargetSubjectButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.TargetSubjectButton + 0xF8), x0);
            if (this.ViewSenderButton == 0) goto L_1F8CEB4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.ViewSenderButton_Activated()));
            if (MEM64(this.ViewSenderButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewSenderButton + 0xF8), x0);
            if (this.ViewSubjectButton == 0) goto L_1F8CEB4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.ViewSubjectButton_Activated()));
            if (MEM64(this.ViewSubjectButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewSubjectButton + 0xF8), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.NextMessageButton;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F8CD94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.NextMessageButton;
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F8CD94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8CDF0;
            if (this.NextMessageButton == 0) {
                x0 = t1;
                goto L_1F8CEB4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.NextMessageButton_Activated()));
            if (MEM64(this.NextMessageButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.NextMessageButton + 0xF8), x0);
            L_1F8CDF0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.PreviousMessageButton;
                goto L_1F8CE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.PreviousMessageButton;
            L_1F8CE04:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F8CE60;
            }
            if (this.PreviousMessageButton == 0) {
                x0 = t2;
                goto L_1F8CEB4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.PreviousMessageButton_Activated()));
            if (MEM64(this.PreviousMessageButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.PreviousMessageButton + 0xF8), x0);
            L_1F8CE60:
            if (this.DeleteMessageButton == 0) goto L_1F8CEB4;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessageUI.DeleteMessageButton_Activated()));
            if (MEM64(this.DeleteMessageButton + 0xF8) == 0) goto L_1F8CEB4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteMessageButton + 0xF8), x0); // tail call
            return;
            L_1F8CEB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8CEB8 Offset: 0x1F8CEB8
        protected override void refresh()
        {
            if ((*(0x3B0B018) & 1) != 0) {
                x19 = this;
                goto L_1F8CEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B018) = 1;
            L_1F8CEE8:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.MessageUI.CheckNewItem(this);
            if (this.Message == 0) goto L_1F8D180;
            t1 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFriendlyToText(this.Message);
            if (this.MessageToLabel == 0) {
                x0 = t1;
                goto L_1F8D190;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.MessageToLabel) + 0x5E8))(this.MessageToLabel, t1, MEM64(MEM64(this.MessageToLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.Message == 0) {
                x0 = this.Message;
                goto L_1F8D190;
            }
            t3 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetMessageText(this.Message);
            if (this.MessageTextLabel == 0) {
                x0 = t3;
                goto L_1F8D190;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.MessageTextLabel) + 0x5E8))(this.MessageTextLabel, t3, MEM64(MEM64(this.MessageTextLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.Message == 0) {
                x0 = this.Message;
                goto L_1F8D190;
            }
            t5 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFriendlyFromText(this.Message);
            if (this.MessageFromLabel == 0) {
                x0 = t5;
                goto L_1F8D190;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.MessageFromLabel) + 0x5E8))(this.MessageFromLabel, t5, MEM64(MEM64(this.MessageFromLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.Message == 0) {
                x0 = this.Message;
                goto L_1F8D190;
            }
            t7 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFriendlySubjectText(this.Message);
            if (this.MessageSubjectLabel == 0) {
                x0 = t7;
                goto L_1F8D190;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.MessageSubjectLabel) + 0x558))(this.MessageSubjectLabel, t7, MEM64(MEM64(this.MessageSubjectLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.TargetSenderButton == 0) {
                x0 = this.TargetSenderButton;
                goto L_1F8D190;
            }
            t9 = UnityEngine.Component.get_gameObject(this.TargetSenderButton);
            t10 = Pixelfactor.IP.UI.MessageUI.CanTargetSender(this);
            if (t9 == 0) {
                x0 = t10;
                goto L_1F8D190;
            }
            UnityEngine.GameObject.SetActive(t9, (t10 & 1));
            if (this.TargetSubjectButton == 0) {
                x0 = this.TargetSubjectButton;
                goto L_1F8D190;
            }
            t11 = UnityEngine.Component.get_gameObject(this.TargetSubjectButton);
            t12 = Pixelfactor.IP.UI.MessageUI.CanTargetSubject(this);
            if (t11 == 0) {
                x0 = t12;
                goto L_1F8D190;
            }
            UnityEngine.GameObject.SetActive(t11, (t12 & 1));
            if (this.ViewSenderButton == 0) {
                x0 = this.ViewSenderButton;
                goto L_1F8D190;
            }
            t13 = UnityEngine.Component.get_gameObject(this.ViewSenderButton);
            t14 = Pixelfactor.IP.UI.MessageUI.CanViewSender(this);
            if (t13 == 0) {
                x0 = t14;
                goto L_1F8D190;
            }
            UnityEngine.GameObject.SetActive(t13, (t14 & 1));
            if (this.ViewSubjectButton == 0) {
                x0 = this.ViewSubjectButton;
                goto L_1F8D190;
            }
            t15 = UnityEngine.Component.get_gameObject(this.ViewSubjectButton);
            t16 = Pixelfactor.IP.UI.MessageUI.CanViewSubject(this);
            if (t15 == 0) {
                x0 = t16;
                goto L_1F8D190;
            }
            UnityEngine.GameObject.SetActive(t15, (t16 & 1));
            if (this.Message == 0) goto L_1F8D190;
            if (this.SenderContextButton == 0) {
                x0 = this.SenderContextButton;
                goto L_1F8D190;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(this.SenderContextButton, MEM64(this.Message + 0x40));
            if (this.Message == 0) goto L_1F8D190;
            if (this.SubjectContextButton == 0) {
                x0 = this.SubjectContextButton;
                goto L_1F8D190;
            }
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(this.SubjectContextButton, MEM64(this.Message + 0x68));
            if (this.DeleteMessageButton == 0) {
                x0 = this.DeleteMessageButton;
                goto L_1F8D190;
            }
            t17 = UnityEngine.Component.get_gameObject(this.DeleteMessageButton);
            if (this.Message == 0) {
                x0 = t17;
                goto L_1F8D190;
            }
            if (t17 == 0) {
                x0 = t17;
                goto L_1F8D190;
            }
            UnityEngine.GameObject.SetActive(t17, MEM8(this.Message + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.DateLabel;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8D0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.DateLabel;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8D0F8:
            if (*(0x3B067FB) != 0) goto L_1F8D118;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8D118:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8D12C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8D12C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8D190;
            if (this.Message == 0) goto L_1F8D190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1F8D190;
            }
            t18 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetFormattedGameWorldDateAndAgeFromRealElapsedSeconds(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), 0);
            if (x20 == 0) {
                x0 = t18;
                goto L_1F8D190;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t18, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.Message == 0) {
                x0 = t19;
                goto L_1F8D190;
            }
            MEM8(this.Message + 0x38) = 1;
            L_1F8D180:
            return;
            L_1F8D190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D480 Offset: 0x1F8D480
        protected override void update()
        {
            if ((*(0x3B0B019) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F8D4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B019) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F8D4C4:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.MessageUI.CheckNewItem(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.MessagesUI;
                goto L_1F8D4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.MessagesUI;
            L_1F8D4EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8D530;
            if (this.MessagesUI == 0) {
                x0 = this.MessagesUI;
                goto L_1F8D610;
            }
            t2 = UnityEngine.Component.get_gameObject(this.MessagesUI);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F8D610;
            }
            t3 = UnityEngine.GameObject.get_activeInHierarchy(t2);
            if ((t3 & 1) != 0) goto L_1F8D530;
            if (this.MessagesUI == 0) {
                x0 = this.MessagesUI;
                goto L_1F8D610;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this.MessagesUI);
            L_1F8D530:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.MessagesUI;
                goto L_1F8D544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.MessagesUI;
            L_1F8D544:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F8D578;
            if (this.MessagesUI == 0) {
                x0 = this.MessagesUI;
                goto L_1F8D610;
            }
            t5 = Pixelfactor.IP.UI.MessagesUI.get_ActiveItems(this.MessagesUI);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F8D610;
            }
            x20 = (MEM32(t5 + 0x18) > 1 ? 1 : 0);
            goto L_1F8D57C;
            L_1F8D578:
            x20 = 0;
            L_1F8D57C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.NextMessageButton;
                goto L_1F8D590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.NextMessageButton;
            L_1F8D590:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1F8D5B8;
            if (this.NextMessageButton == 0) {
                x0 = this.NextMessageButton;
                goto L_1F8D610;
            }
            UnityEngine.UI.Selectable.set_interactable(this.NextMessageButton, x20);
            L_1F8D5B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.PreviousMessageButton;
                goto L_1F8D5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.PreviousMessageButton;
            L_1F8D5CC:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F8D600;
            if (this.PreviousMessageButton == 0) {
                x0 = this.PreviousMessageButton;
                goto L_1F8D610;
            }
            UnityEngine.UI.Selectable.set_interactable(this.PreviousMessageButton, x20); // tail call
            return;
            L_1F8D600:
            return;
            L_1F8D610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D614 Offset: 0x1F8D614
        private void DeleteMessageButton_Activated()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8D64C;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1F8D64C;
            }
            Pixelfactor.IP.Engine.GamePlayer.RemoveMessage(MEM64(t1 + 0x4B0), this.Message);
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
            L_1F8D64C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D650 Offset: 0x1F8D650
        private void PreviousMessageButton_Activated()
        {
        }

        // RVA: 0x1F8D6FC Offset: 0x1F8D6FC
        private void NextMessageButton_Activated()
        {
            Pixelfactor.IP.UI.MessageUI.SwitchMessage(this, x1); // tail call
            return;
        }

        // RVA: 0x1F8D654 Offset: 0x1F8D654
        private void SwitchMessage(int change)
        {
            if ((*(0x3B0B01A) & 1) != 0) {
                x1 = change;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F8D688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B01A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F8D688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MessagesUI;
                goto L_1F8D69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MessagesUI;
            L_1F8D69C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8D6EC;
            if (this.MessagesUI == 0) {
                x0 = this.MessagesUI;
                goto L_1F8D6F8;
            }
            t2 = Pixelfactor.IP.UI.MessagesUI.SwitchItem(this.MessagesUI, this.Message, -1);
            this.Message = t2;
            IL2CPP_WRITE_BARRIER((this + 0xd0), t2);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1F8D6EC:
            return;
            L_1F8D6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D700 Offset: 0x1F8D700
        private void TargetSubjectButton_Activated()
        {
            if ((*(0x3B0B01B) & 1) != 0) {
                x19 = this;
                goto L_1F8D738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B01B) = 1;
            L_1F8D738:
            t1 = Pixelfactor.IP.UI.MessageUI.CanTargetSubject(this);
            if ((t1 & 1) == 0) goto L_1F8D840;
            if (this.Message == 0) {
                x0 = t1;
                goto L_1F8D88C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Message + 0x68);
                goto L_1F8D768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Message + 0x68);
            L_1F8D768:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8D84C;
            if (this.Message == 0) {
                x0 = t2;
                goto L_1F8D88C;
            }
            if (MEM64(this.Message + 0x68) == 0) {
                x0 = t2;
                goto L_1F8D88C;
            }
            if (MEM8(MEM64(this.Message + 0x68) + 0x30) == 0) goto L_1F8D84C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8D7AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8D7AC:
            if (*(0x3B067FB) != 0) goto L_1F8D7CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8D7CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8D7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8D7E0:
            if (this.Message == 0) goto L_1F8D88C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8D88C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.IsUnitDiscoveredByLocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(this.Message + 0x68));
            if ((t3 & 1) == 0) goto L_1F8D84C;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F8D88C;
            }
            if (this.Message == 0) {
                x0 = t4;
                goto L_1F8D88C;
            }
            if (MEM64(t4 + 0x4B0) == 0) {
                x0 = MEM64(t4 + 0x4B0);
                goto L_1F8D88C;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToUnit(MEM64(t4 + 0x4B0), MEM64(this.Message + 0x68), 1, 1); // tail call
            return;
            L_1F8D840:
            return;
            L_1F8D84C:
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F8D88C;
            }
            if (this.Message == 0) {
                x0 = t5;
                goto L_1F8D88C;
            }
            if (MEM64(t5 + 0x4B0) == 0) {
                x0 = MEM64(t5 + 0x4B0);
                goto L_1F8D88C;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToSectorPosition(MEM64(t5 + 0x4B0), MEM64(this.Message + 0x70), 0, 0); // tail call
            return;
            L_1F8D88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D890 Offset: 0x1F8D890
        private void TargetSenderButton_Activated()
        {
            if ((*(0x3B0B01C) & 1) != 0) {
                x19 = this;
                goto L_1F8D8C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B01C) = 1;
            L_1F8D8C8:
            t1 = Pixelfactor.IP.UI.MessageUI.CanTargetSender(this);
            if ((t1 & 1) == 0) goto L_1F8D9D0;
            if (this.Message == 0) {
                x0 = t1;
                goto L_1F8DA1C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Message + 0x40);
                goto L_1F8D8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Message + 0x40);
            L_1F8D8F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8D9DC;
            if (this.Message == 0) {
                x0 = t2;
                goto L_1F8DA1C;
            }
            if (MEM64(this.Message + 0x40) == 0) {
                x0 = t2;
                goto L_1F8DA1C;
            }
            if (MEM8(MEM64(this.Message + 0x40) + 0x30) == 0) goto L_1F8D9DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8D93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8D93C:
            if (*(0x3B067FB) != 0) goto L_1F8D95C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8D95C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8D970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8D970:
            if (this.Message == 0) goto L_1F8DA1C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8DA1C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.IsUnitDiscoveredByLocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(this.Message + 0x40));
            if ((t3 & 1) == 0) goto L_1F8D9DC;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F8DA1C;
            }
            if (this.Message == 0) {
                x0 = t4;
                goto L_1F8DA1C;
            }
            if (MEM64(t4 + 0x4B0) == 0) {
                x0 = MEM64(t4 + 0x4B0);
                goto L_1F8DA1C;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToUnit(MEM64(t4 + 0x4B0), MEM64(this.Message + 0x40), 1, 1); // tail call
            return;
            L_1F8D9D0:
            return;
            L_1F8D9DC:
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F8DA1C;
            }
            if (this.Message == 0) {
                x0 = t5;
                goto L_1F8DA1C;
            }
            if (MEM64(t5 + 0x4B0) == 0) {
                x0 = MEM64(t5 + 0x4B0);
                goto L_1F8DA1C;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToSectorPosition(MEM64(t5 + 0x4B0), MEM64(this.Message + 0x48), 0, 0); // tail call
            return;
            L_1F8DA1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8DA20 Offset: 0x1F8DA20
        private void ViewSubjectButton_Activated()
        {
            if ((*(0x3B0B01D) & 1) != 0) {
                x19 = this;
                goto L_1F8DA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B01D) = 1;
            L_1F8DA4C:
            t1 = Pixelfactor.IP.UI.MessageUI.CanViewSubject(this);
            if ((t1 & 1) == 0) goto L_1F8DB04;
            if (this.Message == 0) {
                x0 = t1;
                goto L_1F8DBA4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Message + 0x68);
                goto L_1F8DA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Message + 0x68);
            L_1F8DA7C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F8DB10;
            }
            if (this.Message == 0) {
                x0 = t2;
                goto L_1F8DBA4;
            }
            if (MEM64(this.Message + 0x68) == 0) {
                x0 = t2;
                goto L_1F8DBA4;
            }
            if (MEM8(MEM64(this.Message + 0x68) + 0x30) == 0) {
                x0 = t2;
                goto L_1F8DB10;
            }
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1F8DAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8DAC8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8DBA4;
            if (this.Message == 0) goto L_1F8DBA4;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenForUnitRespectingIntel(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.Message + 0x68), MEM64(this.Message + 0x70), x3); // tail call
            return;
            L_1F8DB04:
            return;
            L_1F8DB10:
            if (*(0x3B067FC) != 0) goto L_1F8DB30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8DB30:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8DBA4;
            if (this.Message == 0) goto L_1F8DBA4;
            if (MEM64(this.Message + 0x70) == 0) goto L_1F8DBA4;
            t3 = UnityEngine.Component.get_transform(MEM64(this.Message + 0x70));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8DBA4;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.Message == 0) {
                x0 = t4;
                goto L_1F8DBA4;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenShowingWorldPosition(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.Message + 0x70), x2); // tail call
            return;
            L_1F8DBA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8E0E4 Offset: 0x1F8E0E4
        private void ViewSenderButton_Activated()
        {
            if ((*(0x3B0B01E) & 1) != 0) {
                x19 = this;
                goto L_1F8E110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B01E) = 1;
            L_1F8E110:
            t1 = Pixelfactor.IP.UI.MessageUI.CanViewSender(this);
            if ((t1 & 1) == 0) goto L_1F8E1C8;
            if (this.Message == 0) {
                x0 = t1;
                goto L_1F8E268;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Message + 0x40);
                goto L_1F8E140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Message + 0x40);
            L_1F8E140:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F8E1D4;
            }
            if (this.Message == 0) {
                x0 = t2;
                goto L_1F8E268;
            }
            if (MEM64(this.Message + 0x40) == 0) {
                x0 = t2;
                goto L_1F8E268;
            }
            if (MEM8(MEM64(this.Message + 0x40) + 0x30) == 0) {
                x0 = t2;
                goto L_1F8E1D4;
            }
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_1F8E18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8E18C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8E268;
            if (this.Message == 0) goto L_1F8E268;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenForUnitRespectingIntel(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.Message + 0x40), MEM64(this.Message + 0x48), x3); // tail call
            return;
            L_1F8E1C8:
            return;
            L_1F8E1D4:
            if (*(0x3B067FC) != 0) goto L_1F8E1F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F8E1F4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F8E268;
            if (this.Message == 0) goto L_1F8E268;
            if (MEM64(this.Message + 0x48) == 0) goto L_1F8E268;
            t3 = UnityEngine.Component.get_transform(MEM64(this.Message + 0x48));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8E268;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.Message == 0) {
                x0 = t4;
                goto L_1F8E268;
            }
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenShowingWorldPosition(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.Message + 0x48), x2); // tail call
            return;
            L_1F8E268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D350 Offset: 0x1F8D350
        public bool CanViewSender()
        {
            if ((*(0x3B0B01F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F8D37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B01F) = 1;
            L_1F8D37C:
            if (this.Message == 0) goto L_1F8D3B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.Message + 0x48);
                goto L_1F8D3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.Message + 0x48);
            L_1F8D3A0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F8D3B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D220 Offset: 0x1F8D220
        public bool CanTargetSender()
        {
            if ((*(0x3B0B020) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F8D24C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B020) = 1;
            L_1F8D24C:
            if (this.Message == 0) goto L_1F8D288;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.Message + 0x48);
                goto L_1F8D270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.Message + 0x48);
            L_1F8D270:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F8D288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D3BC Offset: 0x1F8D3BC
        public bool CanViewSubject()
        {
            if ((*(0x3B0B021) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F8D3E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B021) = 1;
            L_1F8D3E8:
            if (this.Message == 0) goto L_1F8D47C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Message + 0x68);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8D40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Message + 0x68);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8D40C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.Message;
                goto L_1F8D42C;
            }
            if (this.Message != 0) {
                x8 = this.Message;
                goto L_1F8D450;
            }
            x0 = t1;
            goto L_1F8D47C;
            L_1F8D42C:
            if (x8 == 0) goto L_1F8D47C;
            if (MEM64(x8 + 0x68) == 0) goto L_1F8D47C;
            if (MEM8(MEM64(x8 + 0x68) + 0x30) == 0) goto L_1F8D450;
            return 0;
            L_1F8D450:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x8 + 0x70);
                goto L_1F8D464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x8 + 0x70);
            L_1F8D464:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F8D47C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D28C Offset: 0x1F8D28C
        public bool CanTargetSubject()
        {
            if ((*(0x3B0B022) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F8D2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B022) = 1;
            L_1F8D2B8:
            if (this.Message == 0) goto L_1F8D34C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Message + 0x68);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8D2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Message + 0x68);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8D2DC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.Message;
                goto L_1F8D2FC;
            }
            if (this.Message != 0) {
                x8 = this.Message;
                goto L_1F8D320;
            }
            x0 = t1;
            goto L_1F8D34C;
            L_1F8D2FC:
            if (x8 == 0) goto L_1F8D34C;
            if (MEM64(x8 + 0x68) == 0) goto L_1F8D34C;
            if (MEM8(MEM64(x8 + 0x68) + 0x30) == 0) goto L_1F8D320;
            return 0;
            L_1F8D320:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x8 + 0x70);
                goto L_1F8D334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x8 + 0x70);
            L_1F8D334:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F8D34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8D194 Offset: 0x1F8D194
        private void CheckNewItem()
        {
            if ((*(0x3B0B023) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.MessageUI));
                goto L_1F8D1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MessageUI));
            *(0x3B0B023) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.MessageUI));
            L_1F8D1C8:
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_1F8D214;
            this.Message = MEM64(MEM64(MEM64(x20) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0xD0), MEM64(MEM64(MEM64(x20) + 0xB8)));
            MEM64(MEM64(MEM64(x20) + 0xB8)) = 0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1F8D214:
            return;
        }

        // RVA: 0x1F8E26C Offset: 0x1F8E26C
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
