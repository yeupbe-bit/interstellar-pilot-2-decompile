// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9926
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitShipTraderData
    {
        // ---- Fields ----
        private List<ModelUnitShipTraderItem> <Items>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E5C828 Offset: 0x1E5C828
        public List<ModelUnitShipTraderItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1E5C830 Offset: 0x1E5C830
        public void set_Items(List<ModelUnitShipTraderItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5C838 Offset: 0x1E5C838
        public void .ctor()
        {
            if ((*(0x3B0A3C0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelUnitShipTraderItem>));
                goto L_1E5C878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnitShipTraderItem>));
            *(0x3B0A3C0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelUnitShipTraderItem>));
            L_1E5C878:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5C8BC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Items>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5C8BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
