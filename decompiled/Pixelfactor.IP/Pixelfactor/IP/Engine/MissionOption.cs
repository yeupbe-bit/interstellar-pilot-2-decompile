// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1316
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public struct MissionOption
    {
        // ---- Fields ----
        private string <Title>k__BackingField; // 0x0
        private string <MethodName>k__BackingField; // 0x8

        // ---- Methods ----

        // RVA: 0x1FA93B4 Offset: 0x1FA93B4
        public string get_Title()
        {
            return this.<Title>k__BackingField;
        }

        // RVA: 0x1FA93BC Offset: 0x1FA93BC
        private void set_Title(string value)
        {
            this.<Title>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x1FA93C4 Offset: 0x1FA93C4
        public string get_MethodName()
        {
            return this.<MethodName>k__BackingField;
        }

        // RVA: 0x1FA93CC Offset: 0x1FA93CC
        private void set_MethodName(string value)
        {
            this.<MethodName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }

        // RVA: 0x1FA93D4 Offset: 0x1FA93D4
        public void .ctor(string title, string methodName)
        {
            this.<MethodName>k__BackingField = 0;
            this.<Title>k__BackingField = title;
            IL2CPP_WRITE_BARRIER(this, title);
            MEM64((this + 0x8)) = methodName;
            IL2CPP_WRITE_BARRIER((this + 0x8), methodName); // tail call
            return;
        }
    }
}
