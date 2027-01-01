// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 47
// ============================================================================
namespace Pixelfactor.IP
{
    public class SimpleTexture : MonoBehaviour
    {
        // ---- Fields ----
        public Color Color; // 0x18
        public Texture2D Texture; // 0x28

        // ---- Methods ----

        // RVA: 0x1D6E230 Offset: 0x1D6E230
        private void OnGUI()
        {
        }

        // RVA: 0x1D6E234 Offset: 0x1D6E234
        private void Draw()
        {
            if ((*(0x3B09CE9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D6E280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CE9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D6E280:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Texture;
                goto L_1D6E294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Texture;
            L_1D6E294:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6E398;
            if (MEM32(typeof(UnityEngine.GUI) + 0xE0) != 0) {
                f10 = MEM32(this + 0x1C);
                f11 = this.Color;
                f8 = MEM32(this + 0x24);
                f9 = MEM32(this + 0x20);
                goto L_1D6E2C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.GUI));
            f10 = MEM32(this + 0x1C);
            f11 = this.Color;
            f8 = MEM32(this + 0x24);
            f9 = MEM32(this + 0x20);
            L_1D6E2C8:
            UnityEngine.GUI.set_color(0);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6E3B0;
            }
            UnityEngine.Transform.get_localPosition(t2);
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D6E3B0;
            }
            UnityEngine.Transform.get_localPosition(t3);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D6E3B0;
            }
            UnityEngine.Transform.get_localScale(t4);
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D6E3B0;
            }
            UnityEngine.Transform.get_localScale(t5);
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            UnityEngine.GUI.DrawTexture(this.Texture, 0);
            UnityEngine.GUI.set_color(0);
            L_1D6E398:
            return;
            L_1D6E3B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E3B4 Offset: 0x1D6E3B4
        private void OnDrawGizmos()
        {
            Pixelfactor.IP.SimpleTexture.Draw(this); // tail call
            return;
        }

        // RVA: 0x1D6E3B8 Offset: 0x1D6E3B8
        public void .ctor()
        {
            this.Color = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
