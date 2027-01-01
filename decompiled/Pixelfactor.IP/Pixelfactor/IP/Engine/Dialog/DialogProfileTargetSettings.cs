// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Dialog
// TypeDefIndex: 2106
// ============================================================================
namespace Pixelfactor.IP.Engine.Dialog
{
    public class DialogProfileTargetSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinAggression; // 0x18
        public float MaxAggression; // 0x1C
        public float MinProperness; // 0x20
        public float MaxProperness; // 0x24
        public float MinVirtue; // 0x28
        public float MaxVirtue; // 0x2C

        // ---- Methods ----

        // RVA: 0x2118208 Offset: 0x2118208
        public void .ctor()
        {
            this.MaxAggression = 0x3f800000;
            this.MaxProperness = 0x3f800000;
            this.MaxVirtue = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
