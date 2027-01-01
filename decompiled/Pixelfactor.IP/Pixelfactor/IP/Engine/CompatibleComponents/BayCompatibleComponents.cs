// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CompatibleComponents
// TypeDefIndex: 2204
// ============================================================================
namespace Pixelfactor.IP.Engine.CompatibleComponents
{
    public class BayCompatibleComponents
    {
        // ---- Fields ----
        private List<ComponentClass> components; // 0x10

        // ---- Methods ----

        // RVA: 0x213435C Offset: 0x213435C
        public List<ComponentClass> get_ComponentClasses()
        {
            return this.components;
        }

        // RVA: 0x2134364 Offset: 0x2134364
        public void .ctor()
        {
            if ((*(0x3B0BE45) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
                goto L_21343A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentClass>));
            *(0x3B0BE45) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
            L_21343A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21343EC;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.components = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21343EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
