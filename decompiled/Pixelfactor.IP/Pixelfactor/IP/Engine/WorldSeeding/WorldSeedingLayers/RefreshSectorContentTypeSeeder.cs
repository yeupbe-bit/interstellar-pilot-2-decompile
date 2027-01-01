// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1499
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class RefreshSectorContentTypeSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FFE864 Offset: 0x1FFE864
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3FB) & 1) != 0) {
                x1 = world;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FFE8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Refreshing sector content..." /* string literal */);
            *(0x3B0B3FB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FFE8B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FFE8C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFE8C0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFE900;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot("Refreshing sector content..." /* string literal */);
                goto L_1FFE8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot("Refreshing sector content..." /* string literal */);
            L_1FFE8EC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FFE900:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FFE910;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FFE910:
            if (*(0x3B067FB) != 0) goto L_1FFE930;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFE930:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FFE944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FFE944:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FFE960;
            }
            Pixelfactor.IP.Engine.EngineASX.RefreshSectorContentType(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1FFE960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFE964 Offset: 0x1FFE964
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
