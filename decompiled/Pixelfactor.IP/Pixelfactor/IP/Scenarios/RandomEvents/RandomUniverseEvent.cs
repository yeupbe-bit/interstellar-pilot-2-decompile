// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1014
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class RandomUniverseEvent : MonoBehaviour
    {
        // ---- Fields ----
        public int MinSeedCount; // 0x18
        public int MaxSeedCount; // 0x1C
        public WorldBase World; // 0x20

        // ---- Methods ----

        // RVA: 0x1F012DC Offset: 0x1F012DC
        public void GenerateSilent()
        {
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
        }

        // RVA: 0x1F012EC Offset: 0x1F012EC
        public void GenerateWithNotifications()
        {
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
        }

        // RVA: 0x1F012FC Offset: 0x1F012FC
        public virtual void Generate(bool silent = False)
        {
            return;
        }

        // RVA: 0x1F01300 Offset: 0x1F01300
        private void Awake()
        {
            if ((*(0x3B0AA8C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F01344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.ComponentExtensions.FindInParents<WorldBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA8C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F01344:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.World;
                goto L_1F0135C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = this.World;
            L_1F0135C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F013A0;
            t2 = Pixelfactor.IP.ComponentExtensions.FindInParents<object>(this);
            this.World = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1F013A0:
            return;
        }

        // RVA: 0x1F013B0 Offset: 0x1F013B0
        private void Start()
        {
            return;
        }

        // RVA: 0x1F013B4 Offset: 0x1F013B4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
