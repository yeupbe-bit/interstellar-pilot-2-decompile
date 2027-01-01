// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1095
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ScenarioLoadData
    {
        // ---- Fields ----
        public string FullSaveGamePath; // 0x10
        public ScenarioInfo ScenarioInfo; // 0x18
        public Version SaveVersion; // 0x20
        public WorldSeedSettings SeedSettings; // 0x28
        public int CustomSeed; // 0x30

        // ---- Methods ----

        // RVA: 0x1F10E1C Offset: 0x1F10E1C
        public void .ctor()
        {
            this.CustomSeed = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
