// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1354
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AutoRecycleParticleSystem : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FC0590 Offset: 0x1FC0590
        private void Update()
        {
            if ((*(0x3B0B232) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
                goto L_1FC05DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B232) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
            L_1FC05DC:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC06DC;
            }
            t2 = UnityEngine.ParticleSystem.IsAlive(t1);
            if ((t2 & 1) != 0) goto L_1FC06D0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC0610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC0610:
            if (*(0x3B067FB) != 0) goto L_1FC0630;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC0630:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC064C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC064C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC0668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1FC0668:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC06D0;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FC06DC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x570);
                goto L_1FC0694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x570);
            L_1FC0694:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FC06D0;
            t5 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(x20 + 0x570) == 0) {
                x0 = t5;
                goto L_1FC06DC;
            }
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(MEM64(x20 + 0x570), t5); // tail call
            return;
            L_1FC06D0:
            return;
            L_1FC06DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC06E0 Offset: 0x1FC06E0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
