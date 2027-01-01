// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2214
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class DialogOption : MonoBehaviour, ICommsStageOption
    {
        // ---- Fields ----
        public int CreditsCost; // 0x18
        private DialogStage dialogStage; // 0x20
        public DialogStage TargetDialogStage; // 0x28
        public string Text; // 0x30
        public int TimesEntered; // 0x38
        public int UniqueId; // 0x3C
        private ICommsStageOptionGroup <OptionGroup>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x2136698 Offset: 0x2136698
        public DialogStage get_DialogStage()
        {
            return this.dialogStage;
        }

        // RVA: 0x21366A0 Offset: 0x21366A0
        public DialogBase get_Dialog()
        {
            if (this.dialogStage == 0) {
                x0 = this;
                goto L_21366B8;
            }
            return MEM64(this.dialogStage + 0x20);
            L_21366B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21366BC Offset: 0x21366BC
        public string get_OptionText()
        {
            if ((*(0x3B0BE60) & 1) != 0) {
                x19 = this;
                goto L_21366F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} [Pay {1} Credits]" /* string literal */);
            *(0x3B0BE60) = 1;
            L_21366F4:
            if (this.CreditsCost < 1) goto L_2136754;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.Text;
                x20 = this.CreditsCost;
                x21 = &slot("{0} [Pay {1} Credits]" /* string literal */);
                goto L_2136724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.Text;
            x20 = this.CreditsCost;
            x21 = &slot("{0} [Pay {1} Credits]" /* string literal */);
            L_2136724:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            return System.String.Format(MEM64(x21), x19, t1); // tail call
            L_2136754:
            return MEM64(x19 + 0x30);
        }

        // RVA: 0x2136764 Offset: 0x2136764
        public int get_NumberTimesSelected()
        {
            return this.TimesEntered;
        }

        // RVA: 0x213676C Offset: 0x213676C
        public void set_NumberTimesSelected(int value)
        {
            this.TimesEntered = value;
            return;
        }

        // RVA: 0x2136774 Offset: 0x2136774
        public ICommsStageOptionGroup get_OptionGroup()
        {
            return this.<OptionGroup>k__BackingField;
        }

        // RVA: 0x213677C Offset: 0x213677C
        public void set_OptionGroup(ICommsStageOptionGroup value)
        {
            this.<OptionGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x2136784 Offset: 0x2136784
        public virtual void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = engine;
                goto L_21367AC;
            }
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_21367AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21367B0 Offset: 0x21367B0
        public virtual void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = engine;
                goto L_21367E0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), engine, x3, x4, x5, x6, x7);
            this.TimesEntered = t1;
            return;
            L_21367E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21367E4 Offset: 0x21367E4
        public void Init(DialogStage dialogStage)
        {
            if ((*(0x3B0BE61) & 1) != 0) {
                x19 = this;
                x20 = dialogStage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2136820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE61) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2136820:
            this.dialogStage = dialogStage;
            IL2CPP_WRITE_BARRIER((this + 0x20), dialogStage);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2136840;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2136840:
            if (*(0x3B067FB) != 0) goto L_2136860;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2136860:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2136874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2136874:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21368A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_21368A0;
            }
            Pixelfactor.IP.Engine.WorldBase.RegisterDialogOption(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), this); // tail call
            return;
            L_21368A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21368A4 Offset: 0x21368A4
        public void Select(ICommsController commsController)
        {
            if ((*(0x3B0BE62) & 1) != 0) {
                x1 = commsController;
                x19 = commsController;
                x20 = this;
                goto L_21368FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Execute" /* string literal */);
            *(0x3B0BE62) = 1;
            L_21368FC:
            if (this.CreditsCost < 1) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_21369E8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_2136924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_2136924:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2136940;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2136940:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2136954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2136954:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2136B00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2136B00;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t1 >= this.CreditsCost) goto L_21369E8;
            if (*(0x3B067FC) != 0) goto L_213699C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_213699C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2136B00;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Insufficient credits" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_21369E8:
            this.TimesEntered = (this.TimesEntered + 1);
            UnityEngine.Component.BroadcastMessage(this, "Execute" /* string literal */, 1);
            if (this.CreditsCost < 1) goto L_2136A88;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2136A2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2136A2C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2136A48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2136A48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2136A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2136A5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2136B00;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), (-this.CreditsCost), 0, 0, 0, 0);
            L_2136A88:
            if (x19 == 0) goto L_2136B00;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = this.TargetDialogStage;
                goto L_2136AC8;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x20 = this.TargetDialogStage;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2136AB0:
            if (MEM64(x10 - 0x8) == x1) goto L_2136AD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2136AB0;
            }
            L_2136AC8:
            il2cpp_helper_0xB00148(x19);
            goto L_2136AE4;
            L_2136AD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2136AE4:
            goto MEM64(x0); // indirect jump / switch
            L_2136B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2136B04 Offset: 0x2136B04
        public void AutoNameGameObject()
        {
            if ((*(0x3B0BE63) & 1) != 0) {
                x19 = this;
                x20 = &slot("DialogOption_{0}_{1}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_2136B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("DialogOption_{0}_{1}" /* string literal */);
            *(0x3B0BE63) = 1;
            x20 = &slot("DialogOption_{0}_{1}" /* string literal */);
            x21 = &slot(typeof(int));
            L_2136B50:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (this.Text == 0) {
                x20 = x0;
                x21 = MEM64(x20);
                goto L_2136B9C;
            }
            t1 = System.String.Substring(this.Text, 0, (MEM32(this.Text + 0x10) < 5 ? MEM32(this.Text + 0x10) : 5));
            x2 = t1;
            x20 = x0;
            x21 = MEM64(x20);
            goto L_2136BA0;
            L_2136B9C:
            x2 = 0;
            L_2136BA0:
            t2 = System.String.Format(x21, x20, x2);
            UnityEngine.Object.set_name(this, t2);
            return;
        }

        // RVA: 0x2136BD0 Offset: 0x2136BD0
        public void .ctor()
        {
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
