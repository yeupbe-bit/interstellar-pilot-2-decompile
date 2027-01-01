// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2139
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ComponentType : MonoBehaviour
    {
        // ---- Fields ----
        public bool AllowSell; // 0x18
        public bool CanBeDamaged; // 0x19
        public bool CanSetUserPower; // 0x1A
        public string Description; // 0x20
        public string FriendlyName; // 0x28
        public bool InitialAutoChargeValue; // 0x30
        public int MaxCount; // 0x34
        public int MinCount; // 0x38
        public int RechargePriority; // 0x3C
        public bool RequiresRecharge; // 0x40

        // ---- Methods ----

        // RVA: 0x2123E08 Offset: 0x2123E08
        public void .ctor()
        {
            this.AllowSell = 0x101;
            this.CanSetUserPower = 1;
            this.InitialAutoChargeValue = 1;
            this.MaxCount = 0x64;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
