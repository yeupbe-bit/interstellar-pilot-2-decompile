// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1257
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DebrisMaker : MonoBehaviour
    {
        // ---- Fields ----
        public DebrisSimple[] DebrisPrefabs; // 0x18
        public int MaxCount; // 0x20
        public int MinCount; // 0x24

        // ---- Methods ----

        // RVA: 0x1F6C9D0 Offset: 0x1F6C9D0
        public void CreateDebris(EngineASX engine, Vector3 position)
        {
            if ((*(0x3B0AECD) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = engine;
                x20 = this;
                goto L_1F6CA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<DebrisSimple>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AECD) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F6CA28:
            t1 = UnityEngine.Random.Range(this.MinCount, this.MaxCount);
            if (t1 < 1) goto L_1F6CAC0;
            x21 = t1;
            x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<DebrisSimple>()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F6CA50:
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.DebrisPrefabs);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t2;
                goto L_1F6CA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t2;
            L_1F6CA74:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F6CAB8;
            if (x22 == 0) {
                x0 = t3;
                goto L_1F6CADC;
            }
            t4 = UnityEngine.Component.get_gameObject(x22);
            if (engine == 0) {
                x0 = t4;
                goto L_1F6CADC;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayPooledDebris(engine, t4, 0);
            L_1F6CAB8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1F6CA50;
            }
            L_1F6CAC0:
            return;
            L_1F6CADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6CAE0 Offset: 0x1F6CAE0
        public void .ctor()
        {
            this.MaxCount = *(0x2B42B70);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
