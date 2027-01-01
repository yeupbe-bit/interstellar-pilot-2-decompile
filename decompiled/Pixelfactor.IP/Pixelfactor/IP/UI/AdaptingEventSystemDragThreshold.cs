// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 74
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class AdaptingEventSystemDragThreshold : MonoBehaviour
    {
        // ---- Fields ----
        private EventSystem eventSystem; // 0x18
        private int referenceDPI; // 0x20
        private float referencePixelDrag; // 0x24
        private bool runOnAwake; // 0x28

        // ---- Methods ----

        // RVA: 0x1D764EC Offset: 0x1D764EC
        private void Awake()
        {
            if (this.runOnAwake == 0) goto L_1D76510;
            UnityEngine.Screen.get_dpi();
            Pixelfactor.IP.UI.AdaptingEventSystemDragThreshold.UpdatePixelDrag(this, x1); // tail call
            return;
            L_1D76510:
            return;
        }

        // RVA: 0x1D76518 Offset: 0x1D76518
        public void UpdatePixelDrag(float screenDpi)
        {
            if ((*(0x3B09D4D) & 1) != 0) {
                f8 = f0;
                x1 = screenDpi;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D76570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Trying to set pixel drag for adapting to screen dpi, but there is no event system assigned to the script" /* string literal */);
            *(0x3B09D4D) = 1;
            f8 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D76570:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.eventSystem;
                goto L_1D76584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.eventSystem;
            L_1D76584:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D765C8;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Trying to set pixel drag for adapting to screen dpi, but there is no event system assigned to the script" /* string literal */);
                goto L_1D765B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Trying to set pixel drag for adapting to screen dpi, but there is no event system assigned to the script" /* string literal */);
            L_1D765B8:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            L_1D765C8:
            if (*(0x3B06C10) != 0) {
                f8 = (f8 / (float)(this.referenceDPI));
                f9 = this.referencePixelDrag;
                x20 = this.eventSystem;
                goto L_1D765F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (f8 / (float)(this.referenceDPI));
            f9 = this.referencePixelDrag;
            x20 = this.eventSystem;
            L_1D765F8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_1D76614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 * f8);
            L_1D76614:
            t2 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t2;
                goto L_1D76644;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t2;
                goto L_1D7669C;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t2;
            goto L_1D76658;
            L_1D76644:
            if (f0 != ?) {
                f1 = ?;
                goto L_1D766AC;
            }
            f0 = local_8;
            f1 = ?;
            L_1D76658:
            if (x20 == 0) goto L_1D766B8;
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            L_1D7666C:
            MEM32(x20 + 0x34) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            return;
            L_1D7669C:
            if (x20 != 0) {
                f0 = ((int)((f8 + f1)));
                goto L_1D7666C;
            }
            goto L_1D766B8;
            L_1D766AC:
            if (x20 != 0) {
                f0 = ((int)((f8 + f1)));
                goto L_1D7666C;
            }
            L_1D766B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D766BC Offset: 0x1D766BC
        private void Reset()
        {
            if ((*(0x3B09D4E) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D76700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<EventSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D4E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D76700:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.eventSystem;
                goto L_1D76718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.eventSystem;
            L_1D76718:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1D7675C;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.eventSystem = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1D7675C:
            return;
        }

        // RVA: 0x1D7676C Offset: 0x1D7676C
        public void .ctor()
        {
            this.referenceDPI = 0x4100;
            this.runOnAwake = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
