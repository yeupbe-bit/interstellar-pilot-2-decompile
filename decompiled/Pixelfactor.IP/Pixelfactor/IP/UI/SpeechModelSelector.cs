// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 269
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SpeechModelSelector : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x20AF1B4 Offset: 0x20AF1B4
        private void OnClick()
        {
            if ((*(0x3B0B992) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<SpeechModel>()));
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20AF20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<SpeechModel>()));
            *(0x3B0B992) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<SpeechModel>()));
            x21 = &slot(typeof(UnityEngine.Object));
            L_20AF20C:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_20AF238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_20AF238:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_20AF340;
            if (x19 == 0) {
                x0 = t3;
                goto L_20AF350;
            }
            if (MEM64(x19 + 0x18) == 0) goto L_20AF340;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x18) + 0x30);
                goto L_20AF26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x18) + 0x30);
            L_20AF26C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20AF340;
            if (MEM64(x19 + 0x18) == 0) {
                x0 = t4;
                goto L_20AF350;
            }
            if (MEM64(MEM64(x19 + 0x18) + 0x30) == 0) {
                x0 = t4;
                goto L_20AF350;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x19 + 0x18) + 0x30) + 0x68);
                goto L_20AF2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x19 + 0x18) + 0x30) + 0x68);
            L_20AF2A4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_20AF340;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20AF2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20AF2D0:
            if (*(0x3B067FB) != 0) goto L_20AF2F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20AF2F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20AF304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20AF304:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20AF350;
            if (MEM64(x19 + 0x18) == 0) goto L_20AF350;
            if (MEM64(MEM64(x19 + 0x18) + 0x30) == 0) goto L_20AF350;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_20AF350;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), MEM64(MEM64(MEM64(x19 + 0x18) + 0x30) + 0x68)); // tail call
            return;
            L_20AF340:
            return;
            L_20AF350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF354 Offset: 0x20AF354
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
