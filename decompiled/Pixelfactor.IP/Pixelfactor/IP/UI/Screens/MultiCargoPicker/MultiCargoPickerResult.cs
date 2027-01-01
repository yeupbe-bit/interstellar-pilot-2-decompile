// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.MultiCargoPicker
// TypeDefIndex: 668
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.MultiCargoPicker
{
    public class MultiCargoPickerResult
    {
        // ---- Fields ----
        private List<CargoClass> <CargoClasses>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x21E9274 Offset: 0x21E9274
        public List<CargoClass> get_CargoClasses()
        {
            return this.<CargoClasses>k__BackingField;
        }

        // RVA: 0x21E927C Offset: 0x21E927C
        public void set_CargoClasses(List<CargoClass> value)
        {
            this.<CargoClasses>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21E9284 Offset: 0x21E9284
        public void .ctor()
        {
            if ((*(0x3B0C582) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_21E92C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0C582) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_21E92C4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E9308;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<CargoClasses>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21E9308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
