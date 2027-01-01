// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9855
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelClaim
    {
        // ---- Fields ----
        private List<ModelClaimFaction> <ClaimingFactions>k__BackingField; // 0x10
        private ModelUnit <Unit>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E50BF8 Offset: 0x1E50BF8
        public List<ModelClaimFaction> get_ClaimingFactions()
        {
            return this.<ClaimingFactions>k__BackingField;
        }

        // RVA: 0x1E50C00 Offset: 0x1E50C00
        public void set_ClaimingFactions(List<ModelClaimFaction> value)
        {
            this.<ClaimingFactions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E50C08 Offset: 0x1E50C08
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E50C10 Offset: 0x1E50C10
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E50C18 Offset: 0x1E50C18
        public void .ctor()
        {
            if ((*(0x3B0A3A6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelClaimFaction>));
                goto L_1E50C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelClaimFaction>));
            *(0x3B0A3A6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelClaimFaction>));
            L_1E50C58:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E50CA0;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.<ClaimingFactions>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E50CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
