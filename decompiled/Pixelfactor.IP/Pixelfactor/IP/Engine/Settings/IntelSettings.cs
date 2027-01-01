// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1663
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class IntelSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float NonStaticTargetPersistTime; // 0x18
        public float NonStaticMaxTimeBeforeDisposal; // 0x1C
        public float NonStaticTargetPersistTimeWhenPlayerPilotting; // 0x20
        public float NonStaticTargetPersistTimeActiveSector; // 0x24
        public float UnitScanWhenActiveFrequency; // 0x28
        public float UnitScanWhenInactiveFrequency; // 0x2C
        public float MaxScanRange; // 0x30

        // ---- Methods ----

        // RVA: 0x2026178 Offset: 0x2026178
        public void .ctor()
        {
            this.UnitScanWhenActiveFrequency = 0x400040a0;
            this.NonStaticTargetPersistTime = *(0x2B43C40);
            this.MaxScanRange = 0x44fa0000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
