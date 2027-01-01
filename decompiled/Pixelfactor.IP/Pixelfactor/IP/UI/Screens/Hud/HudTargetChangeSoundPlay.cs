// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 703
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudTargetChangeSoundPlay : MonoBehaviour
    {
        // ---- Fields ----
        public AudioClip AudioClip; // 0x18
        public HudScreen HudScreen; // 0x20
        private Unit lastTarget; // 0x28

        // ---- Methods ----

        // RVA: 0x21FB058 Offset: 0x21FB058
        private void Update()
        {
            if ((*(0x3B0C63E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21FB098;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C63E) = 1;
            L_21FB098:
            if (this.HudScreen == 0) goto L_21FB1C8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.HudScreen + 0x178);
                x21 = (this + 0x28);
                x22 = this.lastTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21FB0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.HudScreen + 0x178);
            x21 = (this + 0x28);
            x22 = this.lastTarget;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21FB0C4:
            t1 = UnityEngine.Object.op_Inequality(x20, x22);
            if ((t1 & 1) == 0) goto L_21FB1B4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21FB0E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21FB0E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21FB194;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FB114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FB114:
            if (*(0x3B07B16) != 0) goto L_21FB134;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FB134:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FB148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21FB148:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FB1C8;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x340) == 0) goto L_21FB194;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.AudioClip;
                goto L_21FB170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.AudioClip;
            L_21FB170:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_21FB194;
            Pixelfactor.IP.AudioHelper.PlaySound(this.AudioClip, 0);
            L_21FB194:
            MEM64(x21) = x20;
            IL2CPP_WRITE_BARRIER(x21, x20); // tail call
            return;
            L_21FB1B4:
            return;
            L_21FB1C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FB1CC Offset: 0x21FB1CC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
