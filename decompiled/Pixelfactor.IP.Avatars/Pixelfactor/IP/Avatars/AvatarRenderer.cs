// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11555
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarRenderer : MonoBehaviour
    {
        // ---- Fields ----
        private AvatarRenderLayer[] renderLayers; // 0x18

        // ---- Methods ----

        // RVA: 0x1D6557C Offset: 0x1D6557C
        private void Awake()
        {
            if ((*(0x3B09CA0) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<AvatarRenderLayer>()));
                goto L_1D655B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<AvatarRenderLayer>()));
            *(0x3B09CA0) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<AvatarRenderLayer>()));
            L_1D655B0:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            this.renderLayers = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x1D655D4 Offset: 0x1D655D4
        public void SetAvatar(AvatarData avatarData)
        {
            if ((*(0x3B09CA1) & 1) != 0) {
                x0 = this;
                x1 = avatarData;
                x19 = avatarData;
                x20 = this;
                goto L_1D65644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<AvatarDataAsset>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AvatarDataAsset, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Avatars.AvatarRenderer.<>c__DisplayClass2_0.<SetAvatar>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarRenderer.<>c__DisplayClass2_0));
            *(0x3B09CA1) = 1;
            L_1D65644:
            if (this.renderLayers == 0) goto L_1D657EC;
            if (MEM32(this.renderLayers + 0x18) < 1) goto L_1D657D0;
            x24 = this.renderLayers;
            x25 = 0;
            x26 = (this.renderLayers + 0x20);
            x27 = &slot(typeof(System.Func<AvatarDataAsset, bool>));
            x28 = &slot(methodof(Pixelfactor.IP.Avatars.AvatarRenderer.<>c__DisplayClass2_0.<SetAvatar>b__0()));
            L_1D65678:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Avatars.AvatarRenderer.<>c__DisplayClass2_0));
            if (x0 == 0) goto L_1D657EC;
            System.Object.ctor(x0);
            if (x25 >= MEM32(x24 + 0x18)) goto L_1D657F0;
            MEM64(x0 + 0x10) = MEM64(x26[x25]);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(x26[x25]));
            if (avatarData == 0) goto L_1D657EC;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1D657EC;
            System.Func<object, bool>.ctor(x0, x0, MEM64(x28));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(avatarData + 0x10), x0);
            if (MEM64(x0 + 0x10) == 0) {
                x0 = t1;
                goto L_1D657EC;
            }
            if (MEM64(MEM64(x0 + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(x0 + 0x10) + 0x20);
                goto L_1D657EC;
            }
            if (t1 == 0) {
                x0 = MEM64(MEM64(x0 + 0x10) + 0x20);
                goto L_1D657B4;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(MEM64(x0 + 0x10) + 0x20), 1);
            if (MEM64((x0 + 0x10)) == 0) goto L_1D657EC;
            if (MEM64(t1 + 0x18) == 0) goto L_1D657EC;
            if (MEM64(MEM64((x0 + 0x10)) + 0x20) == 0) {
                x0 = MEM64(MEM64((x0 + 0x10)) + 0x20);
                goto L_1D657EC;
            }
            UnityEngine.UI.Image.set_sprite(MEM64(MEM64((x0 + 0x10)) + 0x20), MEM64(MEM64(t1 + 0x18) + 0x20));
            if (MEM64((x0 + 0x10)) == 0) goto L_1D657EC;
            if (MEM64(MEM64((x0 + 0x10)) + 0x18) == 0) goto L_1D657EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (x0 + 0x10);
                x21 = MEM64(MEM64(MEM64((x0 + 0x10)) + 0x18) + 0x28);
                goto L_1D65764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (x0 + 0x10);
            x21 = MEM64(MEM64(MEM64((x0 + 0x10)) + 0x18) + 0x28);
            L_1D65764:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D657C0;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1D657EC;
            }
            if (MEM64(MEM64(x20) + 0x18) == 0) {
                x0 = t2;
                goto L_1D657EC;
            }
            t3 = Pixelfactor.IP.Avatars.AvatarData.GetColour(avatarData, MEM64(MEM64(MEM64(x20) + 0x18) + 0x28));
            if (MEM64(MEM64(x20) + 0x20) == 0) {
                x0 = t3;
                goto L_1D657EC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0x20)) + 0x2A8))(MEM64(MEM64(x20) + 0x20), MEM64(MEM64(MEM64(MEM64(x20) + 0x20)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            goto L_1D657C0;
            L_1D657B4:
            UnityEngine.Behaviour.set_enabled(x0, 0);
            L_1D657C0:
            if ((x25 + 1) < MEM64(x24 + 0x18)) {
                x25 = (x25 + 1);
                goto L_1D65678;
            }
            L_1D657D0:
            return;
            L_1D657EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D657F0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D657FC Offset: 0x1D657FC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
