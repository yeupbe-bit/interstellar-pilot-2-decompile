// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1015
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class RandomUniverseEventsController : MonoBehaviour
    {
        // ---- Fields ----
        public float MaxTimeBetweenEvents; // 0x18
        public float MinTimeBetweenEvents; // 0x1C
        public double NextEventTime; // 0x20

        // ---- Methods ----

        // RVA: 0x1F013BC Offset: 0x1F013BC
        public void GenerateEvent()
        {
            if ((*(0x3B0AA8D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<RandomUniverseEvent>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<RandomUniverseEvent>()));
                goto L_1F0141C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<RandomUniverseEvent>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<RandomUniverseEvent>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA8D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<RandomUniverseEvent>()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<RandomUniverseEvent>()));
            L_1F0141C:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F01448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t2;
            L_1F01448:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1F01480;
            if (x19 == 0) {
                x0 = t3;
                goto L_1F01490;
            }
            goto MEM64(MEM64(x19) + 0x178); // indirect jump / switch
            L_1F01480:
            return;
            L_1F01490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01494 Offset: 0x1F01494
        public void Init()
        {
            if ((*(0x3B0AA8E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F014CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AA8E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F014CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F014DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F014DC:
            if (*(0x3B067FB) != 0) goto L_1F014FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F014FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F01510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F01510:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0154C;
            t1 = UnityEngine.Random.get_value();
            this.NextEventTime = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) + ((int)((t1 * this.MaxTimeBetweenEvents))));
            return;
            L_1F0154C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01550 Offset: 0x1F01550
        private void UpdateNextEventTime()
        {
            t1 = Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEventsController.GetNextEventTime(this);
            this.NextEventTime = t1;
            return;
        }

        // RVA: 0x1F01644 Offset: 0x1F01644
        private void Update()
        {
            if ((*(0x3B0AA8F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F01678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AA8F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F01678:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0168C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0168C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F01724;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F016A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F016A4:
            if (*(0x3B067FB) != 0) goto L_1F016C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F016C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F016D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F016D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F01730;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1F01730;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 1) goto L_1F01724;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0xE0) == 0) goto L_1F01730;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0xE0) + 0x600) <= this.NextEventTime) goto L_1F01724;
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEventsController.GenerateEvent(this);
            t1 = Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEventsController.GetNextEventTime(this);
            this.NextEventTime = t1;
            L_1F01724:
            return;
            L_1F01730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01568 Offset: 0x1F01568
        private double GetNextEventTime()
        {
            if ((*(0x3B0AA90) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F015A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AA90) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F015A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F015B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F015B4:
            if (*(0x3B067FB) != 0) goto L_1F015D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F015D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F015E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F015E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F01640;
            t1 = UnityEngine.Random.get_value();
            return x0;
            L_1F01640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01734 Offset: 0x1F01734
        public void .ctor()
        {
            this.MaxTimeBetweenEvents = *(0x2B42498);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
