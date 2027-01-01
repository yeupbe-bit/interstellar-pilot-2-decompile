// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes
// TypeDefIndex: 1516
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes
{
    public class SetAllSecurityLevelsSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200633C Offset: 0x200633C
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B429) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2006384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Set all security levels..." /* string literal */);
            *(0x3B0B429) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2006384:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2006394;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2006394:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20063CC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Set all security levels..." /* string literal */);
                goto L_20063B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Set all security levels..." /* string literal */);
            L_20063B8:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_20063CC:
            if (world == 0) goto L_20063E8;
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(world); // tail call
            return;
            L_20063E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20063EC Offset: 0x20063EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
