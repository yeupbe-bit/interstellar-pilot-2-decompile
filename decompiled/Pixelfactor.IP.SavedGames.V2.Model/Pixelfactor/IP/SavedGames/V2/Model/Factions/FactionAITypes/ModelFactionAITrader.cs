// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes
// TypeDefIndex: 10076
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes
{
    public class ModelFactionAITrader : ModelFactionAI
    {
        // ---- Fields ----
        private bool <TradeOnlySpecificCargoTypes>k__BackingField; // 0x58
        private List<ModelCargoClass> <TradeSpecificCargoTypes>k__BackingField; // 0x60

        // ---- Methods ----

        // RVA: 0x1E5FFC8 Offset: 0x1E5FFC8
        public bool get_TradeOnlySpecificCargoTypes()
        {
            return this.<TradeOnlySpecificCargoTypes>k__BackingField;
        }

        // RVA: 0x1E5FFD0 Offset: 0x1E5FFD0
        public void set_TradeOnlySpecificCargoTypes(bool value)
        {
            this.<TradeOnlySpecificCargoTypes>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5FFDC Offset: 0x1E5FFDC
        public List<ModelCargoClass> get_TradeSpecificCargoTypes()
        {
            return this.<TradeSpecificCargoTypes>k__BackingField;
        }

        // RVA: 0x1E5FFE4 Offset: 0x1E5FFE4
        public void set_TradeSpecificCargoTypes(List<ModelCargoClass> value)
        {
            this.<TradeSpecificCargoTypes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1E5FFEC Offset: 0x1E5FFEC
        public override FactionAIType get_AIType()
        {
            return 1;
        }

        // RVA: 0x1E5FFF4 Offset: 0x1E5FFF4
        public void .ctor()
        {
            if ((*(0x3B0A3D0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelCargoClass>));
                goto L_1E60034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCargoClass>));
            *(0x3B0A3D0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelCargoClass>));
            L_1E60034:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E60074;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.<TradeSpecificCargoTypes>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionAI.ctor(this); // tail call
            return;
            L_1E60074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
