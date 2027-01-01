// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2186
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class ShipPurposeItem
    {
        // ---- Fields ----
        public FactionStrategy FactionStrategy; // 0x10
        public float Effectiveness; // 0x14

        // ---- Methods ----

        // RVA: 0x2131C9C Offset: 0x2131C9C
        public void .ctor()
        {
            this.Effectiveness = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
