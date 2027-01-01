// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9881
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionIntel
    {
        // ---- Fields ----
        private List<ModelSector> <Sectors>k__BackingField; // 0x10
        private List<ModelUnit> <Units>k__BackingField; // 0x18
        private List<ModelUnit> <EnteredWormholes>k__BackingField; // 0x20
        private List<ModelFactionShipIntel> <Ships>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5A624 Offset: 0x1E5A624
        public List<ModelSector> get_Sectors()
        {
            return this.<Sectors>k__BackingField;
        }

        // RVA: 0x1E5A62C Offset: 0x1E5A62C
        public void set_Sectors(List<ModelSector> value)
        {
            this.<Sectors>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5A634 Offset: 0x1E5A634
        public List<ModelUnit> get_Units()
        {
            return this.<Units>k__BackingField;
        }

        // RVA: 0x1E5A63C Offset: 0x1E5A63C
        public void set_Units(List<ModelUnit> value)
        {
            this.<Units>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5A644 Offset: 0x1E5A644
        public List<ModelUnit> get_EnteredWormholes()
        {
            return this.<EnteredWormholes>k__BackingField;
        }

        // RVA: 0x1E5A64C Offset: 0x1E5A64C
        public void set_EnteredWormholes(List<ModelUnit> value)
        {
            this.<EnteredWormholes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5A654 Offset: 0x1E5A654
        public List<ModelFactionShipIntel> get_Ships()
        {
            return this.<Ships>k__BackingField;
        }

        // RVA: 0x1E5A65C Offset: 0x1E5A65C
        public void set_Ships(List<ModelFactionShipIntel> value)
        {
            this.<Ships>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5A664 Offset: 0x1E5A664
        public void .ctor()
        {
            if ((*(0x3B0A3B4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
                goto L_1E5A6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionShipIntel>));
            *(0x3B0A3B4) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
            L_1E5A6D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5A7B8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Sectors>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelUnit>));
            if (x0 == 0) goto L_1E5A7B8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Units>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelUnit>));
            if (x0 == 0) goto L_1E5A7B8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<EnteredWormholes>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFactionShipIntel>));
            if (x0 == 0) goto L_1E5A7B8;
            System.Collections.Generic.List<ModelFactionShipIntel>.ctor(x0);
            this.<Ships>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5A7B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
