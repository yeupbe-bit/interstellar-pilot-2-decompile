// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Rendering
// TypeDefIndex: 1017
// ============================================================================
namespace Pixelfactor.IP.Rendering
{
    public class CameraExtendFog : MonoBehaviour
    {
        // ---- Fields ----
        private float lastFogStart; // 0x18
        private float lastFogEnd; // 0x1C
        public float FogStartMultiplier; // 0x20
        public float FogEndMultiplier; // 0x24

        // ---- Methods ----

        // RVA: 0x1F018EC Offset: 0x1F018EC
        private void OnPreRender()
        {
            t1 = UnityEngine.RenderSettings.get_fog();
            if ((t1 & 1) == 0) goto L_1F01944;
            t2 = UnityEngine.RenderSettings.get_fogStartDistance();
            this.lastFogStart = t2;
            t3 = UnityEngine.RenderSettings.get_fogEndDistance();
            this.lastFogEnd = t3;
            UnityEngine.RenderSettings.set_fogStartDistance(0);
            UnityEngine.RenderSettings.set_fogEndDistance(0); // tail call
            return;
            L_1F01944:
            return;
        }

        // RVA: 0x1F0194C Offset: 0x1F0194C
        private void OnPostRender()
        {
            t1 = UnityEngine.RenderSettings.get_fog();
            if ((t1 & 1) == 0) goto L_1F0197C;
            UnityEngine.RenderSettings.set_fogStartDistance(0);
            UnityEngine.RenderSettings.set_fogEndDistance(0); // tail call
            return;
            L_1F0197C:
            return;
        }

        // RVA: 0x1F01984 Offset: 0x1F01984
        public void .ctor()
        {
            this.FogStartMultiplier = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
