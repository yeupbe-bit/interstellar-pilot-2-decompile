// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2225
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsMessage : ICommsMessage
    {
        // ---- Fields ----
        private string <MessageText>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x21374E0 Offset: 0x21374E0
        public string get_MessageText()
        {
            return this.<MessageText>k__BackingField;
        }

        // RVA: 0x21374E8 Offset: 0x21374E8
        public void set_MessageText(string value)
        {
            this.<MessageText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21374F0 Offset: 0x21374F0
        public virtual void Confirm()
        {
            return;
        }

        // RVA: 0x21374F4 Offset: 0x21374F4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
