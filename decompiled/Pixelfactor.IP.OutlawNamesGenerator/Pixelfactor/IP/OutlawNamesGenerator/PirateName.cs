// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: Pixelfactor.IP.OutlawNamesGenerator
// TypeDefIndex: 11623
// ============================================================================
namespace Pixelfactor.IP.OutlawNamesGenerator
{
    public class PirateName
    {
        // ---- Fields ----
        private PirateNamePrefixType <PrefixType>k__BackingField; // 0x10
        private string <SingularName>k__BackingField; // 0x18
        private string <PluralName>k__BackingField; // 0x20
        private GenderChoice <Gender>k__BackingField; // 0x28
        private bool <AllowNameAfterCount>k__BackingField; // 0x2C

        // ---- Methods ----

        // RVA: 0x1D7E954 Offset: 0x1D7E954
        public PirateNamePrefixType get_PrefixType()
        {
            return this.<PrefixType>k__BackingField;
        }

        // RVA: 0x1D7E95C Offset: 0x1D7E95C
        public void set_PrefixType(PirateNamePrefixType value)
        {
            this.<PrefixType>k__BackingField = value;
            return;
        }

        // RVA: 0x1D7E964 Offset: 0x1D7E964
        public string get_SingularName()
        {
            return this.<SingularName>k__BackingField;
        }

        // RVA: 0x1D7E96C Offset: 0x1D7E96C
        public void set_SingularName(string value)
        {
            this.<SingularName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1D7E974 Offset: 0x1D7E974
        public string get_PluralName()
        {
            return this.<PluralName>k__BackingField;
        }

        // RVA: 0x1D7E97C Offset: 0x1D7E97C
        public void set_PluralName(string value)
        {
            this.<PluralName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1D7E984 Offset: 0x1D7E984
        public GenderChoice get_Gender()
        {
            return this.<Gender>k__BackingField;
        }

        // RVA: 0x1D7E98C Offset: 0x1D7E98C
        public void set_Gender(GenderChoice value)
        {
            this.<Gender>k__BackingField = value;
            return;
        }

        // RVA: 0x1D7E994 Offset: 0x1D7E994
        public bool get_AllowNameAfterCount()
        {
            return this.<AllowNameAfterCount>k__BackingField;
        }

        // RVA: 0x1D7E99C Offset: 0x1D7E99C
        public void set_AllowNameAfterCount(bool value)
        {
            this.<AllowNameAfterCount>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1D7E9A8 Offset: 0x1D7E9A8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
