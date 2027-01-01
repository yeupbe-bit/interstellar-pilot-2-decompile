// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 150
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HullSlider : MonoBehaviour
    {
        // ---- Fields ----
        public Unit Unit; // 0x18
        public Text Label; // 0x20
        public Slider Slider; // 0x28

        // ---- Methods ----

        // RVA: 0x1E75460 Offset: 0x1E75460
        public void Refresh()
        {
            if ((*(0x3B0A4B2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E754B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            *(0x3B0A4B2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E754B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1E754C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_1E754C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E755B4;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1E755C8;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = this.Unit;
                goto L_1E755C8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetMaxHealth(this.Unit);
            if (this.Unit == 0) goto L_1E755C8;
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = MEM64(this.Unit + 0x90);
                goto L_1E755C8;
            }
            Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(this.Unit + 0x90));
            if (this.Slider == 0) goto L_1E755C8;
            t3 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x428))(this.Slider, MEM64(MEM64(this.Slider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f8 = MEM32(MEM64(this.Unit + 0x90) + 0x38);
                f9 = t2;
                x19 = this.Label;
                x21 = &slot("{0} / {1}" /* string literal */);
                goto L_1E75554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f8 = MEM32(MEM64(this.Unit + 0x90) + 0x38);
            f9 = t2;
            x19 = this.Label;
            x21 = &slot("{0} / {1}" /* string literal */);
            L_1E75554:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatHullValue(0);
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatHullValue(0);
            t6 = System.String.Format(MEM64(x21), t4, t5);
            if (x19 == 0) {
                x0 = t6;
                goto L_1E755C8;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E755B4:
            return;
            L_1E755C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E755CC Offset: 0x1E755CC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
