// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter
// TypeDefIndex: 1554
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter
{
    public class AsteroidDepleterSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x2010170 Offset: 0x2010170
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B462) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20101B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Depleting asteroids..." /* string literal */);
            *(0x3B0B462) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20101B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20101C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20101C8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2010200;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Depleting asteroids..." /* string literal */);
                goto L_20101EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Depleting asteroids..." /* string literal */);
            L_20101EC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_2010200:
            if (world == 0) goto L_201022C;
            if (MEM64(world + 0x70) == 0) goto L_201022C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_201022C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter.AsteroidDepleterSeeder.DepleteAsteroids(this, MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x28)); // tail call
            return;
            L_201022C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2010230 Offset: 0x2010230
        private void DepleteAsteroids(AsteroidDepleterSeederSettings depletionSettings)
        {
            if ((*(0x3B0B463) & 1) != 0) {
                x1 = depletionSettings;
                x19 = depletionSettings;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20102A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B463) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20102A0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20102B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20102B8:
            if (*(0x3B067FB) != 0) goto L_20102D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20102D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20102EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20102EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2010368;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2010368;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_2010324:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2010348;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter.AsteroidDepleterSeeder.DepleteAsteroidsInSector(this, 0, depletionSettings);
            goto L_2010324;
            L_2010348:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2010354:
            return;
            L_2010368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2010370:
            if (x1 != 1) {
                x20 = x0;
                goto L_20103A4;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2010354;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_20103A4:
            x19 = 0;
            goto L_20103B0;
            L_20103B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20103C8;
            _Unwind_Resume(x20);
            L_20103C8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20103D4 Offset: 0x20103D4
        private void DepleteAsteroidsInSector(Sector sector, AsteroidDepleterSeederSettings depletionSettings)
        {
            if ((*(0x3B0B464) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = depletionSettings;
                x2 = depletionSettings;
                x20 = sector;
                x21 = 0x3b0b000;
                goto L_201042C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0B464) = 1;
            x21 = 0x3b0b000;
            L_201042C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_20104E8;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x10);
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t1 == 0) goto L_20104D0;
            if (t2 == 0) goto L_20104D0;
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            L_2010488:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20104C4;
            }
            if (0 == 0) {
                x0 = t4;
                goto L_20104E0;
            }
            if (*(0xE0) == 0) {
                x0 = t4;
                goto L_20104E4;
            }
            if (MEM32(*(0xE0) + 0x38) != 1) {
                x0 = t4;
                goto L_2010488;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidDepleter.AsteroidDepleterSeeder.DepleteAsteroidsAroundStation(t4, 0, depletionSettings);
            goto L_2010488;
            L_20104C4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_20104D0:
            return;
            L_20104E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20104E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20104E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20104F8;
            L_20104F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_201052C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_20104D0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_201052C:
            x20 = 0;
            goto L_2010538;
            L_2010538:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2010550;
            _Unwind_Resume(x19);
            L_2010550:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x201055C Offset: 0x201055C
        private void DepleteAsteroidsAroundStation(Unit station, AsteroidDepleterSeederSettings depletionSettings)
        {
            if ((*(0x3B0B465) & 1) != 0) {
                x0 = this;
                x1 = station;
                x19 = depletionSettings;
                x2 = depletionSettings;
                x20 = station;
                goto L_20105D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Asteroid>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B465) = 1;
            L_20105D4:
            if (station == 0) goto L_20109B4;
            t1 = UnityEngine.Component.get_transform(station);
            if (t1 == 0) {
                x0 = t1;
                goto L_20109B4;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (depletionSettings == 0) {
                x0 = t2;
                goto L_20109B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(depletionSettings + 0x20);
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2010628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f11 = MEM32(depletionSettings + 0x20);
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2010628:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_2010644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_2010644:
            if (*(0x3B07B16) != 0) goto L_2010664;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2010664:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2010678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2010678:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20109B4;
            t3 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2A8));
            t4 = UnityEngine.Physics.OverlapSphereNonAlloc(x22, t3, 2, 0, x4);
            if (t4 < 1) goto L_2010984;
            f14 = ?;
            f15 = ?;
            x22 = t4;
            x23 = &slot(typeof(System.Math));
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Asteroid>()));
            x27 = 0x3b06000;
            x28 = 0x3b06000;
            L_20106E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20106FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20106FC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20109B4;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20109B8;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_20109B4;
            }
            t5 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            t6 = UnityEngine.Component.get_transform(station);
            if (t6 == 0) {
                x0 = t6;
                goto L_20109B4;
            }
            t7 = UnityEngine.Transform.get_position(t6);
            if (t5 == 0) {
                x0 = t7;
                goto L_20109B4;
            }
            t8 = UnityEngine.Component.get_transform(t5);
            if (t8 == 0) {
                x0 = t8;
                goto L_20109B4;
            }
            UnityEngine.Transform.get_position(t8);
            if (MEM8(x28 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x24 = t5;
                goto L_201078C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x28 + 0x710) = x29;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x24 = t5;
            L_201078C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_20107A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_20107A8:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_2010848;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20107DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20107DC:
            if (MEM8(x27 + 0x7FB) != 0) goto L_20107F0;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0x7FB) = x29;
            L_20107F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2010804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2010804:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20109B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20109B4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x198) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x198) + 1);
            t9 = UnityEngine.Component.GetComponent<object>(x24);
            if (t9 == 0) {
                x0 = t9;
                goto L_20109B4;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(t9);
            goto L_2010978;
            L_2010848:
            if (MEM32(x24 + 0x18) < 1) goto L_2010978;
            t10 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (*(0x3B06C10) != 0) {
                f8 = t10;
                f9 = (float)(MEM32(x24 + 0x18));
                goto L_201088C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B06C10) = x29;
            f8 = t10;
            f9 = (float)(MEM32(x24 + 0x18));
            L_201088C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = MEM64(x23);
                goto L_20108A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f9 = (f8 * f9);
            L_20108A0:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_20108CC;
            }
            if (f0 != f14) {
                f8 = ((int)(f9));
                goto L_20108F0;
            }
            f0 = local_8;
            f1 = ?;
            goto L_20108DC;
            L_20108CC:
            if (f0 != f15) goto L_20108FC;
            f0 = local_8;
            f1 = ?;
            L_20108DC:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_2010904;
            L_20108F0:
            f0 = ((int)((f8 + f14)));
            goto L_2010904;
            L_20108FC:
            f0 = ((int)((f8 + f15)));
            L_2010904:
            MEM32(x24 + 0x18) = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2010930;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2010930:
            if (MEM8(x27 + 0x7FB) != 0) goto L_2010944;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0x7FB) = x29;
            L_2010944:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2010958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2010958:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20109B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20109B4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x19C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x19C) + 1);
            L_2010978:
            if (x22 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_20106E8;
            }
            L_2010984:
            return;
            L_20109B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20109B8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20109BC Offset: 0x20109BC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
