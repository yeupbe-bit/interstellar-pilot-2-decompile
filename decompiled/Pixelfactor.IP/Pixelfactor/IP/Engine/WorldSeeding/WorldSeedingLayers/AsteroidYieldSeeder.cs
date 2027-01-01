// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1442
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class AsteroidYieldSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public AsteroidYieldSeederSettings AsteroidYieldSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FEA868 Offset: 0x1FEA868
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B382) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEA8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding asteroid yield..." /* string literal */);
            *(0x3B0B382) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEA8B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEA8C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEA8C0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEA8F8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding asteroid yield..." /* string literal */);
                goto L_1FEA8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding asteroid yield..." /* string literal */);
            L_1FEA8E4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FEA8F8:
            if (world == 0) goto L_1FEA930;
            if (MEM64(world + 0x70) == 0) goto L_1FEA930;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEA930;
            this.AsteroidYieldSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xE0);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xE0));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidYieldSeeder.SeedAsteroidYields(MEM64((this + 0x18))); // tail call
            return;
            L_1FEA930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEA934 Offset: 0x1FEA934
        public static void SeedAsteroidYields(AsteroidYieldSeederSettings settings)
        {
            if ((*(0x3B0B383) & 1) != 0) {
                x0 = settings;
                x19 = settings;
                goto L_1FEA9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B383) = 1;
            L_1FEA9E8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (settings == 0) goto L_1FEAC54;
            if (MEM32(settings + 0x1C) < 1) goto L_1FEAC04;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = MEM32(settings + 0x1C);
                goto L_1FEAA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = MEM32(settings + 0x1C);
            L_1FEAA20:
            if (*(0x3B067FB) != 0) goto L_1FEAA40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FEAA40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FEAA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FEAA54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEAC54;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FEAC54;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            f9 = ?;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_1FEAAC0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEABF8;
            }
            if (0x3b06000 == 0) {
                x0 = t2;
                goto L_1FEAC48;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(0x3b06000, 0x10);
            t4 = Pixelfactor.IP.Engine.Sector.get_AdjustedSecurityLevel01(0x3b06000);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f10 = MEM32(settings + 0x18);
                f11 = MEM32(settings + 0x20);
                f8 = t4;
                x20 = t3;
                x21 = ptr_AA4038;
                goto L_1FEAB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f10 = MEM32(settings + 0x18);
            f11 = MEM32(settings + 0x20);
            f8 = t4;
            x20 = t3;
            x21 = ptr_AA4038;
            L_1FEAB18:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) {
                f8 = (f10 + ((f9 - f8) * f11));
                x0 = t5;
                goto L_1FEAB40;
            }
            f8 = ((f10 + ((f9 - f8) * f11)) + MEM32(settings + 0x24));
            x0 = t5;
            L_1FEAB40:
            if (x20 == 0) goto L_1FEAAC0;
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(x20);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1FEAB64:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FEAB98;
            }
            if (x20 == 0) {
                x0 = t7;
                goto L_1FEABC0;
            }
            x21 = x24;
            L_1FEAB80:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidYieldSeeder.TryYieldForAsteroid(MEM64(x20 + 0x78), x1, x2);
            if (MEM32(settings + 0x1C) != 1) {
                x21 = (x21 - 1);
                goto L_1FEAB80;
            }
            goto L_1FEAB64;
            L_1FEAB98:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_1FEAC4C;
            }
            if (3 == 3) {
                x22 = 0;
                goto L_1FEAAC0;
            }
            if (3 == 0) {
                x22 = 0;
                goto L_1FEAAC0;
            }
            goto L_1FEABF8;
            L_1FEABC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEAC48;
            L_1FEABF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FEAC04:
            return;
            L_1FEAC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEAC4C:
            il2cpp_helper_0xAF5570(x22);
            L_1FEAC54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEAC84;
            L_1FEAC84:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FEACBC;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1FEAC04;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_1FEACBC:
            x19 = 0;
            goto L_1FEACC8;
            L_1FEACC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FEACE0;
            _Unwind_Resume(x20);
            L_1FEACE0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEACEC Offset: 0x1FEACEC
        private static void TryYieldForAsteroid(Asteroid asteroid, Sector sector, float prob)
        {
            t1 = UnityEngine.Random.get_value();
            if (t1 >= 0) goto L_1FEAD40;
            if (asteroid == 0) goto L_1FEAD4C;
            return Pixelfactor.IP.Engine.Asteroid.YieldCargo(asteroid, 0, 0, 0, 0, 0, 0); // tail call
            L_1FEAD40:
            return;
            L_1FEAD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEAD50 Offset: 0x1FEAD50
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
