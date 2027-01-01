// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9865
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitComponentHealthData
    {
        // ---- Fields ----
        private List<ModelComponentUnitComponentHealthDataItem> <Items>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E59828 Offset: 0x1E59828
        public List<ModelComponentUnitComponentHealthDataItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1E59830 Offset: 0x1E59830
        public void set_Items(List<ModelComponentUnitComponentHealthDataItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E59838 Offset: 0x1E59838
        public void .ctor()
        {
            if ((*(0x3B0A3AC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>));
                goto L_1E59878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>));
            *(0x3B0A3AC) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>));
            L_1E59878:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E598BC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Items>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E598BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
