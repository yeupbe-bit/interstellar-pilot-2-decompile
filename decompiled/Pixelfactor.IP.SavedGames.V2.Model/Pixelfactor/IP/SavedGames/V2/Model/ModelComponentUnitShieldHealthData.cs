// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9874
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitShieldHealthData
    {
        // ---- Fields ----
        private List<ModelComponentUnitShieldHealthDataItem> <Items>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E59DB0 Offset: 0x1E59DB0
        public List<ModelComponentUnitShieldHealthDataItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1E59DB8 Offset: 0x1E59DB8
        public void set_Items(List<ModelComponentUnitShieldHealthDataItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E59DC0 Offset: 0x1E59DC0
        public void .ctor()
        {
            if ((*(0x3B0A3B1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>));
                goto L_1E59E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>));
            *(0x3B0A3B1) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>));
            L_1E59E00:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E59E44;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Items>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E59E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
