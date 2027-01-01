// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 307
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitConstructionControllerUI : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI Text; // 0x18
        public bool IgnoreDistance; // 0x20
        public Unit Unit; // 0x28
        public Image Image; // 0x30

        // ---- Methods ----

        // RVA: 0x2153940 Offset: 0x2153940
        private void Awake()
        {
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_2153974;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, 0);
            if (this.Text == 0) {
                x0 = this.Text;
                goto L_2153974;
            }
            UnityEngine.Behaviour.set_enabled(this.Text, 0); // tail call
            return;
            L_2153974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153978 Offset: 0x2153978
        public void Refresh()
        {
        }

        // RVA: 0x215397C Offset: 0x215397C
        private void ShowOrHideUnderConstruction()
        {
            t1 = Pixelfactor.IP.UI.UnitConstructionControllerUI.ShouldShowUnderConstructionInfo(this.Unit, this.IgnoreDistance);
            if (this.Text == 0) {
                x0 = t1;
                goto L_21539F8;
            }
            UnityEngine.Behaviour.set_enabled(this.Text, (t1 & 1));
            if (this.Image == 0) goto L_21539F8;
            UnityEngine.Behaviour.set_enabled(this.Image, (t1 & 1));
            if ((t1 & 1) == 0) goto L_21539E8;
            Pixelfactor.IP.UI.UnitConstructionControllerUI.RefreshUnderConstructionText(this); // tail call
            return;
            L_21539E8:
            return;
            L_21539F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21539FC Offset: 0x21539FC
        public bool ShouldShowUnderConstructionInfo()
        {
            return Pixelfactor.IP.UI.UnitConstructionControllerUI.ShouldShowUnderConstructionInfo(this.Unit, this.IgnoreDistance); // tail call
        }

        // RVA: 0x2153AE8 Offset: 0x2153AE8
        public static bool ShouldShowUnderConstructionInfo(Unit unit, bool ignoreDistance)
        {
            if ((*(0x3B0BF9D) & 1) != 0) {
                x1 = ignoreDistance;
                x19 = unit;
                x20 = ignoreDistance;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2153B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF9D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2153B34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2153B44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2153B44:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_2153C1C;
            if (unit == 0) {
                x0 = t1;
                goto L_2153C38;
            }
            if (MEM8(unit + 0x30) == 0) goto L_2153C1C;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2153C20;
            }
            if ((ignoreDistance & 1) != 0) {
                x0 = t2;
                goto L_2153C20;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x70);
                goto L_2153B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0x70);
            L_2153B8C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2153C1C;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t3;
                goto L_2153C38;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(unit + 0x70) + 0x64);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2153BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(unit + 0x70) + 0x64);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2153BC4:
            if (*(0x3B07B16) != 0) goto L_2153BE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2153BE4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2153BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2153BF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2153C38;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2153C38;
            x0 = (f8 < 0 ? 1 : 0);
            goto L_2153C20;
            L_2153C1C:
            x0 = 0;
            L_2153C20:
            return (x0 & 1);
            L_2153C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153A0C Offset: 0x2153A0C
        private void RefreshUnderConstructionText()
        {
            if ((*(0x3B0BF9E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2153A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}%" /* string literal */);
            *(0x3B0BF9E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2153A4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Text;
                goto L_2153A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Text;
            L_2153A60:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2153AD8;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_2153AE4;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t1;
                goto L_2153AE4;
            }
            if (this.Text == 0) {
                x0 = this.Text;
                goto L_2153AE4;
            }
            TMPro.TMP_Text.SetText(this.Text, "{0}%" /* string literal */, 0); // tail call
            return;
            L_2153AD8:
            return;
            L_2153AE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153C3C Offset: 0x2153C3C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
