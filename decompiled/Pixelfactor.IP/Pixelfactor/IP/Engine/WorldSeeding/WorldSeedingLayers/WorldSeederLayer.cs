// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1508
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class WorldSeederLayer : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200478C Offset: 0x200478C
        public void Seed(WorldBase world)
        {
            if ((*(0x3B0B41A) & 1) != 0) {
                x19 = world;
                x20 = this;
                x22 = &slot("SeedLayer" /* string literal */);
                goto L_20047C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("SeedLayer" /* string literal */);
            *(0x3B0B41A) = 1;
            x22 = &slot("SeedLayer" /* string literal */);
            L_20047C8:
            UnityEngine.Component.SendMessage(this, MEM64(x22), world, 0); // tail call
            return;
        }

        // RVA: 0x20047EC Offset: 0x20047EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
