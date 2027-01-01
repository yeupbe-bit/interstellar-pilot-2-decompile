// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
// TypeDefIndex: 573
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
{
    public class PatrolOrderCreatorForm : MonoBehaviour
    {
        // ---- Fields ----
        public PatrolOrderCreatorList PatrolOrderCreatorList; // 0x18
        public Button ConfirmButton; // 0x20
        public Toggle IsLoopToggle; // 0x28
        public Toggle RepeatToggle; // 0x30

        // ---- Methods ----

        // RVA: 0x21D2570 Offset: 0x21D2570
        public void Refresh()
        {
            if ((*(0x3B0C462) & 1) != 0) {
                x19 = this;
                goto L_21D259C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.Refresh()));
            *(0x3B0C462) = 1;
            L_21D259C:
            if (this.PatrolOrderCreatorList == 0) {
                x0 = this.PatrolOrderCreatorList;
                goto L_21D25BC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.PatrolOrderCreatorList); // tail call
            return;
            L_21D25BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D25C0 Offset: 0x21D25C0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
