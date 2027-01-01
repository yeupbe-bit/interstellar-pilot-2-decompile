// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1208
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitComponentTrader : MonoBehaviour
    {
        // ---- Fields ----
        public bool SellsSpecificComponents; // 0x18
        public ComponentClass[] AvailableComponentClasses; // 0x20
        private UnitComponentHolder <UnitComponents>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1F51600 Offset: 0x1F51600
        public void Init()
        {
            if ((*(0x3B0AE00) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
                goto L_1F51634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            *(0x3B0AE00) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            L_1F51634:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.<UnitComponents>k__BackingField = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x1F5B140 Offset: 0x1F5B140
        public UnitComponentHolder get_UnitComponents()
        {
            return this.<UnitComponents>k__BackingField;
        }

        // RVA: 0x1F5B148 Offset: 0x1F5B148
        private void set_UnitComponents(UnitComponentHolder value)
        {
            this.<UnitComponents>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1F5B150 Offset: 0x1F5B150
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
