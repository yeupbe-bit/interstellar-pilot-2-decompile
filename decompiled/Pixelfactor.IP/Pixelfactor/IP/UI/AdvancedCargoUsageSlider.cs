// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 75
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class AdvancedCargoUsageSlider : MonoBehaviour
    {
        // ---- Fields ----
        public CargoBayComponent CargoBay; // 0x18
        public Text Label; // 0x20
        public Slider Slider; // 0x28
        public Slider ExpectedUsageSlider; // 0x30
        public float ExpectedCargoUsage; // 0x38

        // ---- Methods ----

        // RVA: 0x1D76788 Offset: 0x1D76788
        public void SetUnit(Unit unit)
        {
            if ((*(0x3B09D4F) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1D767B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D4F) = 1;
            L_1D767B8:
            if (unit == 0) goto L_1D76828;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            this.CargoBay = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64((this + 0x18));
                goto L_1D767F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x18);
            x21 = MEM64((this + 0x18));
            L_1D767F8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D7681C;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1D76828;
            }
            this.ExpectedCargoUsage = MEM32(MEM64(x20) + 0x30);
            L_1D7681C:
            return;
            L_1D76828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7682C Offset: 0x1D7682C
        public void SetUnitAndRefresh(Unit unit)
        {
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnit(this, unit);
        }

        // RVA: 0x1D76844 Offset: 0x1D76844
        public void Refresh()
        {
            if ((*(0x3B09D50) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D76898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} / {1}" /* string literal */);
            *(0x3B09D50) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D76898:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoBay;
                goto L_1D768AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoBay;
            L_1D768AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D76998;
            if (this.CargoBay == 0) {
                x0 = this.CargoBay;
                goto L_1D769AC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(this.CargoBay);
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1D769AC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x428))(this.Slider, MEM64(MEM64(this.Slider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f8 = t2;
                f9 = MEM32(this.CargoBay + 0x30);
                x20 = this.Label;
                x22 = &slot("{0} / {1}" /* string literal */);
                goto L_1D76918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f8 = t2;
            f9 = MEM32(this.CargoBay + 0x30);
            x20 = this.Label;
            x22 = &slot("{0} / {1}" /* string literal */);
            L_1D76918:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            t6 = System.String.Format(MEM64(x22), t4, t5);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D769AC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t6, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.ExpectedUsageSlider == 0) {
                x0 = this.ExpectedUsageSlider;
                goto L_1D769AC;
            }
            goto MEM64(MEM64(this.ExpectedUsageSlider) + 0x428); // indirect jump / switch
            L_1D76998:
            return;
            L_1D769AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D769B0 Offset: 0x1D769B0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
