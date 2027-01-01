// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Bars
// TypeDefIndex: 2280
// ============================================================================
namespace Pixelfactor.IP.Engine.Bars
{
    public struct BarName
    {
        // ---- Fields ----
        public string Name; // 0x0
        public string ShortName; // 0x8

        // ---- Methods ----

        // RVA: 0x2149614 Offset: 0x2149614
        public void .ctor(string name, string shortName)
        {
            this.ShortName = 0;
            this.Name = name;
            IL2CPP_WRITE_BARRIER(this, name);
            MEM64((this + 0x8)) = shortName;
            IL2CPP_WRITE_BARRIER((this + 0x8), shortName); // tail call
            return;
        }
    }
}
