// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ScenarioOptions
// TypeDefIndex: 1529
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ScenarioOptions
{
    public class ScenarioOptionsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public ScenarioOptions ScenarioOptions; // 0x18

        // ---- Methods ----

        // RVA: 0x2009254 Offset: 0x2009254
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B43A) & 1) != 0) {
                x1 = world;
                x19 = &slot(typeof(UnityEngine.Debug));
                goto L_2009290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("This component is obsolete" /* string literal */);
            *(0x3B0B43A) = 1;
            x19 = &slot(typeof(UnityEngine.Debug));
            L_2009290:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = &slot("This component is obsolete" /* string literal */);
                goto L_20092A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = &slot("This component is obsolete" /* string literal */);
            L_20092A8:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
        }

        // RVA: 0x20092BC Offset: 0x20092BC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
