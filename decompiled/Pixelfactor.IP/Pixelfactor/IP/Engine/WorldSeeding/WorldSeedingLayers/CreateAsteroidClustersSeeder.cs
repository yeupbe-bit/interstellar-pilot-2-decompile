// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1450
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateAsteroidClustersSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreateAsteroidClustersSeederSettings CreateAsteroidClustersSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FEC1AC Offset: 0x1FEC1AC
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B38C) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEC264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c.<SeedLayer>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Creating asteroid clusters..." /* string literal */);
            *(0x3B0B38C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEC264:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEC274;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEC274:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEC2AC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Creating asteroid clusters..." /* string literal */);
                goto L_1FEC298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Creating asteroid clusters..." /* string literal */);
            L_1FEC298:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FEC2AC:
            if (world == 0) goto L_1FEC58C;
            if (MEM64(world + 0x70) == 0) goto L_1FEC58C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEC58C;
            this.CreateAsteroidClustersSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x70);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x70));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEC2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEC2E8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FEC308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FEC308:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FEC31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FEC31C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEC58C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
                goto L_1FEC348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c));
            L_1FEC348:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FEC3B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1FEC36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Sector, bool>));
            L_1FEC36C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FEC58C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.<>c.<SeedLayer>b__1_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1FEC3B0:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FEC58C;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
                x20 = t2;
                goto L_1FEC408;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1FEC3F0:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEC418;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEC3F0;
            }
            L_1FEC408:
            il2cpp_helper_0xB00148(x20);
            goto L_1FEC424;
            L_1FEC418:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEC424:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1FEC590;
            }
            x0 = t3;
            x20 = t3;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Sector>));
            L_1FEC450:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FEC480;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FEC468:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEC490;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEC468;
            }
            L_1FEC480:
            il2cpp_helper_0xB00148(x20);
            goto L_1FEC49C;
            L_1FEC490:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEC49C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FEC514;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FEC4DC;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FEC4C4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEC4EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEC4C4;
            }
            L_1FEC4DC:
            il2cpp_helper_0xB00148(x20);
            goto L_1FEC4F8;
            L_1FEC4EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEC4F8:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.CreateSectorAsteroidClusters(this, t5);
            goto L_1FEC450;
            L_1FEC514:
            x19 = 0;
            L_1FEC518:
            if (x20 == 0) goto L_1FEC574;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FEC54C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FEC534:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEC55C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEC534;
            }
            L_1FEC54C:
            il2cpp_helper_0xB00148(x20);
            goto L_1FEC568;
            L_1FEC55C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEC568:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FEC574:
            if (x19 != 0) goto L_1FEC594;
            return;
            L_1FEC58C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEC590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEC594:
            il2cpp_helper_0xAF5570(x19);
            goto L_1FEC5A8;
            L_1FEC5A8:
            if (x1 != 1) goto L_1FEC5C0;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x19 = MEM64(t7);
            goto L_1FEC518;
            L_1FEC5C0:
            local_8 = x0;
            if (x20 == 0) {
                x19 = 0;
                goto L_1FEC624;
            }
            x19 = 0;
            L_1FEC5CC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FEC5FC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FEC5E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEC60C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEC5E4;
            }
            L_1FEC5FC:
            il2cpp_helper_0xB00148(x20);
            goto L_1FEC618;
            L_1FEC60C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEC618:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FEC624:
            if (x19 != 0) goto L_1FEC630;
            _Unwind_Resume(x0);
            L_1FEC630:
            il2cpp_helper_0xAF5570(x19);
            local_8 = x0;
            if (x20 != 0) goto L_1FEC5CC;
            goto L_1FEC624;
        }

        // RVA: 0x1FEC648 Offset: 0x1FEC648
        public void CreateSectorAsteroidClusters(Sector sector)
        {
            if ((*(0x3B0B38D) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_1FEC678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B38D) = 1;
            L_1FEC678:
            if (sector == 0) goto L_1FEC6DC;
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.GetAsteroidClusterPrefab(x0, MEM64(sector + 0x108));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_1FEC6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_1FEC6A4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FEC6D0;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.CreateSectorAsteroidClusters(this, sector, x21); // tail call
            return;
            L_1FEC6D0:
            return;
            L_1FEC6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEC6E0 Offset: 0x1FEC6E0
        private AsteroidCluster GetAsteroidClusterPrefab(AsteroidType asteroidType)
        {
            if ((*(0x3B0B38E) & 1) != 0) {
                x1 = asteroidType;
                x19 = asteroidType;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FEC720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B38E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FEC720:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEC730;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEC730:
            t1 = UnityEngine.Object.op_Inequality(asteroidType, 0);
            if ((t1 & 1) == 0) goto L_1FEC764;
            if (asteroidType == 0) {
                x0 = t1;
                goto L_1FEC774;
            }
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(asteroidType + 0x38)); // tail call
            L_1FEC764:
            return 0;
            L_1FEC774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEC778 Offset: 0x1FEC778
        public void CreateSectorAsteroidClusters(Sector sector, AsteroidCluster asteroidClusterPrefab)
        {
            if ((*(0x3B0B38F) & 1) != 0) {
                x1 = sector;
                x19 = asteroidClusterPrefab;
                x2 = asteroidClusterPrefab;
                x20 = sector;
                x21 = this;
                goto L_1FEC7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B38F) = 1;
            L_1FEC7C8:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.GetRandomAsteroidClusterCount(this);
            if (t1 < 1) goto L_1FEC8DC;
            x22 = t1;
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            L_1FEC7EC:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.TryGenerateAsteroidCluster(this, sector, asteroidClusterPrefab);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t2;
                goto L_1FEC814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t2;
            L_1FEC814:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1FEC8D4;
            t4 = UnityEngine.Random.get_value();
            if (this.CreateAsteroidClustersSeederSettings == 0) goto L_1FEC8F8;
            if (t4 >= 0) goto L_1FEC8D4;
            if (x23 == 0) goto L_1FEC8F8;
            if (MEM64(x23 + 0x20) == 0) goto L_1FEC8F8;
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x23 + 0x20) + 0x48));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t5;
                goto L_1FEC874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t5;
            L_1FEC874:
            t6 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t6 & 1) == 0) goto L_1FEC8D4;
            if (MEM64(x23 + 0x18) == 0) {
                x0 = t6;
                goto L_1FEC8F8;
            }
            t7 = UnityEngine.Component.get_transform(x23);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FEC8F8;
            }
            UnityEngine.Transform.get_localPosition(t7);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.CreateGasCloud(sector, x24, x2, x3);
            L_1FEC8D4:
            if (t4 != MEM32(this.CreateAsteroidClustersSeederSettings + 0x30)) {
                x22 = (x22 - 1);
                goto L_1FEC7EC;
            }
            L_1FEC8DC:
            return;
            L_1FEC8F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FECABC Offset: 0x1FECABC
        public static void CreateGasCloud(Sector sector, float radius, Vector3 localPosition, Unit randomGasCloudPrefab)
        {
            if ((*(0x3B0B390) & 1) != 0) {
                f10 = f2;
                f11 = f1;
                f8 = f0;
                f9 = f3;
                x0 = sector;
                x1 = radius;
                x19 = sector;
                x2 = localPosition;
                x20 = radius;
                x3 = randomGasCloudPrefab;
                goto L_1FECB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Unit>()));
            *(0x3B0B390) = 1;
            f10 = f2;
            f11 = f1;
            f8 = f0;
            f9 = f3;
            L_1FECB10:
            if (sector == 0) goto L_1FECBC8;
            t1 = UnityEngine.Component.get_transform(sector);
            t2 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(radius, t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FECBC8;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FECBC8;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            MEM32(t2 + 0x60) = f8;
            Pixelfactor.IP.Engine.Unit.Init(t2, 0);
            t4 = UnityEngine.Component.GetComponent<object>(t2);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FECBC8;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitGasCloud.Init(t4);
            Pixelfactor.IP.Engine.Core.Units.UnitGasCloud.ApplyRadius(t4);
            Pixelfactor.IP.Engine.SectorObject.SetSector(t2, sector, 0); // tail call
            return;
            L_1FECBC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEC8FC Offset: 0x1FEC8FC
        private int GetRandomAsteroidClusterCount()
        {
            if (this.CreateAsteroidClustersSeederSettings == 0) {
                x0 = this;
                goto L_1FEC91C;
            }
            return UnityEngine.Random.Range(MEM32(this.CreateAsteroidClustersSeederSettings + 0x18), (MEM32(this.CreateAsteroidClustersSeederSettings + 0x1C) + 1)); // tail call
            L_1FEC91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEC920 Offset: 0x1FEC920
        private AsteroidCluster TryGenerateAsteroidCluster(Sector sector, AsteroidCluster asteroidClusterPrefab)
        {
            if ((*(0x3B0B391) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = asteroidClusterPrefab;
                x20 = asteroidClusterPrefab;
                x21 = this;
                goto L_1FEC988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<AsteroidCluster>()));
            *(0x3B0B391) = 1;
            L_1FEC988:
            local_0 = 0;
            local_8 = 0;
            if (this.CreateAsteroidClustersSeederSettings == 0) goto L_1FECAB8;
            t1 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            f8 = t1;
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x23 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<AsteroidCluster>()));
            x25 = 6;
            L_1FEC9C4:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.TryGenerateAsteroidClusterSectorPosition(this, sector, x2);
            if ((t2 & 0xff) != 0) {
                x0 = t2;
                goto L_1FEC9F0;
            }
            if ((t2 & 0xff) != 0) {
                x25 = (x25 - 1);
                goto L_1FEC9C4;
            }
            local_0 = t2;
            local_8 = x1;
            x20 = 0;
            goto L_1FECA98;
            L_1FEC9F0:
            local_0 = x0;
            local_8 = x1;
            t3 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(x20, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FECAB8;
            }
            if (MEM64(t3 + 0x18) == 0) {
                x0 = t3;
                goto L_1FECAB8;
            }
            MEM32(MEM64(t3 + 0x18) + 0x60) = f8;
            t4 = UnityEngine.Component.get_transform(t3);
            if (sector == 0) {
                x0 = t4;
                goto L_1FECAB8;
            }
            t5 = UnityEngine.Component.get_transform(sector);
            if (t4 == 0) {
                x0 = t5;
                goto L_1FECAB8;
            }
            UnityEngine.Transform.SetParent(t4, t5, 1);
            t6 = UnityEngine.Component.get_transform(t3);
            t7 = System.Nullable<Vector3>.get_Value(sp);
            if (t6 == 0) {
                x0 = t7;
                goto L_1FECAB8;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            t8 = UnityEngine.Component.GetComponent<object>(t3);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FECAB8;
            }
            Pixelfactor.IP.Engine.Unit.Init(t8, 1);
            x20 = t3;
            L_1FECA98:
            return x20;
            L_1FECAB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FECBCC Offset: 0x1FECBCC
        private Nullable<Vector3> TryGenerateAsteroidClusterSectorPosition(Sector sector, float clusterRadius)
        {
            local_ac = f0;
            if ((*(0x3B0B392) & 1) != 0) {
                x1 = sector;
                x19 = this;
                x2 = clusterRadius;
                x20 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FECC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0B392) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FECC6C:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FECC88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FECC88:
            if (*(0x3B07B16) != 0) goto L_1FECCA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FECCA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FECCBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FECCBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FECEFC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FECEFC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1FECEFC;
            if (*(0x3B0666F) != 0) {
                f8 = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + -0x3cb80000);
                x21 = 0x3b06000;
                goto L_1FECD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f8 = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + -0x3cb80000);
            x21 = 0x3b06000;
            L_1FECD08:
            if ((f8 - f0) <= 0) goto L_1FECD50;
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t1 = UnityEngine.Random.Range(0, x1);
            if (sector != 0) {
                f10 = (f1 * t1);
                f11 = (f2 * t1);
                f9 = (f0 * t1);
                goto L_1FECD6C;
            }
            f10 = (f1 * t1);
            f11 = (f2 * t1);
            f9 = (f0 * t1);
            goto L_1FECEFC;
            L_1FECD50:
            if (sector == 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                f11 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                goto L_1FECEFC;
            }
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f11 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            L_1FECD6C:
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x200);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FECEA4;
            }
            t3 = System.Linq.Enumerable.Any<object>(t2);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FECEA4;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_30 = local_8;
            local_40 = local_18;
            x0 = t4;
            x20 = &slot(typeof(System.Math));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = 0x3b06000;
            x24 = 1;
            L_1FECDE0:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FECE98;
            }
            if (this.CreateAsteroidClustersSeederSettings == 0) {
                x0 = t5;
                goto L_1FECEF4;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1FECEF8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(local_18) + 0x1B8))(local_18, MEM64(MEM64(local_18) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x23 + 0x710) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = MEM32(local_18 + 0x60);
                f8 = MEM32(this.CreateAsteroidClustersSeederSettings + 0x20);
                goto L_1FECE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x710) = x24;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = MEM32(local_18 + 0x60);
            f8 = MEM32(this.CreateAsteroidClustersSeederSettings + 0x20);
            L_1FECE34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FECE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FECE44:
            if (sqrt((((f14 - f11) * (f14 - f11)) + (((f12 - f9) * (f12 - f9)) + ((f13 - f10) * (f13 - f10))))) >= 0) goto L_1FECDE0;
            local_20 = 0;
            local_28 = 0;
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            local_50 = 0;
            goto L_1FECEC8;
            L_1FECE98:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            L_1FECEA4:
            local_50 = 0;
            local_58 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x50), methodof(System.Nullable<Vector3>..ctor()));
            L_1FECEC8:
            return 0;
            L_1FECEF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FECEF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FECEFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FECF10;
            L_1FECF10:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FECF44;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_1FECEA4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FECF44:
            x20 = 0;
            goto L_1FECF50;
            L_1FECF50:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1FECF68;
            _Unwind_Resume(x19);
            L_1FECF68:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FECF74 Offset: 0x1FECF74
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
