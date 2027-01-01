// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1187
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitAttributeLevels
    {
        // ---- Fields ----
        public UnitAttributeTypes AttributeType; // 0x10
        public float BaseValue; // 0x14
        public float ChangePerLevel; // 0x18

        // ---- Methods ----

        // RVA: 0x1F48230 Offset: 0x1F48230
        public void .ctor()
        {
            this.AttributeType = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
