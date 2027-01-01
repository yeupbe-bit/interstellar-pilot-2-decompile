// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2211
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class CommsStageOptionTargetGroup : ICommsStageOption
    {
        // ---- Fields ----
        private int <NumberTimesSelected>k__BackingField; // 0x10
        private ICommsStageOptionGroup <OptionGroup>k__BackingField; // 0x18
        private string <OptionText>k__BackingField; // 0x20
        private ICommsStageOptionGroup <TargetOptionGroup>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x2135C78 Offset: 0x2135C78
        public int get_NumberTimesSelected()
        {
            return this.<NumberTimesSelected>k__BackingField;
        }

        // RVA: 0x2135C80 Offset: 0x2135C80
        public void set_NumberTimesSelected(int value)
        {
            this.<NumberTimesSelected>k__BackingField = value;
            return;
        }

        // RVA: 0x2135C88 Offset: 0x2135C88
        public ICommsStageOptionGroup get_OptionGroup()
        {
            return this.<OptionGroup>k__BackingField;
        }

        // RVA: 0x2135C90 Offset: 0x2135C90
        public void set_OptionGroup(ICommsStageOptionGroup value)
        {
            this.<OptionGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2135C98 Offset: 0x2135C98
        public string get_OptionText()
        {
            return this.<OptionText>k__BackingField;
        }

        // RVA: 0x2135CA0 Offset: 0x2135CA0
        public void set_OptionText(string value)
        {
            this.<OptionText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2135CA8 Offset: 0x2135CA8
        public ICommsStageOptionGroup get_TargetOptionGroup()
        {
            return this.<TargetOptionGroup>k__BackingField;
        }

        // RVA: 0x2135CB0 Offset: 0x2135CB0
        public void set_TargetOptionGroup(ICommsStageOptionGroup value)
        {
            this.<TargetOptionGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2135CB8 Offset: 0x2135CB8
        public void Select(ICommsController commsController)
        {
            if ((*(0x3B0BE58) & 1) != 0) {
                x0 = this;
                x1 = commsController;
                x19 = commsController;
                x20 = this;
                goto L_2135CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BE58) = 1;
            L_2135CE8:
            if (commsController == 0) goto L_2135DBC;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = this.<TargetOptionGroup>k__BackingField;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_2135D28;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = this.<TargetOptionGroup>k__BackingField;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2135D10:
            if (MEM64(x10 - 0x8) == x1) goto L_2135D38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2135D10;
            }
            L_2135D28:
            il2cpp_helper_0xB00148(commsController);
            goto L_2135D48;
            L_2135D38:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_2135D48:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, x20, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2135D88;
            }
            x0 = t1;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2135D70:
            if (MEM64(x10 - 0x8) == x1) goto L_2135D98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2135D70;
            }
            L_2135D88:
            il2cpp_helper_0xB00148(commsController);
            goto L_2135DA8;
            L_2135D98:
            x0 = ((x8 + (MEM32(x10) + 7)) + 0x138);
            L_2135DA8:
            goto MEM64(x0); // indirect jump / switch
            L_2135DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2135DC0 Offset: 0x2135DC0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
