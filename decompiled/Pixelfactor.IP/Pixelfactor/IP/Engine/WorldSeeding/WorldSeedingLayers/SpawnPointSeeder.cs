// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1504
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class SpawnPointSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public SpawnPointSeederSettings SpawnPointSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FFF020 Offset: 0x1FFF020
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B400) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FFF0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseWorld));
            IL2CPP_RUNTIME_CLASS_INIT("Create spawn points..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loading the {0} game type" /* string literal */);
            *(0x3B0B400) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FFF0BC:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FFF0D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFF0D0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FFF108;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Create spawn points..." /* string literal */);
                goto L_1FFF0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Create spawn points..." /* string literal */);
            L_1FFF0F4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FFF108:
            if (world == 0) goto L_1FFF518;
            if (MEM64(world + 0x70) == 0) goto L_1FFF518;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FFF518;
            this.SpawnPointSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xC0);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xC0));
            if (MEM8(MEM64(world) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Scenarios.UniverseWorld) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Scenarios.UniverseWorld);
                goto L_1FFF51C;
            }
            if (MEM64((MEM64(MEM64(world) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Scenarios.UniverseWorld) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Scenarios.UniverseWorld)) {
                x1 = typeof(Pixelfactor.IP.Scenarios.UniverseWorld);
                goto L_1FFF51C;
            }
            t2 = Pixelfactor.IP.Scenarios.UniverseWorld.GetUniverseScenarioData(world);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FFF518;
            }
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.CreateSpawnPoints(MEM64(t2 + 0x38), MEM64((this + 0x18)), (sp + 8));
            Pixelfactor.IP.Engine.World.RespawnPlayerIfNull(world);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x22 = t3;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FFF1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x22 = t3;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FFF1B4:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_1FFF294;
            }
            if (0 == 0) {
                x0 = t4;
                goto L_1FFF518;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = *(0xA8);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_1FFF1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = *(0xA8);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_1FFF1F0:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_1FFF294;
            if (MEM64(x21 + 0x38) == 0) {
                x0 = t5;
                goto L_1FFF518;
            }
            t6 = UnityEngine.Random.Range(0, x1);
            if (0 == 0) goto L_1FFF518;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = t6;
                x23 = *(0xA8);
                goto L_1FFF238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = t6;
            x23 = *(0xA8);
            L_1FFF238:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1FFF254;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1FFF254:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFF268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FFF268:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FFF518;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x23 == 0) {
                x0 = t7;
                goto L_1FFF518;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(x23, t7, 0);
            L_1FFF294:
            if (MEM64(x21 + 0x38) == 0) {
                x0 = MEM64(x21 + 0x38);
                goto L_1FFF518;
            }
            t8 = UnityEngine.Object.get_name(MEM64(x21 + 0x38));
            t9 = System.String.Format("Loading the {0} game type" /* string literal */, t8);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x23 = t9;
                goto L_1FFF2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x23 = t9;
            L_1FFF2E0:
            UnityEngine.Debug.Log(x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FFF2FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FFF2FC:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1FFF318;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1FFF318:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFF32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FFF32C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FFF518;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64(x21 + 0x38) == 0) {
                x0 = t10;
                goto L_1FFF518;
            }
            if (t10 == 0) {
                x0 = t10;
                goto L_1FFF518;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(t10, MEM32(MEM64(x21 + 0x38) + 0x50));
            if (MEM8(x25 + 0x7FB) != 0) goto L_1FFF374;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1FFF374:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFF388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FFF388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFF518;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FFF518;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_1FFF518;
            }
            MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0xA0) = MEM64(x21 + 0x40);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0xA0), MEM64(x21 + 0x40));
            t11 = System.String.IsNullOrEmpty(MEM64(x21 + 0x40));
            if ((t11 & 1) == 0) goto L_1FFF484;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FFF3D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FFF3D0:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1FFF3EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1FFF3EC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFF400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FFF400:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFF518;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FFF518;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FFF430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FFF430:
            if (*(0x3B07B16) != 0) goto L_1FFF450;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FFF450:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FFF464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FFF464:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FFF518;
            if (x23 == 0) goto L_1FFF518;
            MEM64(x23 + 0xA0) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308);
            IL2CPP_WRITE_BARRIER((x23 + 0xA0), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308));
            L_1FFF484:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FFF494;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FFF494:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1FFF4B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1FFF4B0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFF4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FFF4C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFF518;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FFF518;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_1FFF518;
            }
            Pixelfactor.IP.Engine.Person.RefreshName(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.SpawnStartingShipsFromGameType(this, world, x21, x22);
            return;
            L_1FFF518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFF51C:
            il2cpp_helper_0xB0EE7C(world);
        }

        // RVA: 0x1FFF524 Offset: 0x1FFF524
        public static List<UniverseWorldSpawnData> CreateSpawnPoints(UniverseGameTypeInfo gameTypeInfo, SpawnPointSeederSettings settings, out Unit spawnStation)
        {
            if ((*(0x3B0B401) & 1) != 0) {
                x1 = settings;
                x19 = gameTypeInfo;
                x2 = spawnStation;
                x20 = &slot(typeof(System.Collections.Generic.List<UniverseWorldSpawnData>));
                x21 = spawnStation;
                x22 = settings;
                goto L_1FFF5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseWorldSpawnData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseWorldSpawnData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseWorldSpawnData>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UniverseWorldSpawnData>()));
            IL2CPP_RUNTIME_CLASS_INIT("SpawnPointSeeder: Failed to determine spawn position for game type: " /* string literal */);
            *(0x3B0B401) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UniverseWorldSpawnData>));
            L_1FFF5D0:
            local_28 = 0;
            local_20 = 0;
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FFF7F8;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFF618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFF618:
            if (*(0x3B067FB) != 0) goto L_1FFF638;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFF638:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FFF64C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FFF64C:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.GetGameTypeSpawnPosition(MEM64(MEM64(x0 + 0xB8) + 0x10), gameTypeInfo, settings, spawnStation, (sp + 0x28), (sp + 0x18), (sp + 8));
            if ((t1 & 1) == 0) goto L_1FFF7FC;
            if (gameTypeInfo == 0) {
                x0 = t1;
                goto L_1FFF7F8;
            }
            if (MEM64(gameTypeInfo + 0x48) == 0) {
                x0 = t1;
                goto L_1FFF7F8;
            }
            f15 = ?;
            x23 = 0;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UniverseWorldSpawnData>()));
            x25 = &slot(methodof(System.Collections.Generic.List<UniverseWorldSpawnData>.Add()));
            x8 = MEM64(gameTypeInfo + 0x48);
            L_1FFF6A8:
            if (x23 >= MEM32(x8 + 0x18)) goto L_1FFF860;
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t2 == 0) {
                x0 = t2;
                goto L_1FFF7F8;
            }
            MEM32(t2 + 0x24) = MEM32(gameTypeInfo + 0x28);
            t3 = UnityEngine.Component.get_transform(t2);
            if (0 == 0) {
                x0 = t3;
                goto L_1FFF7F8;
            }
            t4 = UnityEngine.Component.get_transform(0);
            if (t3 == 0) {
                x0 = t4;
                goto L_1FFF7F8;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            t5 = UnityEngine.Component.get_transform(t2);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FFF7F8;
            }
            UnityEngine.Transform.set_localRotation(t5, 0);
            t6 = UnityEngine.Component.get_transform(t2);
            t7 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (t6 == 0) {
                x0 = t7;
                goto L_1FFF7F8;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            MEM64(t2 + 0x18) = gameTypeInfo;
            MEM32((t2 + 0x18) + 0x8) = x23;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), gameTypeInfo);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_1FFF7F8;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x21 = t2;
                x9 = MEM64(x25);
                goto L_1FFF7D4;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t2);
            goto L_1FFF7EC;
            L_1FFF7D4:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            L_1FFF7EC:
            if (MEM64(gameTypeInfo + 0x48) != 0) {
                x23 = (x23 + 1);
                x8 = MEM64(gameTypeInfo + 0x48);
                goto L_1FFF6A8;
            }
            L_1FFF7F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFF7FC:
            if (gameTypeInfo == 0) {
                x21 = "SpawnPointSeeder: Failed to determine spawn position for game type: " /* string literal */;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FFF82C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(gameTypeInfo) + 0x168))(gameTypeInfo, MEM64(MEM64(gameTypeInfo) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t8;
            x21 = "SpawnPointSeeder: Failed to determine spawn position for game type: " /* string literal */;
            x22 = &slot(typeof(UnityEngine.Debug));
            goto L_1FFF830;
            L_1FFF82C:
            x1 = 0;
            L_1FFF830:
            t9 = System.String.Concat(x21, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t9;
                goto L_1FFF854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t9;
            L_1FFF854:
            UnityEngine.Debug.LogError(x19);
            L_1FFF860:
            return x20;
        }

        // RVA: 0x1FFF88C Offset: 0x1FFF88C
        private void SpawnStartingShipsFromGameType(UniverseWorld universeWorld, UniverseScenarioData loadData, List<UniverseWorldSpawnData> spawnLocations)
        {
            if ((*(0x3B0B402) & 1) != 0) {
                x0 = this;
                x1 = universeWorld;
                x19 = loadData;
                x2 = loadData;
                x20 = this;
                x21 = universeWorld;
                x22 = spawnLocations;
                x3 = spawnLocations;
                goto L_1FFF940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseWorldSpawnData>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseWorldSpawnData>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseWorldSpawnData>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseWorldSpawnData>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseWorldSpawnData>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UniverseGameType));
            IL2CPP_RUNTIME_CLASS_INIT("No spawn location defined for game type {0}" /* string literal */);
            *(0x3B0B402) = 1;
            L_1FFF940:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (spawnLocations == 0) goto L_1FFFB58;
            if (MEM32(spawnLocations + 0x18) < 1) goto L_1FFFA84;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(spawnLocations);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseWorldSpawnData>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseWorldSpawnData>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FFF998:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFFA18;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_1FFFA2C;
            }
            t3 = Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.Spawn(0x3b0b000, universeWorld, loadData);
            t4 = Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.get_IsPlayerSpawn(0x3b0b000);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FFF998;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t3;
                goto L_1FFF9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t3;
            L_1FFF9E8:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FFF998;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_1FFFA30;
            }
            if (universeWorld == 0) {
                x0 = t5;
                goto L_1FFFA34;
            }
            Pixelfactor.IP.Engine.World.RespawnAtUnit(universeWorld, MEM64(x22 + 0x88));
            goto L_1FFF998;
            L_1FFFA18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (loadData != 0) goto L_1FFFB30;
            goto L_1FFFB58;
            L_1FFFA2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFFA30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFFA34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFFA58;
            L_1FFFA58:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FFFB6C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x22 = MEM64(t6);
                goto L_1FFFB74;
            }
            x21 = x0;
            L_1FFFA84:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (loadData == 0) goto L_1FFFB58;
            if (MEM64(loadData + 0x38) == 0) goto L_1FFFB58;
            local_8 = MEM32(MEM64(loadData + 0x38) + 0x38);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Engine.UniverseGameType));
            if (x0 == 0) {
                x21 = x0;
                goto L_1FFFB58;
            }
            if (x0 == 0) {
                x21 = x0;
                x22 = x0;
                goto L_1FFFAE4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) {
                x21 = x0;
                goto L_1FFFB60;
            }
            x21 = x0;
            x22 = x0;
            L_1FFFAE4:
            if (MEM32(x21 + 0x18) == 0) goto L_1FFFB5C;
            MEM64(x21 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x23 = &slot("No spawn location defined for game type {0}" /* string literal */);
                goto L_1FFFB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x23 = &slot("No spawn location defined for game type {0}" /* string literal */);
            L_1FFFB1C:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x23), x21);
            L_1FFFB30:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.ApplySpecificGameTypeSetup(this, MEM64(loadData + 0x38));
            return;
            L_1FFFB58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFFB5C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FFFB60:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FFFB6C:
            x22 = 0;
            goto L_1FFFB80;
            L_1FFFB74:
            il2cpp_helper_0xAF5570(x22);
            x21 = x0;
            L_1FFFB80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1FFFB98;
            _Unwind_Resume(x21);
            L_1FFFB98:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFFC14 Offset: 0x1FFFC14
        private void ApplySpecificGameTypeSetup(UniverseGameTypeInfo gameTypeInfo)
        {
            if (gameTypeInfo == 0) {
                x0 = this;
                x1 = gameTypeInfo;
                goto L_1FFFC7C;
            }
            if ((MEM32(gameTypeInfo + 0x38) - 9) > 6) goto L_1FFFC64;
            goto (0x1fffc44 + MEM8(0x2b43649[(MEM32(gameTypeInfo + 0x38) - 9)])); // indirect jump / switch
            L_1FFFC64:
            return;
            L_1FFFC7C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2001940 Offset: 0x2001940
        private void SetupVeteranGameMode()
        {
            if ((*(0x3B0B403) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20019CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B403) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20019CC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20019E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20019E4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2001A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2001A04:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001A18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002168;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t1;
                goto L_2001A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t1;
            L_2001A4C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001A60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_200216C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_2002170;
            }
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(t2 + 0x20);
                goto L_2001A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = MEM64(t2 + 0x20);
            L_2001A98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001AAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2002174;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2002178;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_200217C;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_2002180;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionStaticIntel(x20, x21, MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xA0), 0, 0);
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001B08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2001B08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001B1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002184;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t3;
                goto L_2001B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t3;
            L_2001B50:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001B64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002188;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_200218C;
            }
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(t4 + 0x20);
                goto L_2001B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = MEM64(t4 + 0x20);
            L_2001B9C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001BB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2002190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2002194;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_2002198;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_200219C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionUnitIntel(x20, x21, MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xA0), 0, 0);
            if (MEM8(x23 + 0x7FB) != 0) {
                f8 = *(0x2B42320);
                goto L_2001C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f8 = *(0x2B42320);
            L_2001C14:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001C28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20021A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_20021A4;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_30 = local_18;
            local_20 = local_8;
            f10 = *(0x2B42588);
            f11 = ?;
            f12 = ?;
            f13 = *(0x2B421DC);
            f14 = *(0x2ADDD88);
            f15 = ?;
            f9 = *(0x2B433B4);
            x0 = t5;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = 1;
            L_2001CAC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20020F0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2001CD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2001CD0:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2001CAC;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2001CF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2001CF4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001D08;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2001D08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001D1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002130;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t8;
                goto L_2001D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t8;
            L_2001D44:
            t9 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2001CAC;
            }
            if (x20 == 0) {
                x0 = t9;
                goto L_2002134;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x20);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2001CAC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x70);
                goto L_2001D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x20 + 0x70);
            L_2001D80:
            t11 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_2001CAC;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2001DA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2001DA4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001DB8;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2001DB8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001DCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002138;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t12 == 0) {
                x0 = t12;
                goto L_200213C;
            }
            if (MEM64(t12 + 0xA0) == 0) {
                x0 = MEM64(t12 + 0xA0);
                goto L_2002140;
            }
            t13 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(t12 + 0xA0), MEM64(x20 + 0x70));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_2001CAC;
            }
            t14 = UnityEngine.Random.get_value();
            if (t14 >= 0) goto L_2001CAC;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2001E1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2001E1C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001E30;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2001E30:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001E44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002144;
            }
            t15 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x20, t15);
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001E7C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2001E7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001E90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002148;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t16 == 0) {
                x0 = t16;
                goto L_200214C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(t16, x20);
            if (MEM32(x20 + 0x1B4) == 0x20) goto L_2001F5C;
            if (MEM32(x20 + 0x1B4) != 0x40) goto L_20020C0;
            t17 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancerOrGang(x20);
            if ((t17 & 1) != 0) {
                x0 = t17;
                goto L_2001CAC;
            }
            t18 = UnityEngine.Random.get_value();
            if (t18 >= 0) goto L_2001CAC;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2001EF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2001EF8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001F0C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2001F0C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001F20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002160;
            }
            t19 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            UnityEngine.Random.Range(0, x1);
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWithTwoWay(x20, t19, 0);
            x21 = t19;
            goto L_2001CAC;
            L_2001F5C:
            if (x24 > 0) goto L_20020E0;
            t20 = UnityEngine.Random.get_value();
            if (t20 >= 0) goto L_20020E0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2001F84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2001F84:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2001F98;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2001F98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2001FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2001FAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002150;
            }
            t21 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t21 == 0) {
                x0 = t21;
                goto L_2002154;
            }
            if (MEM64(t21 + 0x20) == 0) {
                x0 = t21;
                goto L_2002158;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(MEM64(t21 + 0x20) + 0x110);
                goto L_2001FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(MEM64(t21 + 0x20) + 0x110);
            L_2001FE0:
            t22 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t22 & 1) == 0) goto L_20020E0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2002004;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2002004:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2002018;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2002018:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_200202C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_200202C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_200215C;
            }
            t23 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(x20, t23, 0, 0);
            if (MEM8(x23 + 0x7FB) != 0) goto L_200206C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_200206C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2002080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2002080:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002164;
            }
            t24 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            UnityEngine.Random.Range(0, x1);
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWithTwoWay(x20, t24, 0);
            x21 = t24;
            x24 = (x24 + 1);
            goto L_2001CAC;
            L_20020C0:
            t25 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x20);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.SeedRandomPlayerFactionOption(x20, x1);
            goto L_2001CAC;
            L_20020E0:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.SeedRandomPlayerFactionOption(x20, x1);
            goto L_2001CAC;
            L_20020F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_20021A8;
            }
            L_2002104:
            return;
            L_2002130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200213C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002148:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200214C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200215C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002168:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200216C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200217C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200218C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2002198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200219C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20021A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20021A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20021A8:
            il2cpp_helper_0xAF5570(x21);
            goto L_20022B4;
            L_20022B4:
            x19 = x1;
            x20 = x0;
            goto L_2002328;
            L_2002318:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20023A8;
            L_2002328:
            if (x19 != 1) goto L_20023C4;
            t26 = __cxa_begin_catch(x20);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t26;
                goto L_2002388;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t26);
                goto L_2002378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t26);
            L_2002378:
            UnityEngine.Debug.LogException(x19);
            goto L_2002104;
            L_2002388:
            t27 = __cxa_allocate_exception(8);
            MEM64(t27) = MEM64(x19);
            __cxa_throw(t27);
            L_20023A8:
            il2cpp_helper_0xAF5570(x21);
            x19 = x1;
            x20 = x0;
            goto L_2002318;
            L_20023C4:
            t28 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t28);
        }

        // RVA: 0x20023D0 Offset: 0x20023D0
        private static void SeedRandomPlayerFactionOption(Faction faction, float probOfOpinion)
        {
            if ((*(0x3B0B404) & 1) != 0) {
                f9 = f0;
                x1 = probOfOpinion;
                x19 = faction;
                goto L_2002404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B404) = 1;
            f9 = f0;
            L_2002404:
            t1 = UnityEngine.Random.get_value();
            t2 = UnityEngine.Random.get_value();
            if (t2 >= 0) goto L_20024A4;
            if (t1 >= 0) {
                f8 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20024B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2002448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2002448:
            if (*(0x3B067FB) != 0) goto L_2002468;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2002468:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200247C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200247C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002568;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            x20 = t3;
            goto L_2002540;
            L_20024A4:
            return;
            L_20024B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20024C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20024C4:
            if (*(0x3B067FB) != 0) goto L_20024E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20024E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20024F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20024F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2002568;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (f8 <= *(0x2B42320)) {
                x20 = t4;
                goto L_2002530;
            }
            x20 = t4;
            goto L_2002540;
            L_2002530:
            L_2002540:
            UnityEngine.Random.Range(0, x1);
            if (faction == 0) goto L_2002568;
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWithTwoWay(faction, x20, 0); // tail call
            return;
            L_2002568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200256C Offset: 0x200256C
        private bool CanTakeControlOfEmpireFaction(Faction faction)
        {
            if ((*(0x3B0B405) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                goto L_20025A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("CLL Systems" /* string literal */);
            *(0x3B0B405) = 1;
            L_20025A4:
            if (faction == 0) goto L_200267C;
            t1 = System.String.op_Equality(MEM64(faction + 0x1C0), "CLL Systems" /* string literal */);
            if ((t1 & 1) == 0) goto L_20025CC;
            x0 = 0;
            goto L_2002670;
            L_20025CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20025E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20025E4:
            if (*(0x3B067FB) != 0) goto L_2002604;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2002604:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2002618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2002618:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200267C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_200267C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x130) == 0) goto L_200267C;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x130) + 0x90) != 0xfa0) goto L_200266C;
            if (MEM32(faction + 0x1F4) == 0x3e8) {
                x0 = 1;
                goto L_2002670;
            }
            if (MEM32(faction + 0x1F4) == 0x1770) {
                x0 = 1;
                goto L_2002670;
            }
            x0 = (MEM32(faction + 0x1F4) == 0x2328 ? 1 : 0);
            goto L_2002670;
            L_200266C:
            x0 = 1;
            L_2002670:
            return x0;
            L_200267C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2000A60 Offset: 0x2000A60
        private void SetupEmpireGameMode()
        {
            if ((*(0x3B0B406) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0));
                goto L_2000B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Unit, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupEmpireGameMode>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupEmpireGameMode>b__8_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupEmpireGameMode>b__8_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0.<SetupEmpireGameMode>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0.<SetupEmpireGameMode>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B406) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0));
            L_2000B88:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20010E0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = x0;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2000BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = x0;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2000BC8:
            if (local_b7fb != 0) goto L_2000BE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_2000BE8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2000BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2000BFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20010E0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20010E0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
                x19 = MEM64(t1 + 0x1F8);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
                goto L_2000C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            x19 = MEM64(t1 + 0x1F8);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            L_2000C38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2000CA0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<Unit, bool>));
                goto L_2000C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x23 = &slot(typeof(System.Func<Unit, bool>));
            L_2000C5C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20010E0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupEmpireGameMode>b__8_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_2000CA0:
            t2 = System.Linq.Enumerable.Where<object>(x19, x20);
            t3 = System.Linq.Enumerable.FirstOrDefault<object>(t2);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x19 = t3;
                x28 = &slot(methodof(System.Linq.Enumerable.Where<Unit>()));
                goto L_2000CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x19 = t3;
            x28 = &slot(methodof(System.Linq.Enumerable.Where<Unit>()));
            L_2000CE0:
            if (1 != 0) goto L_2000CFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_2000CFC:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2000D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2000D10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20010E0;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) goto L_20010E0;
            System.Func<object, bool>.ctor(x0, x21, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0.<SetupEmpireGameMode>b__1()));
            t4 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458), x0);
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t4);
            MEM64(x21 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t5);
            if (1 != 0) {
                x20 = (x21 + 0x18);
                x23 = &slot(typeof(System.Func<Faction, bool>));
                goto L_2000DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            x20 = (x21 + 0x18);
            x23 = &slot(typeof(System.Func<Faction, bool>));
            L_2000DA8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2000DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2000DBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20010E0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_20010E0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_20010E0;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_20010E0;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xD8) == 0) goto L_20010E0;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20010E0;
            System.Func<object, bool>.ctor(x0, x21, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c__DisplayClass8_0.<SetupEmpireGameMode>b__2()));
            t6 = System.Linq.Enumerable.Any<object>(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xD8) + 0x60), x0);
            if ((t6 & 1) != 0) {
                x8 = MEM64(x21 + 0x18);
                goto L_2000E40;
            }
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t6;
                goto L_20010E0;
            }
            MEM32(MEM64(x21 + 0x18) + 0x150) = 0x3f000000;
            x8 = MEM64(x21 + 0x18);
            L_2000E40:
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SwitchLocalPlayerFactionToAndDestroyExisting(x8);
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2000E5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2000E5C:
            if (1 != 0) goto L_2000E78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_2000E78:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2000E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2000E8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20010E0;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.BountyHelper.ReleaseBountiesOnFaction(t7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_2000EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x27 = &slot(typeof(UnityEngine.Object));
            L_2000EC0:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_200109C;
            if (MEM64(x20) == 0) {
                x0 = t8;
                goto L_20010E0;
            }
            if (x19 == 0) {
                x0 = t8;
                goto L_20010E0;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x19, MEM64(MEM64(x20) + 0x70));
            if (MEM64(x20) == 0) goto L_20010E0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x21 = MEM64(MEM64(x20) + 0x1F8);
                goto L_2000F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x21 = MEM64(MEM64(x20) + 0x1F8);
            L_2000F10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2000F78;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2000F2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_2000F2C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_20010E0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupEmpireGameMode>b__8_3()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_2000F78:
            t9 = System.Linq.Enumerable.Where<object>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t9;
                x8 = MEM64(x24);
                goto L_2000FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t9;
            x8 = MEM64(x24);
            L_2000FA4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_2001010;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Unit, int>));
                goto L_2000FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<Unit, int>));
            x8 = MEM64(x24);
            L_2000FCC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20010E0;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupEmpireGameMode>b__8_4()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_2001010:
            t10 = System.Linq.Enumerable.OrderByDescending<object, int>(x21, x22);
            t11 = System.Linq.Enumerable.FirstOrDefault<object>(t10);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t11;
                goto L_2001050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t11;
            L_2001050:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) goto L_200109C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_200107C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_200107C:
            Pixelfactor.IP.Engine.UnitExtensions.MoveNearTo(x19, x21);
            Pixelfactor.IP.Engine.UnitExtensions.LookAt(x19, x21);
            L_200109C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x19 = MEM64(x20);
                goto L_20010B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x19 = MEM64(x20);
            L_20010B8:
            Pixelfactor.IP.Engine.FactionExtensions.RepairAllUnits(x19);
            return;
            L_20010E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x19 = x0;
                goto L_2001184;
            }
            t13 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t13;
                goto L_200115C;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t13);
                goto L_2001138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t13);
            L_2001138:
            UnityEngine.Debug.LogException(x19); // tail call
            return;
            L_200115C:
            t14 = __cxa_allocate_exception(8);
            MEM64(t14) = MEM64(x19);
            t15 = __cxa_throw(t14);
            __cxa_end_catch(t15);
            x19 = t15;
            L_2001184:
            t16 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t16);
        }

        // RVA: 0x2002688 Offset: 0x2002688
        private float ScoreBanditFactionForSpawning(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_20026F0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetValidShipAndStationCount(faction);
            t3 = UnityEngine.Random.get_value();
            return x0;
            L_20026F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2001190 Offset: 0x2001190
        private void SetupBanditsGameMode(UniverseGameTypeInfo gameTypeInfo)
        {
            if ((*(0x3B0B407) & 1) != 0) {
                x1 = gameTypeInfo;
                x19 = gameTypeInfo;
                x21 = this;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20012D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Faction, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Unit, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<SetupBanditsGameMode>b__10_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Could not find bandit faction to take control of" /* string literal */);
            *(0x3B0B407) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20012D4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20012E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20012E4:
            if (*(0x3B067FB) != 0) {
                x28 = 0x3b06000;
                goto L_2001304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x28 = 0x3b06000;
            L_2001304:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2001318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2001318:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2001890;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2001890;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
                x20 = MEM64(t1 + 0x1F8);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
                goto L_2001354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            x20 = MEM64(t1 + 0x1F8);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            L_2001354:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_20013BC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<Unit, bool>));
                goto L_2001378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x24 = &slot(typeof(System.Func<Unit, bool>));
            L_2001378:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2001890;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_20013BC:
            t2 = System.Linq.Enumerable.Where<object>(x20, x22);
            t3 = System.Linq.Enumerable.FirstOrDefault<object>(t2);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t3;
                goto L_20013FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t3;
            L_20013FC:
            if (MEM8(x28 + 0x7FB) != 0) goto L_2001418;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x28 + 0x7FB) = 1;
            L_2001418:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_200142C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_200142C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2001890;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_2001450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
            L_2001450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_20014B8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<Faction, bool>));
                goto L_2001474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<Faction, bool>));
            L_2001474:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2001890;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x28), x0);
            x23 = x0;
            L_20014B8:
            t4 = System.Linq.Enumerable.Where<object>(x22, x23);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, float>));
            if (x0 == 0) goto L_2001890;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<SetupBanditsGameMode>b__10_2()));
            t5 = System.Linq.Enumerable.OrderByDescending<object, float>(t4, x0);
            t6 = System.Linq.Enumerable.FirstOrDefault<object>(t5);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t6;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2001550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t6;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2001550:
            t7 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t7 & 1) == 0) goto L_20015AC;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Could not find bandit faction to take control of" /* string literal */);
                goto L_2001584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Could not find bandit faction to take control of" /* string literal */);
            L_2001584:
            UnityEngine.Debug.LogError(MEM64(x19), this); // tail call
            return;
            L_20015AC:
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SwitchLocalPlayerFactionToAndDestroyExisting(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20015C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20015C8:
            if (MEM8(x28 + 0x7FB) != 0) goto L_20015E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x28 + 0x7FB) = 1;
            L_20015E4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20015F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20015F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2001890;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.BountyHelper.ReleaseBountiesOnFaction(t8);
            if (MEM8(x28 + 0x7FB) != 0) goto L_2001630;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x28 + 0x7FB) = 1;
            L_2001630:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2001644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2001644:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2001890;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x19 == 0) {
                x0 = t9;
                goto L_2001890;
            }
            if (t9 == 0) {
                x0 = t9;
                goto L_2001890;
            }
            MEM32(t9 + 0x150) = MEM32(x19 + 0x28);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2001678;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2001678:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_2001850;
            if (x22 == 0) {
                x0 = t10;
                goto L_2001890;
            }
            if (x20 == 0) {
                x0 = t10;
                goto L_2001890;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x20, MEM64(x22 + 0x70));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x19 = MEM64(x22 + 0x1F8);
                goto L_20016BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x19 = MEM64(x22 + 0x1F8);
            L_20016BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_2001724;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_20016D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_20016D8:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_2001890;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_3()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_2001724:
            t11 = System.Linq.Enumerable.Where<object>(x19, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = t11;
                x8 = MEM64(x25);
                goto L_2001758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = t11;
            x8 = MEM64(x25);
            L_2001758:
            if (MEM64(MEM64(x8 + 0xB8) + 0x38) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x38);
                goto L_20017C4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, int>));
                goto L_2001780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Unit, int>));
            x8 = MEM64(x25);
            L_2001780:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2001890;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<SetupBanditsGameMode>b__10_4()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x38), x0);
            x21 = x0;
            L_20017C4:
            t12 = System.Linq.Enumerable.OrderByDescending<object, int>(x19, x21);
            t13 = System.Linq.Enumerable.FirstOrDefault<object>(t12);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t13;
                goto L_2001804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t13;
            L_2001804:
            t14 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t14 & 1) == 0) goto L_2001850;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2001830;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2001830:
            Pixelfactor.IP.Engine.UnitExtensions.MoveNearTo(x20, x19);
            Pixelfactor.IP.Engine.UnitExtensions.LookAt(x20, x19);
            L_2001850:
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) goto L_2001868;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_2001868:
            Pixelfactor.IP.Engine.FactionExtensions.RepairAllUnits(x22);
            return;
            L_2001890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x19 = x0;
                goto L_2001934;
            }
            t15 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t15;
                goto L_200190C;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t15);
                goto L_20018E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t15);
            L_20018E8:
            UnityEngine.Debug.LogException(x19); // tail call
            return;
            L_200190C:
            t16 = __cxa_allocate_exception(8);
            MEM64(t16) = MEM64(x19);
            t17 = __cxa_throw(t16);
            __cxa_end_catch(t17);
            x19 = t17;
            L_2001934:
            t18 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t18);
        }

        // RVA: 0x1FFFEF0 Offset: 0x1FFFEF0
        private void SetupRefineryGameMode()
        {
            if ((*(0x3B0B408) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFFFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Missing player unit for refinery owner mode" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot setup refinery owner game type. Refinery parts not defined" /* string literal */);
            *(0x3B0B408) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFFFC0:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FFFFD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FFFFD8:
            if (*(0x3B067FB) != 0) goto L_1FFFFF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFFFF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200000C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200000C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20005B4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2000040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x26 = &slot(typeof(UnityEngine.Object));
            L_2000040:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_2000088;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing player unit for refinery owner mode" /* string literal */);
                goto L_2000074;
            }
            x0 = typeof(UnityEngine.Debug);
            x20 = &slot("Missing player unit for refinery owner mode" /* string literal */);
            L_2000070:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2000074:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            goto L_2000580;
            L_2000088:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20000A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20000A0:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_20000C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_20000C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20000D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20000D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20005B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20005B4;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18);
                goto L_20000FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18);
            L_20000FC:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_2000128;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = &slot("Cannot setup refinery owner game type. Refinery parts not defined" /* string literal */);
                goto L_2000074;
            }
            x0 = MEM64(x23);
            x20 = &slot("Cannot setup refinery owner game type. Refinery parts not defined" /* string literal */);
            goto L_2000070;
            L_2000128:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2000138;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2000138:
            if (MEM8(x24 + 0xB16) != 0) goto L_2000154;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_2000154:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2000168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2000168:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20005B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20005B4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18) == 0) goto L_20005B4;
            if (x20 == 0) goto L_20005B4;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t5 = UnityEngine.Component.get_transform(x20);
            if (t5 == 0) {
                x0 = t5;
                x19 = MEM64(x20 + 0x20);
                goto L_20005B4;
            }
            t6 = UnityEngine.Transform.get_forward(t5);
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18) + 0x40) == 0) {
                x0 = t6;
                x19 = MEM64(x20 + 0x20);
                goto L_20005B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18) + 0x40) + 0x6C);
                f12 = (f0 + (f0 * 0x43480000));
                f8 = (f2 + (f2 * 0x43480000));
                f9 = (f1 + (f1 * 0x43480000));
                x19 = MEM64(x20 + 0x20);
                x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18) + 0xC8);
                goto L_2000208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18) + 0x40) + 0x6C);
            f12 = (f0 + (f0 * 0x43480000));
            f8 = (f2 + (f2 * 0x43480000));
            f9 = (f1 + (f1 * 0x43480000));
            x19 = MEM64(x20 + 0x20);
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x18) + 0xC8);
            L_2000208:
            t7 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponentsAtSafePosition(x21, x19, 0, 0, 0, x5);
            if (t7 == 0) {
                x0 = t7;
                goto L_20005B4;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t7, MEM64(x20 + 0xA8));
            if (MEM64(x20 + 0xA8) == 0) {
                x19 = t7;
                goto L_20005B4;
            }
            if (MEM64(MEM64(x20 + 0xA8) + 0x1F8) == 0) {
                x0 = MEM64(MEM64(x20 + 0xA8) + 0x1F8);
                x19 = t7;
                goto L_20005B4;
            }
            t8 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(MEM64(x20 + 0xA8) + 0x1F8));
            local_50 = local_38;
            local_60 = local_48;
            f11 = *(0x2ADDC54);
            x0 = t8;
            x19 = t7;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x22 = 0x42c80000;
            x27 = 0x42200000;
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20002A4:
            t9 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2000560;
            }
            if (x23 == 0) {
                x0 = t9;
                goto L_20005B0;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_UnitType(x23);
            if (t10 != 1) {
                x0 = t10;
                goto L_20002A4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x20);
                x25 = MEM64(x20 + 0x20);
                goto L_20002E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(x23 + 0x20);
            x25 = MEM64(x20 + 0x20);
            L_20002E8:
            t11 = UnityEngine.Object.op_Equality(x24, x25);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20002A4;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x23);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_20002A4;
            }
            t13 = UnityEngine.Component.get_transform(x23);
            t14 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1B8))(x19, MEM64(MEM64(x19) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_20 = f0;
            local_10 = f1;
            if (*(0x3B080F3) != 0) {
                f8 = f2;
                x0 = t14;
                x24 = t13;
                goto L_2000358;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B080F3) = 1;
            f8 = f2;
            x24 = t13;
            L_2000358:
            if (*(0x3B0670D) != 0) {
                f10 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x54);
                f9 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x5C);
                x8 = MEM64(MEM64(x21) + 0xB8);
                goto L_2000390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B0670D) = 1;
            f10 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x54);
            f9 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x5C);
            x8 = MEM64(MEM64(x21) + 0xB8);
            L_2000390:
            if (x24 == 0) goto L_20005B8;
            UnityEngine.Transform.set_localPosition(x24, 0);
            t15 = UnityEngine.Component.get_transform(x23);
            local_20 = f13;
            t16 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1B8))(x19, MEM64(MEM64(x19) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f12;
                f15 = f11;
                f8 = f0;
                f9 = f1;
                x24 = t15;
                goto L_2000460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f12;
            f15 = f11;
            f8 = f0;
            f9 = f1;
            x24 = t15;
            L_2000460:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_2000478;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_2000478:
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) <= f15) {
                f11 = f15;
                goto L_20004C0;
            }
            f10 = ((f10 - f13) / sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))));
            f11 = f15;
            f12 = f14;
            f8 = ((f8 - f11) / sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))));
            f9 = ((f9 - f12) / sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))));
            goto L_2000504;
            L_20004C0:
            if (*(0x3B0666F) != 0) {
                f12 = f14;
                goto L_20004F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B0666F) = 1;
            f11 = f15;
            f12 = f14;
            L_20004F4:
            f10 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            L_2000504:
            if (*(0x3B06671) != 0) goto L_2000524;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B06671) = 1;
            L_2000524:
            t18 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x24 == 0) {
                x0 = t18;
                goto L_20005BC;
            }
            UnityEngine.Transform.set_localRotation(x24, 0);
            goto L_20002A4;
            L_2000560:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            L_2000574:
            Pixelfactor.IP.Engine.Core.Units.ConstructedStationBroadcaster.Broadcast(x19);
            L_2000580:
            return;
            L_20005B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20005B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20005B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20005BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200060C;
            L_200060C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2000648;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t19) == 0) goto L_2000574;
            il2cpp_helper_0xAF5570(MEM64(t19));
            x20 = x0;
            L_2000648:
            x21 = 0;
            goto L_2000654;
            L_2000654:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (x21 != 0) goto L_2000674;
            _Unwind_Resume(x20);
            L_2000674:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2000680 Offset: 0x2000680
        private void SetupFugitiveGameMode()
        {
            if ((*(0x3B0B409) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200071C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B409) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200071C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2000734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2000734:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_2000754;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_2000754:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2000768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2000768:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20009A8;
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<object>(t1);
            if (t1 == 0) goto L_20009A8;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            f8 = *(0x2B4258C);
            f9 = ?;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = 0;
            x28 = 1;
            L_20007F4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2000974;
            }
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.ShouldAddBountyForFugitiveMode(t3, t1);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20007F4;
            }
            if (t1 == 0) {
                x0 = t4;
                goto L_20009A4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetNearestBountyBoardToHomeSector(t1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t1;
                x21 = t5;
                goto L_2000838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t1;
            x21 = t5;
            L_2000838:
            t6 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_20007F4;
            }
            t7 = UnityEngine.Random.Range(0x1, 0x3);
            if (MEM32(x20 + 0x1B4) != 0x20) {
                x22 = t7;
                goto L_2000888;
            }
            t8 = UnityEngine.Random.Range(10, 0x14);
            x22 = (t8 * t7);
            L_2000888:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2000898;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2000898:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20008AC;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x28;
            L_20008AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20008C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20008C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20009B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_20009AC;
            t9 = Pixelfactor.IP.Engine.BountyHelper.AddBountyWithRounding(x20, x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48), 1, 0, x5);
            if (t9 == 0) {
                x0 = t9;
                goto L_2000968;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2000908;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2000908:
            if (MEM8(x24 + 0x7FB) != 0) goto L_200091C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x28;
            L_200091C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2000930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2000930:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20009B0;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            UnityEngine.Random.Range(0, x1);
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWithTwoWay(x20, t10, 0);
            L_2000968:
            if ((x27 + 1) != 5) {
                x27 = (x27 + 1);
                goto L_20007F4;
            }
            L_2000974:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2000980:
            return;
            L_20009A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20009A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20009AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20009B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20009B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20009FC;
            L_20009FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2000A30;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_2000980;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_2000A30:
            x20 = 0;
            goto L_2000A3C;
            L_2000A3C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2000A54;
            _Unwind_Resume(x19);
            L_2000A54:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20026F4 Offset: 0x20026F4
        private bool ShouldAddBountyForFugitiveMode(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_2002784;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x19 = faction;
                goto L_2002720;
            }
            x0 = t1;
            L_2002710:
            x8 = 0;
            L_2002714:
            return (x8 & 1);
            L_2002720:
            if (MEM32(faction + 0x1B4) <= 8) {
                x9 = MEM32(faction + 0x1B4);
                goto L_200274C;
            }
            if (MEM32(faction + 0x1B4) == 0x40) {
                x8 = 0;
                goto L_2002714;
            }
            if (MEM32(faction + 0x1B4) == 0x200) {
                x8 = 0;
                goto L_2002714;
            }
            if (MEM32(faction + 0x1B4) == 2) {
                x8 = 0;
                goto L_2002714;
            }
            goto L_2002760;
            L_200274C:
            if (x9 == 2) {
                x8 = 0;
                goto L_2002714;
            }
            if (x9 == 8) {
                x8 = 0;
                goto L_2002714;
            }
            L_2002760:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(faction);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_2002710;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_2002714;
            L_2002784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFFC80 Offset: 0x1FFFC80
        private static void SetupFleetCommanderGameType()
        {
            if ((*(0x3B0B40A) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFFCF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B40A) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFFCF4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FFFD0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FFFD0C:
            if (*(0x3B067FB) != 0) goto L_1FFFD2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFFD2C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FFFD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FFFD40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FFFE6C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FFFD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FFFD74:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1FFFE58;
            if (x19 == 0) {
                x0 = t2;
                goto L_1FFFE6C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x19);
            if ((t3 & 1) == 0) goto L_1FFFE58;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x19);
            if ((t4 & 1) == 0) goto L_1FFFE58;
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_1FFFE6C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(MEM64(x19 + 0xA8), 1);
            if (t5 == 0) goto L_1FFFE58;
            t6 = System.Collections.Generic.List<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_1FFFDF8:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FFFE4C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = 0x3b06000;
                goto L_1FFFE1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = 0x3b06000;
            L_1FFFE1C:
            t8 = UnityEngine.Object.op_Inequality(x20, x19);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FFFDF8;
            }
            if (x20 == 0) {
                x0 = t8;
                goto L_1FFFE70;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_1FFFE74;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(x20 + 0x88), x19);
            x0 = t9;
            goto L_1FFFDF8;
            L_1FFFE4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFFE58:
            return;
            L_1FFFE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFFE70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFFE74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFFE8C;
            L_1FFFE8C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFFEC0;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_1FFFE58;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_1FFFEC0:
            x20 = 0;
            goto L_1FFFECC;
            L_1FFFECC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FFFEE4;
            _Unwind_Resume(x19);
            L_1FFFEE4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFFBA4 Offset: 0x1FFFBA4
        private static bool GetGameTypeSpawnPosition(EngineASX engine, UniverseGameTypeInfo gameTypeInfo, SpawnPointSeederSettings settings, out Unit station, out Sector spawnSector, out Vector3 sectorPosition, out Quaternion rotation)
        {
            if (gameTypeInfo == 0) {
                x0 = engine;
                x1 = gameTypeInfo;
                x2 = settings;
                x3 = station;
                x4 = spawnSector;
                x5 = sectorPosition;
                x6 = rotation;
                goto L_1FFFC10;
            }
            if (MEM32(gameTypeInfo + 0x38) != 11) {
                x19 = rotation;
                x20 = sectorPosition;
                x21 = spawnSector;
                goto L_1FFFBF8;
            }
            MEM64(station) = 0;
            IL2CPP_WRITE_BARRIER(station, 0);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.GetSpawnPositionForRefineryOwner(spawnSector, sectorPosition, rotation);
            return 1;
            L_1FFFBF8:
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.GetSafePositionNearStation(1, x1, x2, x3, spawnSector, sectorPosition, rotation); // tail call
            L_1FFFC10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2002788 Offset: 0x2002788
        private static bool GetSpawnPositionForRefineryOwner(out Sector spawnSector, out Vector3 sectorPosition, out Quaternion rotation)
        {
            if ((*(0x3B0B40B) & 1) != 0) {
                x1 = sectorPosition;
                x19 = sectorPosition;
                x2 = rotation;
                x20 = rotation;
                x21 = spawnSector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2002814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B40B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2002814:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_200282C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_200282C:
            if (*(0x3B067FB) != 0) goto L_200284C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_200284C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2002860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2002860:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200298C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_200298C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            f9 = 0;
            x0 = t1;
            x22 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20028A8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2002904;
            }
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.ScoreSectorForRefineryOwnerGameType(0x3b06000);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f8 = t3;
                x23 = 0x3b06000;
                goto L_20028D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f8 = t3;
            x23 = 0x3b06000;
            L_20028D8:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            f9 = ((((f8 > f9 ? 1 : 0) | t4) & 1) != 0 ? f8 : f9);
            x0 = t4;
            x22 = ((((f8 > f9 ? 1 : 0) | t4) & 1) != 0 ? x23 : x22);
            goto L_20028A8;
            L_2002904:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2002910:
            MEM64(spawnSector) = x22;
            IL2CPP_WRITE_BARRIER(spawnSector, x22);
            if (*(0x3B06670) != 0) goto L_2002940;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_2002940:
            MEM64(rotation) = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.GetRefineryOwnerSpawnSectorPosition(MEM64(spawnSector));
            MEM64(sectorPosition) = f0;
            MEM64(sectorPosition + 0x8) = f1;
            MEM32(sectorPosition + 0x8) = f2;
            return 1;
            L_200298C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200299C;
            L_200299C:
            if (x1 != 1) {
                x23 = x0;
                x25 = x24;
                goto L_20029D4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_2002910;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x23 = x0;
            x25 = x24;
            L_20029D4:
            x24 = 0;
            goto L_20029E0;
            L_20029E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x24 != 0) goto L_20029F8;
            _Unwind_Resume(x23);
            L_20029F8:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2002DF8 Offset: 0x2002DF8
        private static Vector3 GetRefineryOwnerSpawnSectorPosition(Sector spawnSector)
        {
            if ((*(0x3B0B40C) & 1) != 0) {
                x0 = spawnSector;
                x19 = 0x3b0b000;
                goto L_2002EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<GetRefineryOwnerSpawnSectorPosition>b__17_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<GetRefineryOwnerSpawnSectorPosition>b__17_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B40C) = 1;
            x19 = 0x3b0b000;
            L_2002EE4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (x29 == 0) goto L_20034A4;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x29, 0x200);
            if (t1 == 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                x20 = 0x3b07000;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2003340;
            }
            if (MEM32(t1 + 0x20) < 1) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                x20 = 0x3b07000;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2003340;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            local_48 = x29;
            f12 = 0;
            f13 = ?;
            f14 = 0;
            x0 = t2;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x20 = 0x3b07000;
            x21 = 0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2002F64:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2003418;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2002F98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2002F98:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetCountOfStationPurposeWithinRadius(x23, 1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x24 = t4;
                goto L_2002FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x24 = t4;
            L_2002FBC:
            if (*(0x3B067FB) != 0) goto L_2002FDC;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B067FB) = 1;
            L_2002FDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2002FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2002FF0:
            if (x23 == 0) goto L_2003488;
            t5 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(x23 + 0x60);
                f8 = f0;
                f9 = f1;
                x25 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_200302C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f10 = f2;
            f11 = MEM32(x23 + 0x60);
            f8 = f0;
            f9 = f1;
            x25 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_200302C:
            if (MEM8(x20 + 0xB16) != 0) goto L_2003044;
            IL2CPP_RUNTIME_CLASS_INIT(x26);
            MEM8(x20 + 0xB16) = 1;
            L_2003044:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2003058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2003058:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x19 = x26;
                goto L_200348C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xE0) != 0) {
                x19 = x26;
                x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC);
                x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
                goto L_2003094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            x19 = x26;
            x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC);
            x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            L_2003094:
            if (MEM64(MEM64(x8 + 0xB8) + 0x40) != 0) {
                x27 = MEM64(MEM64(x8 + 0xB8) + 0x40);
                goto L_2003114;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_20030BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            L_20030BC:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_200349C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<GetRefineryOwnerSpawnSectorPosition>b__17_0()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xB8) + 0x40), x0);
            x27 = x0;
            L_2003114:
            if (x25 == 0) goto L_2003490;
            t6 = Pixelfactor.IP.Engine.EngineASX.CountUnitsInArea(x25, x29, x26, x27, 0, x5);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x25 = t6;
                goto L_2003154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x25 = t6;
            L_2003154:
            if (*(0x3B067FB) != 0) goto L_2003174;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B067FB) = 1;
            L_2003174:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2003188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2003188:
            t7 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(x23 + 0x60);
                f8 = f0;
                f9 = f1;
                x26 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20031C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f10 = f2;
            f11 = MEM32(x23 + 0x60);
            f8 = f0;
            f9 = f1;
            x26 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_20031C0:
            if (MEM8(x20 + 0xB16) != 0) goto L_20031D8;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x20 + 0xB16) = 1;
            L_20031D8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20031EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20031EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2003494;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xE0) != 0) {
                x27 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC);
                x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
                goto L_2003224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            x27 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC);
            x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            L_2003224:
            if (MEM64(MEM64(x8 + 0xB8) + 0x48) != 0) {
                x28 = MEM64(MEM64(x8 + 0xB8) + 0x48);
                goto L_20032A8;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_200324C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            L_200324C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_20034A0;
            System.Func<object, bool>.ctor(x0, x29, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<GetRefineryOwnerSpawnSectorPosition>b__17_1()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xB8) + 0x48), x0);
            x28 = x0;
            L_20032A8:
            if (x26 == 0) goto L_2003498;
            t8 = Pixelfactor.IP.Engine.EngineASX.CountUnitsInArea(x26, x29, x27, x28, 0, x5);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x26 = t8;
                goto L_20032F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x26 = t8;
            L_20032F0:
            t9 = UnityEngine.Object.op_Equality(x21, 0);
            f14 = (((((((((float)(x24) * f13) + f12) + ((float)(x25) * f13)) - (float)(x26)) > f14 ? 1 : 0) | t9) & 1) != 0 ? (((((float)(x24) * f13) + f12) + ((float)(x25) * f13)) - (float)(x26)) : f14);
            x0 = t9;
            x21 = (((((((((float)(x24) * f13) + f12) + ((float)(x25) * f13)) - (float)(x26)) > f14 ? 1 : 0) | t9) & 1) != 0 ? x23 : x21);
            x26 = x19;
            goto L_2002F64;
            L_2003340:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinBounds(x29, 0);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2003370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_2003370:
            if (MEM8(x20 + 0xB16) != 0) goto L_200338C;
            L_2003378:
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            L_200338C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20033A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20033A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20034A4;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_20033C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_20033C0:
            t10 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x29, x20, 4, 0, x4);
            return t10;
            L_2003418:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_200342C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2003444;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2003444:
            Pixelfactor.IP.Engine.UnitExtensions.GetRandomSectorPositionWithinRadius(x21, 0);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2003474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_2003474:
            if (MEM8(x20 + 0xB16) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                goto L_200338C;
            }
            x19 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            goto L_2003378;
            L_2003488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200348C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2003490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2003494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2003498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200349C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20034A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20034A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20034F8;
            L_20034F8:
            goto L_2003518;
            L_2003518:
            x22 = x0;
            x26 = x19;
            goto L_2003530;
            L_2003530:
            if (x1 != 1) goto L_2003568;
            t11 = __cxa_begin_catch(x22);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_200342C;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_2003568:
            x23 = 0;
            goto L_2003574;
            L_2003574:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_2003594;
            _Unwind_Resume(x22);
            L_2003594:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2002C14 Offset: 0x2002C14
        private static float ScoreSectorForRefineryOwnerGameType(Sector sector)
        {
            if ((*(0x3B0B40D) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_2002C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<ScoreSectorForRefineryOwnerGameType>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            *(0x3B0B40D) = 1;
            L_2002C6C:
            if (sector == 0) goto L_2002DF4;
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(sector, 0x200);
            t2 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c) + 0xE0) != 0) {
                f8 = (MEM32(sector + 0xC0) < 0 ? (((t1 > 0 ? ((float)(t1) + 0x42c80000) : 0) + ((float)(t2) * ?)) + ?) : ((t1 > 0 ? ((float)(t1) + 0x42c80000) : 0) + ((float)(t2) * ?)));
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
                x20 = MEM64(sector + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
                goto L_2002CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            f8 = (MEM32(sector + 0xC0) < 0 ? (((t1 > 0 ? ((float)(t1) + 0x42c80000) : 0) + ((float)(t2) * ?)) + ?) : ((t1 > 0 ? ((float)(t1) + 0x42c80000) : 0) + ((float)(t2) * ?)));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c);
            x20 = MEM64(sector + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c));
            L_2002CF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x50) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x50);
                goto L_2002D5C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Faction, bool>));
                goto L_2002D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Faction, bool>));
            L_2002D18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2002DF4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.<>c.<ScoreSectorForRefineryOwnerGameType>b__18_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x50), x0);
            x21 = x0;
            L_2002D5C:
            t3 = System.Linq.Enumerable.Any<object>(x20, x21);
            if (MEM32(sector + 0xC4) >= 0) {
                f0 = ?;
                f8 = ((t3 & 1) != 0 ? (f8 + ?) : f8);
                goto L_2002DB4;
            }
            f0 = ?;
            f8 = (((t3 & 1) != 0 ? (f8 + ?) : f8) + (MEM32(sector + 0xC4) >= 0 ? (min(MEM32(sector + 0xC4), ?) * ?) : ?));
            L_2002DB4:
            if (MEM32(sector + 0x48) < 4) goto L_2002DCC;
            f8 = (f8 - ((float)(MEM32(sector + 0x48)) + f0));
            L_2002DCC:
            t4 = UnityEngine.Random.get_value();
            return x0;
            L_2002DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2002A04 Offset: 0x2002A04
        private static bool GetSafePositionNearStation(EngineASX engine, UniverseGameTypeInfo gameTypeInfo, SpawnPointSeederSettings settings, out Unit station, out Sector spawnSector, out Vector3 sectorPosition, out Quaternion rotation)
        {
            if ((*(0x3B0B40E) & 1) != 0) {
                x19 = sectorPosition;
                x20 = spawnSector;
                x21 = engine;
                x22 = rotation;
                x23 = station;
                x24 = settings;
                x25 = gameTypeInfo;
                goto L_2002A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B40E) = 1;
            L_2002A80:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.GetPositionNearStation(engine, gameTypeInfo, settings, station, spawnSector, sectorPosition, rotation);
            if ((t1 & 1) != 0) goto L_2002BE4;
            if (engine == 0) {
                x0 = t1;
                goto L_2002C10;
            }
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(engine + 0x5A8));
            MEM64(spawnSector) = t2;
            IL2CPP_WRITE_BARRIER(spawnSector, t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(spawnSector);
                goto L_2002AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(spawnSector);
            L_2002AE8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2002BEC;
            if (*(0x3B0666F) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2002B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2002B24:
            MEM64(sectorPosition) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM64(sectorPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            MEM32(sectorPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x20 = MEM64(spawnSector);
                goto L_2002B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            x20 = MEM64(spawnSector);
            L_2002B58:
            if (*(0x3B07B16) != 0) goto L_2002B78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2002B78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2002B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2002B8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2002C10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_2002BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_2002BB4:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x20, x21, 4, 0, x4);
            MEM64(sectorPosition) = f0;
            MEM64(sectorPosition + 0x8) = f1;
            MEM32(sectorPosition + 0x8) = f2;
            L_2002BE4:
            x0 = 1;
            goto L_2002BF0;
            L_2002BEC:
            x0 = 0;
            L_2002BF0:
            return x0;
            L_2002C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20035A0 Offset: 0x20035A0
        private static bool GetPositionNearStation(EngineASX engine, UniverseGameTypeInfo gameTypeInfo, SpawnPointSeederSettings settings, out Unit randomStation, out Sector spawnSector, out Vector3 sectorPosition, out Quaternion rotation)
        {
            if ((*(0x3B0B40F) & 1) != 0) {
                x19 = rotation;
                x2 = settings;
                x20 = sectorPosition;
                x21 = randomStation;
                x22 = spawnSector;
                x23 = settings;
                x24 = gameTypeInfo;
                x3 = randomStation;
                x4 = spawnSector;
                x5 = sectorPosition;
                x6 = rotation;
                goto L_2003610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B40F) = 1;
            L_2003610:
            MEM64(spawnSector) = 0;
            IL2CPP_WRITE_BARRIER(spawnSector, 0);
            if (*(0x3B0666F) != 0) goto L_2003640;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2003640:
            MEM64(sectorPosition) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(sectorPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (*(0x3B06670) != 0) {
                x25 = &slot(typeof(UnityEngine.Vector3));
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2003688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x25 = &slot(typeof(UnityEngine.Vector3));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2003688:
            MEM64(rotation) = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.GetBestStationForGameType(x0, gameTypeInfo, settings);
            MEM64(randomStation) = t1;
            IL2CPP_WRITE_BARRIER(randomStation, t1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(randomStation);
                goto L_20036D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(randomStation);
            L_20036D0:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_2003994;
            if (MEM64(randomStation) == 0) {
                x0 = t2;
                goto L_20039BC;
            }
            MEM64(spawnSector) = MEM64(MEM64(randomStation) + 0x20);
            IL2CPP_WRITE_BARRIER(spawnSector, MEM64(MEM64(randomStation) + 0x20));
            if (*(0x3B080F3) != 0) goto L_200371C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            L_200371C:
            if (MEM64(randomStation) == 0) goto L_20039BC;
            if (MEM64(MEM64(randomStation) + 0xE0) == 0) {
                x0 = MEM64(MEM64(randomStation) + 0xE0);
                goto L_20039BC;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(MEM64(randomStation) + 0xE0));
            if (MEM64(randomStation) == 0) {
                x0 = MEM64(randomStation);
                goto L_20039BC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(randomStation)) + 0x1B8))(MEM64(randomStation), MEM64(MEM64(MEM64(randomStation)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomYRotation();
            UnityEngine.Quaternion.op_Multiply(0, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x22 = MEM64(spawnSector);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20037C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x22 = MEM64(spawnSector);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20037C8:
            if (*(0x3B07B16) != 0) goto L_20037E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20037E8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20037FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20037FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20039BC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + f13);
                f8 = (f8 + f11);
                f9 = (f9 + f12);
                x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC);
                goto L_2003830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + f13);
            f8 = (f8 + f11);
            f9 = (f9 + f12);
            x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC);
            L_2003830:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x22, x23, 4, 0, x4);
            MEM64(sectorPosition) = f0;
            MEM64(sectorPosition + 0x8) = f1;
            MEM32(sectorPosition + 0x8) = f2;
            t5 = UnityEngine.Random.Range(0, x1);
            if (MEM64(randomStation) == 0) {
                x0 = MEM64(randomStation);
                goto L_20039BC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(randomStation)) + 0x1B8))(MEM64(randomStation), MEM64(MEM64(MEM64(randomStation)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06671) != 0) {
                f10 = (f1 - MEM32(sectorPosition + 0x4));
                f11 = (f0 - MEM32(sectorPosition));
                f8 = t5;
                f9 = (f2 - MEM32(sectorPosition + 0x8));
                goto L_20038C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f10 = (f1 - MEM32(sectorPosition + 0x4));
            f11 = (f0 - MEM32(sectorPosition));
            f8 = t5;
            f9 = (f2 - MEM32(sectorPosition + 0x8));
            L_20038C4:
            UnityEngine.Quaternion.LookRotation(0, x1);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            MEM64(rotation) = (((f1 * f2) + ((f3 * f0) + (f0 * f3))) - (f2 * f1));
            MEM64(rotation + 0x8) = ((f18 + (f16 + f17)) - f19);
            MEM64(rotation + 0x8) = ((f20 + (f22 + (f2 * f3))) - (f1 * f0));
            MEM64(rotation + 0x10) = ((f16 - (f1 * f1)) - (f2 * f2));
            x0 = 1;
            goto L_2003998;
            L_2003994:
            x0 = 0;
            L_2003998:
            return x0;
            L_20039BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2003D34 Offset: 0x2003D34
        private static bool CanSpawnAtStation(Unit station)
        {
            if ((*(0x3B0B410) & 1) != 0) {
                x0 = station;
                x19 = station;
                goto L_2003D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B410) = 1;
            L_2003D60:
            if (station == 0) goto L_2003DCC;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDockable(station);
            if ((t1 & 1) == 0) goto L_2003D88;
            if (MEM64(station + 0xE0) == 0) {
                x0 = t1;
                goto L_2003DCC;
            }
            if (MEM32(MEM64(station + 0xE0) + 0x38) != 0x40) goto L_2003D98;
            L_2003D88:
            return 0;
            L_2003D98:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(station + 0xA8);
                goto L_2003DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(station + 0xA8);
            L_2003DB4:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2003DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2003DD0 Offset: 0x2003DD0
        private static float ScoreStationForGameTypeSpawn(UniverseGameTypeInfo gameTypeInfo, Unit station, SpawnPointSeederSettings settings)
        {
            if ((*(0x3B0B411) & 1) != 0) {
                x0 = gameTypeInfo;
                x1 = station;
                x19 = gameTypeInfo;
                x2 = settings;
                x20 = station;
                goto L_2003E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B411) = 1;
            L_2003E14:
            if (station == 0) goto L_200403C;
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.ScoreSectorForGameTypeSpawn(gameTypeInfo, MEM64(station + 0x20));
            if (gameTypeInfo == 0) goto L_200403C;
            if (MEM32(gameTypeInfo + 0x60) == 2) {
                f8 = t1;
                x21 = MEM64(station + 0x20);
                goto L_2003E5C;
            }
            if (MEM32(gameTypeInfo + 0x60) != 1) {
                f8 = t1;
                goto L_2003E70;
            }
            if (MEM64(station + 0x20) == 0) goto L_200403C;
            f8 = (t1 + (MEM32(MEM64(station + 0x20) + 0xC0) * MEM32(gameTypeInfo + 0x64)));
            goto L_2003E70;
            L_2003E5C:
            if (x21 == 0) goto L_200403C;
            f8 = (f8 - (MEM32(x21 + 0xC0) * MEM32(gameTypeInfo + 0x64)));
            L_2003E70:
            if ((MEM32(gameTypeInfo + 0x38) - 2) > 10) goto L_2003FE0;
            goto (0x2003e98 + MEM8(0x2b43650[(MEM32(gameTypeInfo + 0x38) - 2)])); // indirect jump / switch
            L_2003FE0:
            if (MEM64(station + 0xA8) == 0) goto L_200403C;
            if (MEM32(MEM64(station + 0xA8) + 0x150) >= 0) goto L_2004028;
            L_2004028:
            return x0;
            L_200403C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2004040 Offset: 0x2004040
        private static float ScoreSectorForGameTypeSpawn(UniverseGameTypeInfo gameTypeInfo, Sector sector)
        {
            if ((*(0x3B0B412) & 1) != 0) {
                x0 = gameTypeInfo;
                x1 = sector;
                x19 = sector;
                x20 = gameTypeInfo;
                goto L_2004074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B412) = 1;
            L_2004074:
            if (gameTypeInfo == 0) goto L_20041C0;
            if (MEM32(gameTypeInfo + 0x28) <= *(0x2ADDBE0)) {
                f8 = 0;
                goto L_20040B4;
            }
            t1 = Pixelfactor.IP.Engine.SectorExtensions.HasBandits(sector);
            if ((t1 & 1) == 0) {
                f8 = 0;
                goto L_20040B4;
            }
            t2 = UnityEngine.Random.get_value();
            f8 = (? - (t2 + t2));
            L_20040B4:
            if (MEM32(gameTypeInfo + 0x38) > 11) goto L_20041A0;
            goto (0x20040e0 + MEM8(0x2b4365b[MEM32(gameTypeInfo + 0x38)])); // indirect jump / switch
            L_20041A0:
            t3 = UnityEngine.Random.get_value();
            return x0;
            L_20041C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20041C4 Offset: 0x20041C4
        private static bool CanSpawnGameTypeAtStation(UniverseGameTypeInfo gameTypeInfo, Unit station)
        {
            if ((*(0x3B0B413) & 1) != 0) {
                x0 = gameTypeInfo;
                x1 = station;
                x19 = station;
                x20 = gameTypeInfo;
                goto L_20041F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B413) = 1;
            L_20041F4:
            if (station == 0) goto L_2004308;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(station + 0xA8);
                goto L_2004214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(station + 0xA8);
            L_2004214:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200424C;
            }
            if (MEM64(station + 0xA8) == 0) {
                x0 = t1;
                goto L_2004308;
            }
            if (MEM64(MEM64(station + 0xA8) + 0x110) == 0) {
                x0 = t1;
                goto L_2004308;
            }
            if (MEM8(MEM64(MEM64(station + 0xA8) + 0x110) + 0x4C) != 0) goto L_20042C0;
            if (MEM32(MEM64(station + 0xA8) + 0x1B4) == 0x40) goto L_20042C0;
            x0 = t1;
            L_200424C:
            if (gameTypeInfo == 0) goto L_2004308;
            if (MEM32(gameTypeInfo + 0x38) > 11) {
                x0 = 1;
                goto L_20042C4;
            }
            goto (0x2004278 + MEM8(0x2b43667[MEM32(gameTypeInfo + 0x38)])); // indirect jump / switch
            L_20042C0:
            x0 = 0;
            L_20042C4:
            return x0;
            L_2004308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20039C0 Offset: 0x20039C0
        private static Unit GetBestStationForGameType(EngineASX engine, UniverseGameTypeInfo gameTypeInfo, SpawnPointSeederSettings settings)
        {
            if ((*(0x3B0B414) & 1) != 0) {
                x1 = gameTypeInfo;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x2 = settings;
                x20 = gameTypeInfo;
                goto L_2003A78;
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
            *(0x3B0B414) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2003A78:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2003A98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2003A98:
            if (*(0x3B067FB) != 0) goto L_2003AB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2003AB8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2003ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2003ACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2003CA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2003CA4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            f9 = 0;
            x0 = t1;
            x19 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_2003B3C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2003C48;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_2003CA0;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2003B3C;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_2003B80:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2003BFC;
            }
            t6 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.CanSpawnAtStation(0x3b06000);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2003B80;
            }
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.CanSpawnGameTypeAtStation(gameTypeInfo, 0x3b06000);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2003B80;
            }
            t8 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.ScoreStationForGameTypeSpawn(gameTypeInfo, 0x3b06000, x2);
            if (MEM32(local_b0 + 0xE0) != 0) {
                f8 = t8;
                x21 = 0x3b06000;
                goto L_2003BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            f8 = t8;
            x21 = 0x3b06000;
            L_2003BD0:
            t9 = UnityEngine.Object.op_Equality(x19, 0);
            f9 = ((((f8 > f9 ? 1 : 0) | t9) & 1) != 0 ? f8 : f9);
            x0 = t9;
            x19 = ((((f8 > f9 ? 1 : 0) | t9) & 1) != 0 ? x21 : x19);
            goto L_2003B80;
            L_2003BFC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_2003B3C;
            }
            x22 = 0;
            goto L_2003CA8;
            L_2003C48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2003C54:
            return x19;
            L_2003CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2003CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2003CA8:
            il2cpp_helper_0xAF5570(x22);
            goto L_2003CD0;
            L_2003CD0:
            if (x1 != 1) {
                x23 = x0;
                goto L_2003D04;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_2003C54;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x23 = x0;
            L_2003D04:
            x20 = 0;
            goto L_2003D10;
            L_2003D10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2003D28;
            _Unwind_Resume(x23);
            L_2003D28:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200430C Offset: 0x200430C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x2004314 Offset: 0x2004314
        private float <SetupBanditsGameMode>b__10_2(Faction e)
        {
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SpawnPointSeeder.ScoreBanditFactionForSpawning(this, e); // tail call
        }
    }
}
