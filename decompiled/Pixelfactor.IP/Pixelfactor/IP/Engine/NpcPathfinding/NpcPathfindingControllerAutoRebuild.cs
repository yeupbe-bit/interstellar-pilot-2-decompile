// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.NpcPathfinding
// TypeDefIndex: 1749
// ============================================================================
namespace Pixelfactor.IP.Engine.NpcPathfinding
{
    public class NpcPathfindingControllerAutoRebuild : MonoBehaviour
    {
        // ---- Fields ----
        private float lastRebuild; // 0x18
        public float RebuildFrequency; // 0x1C

        // ---- Methods ----

        // RVA: 0x206F228 Offset: 0x206F228
        private void Update()
        {
            if ((*(0x3B0B6D5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206F25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B6D5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206F25C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206F270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206F270:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206F304;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastRebuild + this.RebuildFrequency)) goto L_206F304;
            t2 = UnityEngine.Time.get_time();
            this.lastRebuild = t2;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_206F2B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_206F2B0:
            if (*(0x3B067FB) != 0) goto L_206F2D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206F2D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206F2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206F2E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206F310;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108);
                goto L_206F310;
            }
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.Rebuild(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108)); // tail call
            return;
            L_206F304:
            return;
            L_206F310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206F314 Offset: 0x206F314
        public void .ctor()
        {
            this.RebuildFrequency = 0x3e800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
