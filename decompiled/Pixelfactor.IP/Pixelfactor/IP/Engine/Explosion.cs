// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1103
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Explosion : MonoBehaviour
    {
        // ---- Fields ----
        public ExplosionClass ExplosionClass; // 0x18
        public bool IgnoreShields; // 0x20
        private bool isReady; // 0x21
        public Faction SourceFaction; // 0x28
        public Unit SourceUnit; // 0x30

        // ---- Methods ----

        // RVA: 0x1F14B98 Offset: 0x1F14B98
        public void Init()
        {
            this.isReady = 1;
            return;
        }

        // RVA: 0x1F14BA4 Offset: 0x1F14BA4
        private void Update()
        {
            if ((*(0x3B0AB24) & 1) != 0) {
                x19 = this;
                goto L_1F14BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB24) = 1;
            L_1F14BD0:
            if (this.isReady == 0) goto L_1F14C18;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ExplosionClass;
                goto L_1F14BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ExplosionClass;
            L_1F14BF4:
            UnityEngine.Object.op_Inequality(x20, 0);
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1F14C18:
            return;
        }

        // RVA: 0x1F14C24 Offset: 0x1F14C24
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
