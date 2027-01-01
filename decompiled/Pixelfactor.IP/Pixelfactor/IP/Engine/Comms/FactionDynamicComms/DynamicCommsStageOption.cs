// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2232
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsStageOption : ICommsStageOption
    {
        // ---- Fields ----
        private int <NumberTimesSelected>k__BackingField; // 0x10
        private ICommsStageOptionGroup <OptionGroup>k__BackingField; // 0x18
        private string <OptionText>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x21381CC Offset: 0x21381CC
        public int get_NumberTimesSelected()
        {
            return this.<NumberTimesSelected>k__BackingField;
        }

        // RVA: 0x21381D4 Offset: 0x21381D4
        public void set_NumberTimesSelected(int value)
        {
            this.<NumberTimesSelected>k__BackingField = value;
            return;
        }

        // RVA: 0x21381DC Offset: 0x21381DC
        public ICommsStageOptionGroup get_OptionGroup()
        {
            return this.<OptionGroup>k__BackingField;
        }

        // RVA: 0x21381E4 Offset: 0x21381E4
        public void set_OptionGroup(ICommsStageOptionGroup value)
        {
            this.<OptionGroup>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21381EC Offset: 0x21381EC
        public string get_OptionText()
        {
            return this.<OptionText>k__BackingField;
        }

        // RVA: 0x21381F4 Offset: 0x21381F4
        public void set_OptionText(string value)
        {
            this.<OptionText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x21381FC Offset: 0x21381FC
        public virtual void Select(ICommsController commsController)
        {
            return;
        }

        // RVA: 0x2138200 Offset: 0x2138200
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
