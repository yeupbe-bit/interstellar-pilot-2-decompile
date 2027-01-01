// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2145
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class PassengerModuleClass : ComponentClass
    {
        // ---- Fields ----
        public int PassengerCapacity; // 0x88

        // ---- Methods ----

        // RVA: 0x2124860 Offset: 0x2124860
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDA9) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2124890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<PassengerModuleComponent>()));
            *(0x3B0BDA9) = 1;
            L_2124890:
            if (target == 0) goto L_21248CC;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_21248CC;
            }
            MEM64(t1 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x50), this);
            return t1;
            L_21248CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21248D0 Offset: 0x21248D0
        public void .ctor()
        {
            this.PassengerCapacity = 1;
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
