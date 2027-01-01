// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1006
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class AsteroidYieldEvent : RandomUniverseEvent
    {
        // ---- Methods ----

        // RVA: 0x1EE15DC Offset: 0x1EE15DC
        public override void Generate(bool silent = False)
        {
            if ((*(0x3B0A919) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EE1610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A919) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EE1610:
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEvent.Generate(this, 0);
            t1 = Pixelfactor.IP.Scenarios.RandomEvents.AsteroidYieldEvent.FindRandomAsteroid(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EE1640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1EE1640:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1EE168C;
            if (x19 == 0) {
                x0 = t2;
                goto L_1EE1698;
            }
            return Pixelfactor.IP.Engine.Asteroid.YieldCargo(x19, 0, 0, 0, 0, 0, 0); // tail call
            L_1EE168C:
            return;
            L_1EE1698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE169C Offset: 0x1EE169C
        private Asteroid FindRandomAsteroid()
        {
            if ((*(0x3B0A91A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EE16E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            *(0x3B0A91A) = 1;
            L_1EE16E4:
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            x22 = 4;
            L_1EE16F8:
            if (MEM64(this + 0x20) == 0) goto L_1EE1764;
            if (MEM64(MEM64(this + 0x20) + 0xE0) == 0) goto L_1EE1764;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(this + 0x20) + 0xE0) + 0x5A8));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EE1764;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t1, 0x10);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EE1734;
            }
            if (MEM32(t2 + 0x20) >= 1) {
                x0 = t2;
                goto L_1EE1744;
            }
            x0 = t2;
            L_1EE1734:
            if (MEM32(t2 + 0x20) != 1) {
                x22 = (x22 - 1);
                goto L_1EE16F8;
            }
            x0 = 0;
            goto L_1EE1754;
            L_1EE1744:
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EE1764;
            }
            x0 = MEM64(t3 + 0x78);
            L_1EE1754:
            return x0;
            L_1EE1764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE1768 Offset: 0x1EE1768
        public void .ctor()
        {
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEvent.ctor(this); // tail call
            return;
        }
    }
}
