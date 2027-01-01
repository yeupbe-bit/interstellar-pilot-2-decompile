// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: Pixelfactor.IP.OutlawNamesGenerator
// TypeDefIndex: 11620
// ============================================================================
namespace Pixelfactor.IP.OutlawNamesGenerator
{
    public class GeneratedPirateName
    {
        // ---- Fields ----
        private string <Name>k__BackingField; // 0x10
        private string <ShortName>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1D7E5F8 Offset: 0x1D7E5F8
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1D7E600 Offset: 0x1D7E600
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1D7E608 Offset: 0x1D7E608
        public string get_ShortName()
        {
            return this.<ShortName>k__BackingField;
        }

        // RVA: 0x1D7E610 Offset: 0x1D7E610
        public void set_ShortName(string value)
        {
            this.<ShortName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1D7E618 Offset: 0x1D7E618
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
