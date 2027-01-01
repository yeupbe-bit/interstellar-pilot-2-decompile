// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2005
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionTransaction
    {
        // ---- Fields ----
        private double <GameWorldTime>k__BackingField; // 0x10
        private FactionTransactionType <TransactionType>k__BackingField; // 0x18
        private int <Value>k__BackingField; // 0x1C
        private int <CurrentBalance>k__BackingField; // 0x20
        private Unit <Location>k__BackingField; // 0x28
        private Faction <OtherFaction>k__BackingField; // 0x30
        private CargoClass <RelatedCargoClass>k__BackingField; // 0x38
        private UnitClass <RelatedUnitClass>k__BackingField; // 0x40
        private FactionTransactionTaxType <TaxType>k__BackingField; // 0x48
        private Nullable<int> <RelatedCount>k__BackingField; // 0x4C

        // ---- Methods ----

        // RVA: 0x2103398 Offset: 0x2103398
        public double get_GameWorldTime()
        {
            return this;
        }

        // RVA: 0x21033A0 Offset: 0x21033A0
        public void set_GameWorldTime(double value)
        {
            this.<GameWorldTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x21033A8 Offset: 0x21033A8
        public FactionTransactionType get_TransactionType()
        {
            return this.<TransactionType>k__BackingField;
        }

        // RVA: 0x21033B0 Offset: 0x21033B0
        public void set_TransactionType(FactionTransactionType value)
        {
            this.<TransactionType>k__BackingField = value;
            return;
        }

        // RVA: 0x21033B8 Offset: 0x21033B8
        public int get_Value()
        {
            return this.<Value>k__BackingField;
        }

        // RVA: 0x21033C0 Offset: 0x21033C0
        public void set_Value(int value)
        {
            this.<Value>k__BackingField = value;
            return;
        }

        // RVA: 0x21033C8 Offset: 0x21033C8
        public int get_CurrentBalance()
        {
            return this.<CurrentBalance>k__BackingField;
        }

        // RVA: 0x21033D0 Offset: 0x21033D0
        public void set_CurrentBalance(int value)
        {
            this.<CurrentBalance>k__BackingField = value;
            return;
        }

        // RVA: 0x21033D8 Offset: 0x21033D8
        public Unit get_Location()
        {
            return this.<Location>k__BackingField;
        }

        // RVA: 0x21033E0 Offset: 0x21033E0
        public void set_Location(Unit value)
        {
            this.<Location>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x21033E8 Offset: 0x21033E8
        public Faction get_OtherFaction()
        {
            return this.<OtherFaction>k__BackingField;
        }

        // RVA: 0x21033F0 Offset: 0x21033F0
        public void set_OtherFaction(Faction value)
        {
            this.<OtherFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x21033F8 Offset: 0x21033F8
        public CargoClass get_RelatedCargoClass()
        {
            return this.<RelatedCargoClass>k__BackingField;
        }

        // RVA: 0x2103400 Offset: 0x2103400
        public void set_RelatedCargoClass(CargoClass value)
        {
            this.<RelatedCargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x2103408 Offset: 0x2103408
        public UnitClass get_RelatedUnitClass()
        {
            return this.<RelatedUnitClass>k__BackingField;
        }

        // RVA: 0x2103410 Offset: 0x2103410
        public void set_RelatedUnitClass(UnitClass value)
        {
            this.<RelatedUnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x2103418 Offset: 0x2103418
        public FactionTransactionTaxType get_TaxType()
        {
            return this.<TaxType>k__BackingField;
        }

        // RVA: 0x2103420 Offset: 0x2103420
        public void set_TaxType(FactionTransactionTaxType value)
        {
            this.<TaxType>k__BackingField = value;
            return;
        }

        // RVA: 0x2103428 Offset: 0x2103428
        public Nullable<int> get_RelatedCount()
        {
            return this.<RelatedCount>k__BackingField;
        }

        // RVA: 0x2103430 Offset: 0x2103430
        public void set_RelatedCount(Nullable<int> value)
        {
            this.<RelatedCount>k__BackingField = value;
            return;
        }

        // RVA: 0x2103438 Offset: 0x2103438
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
