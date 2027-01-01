// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1383
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SkyboxCamera : MonoBehaviour
    {
        // ---- Fields ----
        public Skybox Skybox; // 0x18
        public Renderer SkyOverlayRenderer; // 0x20

        // ---- Methods ----

        // RVA: 0x1FD6A1C Offset: 0x1FD6A1C
        public void SetSkyOverlayColor(Color color)
        {
            if (this.SkyOverlayRenderer == 0) {
                x0 = this.SkyOverlayRenderer;
                x1 = color;
                goto L_1FD6A70;
            }
            t1 = UnityEngine.Renderer.get_material(this.SkyOverlayRenderer);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD6A70;
            }
            UnityEngine.Material.set_color(t1, 0); // tail call
            return;
            L_1FD6A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD6A74 Offset: 0x1FD6A74
        public void SetTint(Color color)
        {
            return;
        }

        // RVA: 0x1FD6A78 Offset: 0x1FD6A78
        public void SetExposure(float blend)
        {
            return;
        }

        // RVA: 0x1FD6A7C Offset: 0x1FD6A7C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
