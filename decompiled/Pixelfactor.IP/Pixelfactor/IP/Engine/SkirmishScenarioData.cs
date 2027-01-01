// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1422
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SkirmishScenarioData : ScenarioLoadData
    {
        // ---- Fields ----
        public Sector Sector; // 0x38
        public List<SkirmishTeamParams> Teams; // 0x40
        public bool RandomShipComponents; // 0x48

        // ---- Methods ----

        // RVA: 0x1FE5A3C Offset: 0x1FE5A3C
        public void .ctor()
        {
            Pixelfactor.IP.Engine.ScenarioLoadData.ctor(this); // tail call
            return;
        }
    }
}
