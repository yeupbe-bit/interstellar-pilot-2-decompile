// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9868
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentUnitDockData
    {
        // ---- Fields ----
        private List<ModelComponentUnitDockDataItem> <Items>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E59B80 Offset: 0x1E59B80
        public List<ModelComponentUnitDockDataItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1E59B88 Offset: 0x1E59B88
        public void set_Items(List<ModelComponentUnitDockDataItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E59B90 Offset: 0x1E59B90
        public void .ctor()
        {
            if ((*(0x3B0A3AE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>));
                goto L_1E59BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>));
            *(0x3B0A3AE) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>));
            L_1E59BD0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E59C14;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Items>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E59C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
