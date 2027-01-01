// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Assets.Scripts.Rendering
// TypeDefIndex: 1048
// ============================================================================
namespace Pixelfactor.IP.Assets.Scripts.Rendering
{
    public class CameraIgnoreFog : MonoBehaviour
    {
        // ---- Fields ----
        private bool revertFogState; // 0x18

        // ---- Methods ----

        // RVA: 0x1F06274 Offset: 0x1F06274
        private void OnPreRender()
        {
            t1 = UnityEngine.RenderSettings.get_fog();
            this.revertFogState = (t1 & 1);
            UnityEngine.RenderSettings.set_fog(0); // tail call
            return;
        }

        // RVA: 0x1F0629C Offset: 0x1F0629C
        private void OnPostRender()
        {
            UnityEngine.RenderSettings.set_fog(this.revertFogState); // tail call
            return;
        }

        // RVA: 0x1F062A8 Offset: 0x1F062A8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
