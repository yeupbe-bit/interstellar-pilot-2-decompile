// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1463
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreatePassengersSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FF0B5C Offset: 0x1FF0B5C
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3A9) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF0B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding passsengers..." /* string literal */);
            *(0x3B0B3A9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF0B9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FF0BAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF0BAC:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1FF0BE4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Seeding passsengers..." /* string literal */);
                goto L_1FF0BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Seeding passsengers..." /* string literal */);
            L_1FF0BD0:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_1FF0BE4:
        }

        // RVA: 0x1FF0BF0 Offset: 0x1FF0BF0
        public static void Seed(WorldBase world)
        {
            if ((*(0x3B0B3AA) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF0C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c.<Seed>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c.<Seed>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c));
            *(0x3B0B3AA) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF0C60:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FF0C70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FF0C70:
            if (*(0x3B067FB) != 0) goto L_1FF0C90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FF0C90:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c));
                x8 = MEM64(x19);
                goto L_1FF0CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c));
            x8 = MEM64(x19);
            L_1FF0CB0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1FF0CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            L_1FF0CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FF0D38;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Action<Unit>));
                goto L_1FF0CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Action<Unit>));
            L_1FF0CF0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FF0DD4;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c.<Seed>b__1_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x0 = MEM64(x23);
            x20 = x0;
            L_1FF0D38:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FF0D48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_1FF0D48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FF0DB0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1FF0D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_1FF0D6C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FF0DD4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePassengersSeeder.<>c.<Seed>b__1_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1FF0DB0:
            if (x19 == 0) goto L_1FF0DD4;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x19, x20, x21); // tail call
            return;
            L_1FF0DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF0DD8 Offset: 0x1FF0DD8
        public static void SeedAtUnit(Unit unit)
        {
            if ((*(0x3B0B3AB) & 1) != 0) {
                x19 = unit;
                goto L_1FF0E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B3AB) = 1;
            L_1FF0E2C:
            t1 = UnityEngine.Random.Range(0, x1);
            t2 = Pixelfactor.IP.Engine.PasssengerGroupHelper.GetMaxPassengerGroupCountAtUnit(unit);
            if (*(0x3B0729D) != 0) {
                f8 = t1;
                f9 = (float)(t2);
                goto L_1FF0E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t1;
            f9 = (float)(t2);
            L_1FF0E70:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1FF0E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_1FF0E8C:
            if ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) < 1) goto L_1FF0FF0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = 1;
            x26 = 0x3b06000;
            L_1FF0ED0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FF0EE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FF0EE0:
            t3 = Pixelfactor.IP.Engine.PassengerManager.GetInstantDestination(unit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FF0F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            L_1FF0F04:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FF0FE8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FF0F28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FF0F28:
            t5 = Pixelfactor.IP.Engine.PassengerManager.CreatePassengerGroup(unit, x21, 1);
            if (t5 < 1) goto L_1FF0FE8;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = t5;
                goto L_1FF0F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = t5;
            L_1FF0F58:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FF0F6C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x25;
            L_1FF0F6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FF0F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FF0F80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF100C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FF100C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xDC) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xDC) + 1);
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FF0FB8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x25;
            x0 = MEM64(x20);
            L_1FF0FB8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FF0FC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FF0FC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF100C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FF100C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE0) + x21);
            L_1FF0FE8:
            if (t5 != 1) {
                x22 = (x22 - 1);
                goto L_1FF0ED0;
            }
            L_1FF0FF0:
            return;
            L_1FF100C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF1010 Offset: 0x1FF1010
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
