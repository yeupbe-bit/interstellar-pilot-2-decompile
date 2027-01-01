// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Treaties
// TypeDefIndex: 1634
// ============================================================================
namespace Pixelfactor.IP.Engine.Treaties
{
    public class TreatyBase
    {
        // ---- Fields ----
        private int <UniqueId>k__BackingField; // 0x10
        private Faction <FirstFaction>k__BackingField; // 0x18
        private Faction <OtherFaction>k__BackingField; // 0x20
        private Nullable<double> <EndTime>k__BackingField; // 0x28
        private TreatyType <TreatyType>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x2024EC0 Offset: 0x2024EC0
        public int get_UniqueId()
        {
            return this.<UniqueId>k__BackingField;
        }

        // RVA: 0x2024EC8 Offset: 0x2024EC8
        public void set_UniqueId(int value)
        {
            this.<UniqueId>k__BackingField = value;
            return;
        }

        // RVA: 0x2024ED0 Offset: 0x2024ED0
        public Faction get_FirstFaction()
        {
            return this.<FirstFaction>k__BackingField;
        }

        // RVA: 0x2024ED8 Offset: 0x2024ED8
        public void set_FirstFaction(Faction value)
        {
            this.<FirstFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2024EE0 Offset: 0x2024EE0
        public Faction get_OtherFaction()
        {
            return this.<OtherFaction>k__BackingField;
        }

        // RVA: 0x2024EE8 Offset: 0x2024EE8
        public void set_OtherFaction(Faction value)
        {
            this.<OtherFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2024EF0 Offset: 0x2024EF0
        public Nullable<double> get_EndTime()
        {
            return this.<EndTime>k__BackingField;
        }

        // RVA: 0x2024EFC Offset: 0x2024EFC
        public void set_EndTime(Nullable<double> value)
        {
            this.<EndTime>k__BackingField = value;
            MEM64(this + 0x30) = x2;
            return;
        }

        // RVA: 0x2024F04 Offset: 0x2024F04
        public TreatyType get_TreatyType()
        {
            return this.<TreatyType>k__BackingField;
        }

        // RVA: 0x2024F0C Offset: 0x2024F0C
        public void set_TreatyType(TreatyType value)
        {
            this.<TreatyType>k__BackingField = value;
            return;
        }

        // RVA: 0x2024F14 Offset: 0x2024F14
        public virtual void Init()
        {
            return;
        }

        // RVA: 0x2024F18 Offset: 0x2024F18
        public virtual void OnSigned()
        {
            return;
        }

        // RVA: 0x2024F1C Offset: 0x2024F1C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
