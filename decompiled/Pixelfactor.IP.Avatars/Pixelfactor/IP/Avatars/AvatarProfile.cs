// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11552
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarProfile : MonoBehaviour
    {
        // ---- Fields ----
        public int Id; // 0x18
        public string Name; // 0x20
        public List<AvatarProfileLayer> ProfileLayers; // 0x28
        public AvatarColourSettings ColourSettings; // 0x30

        // ---- Methods ----

        // RVA: 0x1D654DC Offset: 0x1D654DC
        public void .ctor()
        {
            if ((*(0x3B09C9F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AvatarProfileLayer>));
                goto L_1D6551C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfileLayer>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarProfileLayer>));
            *(0x3B09C9F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AvatarProfileLayer>));
            L_1D6551C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D65560;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ProfileLayers = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1D65560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
