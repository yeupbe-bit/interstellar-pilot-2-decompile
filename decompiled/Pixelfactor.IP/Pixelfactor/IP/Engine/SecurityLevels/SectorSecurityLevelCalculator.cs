// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SecurityLevels
// TypeDefIndex: 1681
// ============================================================================
namespace Pixelfactor.IP.Engine.SecurityLevels
{
    public class SectorSecurityLevelCalculator : MonoBehaviour
    {
        // ---- Fields ----
        private int currentSectorIndex; // 0x18
        private float nextUpdateTime; // 0x1C
        private const float updateInterval = 1;

        // ---- Methods ----

        // RVA: 0x2026424 Offset: 0x2026424
        private void Update()
        {
            if ((*(0x3B0B516) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2026474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0B516) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2026474:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2026488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2026488:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2026608;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdateTime) goto L_2026608;
            this.currentSectorIndex = (this.currentSectorIndex + 1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = (this.currentSectorIndex + 1);
                goto L_20264C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = (this.currentSectorIndex + 1);
            L_20264C4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20264E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20264E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20264F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20264F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2026618;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_2026618;
            if (x22 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_2026520;
            x22 = this.currentSectorIndex;
            goto L_2026528;
            L_2026520:
            this.currentSectorIndex = 0;
            x22 = 0;
            L_2026528:
            if (MEM32(x0 + 0xE0) != 0) goto L_2026534;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2026534:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2026550;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2026550:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2026564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2026564:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2026618;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_2026618;
            if (x22 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_20265F4;
            if (MEM32(x0 + 0xE0) != 0) goto L_2026590;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2026590:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20265AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20265AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20265C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20265C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2026618;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2026618;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.currentSectorIndex);
            if (t2 == 0) {
                x0 = t2;
                goto L_2026618;
            }
            Pixelfactor.IP.Engine.Sector.RefreshSecurityLevel(t2);
            L_20265F4:
            t3 = UnityEngine.Time.get_time();
            this.nextUpdateTime = (t3 + ?);
            L_2026608:
            return;
            L_2026618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202661C Offset: 0x202661C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
