// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1452
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateAsteroidsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreateAsteroidsSeederSettings CreateAsteroidsSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FED038 Offset: 0x1FED038
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B394) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FED080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Creating asteroids..." /* string literal */);
            *(0x3B0B394) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FED080:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FED090;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FED090:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FED0C8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Creating asteroids..." /* string literal */);
                goto L_1FED0B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Creating asteroids..." /* string literal */);
            L_1FED0B4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FED0C8:
            if (world == 0) goto L_1FED100;
            if (MEM64(world + 0x70) == 0) goto L_1FED100;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FED100;
            this.CreateAsteroidsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x78);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x78));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.CreateAsteroids(this); // tail call
            return;
            L_1FED100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FED104 Offset: 0x1FED104
        public void CreateAsteroids()
        {
            if ((*(0x3B0B395) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FED1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B395) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FED1B4:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FED1D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FED1D4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FED1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FED1F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FED208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FED208:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FED384;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FED384;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            L_1FED270:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FED324;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FED378;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 0x200);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FED270;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FED2B4:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FED2E4;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FED2FC;
            }
            t6 = UnityEngine.Component.GetComponent<object>(local_18);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.PopulateAsteroidsAroundCluster(this, t6);
            goto L_1FED2B4;
            L_1FED2E4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_1FED270;
            }
            x20 = 0;
            goto L_1FED37C;
            L_1FED2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FED378;
            L_1FED324:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FED330:
            return;
            L_1FED378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FED37C:
            il2cpp_helper_0xAF5570(x20);
            L_1FED384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FED3A8;
            L_1FED3A8:
            if (x1 != 1) goto L_1FED3D4;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t7) == 0) goto L_1FED330;
            il2cpp_helper_0xAF5570(MEM64(t7));
            L_1FED3D4:
            x19 = 0;
            x20 = x0;
            goto L_1FED3E4;
            L_1FED3E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FED3FC;
            _Unwind_Resume(x20);
            L_1FED3FC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FED408 Offset: 0x1FED408
        public void PopulateAsteroidsAroundCluster(AsteroidCluster asteroidCluster)
        {
            if ((*(0x3B0B396) & 1) != 0) {
                x0 = this;
                x1 = asteroidCluster;
                x19 = this;
                x20 = asteroidCluster;
                goto L_1FED46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Asteroid>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot create asteroids in asteroid cluster {0}. No prefabs for asteroid type defined" /* string literal */);
            *(0x3B0B396) = 1;
            L_1FED46C:
            if (asteroidCluster == 0) goto L_1FED564;
            if (MEM64(asteroidCluster + 0x20) == 0) goto L_1FED564;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(asteroidCluster + 0x20) + 0x30));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_1FED4AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_1FED4AC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FED4DC;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.PopulateAsteroidsAroundCluster(this, asteroidCluster, x21); // tail call
            return;
            L_1FED4DC:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1FED564;
            il2cpp_helper_0xB0EA84(asteroidCluster);
            if (x0 == 0) goto L_1FED568;
            if (MEM32(x0 + 0x18) == 0) goto L_1FED574;
            MEM64(x0 + 0x20) = asteroidCluster;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), asteroidCluster);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = x0;
                x22 = &slot("Cannot create asteroids in asteroid cluster {0}. No prefabs for asteroid type defined" /* string literal */);
                goto L_1FED544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = x0;
            x22 = &slot("Cannot create asteroids in asteroid cluster {0}. No prefabs for asteroid type defined" /* string literal */);
            L_1FED544:
            UnityEngine.Debug.LogWarningFormat(this, MEM64(x22), x21); // tail call
            return;
            L_1FED564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FED568:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FED574:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FED578 Offset: 0x1FED578
        public void PopulateAsteroidsAroundCluster(AsteroidCluster asteroidCluster, Asteroid asteroidPrefab)
        {
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.GetMinDesiredAsteroids(asteroidCluster, this.CreateAsteroidsSeederSettings);
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.GetMaxDesiredAsteroids(asteroidCluster, this.CreateAsteroidsSeederSettings);
            t3 = UnityEngine.Random.Range(t1, (t2 + 1));
            if (t3 < 1) goto L_1FED5E4;
            x19 = asteroidPrefab;
            x20 = this;
            x21 = asteroidCluster;
            x22 = t3;
            L_1FED5CC:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.TryGenerateAsteroid(asteroidCluster, asteroidPrefab, this.CreateAsteroidsSeederSettings);
            if (t3 != 1) {
                x22 = (x22 - 1);
                goto L_1FED5CC;
            }
            L_1FED5E4:
            return;
        }

        // RVA: 0x1FED5F4 Offset: 0x1FED5F4
        public static int GetMinDesiredAsteroids(AsteroidCluster asteroidCluster, CreateAsteroidsSeederSettings seederSettings)
        {
            if (seederSettings == 0) {
                x0 = asteroidCluster;
                x1 = seederSettings;
                goto L_1FED684;
            }
            if (asteroidCluster == 0) goto L_1FED684;
            if (MEM64(asteroidCluster + 0x18) == 0) goto L_1FED684;
            if (*(0x3B0729D) != 0) {
                f8 = (float)(MEM32(seederSettings + 0x18));
                f9 = (MEM32(MEM64(asteroidCluster + 0x18) + 0x60) / MEM32(seederSettings + 0x24));
                goto L_1FED640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (float)(MEM32(seederSettings + 0x18));
            f9 = (MEM32(MEM64(asteroidCluster + 0x18) + 0x60) / MEM32(seederSettings + 0x24));
            L_1FED640:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_1FED65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_1FED65C:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_1FED684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FED688 Offset: 0x1FED688
        public static int GetMaxDesiredAsteroids(AsteroidCluster asteroidCluster, CreateAsteroidsSeederSettings seederSettings)
        {
            if (seederSettings == 0) {
                x0 = asteroidCluster;
                x1 = seederSettings;
                goto L_1FED718;
            }
            if (asteroidCluster == 0) goto L_1FED718;
            if (MEM64(asteroidCluster + 0x18) == 0) goto L_1FED718;
            if (*(0x3B0729D) != 0) {
                f8 = (float)(MEM32(seederSettings + 0x1C));
                f9 = (MEM32(MEM64(asteroidCluster + 0x18) + 0x60) / MEM32(seederSettings + 0x24));
                goto L_1FED6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (float)(MEM32(seederSettings + 0x1C));
            f9 = (MEM32(MEM64(asteroidCluster + 0x18) + 0x60) / MEM32(seederSettings + 0x24));
            L_1FED6D4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_1FED6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_1FED6F0:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_1FED718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FED71C Offset: 0x1FED71C
        public static Asteroid TryGenerateAsteroid(AsteroidCluster asteroidCluster, Asteroid asteroidPrefab, CreateAsteroidsSeederSettings seederSettings)
        {
            if ((*(0x3B0B397) & 1) != 0) {
                x19 = asteroidPrefab;
                x2 = seederSettings;
                x20 = asteroidCluster;
                x21 = seederSettings;
                goto L_1FED764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B0B397) = 1;
            L_1FED764:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.TryGenerateAsteroidSectorPosition(asteroidCluster, seederSettings);
            local_0 = t1;
            local_8 = x1;
            if ((t1 & 0xff) == 0) goto L_1FED7B0;
            if (asteroidCluster == 0) {
                x0 = t1;
                goto L_1FED7C8;
            }
            if (MEM64(asteroidCluster + 0x18) == 0) {
                x0 = t1;
                goto L_1FED7C8;
            }
            System.Nullable<Vector3>.get_Value(sp);
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.CreateAsteroid(asteroidPrefab, MEM64(MEM64(asteroidCluster + 0x18) + 0x20), x2);
            x0 = t2;
            goto L_1FED7B4;
            L_1FED7B0:
            x0 = 0;
            L_1FED7B4:
            return x0;
            L_1FED7C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FED958 Offset: 0x1FED958
        public static Asteroid CreateAsteroid(Asteroid prefab, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B398) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = prefab;
                x20 = sector;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Asteroid>()));
                goto L_1FED9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Asteroid>()));
            *(0x3B0B398) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Asteroid>()));
            L_1FED9B4:
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(prefab, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FEDA8C;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (sector == 0) {
                x0 = t2;
                goto L_1FEDA8C;
            }
            t3 = UnityEngine.Component.get_transform(sector);
            if (t2 == 0) {
                x0 = t3;
                goto L_1FEDA8C;
            }
            UnityEngine.Transform.SetParent(t2, t3, 1);
            t4 = UnityEngine.Component.get_transform(t1);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FEDA8C;
            }
            UnityEngine.Transform.set_localPosition(t4, 0);
            t5 = UnityEngine.Component.get_transform(t1);
            t6 = UnityEngine.Random.get_rotationUniform();
            if (t5 == 0) {
                x0 = t6;
                goto L_1FEDA8C;
            }
            UnityEngine.Transform.set_localRotation(t5, 0);
            t7 = UnityEngine.Component.GetComponent<object>(t1);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FEDA8C;
            }
            Pixelfactor.IP.Engine.Unit.Init(t7, 1);
            return t1;
            L_1FEDA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FED7CC Offset: 0x1FED7CC
        public static Nullable<Vector3> TryGenerateAsteroidSectorPosition(AsteroidCluster asteroidCluster, CreateAsteroidsSeederSettings createAsteroidsSeederSettings)
        {
            if ((*(0x3B0B399) & 1) != 0) {
                x0 = asteroidCluster;
                x1 = createAsteroidsSeederSettings;
                x19 = createAsteroidsSeederSettings;
                x20 = asteroidCluster;
                goto L_1FED818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B399) = 1;
            L_1FED818:
            if (asteroidCluster == 0) goto L_1FED954;
            if (MEM64(asteroidCluster + 0x18) == 0) goto L_1FED954;
            t1 = UnityEngine.Random.Range(0, x1);
            if (MEM64(asteroidCluster + 0x18) == 0) {
                x0 = MEM64(asteroidCluster + 0x18);
                goto L_1FED954;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(asteroidCluster + 0x18)) + 0x1B8))(MEM64(asteroidCluster + 0x18), MEM64(MEM64(MEM64(asteroidCluster + 0x18)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM64(asteroidCluster + 0x18) == 0) {
                x0 = t3;
                goto L_1FED954;
            }
            if (createAsteroidsSeederSettings == 0) {
                x0 = t3;
                goto L_1FED954;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = MEM32(createAsteroidsSeederSettings + 0x20);
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f8 = t1;
                f9 = f0;
                x20 = MEM64(MEM64(asteroidCluster + 0x18) + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FED8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f1;
            f11 = f2;
            f12 = MEM32(createAsteroidsSeederSettings + 0x20);
            f13 = f0;
            f14 = f1;
            f15 = f2;
            f8 = t1;
            f9 = f0;
            x20 = MEM64(MEM64(asteroidCluster + 0x18) + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FED8A4:
            if (*(0x3B07B16) != 0) goto L_1FED8C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FED8C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FED8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FED8D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FED954;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f11 + (f8 * f15));
                f8 = (f9 + (f8 * f13));
                f9 = (f10 + (f8 * f14));
                x19 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_1FED918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f11 + (f8 * f15));
            f8 = (f9 + (f8 * f13));
            f9 = (f10 + (f8 * f14));
            x19 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1FED918:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x20, x19, 4, 0, x4); // tail call
            L_1FED954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEDA90 Offset: 0x1FEDA90
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
