// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9885
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionRelationData
    {
        // ---- Fields ----
        private List<ModelFactionRelationDataItem> <Items>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E5A8AC Offset: 0x1E5A8AC
        public List<ModelFactionRelationDataItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1E5A8B4 Offset: 0x1E5A8B4
        public void set_Items(List<ModelFactionRelationDataItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5A8BC Offset: 0x1E5A8BC
        public void .ctor()
        {
            if ((*(0x3B0A3B6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelFactionRelationDataItem>));
                goto L_1E5A8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionRelationDataItem>));
            *(0x3B0A3B6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelFactionRelationDataItem>));
            L_1E5A8FC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5A940;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Items>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5A940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
