// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2217
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class DialogStage : MonoBehaviour, ICommsStage
    {
        // ---- Fields ----
        public bool ChangeDialogEntry; // 0x18
        private DialogBase dialog; // 0x20
        public DialogStage NewDialogEntry; // 0x28
        public DialogStage NextDialogStage; // 0x30
        public int NumTimesShown; // 0x38
        public int UniqueId; // 0x3C
        private DialogStage.FinishedShowingHandler FinishedShowing; // 0x40
        private ICommsMessage message; // 0x48
        private List<DialogOption> dialogOptions; // 0x50
        private List<DialogMessage> dialogMessages; // 0x58

        // ---- Methods ----

        // RVA: 0x2136BE0 Offset: 0x2136BE0
        public void add_FinishedShowing(DialogStage.FinishedShowingHandler value)
        {
            if ((*(0x3B0BE64) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2136C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            *(0x3B0BE64) = 1;
            L_2136C14:
            x20 = (this + 0x40);
            x21 = this.FinishedShowing;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            L_2136C20:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2136C48;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2136C74;
            }
            x8 = t1;
            L_2136C48:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2136C20;
            }
            return;
            L_2136C74:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2136C7C Offset: 0x2136C7C
        public void remove_FinishedShowing(DialogStage.FinishedShowingHandler value)
        {
            if ((*(0x3B0BE65) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2136CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            *(0x3B0BE65) = 1;
            L_2136CB0:
            x20 = (this + 0x40);
            x21 = this.FinishedShowing;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.FinishedShowingHandler));
            L_2136CBC:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2136CE4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2136D10;
            }
            x8 = t1;
            L_2136CE4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2136CBC;
            }
            return;
            L_2136D10:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2136D18 Offset: 0x2136D18
        public List<DialogOption> get_DialogOptions()
        {
            return this.dialogOptions;
        }

        // RVA: 0x2136D20 Offset: 0x2136D20
        public List<DialogMessage> get_DialogMessages()
        {
            return this.dialogMessages;
        }

        // RVA: 0x2136D28 Offset: 0x2136D28
        public DialogBase get_Dialog()
        {
            return this.dialog;
        }

        // RVA: 0x2136D30 Offset: 0x2136D30
        public ICommsMessage get_Message()
        {
            return this.message;
        }

        // RVA: 0x2136D38 Offset: 0x2136D38
        public ICommsHandler get_Handler()
        {
            return this.dialog;
        }

        // RVA: 0x21362AC Offset: 0x21362AC
        public void Init(DialogBase dialog)
        {
            if ((*(0x3B0BE66) & 1) != 0) {
                x19 = this;
                x20 = dialog;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2136318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogOption>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogMessage>.Clear()));
            *(0x3B0BE66) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2136318:
            this.dialog = dialog;
            IL2CPP_WRITE_BARRIER((this + 0x20), dialog);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2136338;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2136338:
            if (*(0x3B067FB) != 0) goto L_2136358;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2136358:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213636C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213636C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_213655C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_213655C;
            }
            Pixelfactor.IP.Engine.WorldBase.RegisterDialogStage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), this);
            if (this.dialogOptions == 0) goto L_213655C;
            MEM32(this.dialogOptions + 0x18) = 0;
            MEM32(this.dialogOptions + 0x1C) = (MEM32(this.dialogOptions + 0x1C) + 1);
            if (MEM32(this.dialogOptions + 0x18) < 1) {
                x2 = MEM32(this.dialogOptions + 0x18);
                goto L_21363B8;
            }
            System.Array.Clear(MEM64(this.dialogOptions + 0x10), 0, MEM32(this.dialogOptions + 0x18));
            L_21363B8:
            t1 = Pixelfactor.IP.Engine.Comms.DialogStage.FindAllOptions(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_213655C;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x0 = t1;
                goto L_2136478;
            }
            x0 = t1;
            x20 = t1;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<DialogOption>.Add()));
            x8 = MEM32(t1 + 0x18);
            L_21363E0:
            if (x22 >= x8) goto L_2136560;
            if (this.dialogOptions == 0) {
                x0 = this.dialogOptions;
                goto L_213655C;
            }
            MEM32(this.dialogOptions + 0x1C) = (MEM32(this.dialogOptions + 0x1C) + 1);
            if (MEM64(this.dialogOptions + 0x10) == 0) {
                x0 = this.dialogOptions;
                goto L_213655C;
            }
            if (MEM64(this.dialogOptions + 0x18) >= MEM32(MEM64(this.dialogOptions + 0x10) + 0x18)) {
                x0 = this.dialogOptions;
                x21 = MEM64((x20 + x22) + 0x20);
                x9 = MEM64(x23);
                goto L_2136444;
            }
            MEM32(this.dialogOptions + 0x18) = (MEM64(this.dialogOptions + 0x18) + 1);
            MEM64((MEM64(this.dialogOptions + 0x10) + MEM64(this.dialogOptions + 0x18)) + 0x20) = MEM64((x20 + x22) + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this.dialogOptions + 0x10) + MEM64(this.dialogOptions + 0x18)) + 0x20), MEM64((x20 + x22) + 0x20));
            if (MEM64((x20 + x22) + 0x20) != 0) {
                x21 = MEM64((x20 + x22) + 0x20);
                goto L_213645C;
            }
            goto L_213655C;
            L_2136444:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            if (x21 == 0) goto L_213655C;
            L_213645C:
            Pixelfactor.IP.Engine.Comms.DialogOption.Init(x21, this);
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21363E0;
            }
            L_2136478:
            if (this.dialogMessages == 0) goto L_213655C;
            MEM32(this.dialogMessages + 0x18) = 0;
            MEM32(this.dialogMessages + 0x1C) = (MEM32(this.dialogMessages + 0x1C) + 1);
            if (MEM32(this.dialogMessages + 0x18) < 1) {
                x2 = MEM32(this.dialogMessages + 0x18);
                goto L_21364A4;
            }
            System.Array.Clear(MEM64(this.dialogMessages + 0x10), 0, MEM32(this.dialogMessages + 0x18));
            L_21364A4:
            t2 = Pixelfactor.IP.Engine.Comms.DialogStage.FindAllMessages(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_213655C;
            }
            if (MEM64(t2 + 0x18) < 1) goto L_213654C;
            x0 = t2;
            x20 = t2;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<DialogMessage>.Add()));
            x23 = (t2 + 0x20);
            x8 = (MEM64(t2 + 0x18) & 0xffffffff);
            L_21364D4:
            if (x21 >= x8) goto L_2136560;
            if (this.dialogMessages == 0) {
                x0 = this.dialogMessages;
                goto L_213655C;
            }
            MEM32(this.dialogMessages + 0x1C) = (MEM32(this.dialogMessages + 0x1C) + 1);
            if (MEM64(this.dialogMessages + 0x10) == 0) {
                x0 = this.dialogMessages;
                x1 = MEM64(x23[x21]);
                goto L_213655C;
            }
            if (MEM64(this.dialogMessages + 0x18) >= MEM32(MEM64(this.dialogMessages + 0x10) + 0x18)) {
                x0 = this.dialogMessages;
                x1 = MEM64(x23[x21]);
                x9 = MEM64(x22);
                goto L_213652C;
            }
            MEM32(this.dialogMessages + 0x18) = (MEM64(this.dialogMessages + 0x18) + 1);
            MEM64((MEM64(this.dialogMessages + 0x10) + MEM64(this.dialogMessages + 0x18)) + 0x20) = MEM64(x23[x21]);
            IL2CPP_WRITE_BARRIER(((MEM64(this.dialogMessages + 0x10) + MEM64(this.dialogMessages + 0x18)) + 0x20), MEM64(x23[x21]));
            goto L_213653C;
            L_213652C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_213653C:
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21364D4;
            }
            L_213654C:
            return;
            L_213655C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2136560:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2136DD0 Offset: 0x2136DD0
        public DialogMessage GetRandomMessage()
        {
            if ((*(0x3B0BE67) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.<>c));
                goto L_2136E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<DialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<DialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<DialogMessage, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.DialogStage.<>c.<GetRandomMessage>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.<>c));
            *(0x3B0BE67) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.DialogStage.<>c));
            L_2136E38:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = this.dialogMessages;
                goto L_2136E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = this.dialogMessages;
            L_2136E50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2136EB8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<DialogMessage, bool>));
                goto L_2136E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<DialogMessage, bool>));
            L_2136E74:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2136EEC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Comms.DialogStage.<>c.<GetRandomMessage>b__24_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2136EB8:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x0); // tail call
            L_2136EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2136D88 Offset: 0x2136D88
        public DialogMessage[] FindAllMessages()
        {
            if ((*(0x3B0BE68) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogMessage>()));
                goto L_2136DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogMessage>()));
            *(0x3B0BE68) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogMessage>()));
            L_2136DBC:
            return UnityEngine.Component.GetComponentsInChildren<object>(this); // tail call
        }

        // RVA: 0x2136D40 Offset: 0x2136D40
        public DialogOption[] FindAllOptions()
        {
            if ((*(0x3B0BE69) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogOption>()));
                goto L_2136D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogOption>()));
            *(0x3B0BE69) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogOption>()));
            L_2136D74:
            return UnityEngine.Component.GetComponentsInChildren<object>(this); // tail call
        }

        // RVA: 0x2136EF0 Offset: 0x2136EF0
        public void Finish(ICommsController commsController)
        {
            if ((*(0x3B0BE6A) & 1) != 0) {
                x0 = this;
                x1 = commsController;
                x19 = commsController;
                x20 = this;
                goto L_2136F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BE6A) = 1;
            L_2136F20:
            if (this.FinishedShowing == 0) goto L_2136F3C;
            t1 = INDIRECT_CALL(MEM64(this.FinishedShowing + 0x18))(MEM64(this.FinishedShowing + 0x40), this, MEM64(this.FinishedShowing + 0x28), x3, x4, x5, x6, x7);
            x0 = t1;
            L_2136F3C:
            if (commsController == 0) goto L_2136FB0;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = this.NextDialogStage;
                goto L_2136F7C;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = this.NextDialogStage;
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2136F64:
            if (MEM64(x10 - 0x8) == x1) goto L_2136F8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2136F64;
            }
            L_2136F7C:
            il2cpp_helper_0xB00148(commsController);
            goto L_2136F98;
            L_2136F8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2136F98:
            goto MEM64(x0); // indirect jump / switch
            L_2136FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2136FB4 Offset: 0x2136FB4
        public IEnumerable<ICommsStageOption> GetOptions()
        {
            if ((*(0x3B0BE6B) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogOption>()));
                goto L_2136FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogOption>()));
            *(0x3B0BE6B) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogOption>()));
            L_2136FE8:
            return UnityEngine.Component.GetComponentsInChildren<object>(this); // tail call
        }

        // RVA: 0x2136FFC Offset: 0x2136FFC
        public void SetVisible(bool visible)
        {
            return;
        }

        // RVA: 0x2137000 Offset: 0x2137000
        public void Show(ICommsController commsController)
        {
            t1 = Pixelfactor.IP.Engine.Comms.DialogStage.GetRandomMessage(this);
            this.message = t1;
            IL2CPP_WRITE_BARRIER((this + 0x48), t1);
            MEM32((this + 0x48) - 0x10) = (MEM32((this + 0x48) - 0x10) + 1);
            if (MEM8((this + 0x48) - 0x30) == 0) goto L_2137054;
            if (this.dialog == 0) {
                x0 = this.dialog;
                goto L_2137060;
            }
            MEM64(this.dialog + 0x28) = this.NewDialogEntry;
            IL2CPP_WRITE_BARRIER((this.dialog + 0x28), this.NewDialogEntry); // tail call
            return;
            L_2137054:
            return;
            L_2137060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2137064 Offset: 0x2137064
        internal void AutoNameGameObject()
        {
            if ((*(0x3B0BE6C) & 1) != 0) {
                x19 = this;
                x20 = &slot("DialogStage_{0}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_21370B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("DialogStage_{0}" /* string literal */);
            *(0x3B0BE6C) = 1;
            x20 = &slot("DialogStage_{0}" /* string literal */);
            x21 = &slot(typeof(int));
            L_21370B0:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            UnityEngine.Object.set_name(this, t1);
            return;
        }

        // RVA: 0x21370F8 Offset: 0x21370F8
        public void .ctor()
        {
            if ((*(0x3B0BE6D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<DialogOption>));
                goto L_2137150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DialogMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DialogOption>));
            *(0x3B0BE6D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<DialogOption>));
            L_2137150:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21371CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.dialogOptions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<DialogMessage>));
            if (x0 == 0) goto L_21371CC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.dialogMessages = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21371CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
