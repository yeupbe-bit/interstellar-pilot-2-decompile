// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1016
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class RandomUniverseEventsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        private WorldBase world; // 0x18

        // ---- Methods ----

        // RVA: 0x1F01748 Offset: 0x1F01748
        private void Awake()
        {
            if ((*(0x3B0AA91) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<WorldBase>()));
                goto L_1F017A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<WorldBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEventsSeeder.World_NewGame()));
            *(0x3B0AA91) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<WorldBase>()));
            L_1F017A0:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.world = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F0180C;
            Pixelfactor.IP.Engine.WorldBase.NewGameHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEventsSeeder.World_NewGame()));
            if (MEM64((this + 0x18)) == 0) goto L_1F0180C;
            Pixelfactor.IP.Engine.WorldBase.add_NewGame(MEM64((this + 0x18)), x0); // tail call
            return;
            L_1F0180C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01810 Offset: 0x1F01810
        private void World_NewGame(WorldBase sender)
        {
        }

        // RVA: 0x1F01814 Offset: 0x1F01814
        private void Seed()
        {
            if ((*(0x3B0AA92) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<RandomUniverseEvent>()));
                goto L_1F0184C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<RandomUniverseEvent>()));
            *(0x3B0AA92) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<RandomUniverseEvent>()));
            L_1F0184C:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F018E0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F018CC;
            x0 = t1;
            x19 = t1;
            x22 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1F01870:
            if (x22 >= x8) goto L_1F018DC;
            if (MEM64((x19 + x22) + 0x20) == 0) goto L_1F018E0;
            t2 = UnityEngine.Random.Range(MEM32(MEM64((x19 + x22) + 0x20) + 0x18), (MEM32(MEM64((x19 + x22) + 0x20) + 0x1C) + 1));
            if (t2 < 1) {
                x0 = t2;
                goto L_1F018BC;
            }
            x20 = MEM64((x19 + x22) + 0x20);
            x21 = t2;
            L_1F018A0:
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, 1, MEM64(MEM64(x20) + 0x180), x3, x4, x5, x6, x7);
            if (t2 != 1) {
                x21 = (x21 - 1);
                goto L_1F018A0;
            }
            x0 = t3;
            L_1F018BC:
            if ((x22 + 1) < MEM32(x19 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F01870;
            }
            L_1F018CC:
            return;
            L_1F018DC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F018E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F018E4 Offset: 0x1F018E4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
