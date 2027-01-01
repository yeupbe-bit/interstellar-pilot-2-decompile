// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1464
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreatePlanetsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreatePlanetsSeederSettings CreatePlanetsSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FF10F0 Offset: 0x1FF10F0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3AE) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF1178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Creating planets" /* string literal */);
            *(0x3B0B3AE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF1178:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF1190;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF1190:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF11C8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Creating planets" /* string literal */);
                goto L_1FF11B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Creating planets" /* string literal */);
            L_1FF11B4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF11C8:
            if (world == 0) goto L_1FF12C4;
            if (MEM64(world + 0x70) == 0) goto L_1FF12C4;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF12C4;
            this.CreatePlanetsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x88);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x88));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF1204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF1204:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FF1224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FF1224:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FF1238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FF1238:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF12C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FF12C4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_1FF1270:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF12A0;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_1FF12C0;
            }
            if (((*(0x5C) >> 1) & 1) == 0) {
                x0 = t3;
                goto L_1FF1270;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.CreateScenePlanets(this, 0);
            goto L_1FF1270;
            L_1FF12A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FF12AC:
            return;
            L_1FF12C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF12C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF12D0;
            L_1FF12D0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF1304;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FF12AC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FF1304:
            x20 = 0;
            goto L_1FF1310;
            L_1FF1310:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FF1328;
            _Unwind_Resume(x19);
            L_1FF1328:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF16B0 Offset: 0x1FF16B0
        private int GetCountOfPlanetClass(PlanetClass planetClass)
        {
            if ((*(0x3B0B3AF) & 1) != 0) {
                x1 = planetClass;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = planetClass;
                goto L_1FF1764;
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
            *(0x3B0B3AF) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF1764:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FF1784;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FF1784:
            if (*(0x3B067FB) != 0) goto L_1FF17A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FF17A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FF17B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FF17B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF1968;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FF1968;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1FF1824:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF1910;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FF1964;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 0x100);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FF1824;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FF1868:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF18B8;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_1FF18D0;
            }
            if (MEM64(local_18 + 0xE0) == 0) {
                x0 = t5;
                goto L_1FF18D8;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = MEM64(MEM64(local_18 + 0xE0) + 0xF0);
                goto L_1FF189C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = MEM64(MEM64(local_18 + 0xE0) + 0xF0);
            L_1FF189C:
            t6 = UnityEngine.Object.op_Equality(x21, planetClass);
            x0 = t6;
            x19 = (x19 + (t6 & 1));
            goto L_1FF1868;
            L_1FF18B8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_1FF1824;
            }
            x22 = 0;
            goto L_1FF196C;
            L_1FF18D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF1968;
            L_1FF18D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF1968;
            L_1FF1910:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FF191C:
            return x19;
            L_1FF1964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF1968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF196C:
            il2cpp_helper_0xAF5570(x22);
            goto L_1FF1994;
            L_1FF1994:
            if (x1 != 1) {
                x23 = x0;
                goto L_1FF19C8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t7) == 0) goto L_1FF191C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x23 = x0;
            L_1FF19C8:
            x20 = 0;
            goto L_1FF19D4;
            L_1FF19D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1FF19EC;
            _Unwind_Resume(x23);
            L_1FF19EC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF19F8 Offset: 0x1FF19F8
        private Unit GetBestPlanetPrefabToSpawn()
        {
            if ((*(0x3B0B3B0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FF1A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.<GetBestPlanetPrefabToSpawn>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Unit, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, float>));
            *(0x3B0B3B0) = 1;
            L_1FF1A4C:
            if (this.CreatePlanetsSeederSettings == 0) goto L_1FF1ABC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, float>));
            if (x0 == 0) goto L_1FF1ABC;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.<GetBestPlanetPrefabToSpawn>b__3_0()));
            System.Linq.Enumerable.OrderBy<object, float>(MEM64(this.CreatePlanetsSeederSettings + 0x18), x0);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_1FF1ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF1334 Offset: 0x1FF1334
        public void CreateScenePlanets(Sector sector)
        {
            if ((*(0x3B0B3B1) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_1FF13CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting moon to have moon component" /* string literal */);
            *(0x3B0B3B1) = 1;
            L_1FF13CC:
            if (this.CreatePlanetsSeederSettings == 0) goto L_1FF16AC;
            t1 = UnityEngine.Random.Range(MEM32(this.CreatePlanetsSeederSettings + 0x28), (MEM32(this.CreatePlanetsSeederSettings + 0x2C) + 1));
            if (t1 < 1) goto L_1FF168C;
            x21 = t1;
            x24 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Unit>()));
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            x28 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1FF141C:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.GetBestPlanetPrefabToSpawn(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t2;
                goto L_1FF143C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t2;
            L_1FF143C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1FF1684;
            t4 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(x22, 0);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FF16AC;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (sector == 0) {
                x0 = t5;
                goto L_1FF16AC;
            }
            t6 = UnityEngine.Component.get_transform(sector);
            if (t5 == 0) {
                x0 = t6;
                goto L_1FF16AC;
            }
            UnityEngine.Transform.SetParent(t5, t6, 1);
            t7 = UnityEngine.Component.get_transform(t4);
            t8 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.GetRandomPlanetLocalPosition(t7, this.CreatePlanetsSeederSettings);
            if (t7 == 0) {
                x0 = t8;
                goto L_1FF16AC;
            }
            UnityEngine.Transform.set_localPosition(t7, 0);
            if (this.CreatePlanetsSeederSettings == 0) goto L_1FF16AC;
            t9 = UnityEngine.Random.Range(0, x1);
            t10 = Pixelfactor.Unity.Utils.UnityRandomHelper.RandomSign();
            t11 = UnityEngine.Component.GetComponent<object>(t4);
            t12 = UnityEngine.Random.Range(0, x1);
            if (t11 == 0) goto L_1FF16AC;
            MEM64(t11 + 0x18) = (t9 * t10);
            MEM64(t11 + 0x20) = t12;
            MEM32(t11 + 0x20) = 0;
            t13 = UnityEngine.Component.GetComponent<object>(t4);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FF16AC;
            }
            Pixelfactor.IP.Engine.Unit.Init(t13, 1);
            t14 = UnityEngine.Random.get_value();
            if (this.CreatePlanetsSeederSettings == 0) goto L_1FF16AC;
            if (t14 >= 0) goto L_1FF1684;
            t15 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(this.CreatePlanetsSeederSettings + 0x20));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t4;
                x23 = t15;
                goto L_1FF1574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t4;
            x23 = t15;
            L_1FF1574:
            t16 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t16 & 1) == 0) goto L_1FF1684;
            t17 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(x23, 0);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FF16AC;
            }
            t18 = UnityEngine.Component.GetComponent<object>(t17);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t17;
                x24 = t18;
                x27 = x24;
                goto L_1FF15D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t17;
            x24 = t18;
            x27 = x24;
            L_1FF15D0:
            t19 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t19 & 1) == 0) goto L_1FF1634;
            if (x24 == 0) {
                x0 = t19;
                goto L_1FF16AC;
            }
            MEM64(x24 + 0x18) = x22;
            IL2CPP_WRITE_BARRIER((x24 + 0x18), x22);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.RandomizeMoon(x24, this.CreatePlanetsSeederSettings);
            t20 = UnityEngine.Component.GetComponent<object>(x23);
            if (t20 == 0) {
                x0 = t20;
                goto L_1FF16AC;
            }
            Pixelfactor.IP.Engine.Unit.Init(t20, 0);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x23, sector);
            goto L_1FF1678;
            L_1FF1634:
            t21 = UnityEngine.Component.get_gameObject(x23);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = t21;
                goto L_1FF1660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = t21;
            L_1FF1660:
            UnityEngine.Debug.LogError("Expecting moon to have moon component" /* string literal */, x22);
            L_1FF1678:
            x24 = x27;
            x27 = x29;
            L_1FF1684:
            if (t14 != MEM32(this.CreatePlanetsSeederSettings + 0x30)) {
                x21 = (x21 - 1);
                goto L_1FF141C;
            }
            L_1FF168C:
            return;
            L_1FF16AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF1B24 Offset: 0x1FF1B24
        public static void RandomizeMoon(Moon moonComponent, CreatePlanetsSeederSettings settings)
        {
            t1 = UnityEngine.Random.get_value();
            if (settings == 0) goto L_1FF1C24;
            t2 = UnityEngine.Random.Range(0, x1);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x19 = moonComponent;
                x20 = settings;
                goto L_1FF1BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1FF1BB0:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            t3 = UnityEngine.Random.Range(0, x1);
            if (moonComponent == 0) goto L_1FF1C24;
            MEM64(moonComponent + 0x20) = (f0 * t3);
            MEM64(moonComponent + 0x28) = (f1 * t3);
            MEM32(moonComponent + 0x28) = (f2 * t3);
            return;
            L_1FF1C24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF1AC0 Offset: 0x1FF1AC0
        public static Vector3 GetRandomPlanetLocalPosition(Sector sector, CreatePlanetsSeederSettings settings)
        {
            if (settings == 0) {
                x0 = sector;
                x1 = settings;
                goto L_1FF1B20;
            }
            t1 = UnityEngine.Random.Range(0, settings);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t2 = UnityEngine.Random.Range(0, x1);
            return x0;
            L_1FF1B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF1C28 Offset: 0x1FF1C28
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1FF1C30 Offset: 0x1FF1C30
        private float <GetBestPlanetPrefabToSpawn>b__3_0(Unit e)
        {
            if (e == 0) {
                x0 = this;
                x1 = e;
                goto L_1FF1C70;
            }
            if (MEM64(e + 0xE0) == 0) goto L_1FF1C70;
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.GetCountOfPlanetClass(this, MEM64(MEM64(e + 0xE0) + 0xF0));
            t2 = UnityEngine.Random.get_value();
            return x0;
            L_1FF1C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
