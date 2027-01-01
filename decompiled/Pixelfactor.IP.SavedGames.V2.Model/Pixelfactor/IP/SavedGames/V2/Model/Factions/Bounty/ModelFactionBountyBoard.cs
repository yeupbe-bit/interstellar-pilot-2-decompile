// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty
// TypeDefIndex: 10077
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty
{
    public class ModelFactionBountyBoard
    {
        // ---- Fields ----
        private List<ModelFactionBountyBoardItem> <Items>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x1E60078 Offset: 0x1E60078
        public List<ModelFactionBountyBoardItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1E60080 Offset: 0x1E60080
        public void set_Items(List<ModelFactionBountyBoardItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60088 Offset: 0x1E60088
        public void .ctor()
        {
            if ((*(0x3B0A3D1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelFactionBountyBoardItem>));
                goto L_1E600C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionBountyBoardItem>));
            *(0x3B0A3D1) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelFactionBountyBoardItem>));
            L_1E600C8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E6010C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Items>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E6010C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
