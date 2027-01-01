// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1656
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class GameAudioSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinThrusterVolume; // 0x18
        public float PlayerThrusterVolumeMultiplier; // 0x1C

        // ---- Methods ----

        // RVA: 0x2025FC8 Offset: 0x2025FC8
        public void .ctor()
        {
            this.MinThrusterVolume = *(0x2B43160);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
