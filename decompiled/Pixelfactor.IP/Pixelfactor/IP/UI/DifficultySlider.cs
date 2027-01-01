// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 109
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DifficultySlider : MonoBehaviour
    {
        // ---- Fields ----
        public Text DifficultyLevelLabel; // 0x18
        public Slider Slider; // 0x20
        public TextMeshProUGUI DifficultyLevelText; // 0x28

        // ---- Methods ----

        // RVA: 0x1E67778 Offset: 0x1E67778
        public void Init()
        {
            if ((*(0x3B0A410) & 1) != 0) {
                x19 = this;
                goto L_1E677BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DifficultySlider.Slider_ValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A410) = 1;
            L_1E677BC:
            Pixelfactor.IP.UI.DifficultySlider.SetupSlider(this);
            if (this.Slider == 0) goto L_1E6783C;
            if (MEM64(this.Slider + 0x120) == 0) {
                x0 = MEM64(this.Slider + 0x120);
                goto L_1E6783C;
            }
            UnityEngine.Events.UnityEventBase.RemoveAllListeners(MEM64(this.Slider + 0x120));
            if (this.Slider == 0) goto L_1E6783C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1E6783C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.DifficultySlider.Slider_ValueChanged()));
            if (MEM64(this.Slider + 0x120) == 0) goto L_1E6783C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.Slider + 0x120), x0); // tail call
            return;
            L_1E6783C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67920 Offset: 0x1E67920
        public void SetGameDifficultyFromSliderValue()
        {
            if ((*(0x3B0A411) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E6797C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Trying to set invalid difficulty index: " /* string literal */);
            *(0x3B0A411) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E6797C:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E67990;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E67990:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1E679B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1E679B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E679CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E679CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E679E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1E679E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E67B80;
            t2 = Pixelfactor.IP.UI.DifficultySlider.GetDifficultySliderIndex(this);
            local_c = t2;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1E67A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1E67A20:
            if (MEM8(x22 + 0xB16) != 0) goto L_1E67A3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1E67A3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E67A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E67A50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E67B90;
            }
            t3 = Pixelfactor.IP.Engine.GameController.get_CombatDifficultyLevelIndex(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (x20 == t3) goto L_1E67B80;
            if (((x20 >> 31) & 1) != 0) {
                x0 = t3;
                goto L_1E67B28;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E67A80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E67A80:
            if (MEM8(x22 + 0xB16) != 0) goto L_1E67A9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1E67A9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E67AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E67AB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E67B90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x258) == 0) goto L_1E67B90;
            if (x20 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x258) + 0x18)) goto L_1E67B28;
            if (MEM32(x0 + 0xE0) != 0) goto L_1E67ADC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1E67ADC:
            if (MEM8(x22 + 0xB16) != 0) goto L_1E67AF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1E67AF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E67B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E67B0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E67B90;
            }
            Pixelfactor.IP.Engine.GameController.set_CombatDifficultyLevelIndex(MEM64(MEM64(x0 + 0xB8) + 0x8), x20);
            goto L_1E67B80;
            L_1E67B28:
            t4 = System.Int32.ToString((sp + 12));
            t5 = System.String.Concat("Trying to set invalid difficulty index: " /* string literal */, t4);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t5;
                goto L_1E67B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t5;
            L_1E67B70:
            UnityEngine.Debug.LogWarning(x20, this);
            L_1E67B80:
            return;
            L_1E67B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67B94 Offset: 0x1E67B94
        public int GetDifficultySliderIndex()
        {
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1E67BD0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x418))(this.Slider, MEM64(MEM64(this.Slider) + 0x420), x2, x3, x4, x5, x6, x7);
            return (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            L_1E67BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67840 Offset: 0x1E67840
        private void SetupSlider()
        {
            if ((*(0x3B0A412) & 1) != 0) {
                x19 = this;
                goto L_1E6786C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A412) = 1;
            L_1E6786C:
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1E6791C;
            }
            UnityEngine.UI.Slider.set_wholeNumbers(this.Slider, 1);
            if (this.Slider == 0) {
                x0 = this.Slider;
                goto L_1E6791C;
            }
            UnityEngine.UI.Slider.set_minValue(this.Slider, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.Slider;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E678B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.Slider;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E678B0:
            if (*(0x3B07B16) != 0) goto L_1E678D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E678D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E678E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E678E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E6791C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x258) == 0) goto L_1E6791C;
            if (x19 == 0) goto L_1E6791C;
            UnityEngine.UI.Slider.set_maxValue(x19, 0); // tail call
            return;
            L_1E6791C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67BD4 Offset: 0x1E67BD4
        public void SetDifficultyLevelIndex(int index)
        {
            if (this.Slider == 0) {
                x0 = this.Slider;
                x1 = index;
                goto L_1E67C08;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Slider) + 0x428))(this.Slider, MEM64(MEM64(this.Slider) + 0x430), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.DifficultySlider.RefreshDifficultyLevelLabel(this); // tail call
            return;
            L_1E67C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67D74 Offset: 0x1E67D74
        private void Slider_ValueChanged(float newValue)
        {
            Pixelfactor.IP.UI.DifficultySlider.SetGameDifficultyFromSliderValue(this);
            Pixelfactor.IP.UI.DifficultySlider.RefreshDifficultyLevelLabel(this); // tail call
            return;
        }

        // RVA: 0x1E67C0C Offset: 0x1E67C0C
        private void RefreshDifficultyLevelLabel()
        {
            if ((*(0x3B0A413) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E67C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A413) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E67C4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DifficultyLevelText;
                goto L_1E67C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DifficultyLevelText;
            L_1E67C60:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E67CF0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.DifficultyLevelText;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E67C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.DifficultyLevelText;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E67C90:
            if (*(0x3B07B16) != 0) goto L_1E67CB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E67CB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E67CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E67CC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E67D70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248) == 0) goto L_1E67D70;
            if (x19 == 0) goto L_1E67D70;
            goto L_1E67D60;
            L_1E67CF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x18);
                goto L_1E67D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19 + 0x18);
            L_1E67D04:
            if (*(0x3B07B16) != 0) goto L_1E67D24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E67D24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E67D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E67D38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E67D70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248) == 0) goto L_1E67D70;
            if (x19 == 0) goto L_1E67D70;
            L_1E67D60:
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E67D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67D8C Offset: 0x1E67D8C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
