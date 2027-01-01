// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2209
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class CommsStageEventOption : ICommsStageOption
    {
        // ---- Fields ----
        private CommsStageEventOption.SelectedHandler Selected; // 0x10
        private int <NumberTimesSelected>k__BackingField; // 0x18
        private ICommsStageOptionGroup <OptionGroup>k__BackingField; // 0x20
        private string <OptionText>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x2135974 Offset: 0x2135974
        public void add_Selected(CommsStageEventOption.SelectedHandler value)
        {
            if ((*(0x3B0BE56) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21359A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            *(0x3B0BE56) = 1;
            L_21359A8:
            x20 = (this + 0x10);
            x21 = this.Selected;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            L_21359B4:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21359DC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2135A08;
            }
            x8 = t1;
            L_21359DC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21359B4;
            }
            return;
            L_2135A08:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2135A10 Offset: 0x2135A10
        public void remove_Selected(CommsStageEventOption.SelectedHandler value)
        {
            if ((*(0x3B0BE57) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2135A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            *(0x3B0BE57) = 1;
            L_2135A44:
            x20 = (this + 0x10);
            x21 = this.Selected;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            L_2135A50:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2135A78;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2135AA4;
            }
            x8 = t1;
            L_2135A78:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2135A50;
            }
            return;
            L_2135AA4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2135AAC Offset: 0x2135AAC
        public int get_NumberTimesSelected()
        {
            return this.<NumberTimesSelected>k__BackingField;
        }

        // RVA: 0x2135AB4 Offset: 0x2135AB4
        public void set_NumberTimesSelected(int value)
        {
            this.<NumberTimesSelected>k__BackingField = value;
            return;
        }

        // RVA: 0x2135ABC Offset: 0x2135ABC
        public ICommsStageOptionGroup get_OptionGroup()
        {
            return this.<OptionGroup>k__BackingField;
        }

        // RVA: 0x2135AC4 Offset: 0x2135AC4
        public void set_OptionGroup(ICommsStageOptionGroup value)
        {
            this.<OptionGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2135ACC Offset: 0x2135ACC
        public string get_OptionText()
        {
            return this.<OptionText>k__BackingField;
        }

        // RVA: 0x2135AD4 Offset: 0x2135AD4
        public void set_OptionText(string value)
        {
            this.<OptionText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2135ADC Offset: 0x2135ADC
        public void Select(ICommsController commsController)
        {
            if (this.Selected == 0) goto L_2135B00;
            goto MEM64(this.Selected + 0x18); // indirect jump / switch
            L_2135B00:
            return;
        }

        // RVA: 0x2135B04 Offset: 0x2135B04
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
