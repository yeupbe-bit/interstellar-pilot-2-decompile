// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1067
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CountermeasureClass : MonoBehaviour
    {
        // ---- Fields ----
        public float Effectiveness; // 0x18
        public bool ExpendAfterDisruption; // 0x1C
        public float MaxDisruptionRange; // 0x20
        public float MinTimeBeforeDisruption; // 0x24
        public float Drag; // 0x28

        // ---- Methods ----

        // RVA: 0x1F0EB60 Offset: 0x1F0EB60
        public void .ctor()
        {
            this.Effectiveness = 0x3f000000;
            this.MaxDisruptionRange = *(0x2B424C0);
            this.Drag = 0x3e99;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
