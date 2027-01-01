// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler
// TypeDefIndex: 1552
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler
{
    public class AsteroidSprinklerSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200F690 Offset: 0x200F690
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B45D) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200F6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Sprinkling asteroids..." /* string literal */);
            *(0x3B0B45D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200F6D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200F6E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200F6E8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200F720;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Sprinkling asteroids..." /* string literal */);
                goto L_200F70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Sprinkling asteroids..." /* string literal */);
            L_200F70C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200F720:
            if (world == 0) goto L_200F74C;
            if (MEM64(world + 0x70) == 0) goto L_200F74C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200F74C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler.AsteroidSprinklerSeeder.SprinkleAsteroids(this, MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x20)); // tail call
            return;
            L_200F74C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200F750 Offset: 0x200F750
        private void SprinkleAsteroids(AsteroidSprinklerSeederSettings sprinklerSettings)
        {
            if ((*(0x3B0B45E) & 1) != 0) {
                x1 = sprinklerSettings;
                x19 = sprinklerSettings;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200F7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0B45E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200F7C8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200F7E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200F7E0:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_200F800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_200F800:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200F814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200F814:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200F934;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_200F934;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x26 = 1;
            L_200F860:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_200F900;
            }
            t3 = UnityEngine.Random.get_value();
            if (sprinklerSettings == 0) goto L_200F928;
            if (t3 >= 0) goto L_200F860;
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler.AsteroidSprinklerSeeder.SprinkleAsteroidsInSector(this, 0x3b0b000, sprinklerSettings);
            if (t4 < 1) {
                x0 = t4;
                goto L_200F860;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200F8B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200F8B4:
            if (MEM8(x24 + 0x7FB) != 0) goto L_200F8C8;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = x26;
            L_200F8C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200F8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200F8DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200F92C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_200F930;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1A8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1A8) + 1);
            goto L_200F860;
            L_200F900:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_200F90C:
            return;
            L_200F928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200F92C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200F930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200F934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200F954;
            L_200F954:
            if (x1 != 1) {
                x19 = x0;
                goto L_200F988;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_200F90C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_200F988:
            x20 = 0;
            goto L_200F994;
            L_200F994:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_200F9AC;
            _Unwind_Resume(x19);
            L_200F9AC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200F9B8 Offset: 0x200F9B8
        private int SprinkleAsteroidsInSector(Sector sector, AsteroidSprinklerSeederSettings sprinklerSettings)
        {
            if ((*(0x3B0B45F) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sprinklerSettings;
                x2 = sprinklerSettings;
                x20 = sector;
                goto L_200FA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B0B45F) = 1;
            L_200FA10:
            local_0 = 0;
            local_8 = 0;
            if (sprinklerSettings == 0) goto L_200FB14;
            t1 = Pixelfactor.Maths.RandomIntWithPower(MEM32(sprinklerSettings + 0x1C), MEM32(sprinklerSettings + 0x20), 0);
            if (t1 < 1) goto L_200FAF0;
            x0 = t1;
            x21 = 0;
            x22 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x25 = 0x3b06000;
            x26 = 1;
            L_200FA50:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler.AsteroidSprinklerSeeder.FindClusterPositionInSector(x0, sector, sprinklerSettings);
            local_0 = t2;
            local_8 = x1;
            if ((t2 & 0xff) == 0) {
                x0 = t2;
                goto L_200FAE4;
            }
            t3 = System.Nullable<Vector3>.get_Value(sp);
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AsteroidSprinkler.AsteroidSprinklerSeeder.CreateAsteroidsAtPosition(t3, sector, sprinklerSettings, x3);
            if (t4 < 1) {
                x0 = t4;
                goto L_200FAE4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_200FA98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_200FA98:
            if (MEM8(x25 + 0x7FB) != 0) goto L_200FAAC;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x25 + 0x7FB) = x26;
            L_200FAAC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_200FAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_200FAC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200FB14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_200FB14;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1A4) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1A4) + 1);
            x21 = (x21 + 1);
            L_200FAE4:
            if (t4 != 1) {
                x22 = (x22 - 1);
                goto L_200FA50;
            }
            goto L_200FAF4;
            L_200FAF0:
            x21 = 0;
            L_200FAF4:
            return x21;
            L_200FB14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200FD64 Offset: 0x200FD64
        private int CreateAsteroidsAtPosition(Sector sector, Vector3 sectorPosition, AsteroidSprinklerSeederSettings sprinklerSettings)
        {
            local_c = f2;
            if ((*(0x3B0B460) & 1) != 0) {
                f10 = f0;
                f9 = f1;
                x0 = this;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x3 = sprinklerSettings;
                goto L_200FE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AsteroidType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Asteroid>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B460) = 1;
            f10 = f0;
            f9 = f1;
            L_200FE18:
            local_10 = 0;
            local_18 = 0;
            if (sectorPosition == 0) goto L_2010118;
            t1 = Pixelfactor.Maths.RandomIntWithPower(MEM32(sectorPosition + 0x28), MEM32(sectorPosition + 0x2C), 0);
            if (t1 < 1) goto L_20100E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_200FE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200FE54:
            if (*(0x3B07B16) != 0) {
                x27 = 0x3b07000;
                goto L_200FE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x27 = 0x3b07000;
            L_200FE74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_200FE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_200FE88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x68) == 0) goto L_2010118;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x68) + 0x60));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t2;
                goto L_200FEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t2;
            L_200FEE0:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20100E0;
            x24 = 0;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            L_200FF0C:
            UnityEngine.Random.get_value();
            t4 = powf(f0, MEM32(sectorPosition + 0x3C));
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = t4;
                f8 = MEM32(sectorPosition + 0x38);
                goto L_200FF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = t4;
            f8 = MEM32(sectorPosition + 0x38);
            L_200FF48:
            if (MEM8(x27 + 0xB16) != 0) goto L_200FF5C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0xB16) = x29;
            L_200FF5C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_200FF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_200FF70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78) == 0) goto L_2010118;
            if (MEM8(x27 + 0xB16) != 0) {
                f15 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78) + 0x20);
                goto L_200FFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0xB16) = x29;
            f15 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78) + 0x20);
            x0 = MEM64(x22);
            L_200FFB0:
            if (MEM32(x0 + 0xE0) != 0) goto L_200FFC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_200FFC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2010118;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f11 = (f10 + ((f14 * f8) * f11));
                f12 = (f9 + ((f14 * f8) * f12));
                f13 = (f2 + ((f14 * f8) * f13));
                x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_2010000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f11 = (f10 + ((f14 * f8) * f11));
            f12 = (f9 + ((f14 * f8) * f12));
            f13 = (f2 + ((f14 * f8) * f13));
            x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_2010000:
            t5 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x26, 4, 0, x4);
            local_10 = t5;
            local_18 = x1;
            if ((t5 & 0xff) == 0) goto L_20100D4;
            if (x23 == 0) {
                x0 = t5;
                goto L_2010118;
            }
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(x23 + 0x30));
            System.Nullable<Vector3>.get_Value((sp + 0x10));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.CreateAsteroid(t6, sector, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2010080;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2010080:
            if (*(0x3B067FB) != 0) goto L_201009C;
            IL2CPP_RUNTIME_CLASS_INIT(x25);
            *(0x3B067FB) = x29;
            L_201009C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20100B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20100B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2010118;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2010118;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1A0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1A0) + 1);
            x24 = (x24 + 1);
            L_20100D4:
            if ((t5 & 0xff) != 0) {
                x21 = (x21 - 1);
                goto L_200FF0C;
            }
            goto L_20100E4;
            L_20100E0:
            x24 = 0;
            L_20100E4:
            return x24;
            L_2010118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200FB18 Offset: 0x200FB18
        private Nullable<Vector3> FindClusterPositionInSector(Sector sector, AsteroidSprinklerSeederSettings asteroidSprinklerSeederSettings)
        {
            if ((*(0x3B0B461) & 1) != 0) {
                x1 = sector;
                x19 = asteroidSprinklerSeederSettings;
                x2 = asteroidSprinklerSeederSettings;
                x20 = sector;
                goto L_200FB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0B461) = 1;
            L_200FB70:
            f8 = *(0x2ADE7A0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            x23 = 3;
            x24 = 0x3b07000;
            x25 = 1;
            L_200FB94:
            t1 = UnityEngine.Random.get_value();
            if (asteroidSprinklerSeederSettings == 0) goto L_200FD60;
            if (t1 >= 0) {
                x0 = sector;
                goto L_200FBBC;
            }
            t2 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomFringeSectorPosition(sector);
            x0 = t2;
            goto L_200FBC8;
            L_200FBBC:
            t3 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinBounds(x0, 0);
            x0 = t3;
            L_200FBC8:
            if (sector == 0) goto L_200FD60;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = MEM32(asteroidSprinklerSeederSettings + 0x34);
                f15 = f2;
                f9 = f0;
                goto L_200FC10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = MEM32(asteroidSprinklerSeederSettings + 0x34);
            f15 = f2;
            f9 = f0;
            L_200FC10:
            if (MEM8(x24 + 0xB16) != 0) goto L_200FC24;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = x25;
            L_200FC24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200FC38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200FC38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200FD60;
            t4 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4));
            t5 = UnityEngine.Physics.CheckSphere(t4, 2, 0, x3);
            if ((t5 & 1) != 0) goto L_200FD08;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = MEM32(asteroidSprinklerSeederSettings + 0x38);
                f15 = f2;
                goto L_200FCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f12 = f0;
            f13 = f1;
            f14 = MEM32(asteroidSprinklerSeederSettings + 0x38);
            f15 = f2;
            L_200FCA8:
            if (MEM8(x24 + 0xB16) != 0) goto L_200FCBC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = x25;
            L_200FCBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200FCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200FCD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200FD60;
            t6 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D8));
            t7 = UnityEngine.Physics.CheckSphere(t6, 2, 0, x3);
            if ((t7 & 1) == 0) goto L_200FD18;
            L_200FD08:
            if (t1 != MEM32(asteroidSprinklerSeederSettings + 0x40)) {
                x23 = (x23 - 1);
                goto L_200FB94;
            }
            local_0 = 0;
            local_8 = 0;
            goto L_200FD34;
            L_200FD18:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x22));
            L_200FD34:
            return 0;
            L_200FD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201011C Offset: 0x201011C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
