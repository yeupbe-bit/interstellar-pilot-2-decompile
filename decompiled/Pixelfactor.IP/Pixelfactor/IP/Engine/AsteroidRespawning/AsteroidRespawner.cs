// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AsteroidRespawning
// TypeDefIndex: 2294
// ============================================================================
namespace Pixelfactor.IP.Engine.AsteroidRespawning
{
    public class AsteroidRespawner
    {
        // ---- Fields ----
        private float nextCheckSectorTime; // 0x10
        private int lastCheckSectorIndex; // 0x14

        // ---- Methods ----

        // RVA: 0x214D790 Offset: 0x214D790
        public void Update()
        {
            if ((*(0x3B0BF54) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214D7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0BF54) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214D7F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_214D800;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_214D800:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_214D820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_214D820:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214D834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214D834:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_214DBB0;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_214DBB0;
            }
            if (MEM8(t1 + 0x19) == 0) goto L_214DB9C;
            t2 = UnityEngine.Time.get_time();
            if (t2 < 0) goto L_214DB9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214D888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214D888:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_214D8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_214D8A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_214D8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_214D8BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) == 0) goto L_214DBB0;
            if (MEM8(x23 + 0xB16) != 0) {
                f8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x20);
                goto L_214D8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0xB16) = 1;
            f8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x20);
            x0 = MEM64(x20);
            L_214D8F8:
            if (MEM32(x0 + 0xE0) != 0) goto L_214D908;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_214D908:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) == 0) goto L_214DBB0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f9 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x18);
                goto L_214D938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f9 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x18);
            L_214D938:
            if (MEM8(x22 + 0x7FB) != 0) goto L_214D954;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_214D954:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214D968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214D968:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_214DBB0;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t3 == 0) {
                x0 = t3;
                goto L_214DBB0;
            }
            t4 = Pixelfactor.Maths.Lerp(0, x1, x2);
            if (MEM8(x22 + 0x7FB) != 0) {
                f8 = t4;
                goto L_214D9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f8 = t4;
            L_214D9C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214D9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214D9D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) < 0) goto L_214DB9C;
            if (MEM32(x0 + 0xE0) != 0) goto L_214D9F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_214D9F8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_214DA14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_214DA14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214DA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214DA28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_214DBB0;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) == 0) goto L_214DB9C;
            t5 = UnityEngine.Time.get_time();
            this.nextCheckSectorTime = (t5 + ?);
            this.lastCheckSectorIndex = (this.lastCheckSectorIndex + 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this.lastCheckSectorIndex + 1);
                goto L_214DA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this.lastCheckSectorIndex + 1);
            L_214DA74:
            if (MEM8(x22 + 0x7FB) != 0) goto L_214DA90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_214DA90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214DAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214DAA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_214DBB0;
            if (x20 < MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_214DAC8;
            this.lastCheckSectorIndex = 0;
            L_214DAC8:
            if (MEM32(x0 + 0xE0) != 0) goto L_214DAD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_214DAD4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_214DAF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_214DAF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214DB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214DB04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_214DBB0;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.lastCheckSectorIndex);
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t6;
                goto L_214DB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t6;
            L_214DB4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214DB60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214DB60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214DBB0;
            if (x20 == 0) goto L_214DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= MEM64(x20 + 0x28)) goto L_214DB9C;
            Pixelfactor.IP.Engine.AsteroidRespawning.AsteroidRespawner.RespawnInSector(this, x20); // tail call
            return;
            L_214DB9C:
            return;
            L_214DBB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214DBB4 Offset: 0x214DBB4
        private void RespawnInSector(Sector sector)
        {
            if ((*(0x3B0BF55) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_214DBF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            *(0x3B0BF55) = 1;
            L_214DBF0:
            if (sector == 0) goto L_214DC6C;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x200);
            if (t1 == 0) goto L_214DC60;
            if (MEM32(t1 + 0x20) < 1) goto L_214DC60;
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x10);
            if (t2 == 0) {
                x21 = t1;
                goto L_214DC38;
            }
            if (MEM32(t2 + 0x20) > 0xc8) goto L_214DC60;
            x21 = t1;
            L_214DC38:
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x21);
            Pixelfactor.IP.Engine.AsteroidRespawning.AsteroidRespawner.RespawnInAsteroidCluster(this, t3); // tail call
            return;
            L_214DC60:
            return;
            L_214DC6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214DC70 Offset: 0x214DC70
        private void RespawnInAsteroidCluster(Unit asteroidCluster)
        {
            t1 = Pixelfactor.IP.Engine.AsteroidRespawning.AsteroidRespawner.AsteroidClusterNeedsNewAsteroids(this, asteroidCluster);
            if ((t1 & 1) == 0) goto L_214DC8C;
            Pixelfactor.IP.Engine.AsteroidRespawning.AsteroidRespawner.SpawnAsteroidInAsteroidCluster(t1, asteroidCluster); // tail call
            return;
            L_214DC8C:
            return;
        }

        // RVA: 0x214DE5C Offset: 0x214DE5C
        private void SpawnAsteroidInAsteroidCluster(Unit asteroidClusterUnit)
        {
            if ((*(0x3B0BF56) & 1) != 0) {
                x0 = this;
                x1 = asteroidClusterUnit;
                x20 = asteroidClusterUnit;
                goto L_214DEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Asteroid>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF56) = 1;
            L_214DEC8:
            if (asteroidClusterUnit == 0) goto L_214E1DC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(asteroidClusterUnit + 0x20);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_214DEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(asteroidClusterUnit + 0x20);
            x24 = &slot(typeof(UnityEngine.Object));
            L_214DEE8:
            t1 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t1 & 1) != 0) goto L_214E1C0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214DF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214DF14:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_214DF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_214DF34:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_214DF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_214DF48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_214E1DC;
            t2 = UnityEngine.Component.GetComponent<object>(asteroidClusterUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_214E1DC;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x0 = t2;
                goto L_214E1DC;
            }
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(t2 + 0x20) + 0x30));
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.TryGenerateAsteroid(t2, t3, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t4;
                goto L_214DFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t4;
            L_214DFCC:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_214E1C0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = MEM64(asteroidClusterUnit + 0x20);
                goto L_214DFFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = MEM64(asteroidClusterUnit + 0x20);
            L_214DFFC:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_214E01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_214E01C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214E030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214E030:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214E1DC;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_214E050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_214E050:
            if (MEM8(x23 + 0xB16) != 0) goto L_214E06C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_214E06C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_214E080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_214E080:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) == 0) goto L_214E1DC;
            if (MEM8(x23 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x28);
                goto L_214E0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x28);
            x0 = MEM64(x19);
            L_214E0BC:
            if (MEM32(x0 + 0xE0) != 0) goto L_214E0CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_214E0CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) == 0) goto L_214E1DC;
            if (MEM8(x20 + 0x7FB) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x2C);
                goto L_214E108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x28) + 0x2C);
            L_214E108:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214E11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214E11C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_214E1DC;
            }
            t6 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t6 == 0) {
                x0 = t6;
                goto L_214E1DC;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_214E1DC;
            }
            MEM64(x22 + 0x28) = (f8 + ((int)((f9 + ((f10 - f9) * (MEM32(t6 + 0x1C) >= 0 ? min(MEM32(t6 + 0x1C), ?) : 0))))));
            if (MEM8(x20 + 0x7FB) != 0) goto L_214E18C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_214E18C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214E1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214E1A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214E1DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_214E1DC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xC0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xC0) + 1);
            L_214E1C0:
            return;
            L_214E1DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214DC94 Offset: 0x214DC94
        private bool AsteroidClusterNeedsNewAsteroids(Unit asteroidCluster)
        {
            if ((*(0x3B0BF57) & 1) != 0) {
                x0 = this;
                x1 = asteroidCluster;
                x19 = asteroidCluster;
                goto L_214DCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BF57) = 1;
            L_214DCE4:
            if (asteroidCluster == 0) goto L_214DE58;
            t1 = UnityEngine.Component.get_transform(asteroidCluster);
            if (t1 == 0) {
                x0 = t1;
                goto L_214DE58;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(asteroidCluster + 0x60);
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214DD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f11 = MEM32(asteroidCluster + 0x60);
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214DD34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_214DD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_214DD50:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_214DD70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_214DD70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214DD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214DD84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214DE58;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2A8));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t2, 0, x3);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = t3;
                goto L_214DDE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = t3;
            L_214DDE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214DDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214DDF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214DE58;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214DE58;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_214DE58;
            t4 = UnityEngine.Component.GetComponent<object>(asteroidCluster);
            t5 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidsSeeder.GetMinDesiredAsteroids(t4, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78));
            return (x20 < t5 ? 1 : 0);
            L_214DE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214E1E0 Offset: 0x214E1E0
        public void .ctor()
        {
            this.lastCheckSectorIndex = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
