// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 746
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetToggleController : MonoBehaviour
    {
        // ---- Fields ----
        public CanvasGroup ToggleListCanvasGroup; // 0x18
        public Unit OrderedUnit; // 0x20
        private List<Toggle> fleetToggles; // 0x28
        public Toggle UnitNoFleetToggle; // 0x30
        public Transform UnitFleetContainer; // 0x38
        public Toggle UnitFleetTogglePrefab; // 0x40

        // ---- Methods ----

        // RVA: 0x1E82A4C Offset: 0x1E82A4C
        public void .ctor()
        {
            if ((*(0x3B0A549) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Toggle>));
                goto L_1E82A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Toggle>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Toggle>));
            *(0x3B0A549) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Toggle>));
            L_1E82A8C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E82AD0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.fleetToggles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E82AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
