// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 83
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CapacitorSlider : MonoBehaviour
    {
        // ---- Fields ----
        public CapacitorComponent Capacitor; // 0x18
        public Text Label; // 0x20
        public Slider Slider; // 0x28

        // ---- Methods ----

        // RVA: 0x1D78FAC Offset: 0x1D78FAC
        public void Refresh()
        {
            if ((*(0x3B09D6D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D78FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            *(0x3B09D6D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D78FFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Capacitor;
                goto L_1D79010;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Capacitor;
            L_1D79010:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D790D8;
            if (this.Capacitor == 0) {
                x0 = t1;
                goto L_1D790E8;
            }
            if (MEM64(this.Capacitor + 0x50) == 0) {
                x0 = t1;
                goto L_1D790E8;
            }
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1D790E8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x428))(this.Slider, MEM64(MEM64(this.Slider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f8 = MEM32(MEM64(this.Capacitor + 0x50) + 0x88);
                f9 = MEM32(this.Capacitor + 0x58);
                x19 = this.Label;
                x21 = &slot("{0} / {1}" /* string literal */);
                goto L_1D7907C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f8 = MEM32(MEM64(this.Capacitor + 0x50) + 0x88);
            f9 = MEM32(this.Capacitor + 0x58);
            x19 = this.Label;
            x21 = &slot("{0} / {1}" /* string literal */);
            L_1D7907C:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(0);
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(0);
            t5 = System.String.Format(MEM64(x21), t3, t4);
            if (x19 == 0) {
                x0 = t5;
                goto L_1D790E8;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1D790D8:
            return;
            L_1D790E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D790EC Offset: 0x1D790EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
