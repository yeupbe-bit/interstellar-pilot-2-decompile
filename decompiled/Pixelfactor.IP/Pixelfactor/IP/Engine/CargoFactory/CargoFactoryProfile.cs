// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2267
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public class CargoFactoryProfile : MonoBehaviour
    {
        // ---- Fields ----
        private List<CargoFactoryProfileItem> items; // 0x18

        // ---- Methods ----

        // RVA: 0x21456E4 Offset: 0x21456E4
        public List<CargoFactoryProfileItem> get_Items()
        {
            return this.items;
        }

        // RVA: 0x21456EC Offset: 0x21456EC
        public void .ctor()
        {
            if ((*(0x3B0BEFD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CargoFactoryProfileItem>));
                goto L_214572C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoFactoryProfileItem>));
            *(0x3B0BEFD) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CargoFactoryProfileItem>));
            L_214572C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2145770;
            System.Collections.Generic.List<object>.ctor(x0);
            this.items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2145770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
