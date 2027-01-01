// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 996
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class TurretControllerSpawner : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1ED8FE0 Offset: 0x1ED8FE0
        public void SpawnTurretNpcs(EngineASX engine)
        {
            if ((*(0x3B0A8DA) & 1) != 0) {
                x1 = engine;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = this;
                goto L_1ED9054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<SpawnTurretNpcs>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c.<SpawnTurretNpcs>b__0_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
            *(0x3B0A8DA) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED9054:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ED9064;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ED9064:
            if (*(0x3B067FB) != 0) goto L_1ED9084;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED9084:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1ED90A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1ED90A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ED9178;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<SpawnTurretNpcs>b__0_0()));
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c);
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x21 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
                goto L_1ED90EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c);
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x21 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c));
            L_1ED90EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1ED9154;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ED9110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_1ED9110:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED9178;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.TurretControllerSpawner.<>c.<SpawnTurretNpcs>b__0_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1ED9154:
            if (x19 == 0) goto L_1ED9178;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x19, x21, x20); // tail call
            return;
            L_1ED9178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED917C Offset: 0x1ED917C
        public static bool ShouldAutomateTurrets(Unit unit)
        {
            if ((*(0x3B0A8DB) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ED91BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A8DB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ED91BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED91CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED91CC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1ED921C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1ED91F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1ED91F8:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t2 & 1) == 0) goto L_1ED921C;
            if (unit == 0) {
                x0 = t2;
                goto L_1ED9258;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t2;
                goto L_1ED9258;
            }
            if (MEM8(MEM64(unit + 0xE0) + 0xA7) == 0) goto L_1ED922C;
            L_1ED921C:
            return 0;
            L_1ED922C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(unit + 0xA8);
                goto L_1ED9240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(unit + 0xA8);
            L_1ED9240:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1ED9258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED925C Offset: 0x1ED925C
        public static void SetupAutoTurretModule(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1ED9298;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1ED9298;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(MEM64(unit + 0x88));
            if (MEM64(unit + 0x88) == 0) goto L_1ED9298;
            if (MEM64(MEM64(unit + 0x88) + 0x1A0) == 0) goto L_1ED9298;
            MEM32(MEM64(MEM64(unit + 0x88) + 0x1A0) + 0x10) = 1;
            return;
            L_1ED9298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED929C Offset: 0x1ED929C
        public void AutomateTurrets(Unit unit)
        {
            Pixelfactor.IP.Scenarios.TurretControllerSpawner.SetupAutoTurretModule(unit);
            if (unit == 0) goto L_1ED92C8;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1ED92C8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetConventionalTurretsAutoFire(MEM64(unit + 0x88), 1); // tail call
            return;
            L_1ED92C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED92CC Offset: 0x1ED92CC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1ED92D4 Offset: 0x1ED92D4
        private void <SpawnTurretNpcs>b__0_0(Unit unit)
        {
            Pixelfactor.IP.Scenarios.TurretControllerSpawner.AutomateTurrets(this, unit); // tail call
            return;
        }
    }
}
