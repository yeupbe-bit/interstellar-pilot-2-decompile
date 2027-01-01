// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Factions
// TypeDefIndex: 10062
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Factions
{
    public class ModelFactionTransaction
    {
        // ---- Fields ----
        private FactionTransactionType <TransactionType>k__BackingField; // 0x10
        private FactionTransactionTaxType <TaxType>k__BackingField; // 0x14
        private int <Value>k__BackingField; // 0x18
        private int <CurrentBalance>k__BackingField; // 0x1C
        private ModelUnit <LocationUnit>k__BackingField; // 0x20
        private ModelFaction <OtherFaction>k__BackingField; // 0x28
        private ModelCargoClass <RelatedCargoClass>k__BackingField; // 0x30
        private ModelUnitClass <RelatedUnitClass>k__BackingField; // 0x34
        private double <GameWorldTime>k__BackingField; // 0x38
        private Nullable<int> <RelatedCount>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5FE84 Offset: 0x1E5FE84
        public FactionTransactionType get_TransactionType()
        {
            return this.<TransactionType>k__BackingField;
        }

        // RVA: 0x1E5FE8C Offset: 0x1E5FE8C
        public void set_TransactionType(FactionTransactionType value)
        {
            this.<TransactionType>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FE94 Offset: 0x1E5FE94
        public FactionTransactionTaxType get_TaxType()
        {
            return this.<TaxType>k__BackingField;
        }

        // RVA: 0x1E5FE9C Offset: 0x1E5FE9C
        public void set_TaxType(FactionTransactionTaxType value)
        {
            this.<TaxType>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FEA4 Offset: 0x1E5FEA4
        public int get_Value()
        {
            return this.<Value>k__BackingField;
        }

        // RVA: 0x1E5FEAC Offset: 0x1E5FEAC
        public void set_Value(int value)
        {
            this.<Value>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FEB4 Offset: 0x1E5FEB4
        public int get_CurrentBalance()
        {
            return this.<CurrentBalance>k__BackingField;
        }

        // RVA: 0x1E5FEBC Offset: 0x1E5FEBC
        public void set_CurrentBalance(int value)
        {
            this.<CurrentBalance>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FEC4 Offset: 0x1E5FEC4
        public ModelUnit get_LocationUnit()
        {
            return this.<LocationUnit>k__BackingField;
        }

        // RVA: 0x1E5FECC Offset: 0x1E5FECC
        public void set_LocationUnit(ModelUnit value)
        {
            this.<LocationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5FED4 Offset: 0x1E5FED4
        public ModelFaction get_OtherFaction()
        {
            return this.<OtherFaction>k__BackingField;
        }

        // RVA: 0x1E5FEDC Offset: 0x1E5FEDC
        public void set_OtherFaction(ModelFaction value)
        {
            this.<OtherFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5FEE4 Offset: 0x1E5FEE4
        public ModelCargoClass get_RelatedCargoClass()
        {
            return this.<RelatedCargoClass>k__BackingField;
        }

        // RVA: 0x1E5FEEC Offset: 0x1E5FEEC
        public void set_RelatedCargoClass(ModelCargoClass value)
        {
            this.<RelatedCargoClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FEF4 Offset: 0x1E5FEF4
        public ModelUnitClass get_RelatedUnitClass()
        {
            return this.<RelatedUnitClass>k__BackingField;
        }

        // RVA: 0x1E5FEFC Offset: 0x1E5FEFC
        public void set_RelatedUnitClass(ModelUnitClass value)
        {
            this.<RelatedUnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FF04 Offset: 0x1E5FF04
        public double get_GameWorldTime()
        {
            return this;
        }

        // RVA: 0x1E5FF0C Offset: 0x1E5FF0C
        public void set_GameWorldTime(double value)
        {
            this.<GameWorldTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FF14 Offset: 0x1E5FF14
        public Nullable<int> get_RelatedCount()
        {
            return this.<RelatedCount>k__BackingField;
        }

        // RVA: 0x1E5FF1C Offset: 0x1E5FF1C
        public void set_RelatedCount(Nullable<int> value)
        {
            this.<RelatedCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FF24 Offset: 0x1E5FF24
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
