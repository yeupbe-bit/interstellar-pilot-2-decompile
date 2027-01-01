// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.FactionOpinionNeutralizer
// TypeDefIndex: 1914
// ============================================================================
namespace Pixelfactor.IP.Engine.FactionOpinionNeutralizer
{
    public class FactionOpinionNeutralizerSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float TimeBeforeOpinionNeutralization; // 0x18
        public float OpinionChangePerHour; // 0x1C
        public int ProcessedAttitudesPerSecond; // 0x20

        // ---- Methods ----

        // RVA: 0x20C0408 Offset: 0x20C0408
        public void .ctor()
        {
            this.ProcessedAttitudesPerSecond = 0xf0;
            this.TimeBeforeOpinionNeutralization = *(0x2B44610);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
