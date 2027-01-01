// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 110
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DisableSelectableHighlightOnMobile : MonoBehaviour
    {
        // ---- Fields ----
        private Selectable button; // 0x18

        // ---- Methods ----

        // RVA: 0x1E67D94 Offset: 0x1E67D94
        private void Start()
        {
            if ((*(0x3B0A414) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(UnityEngine.Component.GetComponent<Selectable>()));
                goto L_1E67DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Selectable>()));
            *(0x3B0A414) = 1;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<Selectable>()));
            L_1E67DCC:
            local_60 = 0;
            local_68 = 0;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) {
                x0 = MEM64((this + 0x18));
                goto L_1E67E4C;
            }
            local_60 = MEM64(MEM64((this + 0x18)) + 0x4C);
            local_0 = MEM64(MEM64((this + 0x18)) + 0x4C);
            local_10 = MEM32(MEM64((this + 0x18)) + 0x4C);
            local_14 = MEM32(MEM64((this + 0x18)) + 0x50);
            local_18 = MEM32(MEM64((this + 0x18)) + 0x54);
            local_1c = MEM32(MEM64((this + 0x18)) + 0x58);
            local_30 = MEM32(MEM64((this + 0x18)) + 0x4C);
            local_34 = MEM32(MEM64((this + 0x18)) + 0x50);
            local_38 = MEM32(MEM64((this + 0x18)) + 0x54);
            local_3c = MEM32(MEM64((this + 0x18)) + 0x58);
            local_20 = MEM64(MEM64((this + 0x18)) + 0x6C);
            local_50 = MEM64(MEM64((this + 0x18)) + 0x9C);
            local_40 = MEM64(MEM64((this + 0x18)) + 0x8C);
            UnityEngine.UI.Selectable.set_colors(MEM64((this + 0x18)), sp);
            return;
            L_1E67E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E67E50 Offset: 0x1E67E50
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
