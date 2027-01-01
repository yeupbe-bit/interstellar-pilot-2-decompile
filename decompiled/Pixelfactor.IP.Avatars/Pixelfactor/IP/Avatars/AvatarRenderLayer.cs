// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11556
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarRenderLayer : MonoBehaviour
    {
        // ---- Fields ----
        public AvatarLayerType AvatarLayerType; // 0x18
        private Image image; // 0x20

        // ---- Methods ----

        // RVA: 0x1D6587C Offset: 0x1D6587C
        private void Awake()
        {
            if ((*(0x3B09CA3) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Image>()));
                goto L_1D658B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Image>()));
            *(0x3B09CA3) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Image>()));
            L_1D658B0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.image = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x1D658D4 Offset: 0x1D658D4
        public Image get_Image()
        {
            return this.image;
        }

        // RVA: 0x1D658DC Offset: 0x1D658DC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
