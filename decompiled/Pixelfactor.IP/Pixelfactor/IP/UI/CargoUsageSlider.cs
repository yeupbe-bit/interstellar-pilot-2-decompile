// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 90
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CargoUsageSlider : MonoBehaviour
    {
        // ---- Fields ----
        public Text Label; // 0x18
        public Slider Slider; // 0x20
        private float oldUsage; // 0x28
        private float oldCapacity; // 0x2C

        // ---- Methods ----

        // RVA: 0x1E61DCC Offset: 0x1E61DCC
        public void RefreshFromCargoBayComponent(CargoBayComponent cargoBay)
        {
            if ((*(0x3B0A3DF) & 1) != 0) {
                x1 = cargoBay;
                x19 = this;
                x20 = cargoBay;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E61E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A3DF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E61E0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E61E1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E61E1C:
            t1 = UnityEngine.Object.op_Implicit(cargoBay);
            if ((t1 & 1) == 0) goto L_1E61E60;
            if (cargoBay == 0) {
                x0 = t1;
                goto L_1E61E74;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(cargoBay);
            Pixelfactor.IP.UI.CargoUsageSlider.Refresh(this, x1, x2); // tail call
            return;
            L_1E61E60:
            return;
            L_1E61E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E61E78 Offset: 0x1E61E78
        public void Refresh(float usage, float capacity)
        {
            if ((*(0x3B0A3E0) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = usage;
                x19 = this;
                x2 = capacity;
                goto L_1E61EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            *(0x3B0A3E0) = 1;
            f8 = f1;
            f9 = f0;
            L_1E61EC8:
            if (this.oldUsage != f9) goto L_1E61EE0;
            if (this.oldCapacity == f8) goto L_1E61FB0;
            L_1E61EE0:
            this.oldUsage = f9;
            MEM64(this + 0x30) = f8;
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1E61FC0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x428))(this.Slider, MEM64(MEM64(this.Slider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Label;
                goto L_1E61F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Label;
            L_1E61F1C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E61FB0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.Label;
                x21 = &slot("{0} / {1}" /* string literal */);
                goto L_1E61F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.Label;
            x21 = &slot("{0} / {1}" /* string literal */);
            L_1E61F54:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            t5 = System.String.Format(MEM64(x21), t3, t4);
            if (x19 == 0) {
                x0 = t5;
                goto L_1E61FC0;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E61FB0:
            return;
            L_1E61FC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E61FC4 Offset: 0x1E61FC4
        public void .ctor()
        {
            this.oldUsage = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
