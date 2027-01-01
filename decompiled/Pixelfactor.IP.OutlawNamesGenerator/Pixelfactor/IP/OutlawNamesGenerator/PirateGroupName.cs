// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: Pixelfactor.IP.OutlawNamesGenerator
// TypeDefIndex: 11622
// ============================================================================
namespace Pixelfactor.IP.OutlawNamesGenerator
{
    public class PirateGroupName
    {
        // ---- Fields ----
        private string <Name>k__BackingField; // 0x10
        private bool <CanMixWithCount>k__BackingField; // 0x18
        private GenderChoice <Gender>k__BackingField; // 0x1C

        // ---- Methods ----

        // RVA: 0x1D7E918 Offset: 0x1D7E918
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1D7E920 Offset: 0x1D7E920
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1D7E928 Offset: 0x1D7E928
        public bool get_CanMixWithCount()
        {
            return this.<CanMixWithCount>k__BackingField;
        }

        // RVA: 0x1D7E930 Offset: 0x1D7E930
        public void set_CanMixWithCount(bool value)
        {
            this.<CanMixWithCount>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1D7E93C Offset: 0x1D7E93C
        public GenderChoice get_Gender()
        {
            return this.<Gender>k__BackingField;
        }

        // RVA: 0x1D7E944 Offset: 0x1D7E944
        public void set_Gender(GenderChoice value)
        {
            this.<Gender>k__BackingField = value;
            return;
        }

        // RVA: 0x1D7E94C Offset: 0x1D7E94C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
