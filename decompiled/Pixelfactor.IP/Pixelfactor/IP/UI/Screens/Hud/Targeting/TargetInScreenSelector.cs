// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.Targeting
// TypeDefIndex: 711
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.Targeting
{
    public class TargetInScreenSelector : MonoBehaviour
    {
        // ---- Fields ----
        public HudScanner HudScanner; // 0x18
        public float SelectedPixelThreshold; // 0x20

        // ---- Methods ----

        // RVA: 0x21F7FA8 Offset: 0x21F7FA8
        public Unit GetTargetAtScreenPos(Vector3 mousePosition, Unit curTarget)
        {
            if ((*(0x3B0C65B) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = mousePosition;
                x19 = mousePosition;
                x2 = curTarget;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F801C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.RectTransformUtility));
            *(0x3B0C65B) = 1;
            f8 = f1;
            f9 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F801C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21F802C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21F802C:
            if (*(0x3B067FB) != 0) goto L_21F804C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F804C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21F8060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21F8060:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21F8210;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_21F8210;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x110);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_21F8090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x110);
            x27 = &slot(typeof(UnityEngine.Object));
            L_21F8090:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = 0;
                goto L_21F81E4;
            }
            if (x21 == 0) {
                x0 = t1;
                goto L_21F8210;
            }
            if (MEM32(x21 + 0x38) < 1) goto L_21F81E0;
            f13 = 0x7f7fffff;
            x22 = 0;
            x23 = 0;
            x24 = &slot(typeof(System.Math));
            x28 = &slot(typeof(UnityEngine.RectTransformUtility));
            L_21F80DC:
            t2 = Pixelfactor.IP.UI.HudTargetController.GetActiveTarget(x21, x23);
            if (t2 == 0) {
                x0 = t2;
                goto L_21F8210;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = t2;
                x26 = MEM64(t2 + 0x50);
                goto L_21F8108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = t2;
            x26 = MEM64(t2 + 0x50);
            L_21F8108:
            t3 = UnityEngine.Object.op_Inequality(x26, mousePosition);
            if ((t3 & 1) == 0) goto L_21F81CC;
            t4 = UnityEngine.Component.get_transform(x25);
            if (t4 == 0) {
                x0 = t4;
                goto L_21F8210;
            }
            UnityEngine.Transform.get_position(t4);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                goto L_21F8150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            L_21F8150:
            UnityEngine.RectTransformUtility.WorldToScreenPoint(0, 0);
            if (local_b7ae != 0) {
                f10 = f0;
                f11 = f1;
                goto L_21F8188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            local_b7ae = 1;
            f10 = f0;
            f11 = f1;
            L_21F8188:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = (f8 - f11);
                f12 = (f9 - f10);
                goto L_21F81A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = (f8 - f11);
            f12 = (f9 - f10);
            L_21F81A0:
            if (sqrt(((f12 * f12) + (f10 * f10))) >= 0) goto L_21F81CC;
            if (sqrt(((f12 * f12) + (f10 * f10))) >= 0) goto L_21F81CC;
            f13 = sqrt(((f12 * f12) + (f10 * f10)));
            x22 = MEM64(x25 + 0x50);
            L_21F81CC:
            if ((x23 + 1) < MEM32(x21 + 0x38)) {
                x23 = (x23 + 1);
                goto L_21F80DC;
            }
            goto L_21F81E4;
            L_21F81E0:
            x22 = 0;
            L_21F81E4:
            return x22;
            L_21F8210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE448 Offset: 0x21FE448
        public static bool IsPositionInScreen(ref Vector3 screenPos)
        {
            if (MEM32(screenPos) < 0) goto L_21FE4A4;
            t1 = UnityEngine.Screen.get_width();
            if (MEM32(screenPos) >= 0) goto L_21FE4A4;
            if (MEM32(screenPos + 0x4) < 0) goto L_21FE4A4;
            t2 = UnityEngine.Screen.get_height();
            if (MEM32(screenPos + 0x4) >= 0) goto L_21FE4A4;
            x0 = (MEM32(screenPos + 0x8) > 0 ? 1 : 0);
            goto L_21FE4A8;
            L_21FE4A4:
            x0 = 0;
            L_21FE4A8:
            return x0;
        }

        // RVA: 0x21FE4B4 Offset: 0x21FE4B4
        public void .ctor()
        {
            this.SelectedPixelThreshold = 0x42b40000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
