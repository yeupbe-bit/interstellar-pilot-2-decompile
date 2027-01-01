// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ScenarioOptions
// TypeDefIndex: 1528
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ScenarioOptions
{
    public class ScenarioOptions : MonoBehaviour
    {
        // ---- Fields ----
        public bool FactionSpawningEnabled; // 0x18
        public bool AsteroidRespawningEnabled; // 0x19
        public float AsteroidRespawnTime; // 0x1C
        public RespawnOnDeathPreference RespawnOnDeath; // 0x20
        public bool Permadeath; // 0x24
        public bool AllowTeleporting; // 0x25
        public bool PlayerPropertyAttackNotifications; // 0x26
        public bool AllowStationCapture; // 0x27
        public bool AllowAbandonShip; // 0x28
        public bool AllowGodMode; // 0x29

        // ---- Methods ----

        // RVA: 0x2009194 Offset: 0x2009194
        public void ApplyOptions(WorldBase world)
        {
            if ((*(0x3B0B439) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20091C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B439) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20091C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20091D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20091D8:
            if (*(0x3B067FB) != 0) goto L_20091F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20091F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200920C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200920C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_200922C;
            }
            Pixelfactor.IP.Engine.EngineASX.SetFactionSpawningEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10), this.FactionSpawningEnabled); // tail call
            return;
            L_200922C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2009230 Offset: 0x2009230
        public void .ctor()
        {
            this.FactionSpawningEnabled = 0x101;
            this.AsteroidRespawnTime = 0x3f000000;
            this.AllowTeleporting = 0x1010101;
            this.AllowGodMode = 0x1010101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
