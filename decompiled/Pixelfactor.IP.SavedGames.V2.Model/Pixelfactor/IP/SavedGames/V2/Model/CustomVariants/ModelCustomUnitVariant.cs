// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.CustomVariants
// TypeDefIndex: 10083
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.CustomVariants
{
    public class ModelCustomUnitVariant
    {
        // ---- Fields ----
        private string <Name>k__BackingField; // 0x10
        private string <Description>k__BackingField; // 0x18
        private ModelUnitClass <UnitClass>k__BackingField; // 0x20
        private List<ModelCustomUnitVariantBayMod> <BayMods>k__BackingField; // 0x28
        private List<ModelCustomUnitVariantCargoBayItem> <CargoItems>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E60490 Offset: 0x1E60490
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1E60498 Offset: 0x1E60498
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E604A0 Offset: 0x1E604A0
        public string get_Description()
        {
            return this.<Description>k__BackingField;
        }

        // RVA: 0x1E604A8 Offset: 0x1E604A8
        public void set_Description(string value)
        {
            this.<Description>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E604B0 Offset: 0x1E604B0
        public ModelUnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1E604B8 Offset: 0x1E604B8
        public void set_UnitClass(ModelUnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E604C0 Offset: 0x1E604C0
        public List<ModelCustomUnitVariantBayMod> get_BayMods()
        {
            return this.<BayMods>k__BackingField;
        }

        // RVA: 0x1E604C8 Offset: 0x1E604C8
        public void set_BayMods(List<ModelCustomUnitVariantBayMod> value)
        {
            this.<BayMods>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E604D0 Offset: 0x1E604D0
        public List<ModelCustomUnitVariantCargoBayItem> get_CargoItems()
        {
            return this.<CargoItems>k__BackingField;
        }

        // RVA: 0x1E604D8 Offset: 0x1E604D8
        public void set_CargoItems(List<ModelCustomUnitVariantCargoBayItem> value)
        {
            this.<CargoItems>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E604E0 Offset: 0x1E604E0
        public void .ctor()
        {
            if ((*(0x3B0A3D4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>));
                x21 = &slot("" /* string literal */);
                goto L_1E60550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0A3D4) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>));
            x21 = &slot("" /* string literal */);
            L_1E60550:
            this.<Name>k__BackingField = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x10), MEM64(x21));
            this.<Description>k__BackingField = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x21));
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E605F0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<BayMods>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>));
            if (x0 == 0) goto L_1E605F0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<CargoItems>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E605F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
