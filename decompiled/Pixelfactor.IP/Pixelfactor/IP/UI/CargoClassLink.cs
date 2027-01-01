// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 85
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CargoClassLink : MonoBehaviour
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x18

        // ---- Methods ----

        // RVA: 0x1D79408 Offset: 0x1D79408
        private void OnClick()
        {
            if ((*(0x3B09D70) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7943C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D70) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7943C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1D79450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoClass;
            L_1D79450:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D794B4;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1D79484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1D79484:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1D794C0;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.CargoClass); // tail call
            return;
            L_1D794B4:
            return;
            L_1D794C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D794C4 Offset: 0x1D794C4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
