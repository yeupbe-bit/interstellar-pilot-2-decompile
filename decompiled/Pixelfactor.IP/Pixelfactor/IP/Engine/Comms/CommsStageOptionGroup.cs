// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2210
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class CommsStageOptionGroup : ICommsStageOptionGroup
    {
        // ---- Fields ----
        private string <DisplayText>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x2135C60 Offset: 0x2135C60
        public string get_DisplayText()
        {
            return this.<DisplayText>k__BackingField;
        }

        // RVA: 0x2135C68 Offset: 0x2135C68
        public void set_DisplayText(string value)
        {
            this.<DisplayText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2135C70 Offset: 0x2135C70
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
