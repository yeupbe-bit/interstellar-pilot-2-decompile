// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionGenerators
// TypeDefIndex: 1777
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionGenerators
{
    public class DestroyShipsMissionGenerator : MissionGenerator
    {
        // ---- Fields ----
        public float MinGateDistanceMultiplier; // 0x18
        public float MaxGateDistanceMultiplier; // 0x1C
        private static List<Faction> potentialEnemyFactions; // 0x0
        public Fleet FleetPrefab; // 0x20
        public int MaxUnitCount; // 0x28
        public DestroyGroupMissionSpec MissionSpecPrefab; // 0x30
        public Person PilotPrefab; // 0x38

        // ---- Methods ----

        // RVA: 0x2078F2C Offset: 0x2078F2C
        public override MissionManagerMissionType get_MissionType()
        {
            return 0;
        }

        // RVA: 0x2078F34 Offset: 0x2078F34
        protected override MissionSpec generateMissionSpec(Unit unit, Faction faction, EngineASX engine)
        {
            if ((*(0x3B0B743) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = engine;
                x22 = faction;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2078FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<DestroyGroupMissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot generate destroy ships mission as faction \"{0}\" doesn't seem to have any relevant enemies" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot generate destroy ships mission as unable to find target ships for enemy faction \"{0}\"" /* string literal */);
            *(0x3B0B743) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2078FC8:
            local_8 = 0;
            local_4 = 0;
            t1 = Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.GetEnemyFaction(this, x1, faction, engine, (sp + 8), (sp + 4));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_2079000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_2079000:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_2079120;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_2079180;
            }
            t3 = UnityEngine.Component.get_transform(unit);
            t4 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.MissionSpecPrefab, t3);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
            if (x0 == 0) goto L_2079180;
            Pixelfactor.IP.Engine.FleetSpawnParams.ctor(x0);
            if (t4 == 0) goto L_2079180;
            MEM64(t4 + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((t4 + 0x60), x0);
            if (MEM64((t4 + 0x60)) == 0) {
                x0 = MEM64((t4 + 0x60));
                goto L_2079180;
            }
            MEM64(MEM64((t4 + 0x60)) + 0x10) = x21;
            IL2CPP_WRITE_BARRIER((MEM64((t4 + 0x60)) + 0x10), x21);
            if (MEM64((t4 + 0x60)) == 0) {
                x0 = MEM64((t4 + 0x60));
                goto L_2079180;
            }
            MEM64(MEM64((t4 + 0x60)) + 0x18) = this.FleetPrefab;
            IL2CPP_WRITE_BARRIER((MEM64((t4 + 0x60)) + 0x18), this.FleetPrefab);
            if (MEM64((t4 + 0x60)) == 0) {
                x0 = MEM64((t4 + 0x60));
                goto L_2079180;
            }
            MEM64(MEM64((t4 + 0x60)) + 0x58) = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER((MEM64((t4 + 0x60)) + 0x58), MEM64(unit + 0x20));
            if (MEM64((t4 + 0x60)) == 0) goto L_2079180;
            Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.GetTargetSectorPosition(this, x1, MEM64(MEM64((t4 + 0x60)) + 0x58));
            MEM64(MEM64((t4 + 0x60)) + 0x48) = f0;
            MEM64(MEM64((t4 + 0x60)) + 0x50) = f1;
            MEM32(MEM64((t4 + 0x60)) + 0x50) = f2;
            Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.GenerateTargetShips(this, MEM64((t4 + 0x60)), x2, x3, 0, x5);
            if (MEM64((t4 + 0x60)) == 0) goto L_2079180;
            if (MEM64(MEM64((t4 + 0x60)) + 0x38) == 0) goto L_2079180;
            if (MEM32(MEM64(MEM64((t4 + 0x60)) + 0x38) + 0x18) >= 1) {
                x22 = t4;
                goto L_2079164;
            }
            x1 = x21;
            x25 = &slot(typeof(UnityEngine.Debug));
            x8 = &slot("Cannot generate destroy ships mission as unable to find target ships for enemy faction \"{0}\"" /* string literal */);
            goto L_207912C;
            L_2079120:
            x1 = x22;
            x8 = &slot("Cannot generate destroy ships mission as faction \"{0}\" doesn't seem to have any relevant enemies" /* string literal */);
            L_207912C:
            t5 = System.String.Format(MEM64(x8), x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t5;
                goto L_2079150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t5;
            L_2079150:
            UnityEngine.Debug.Log(x20, this);
            x22 = 0;
            L_2079164:
            return x22;
            L_2079180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20793F0 Offset: 0x20793F0
        private Vector3 GetTargetSectorPosition(DestroyGroupMissionSpec missionSpec, Sector targetSector)
        {
            if ((*(0x3B0B744) & 1) != 0) {
                x1 = missionSpec;
                x19 = targetSector;
                x2 = targetSector;
                x20 = this;
                goto L_2079438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B744) = 1;
            L_2079438:
            t1 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (targetSector == 0) {
                x0 = t1;
                goto L_207953C;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(targetSector);
            t3 = UnityEngine.Random.Range(0, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = t2;
                f12 = t3;
                f8 = f0;
                f9 = f1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207948C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = t2;
            f12 = t3;
            f8 = f0;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207948C:
            if (*(0x3B07B16) != 0) goto L_20794AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20794AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20794C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20794C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207953C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = ((f10 * f11) * f12);
                f8 = ((f8 * f11) * f12);
                f9 = ((f9 * f11) * f12);
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_2079500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = ((f10 * f11) * f12);
            f8 = ((f8 * f11) * f12);
            f9 = ((f9 * f11) * f12);
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_2079500:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(targetSector, x20, 4, 0, x4); // tail call
            L_207953C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20796DC Offset: 0x20796DC
        private bool CanGenerateEnemiesForFaction(Faction faction, Faction otherFaction, FactionAttitude attitude)
        {
            if ((*(0x3B0B745) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = faction;
                x21 = attitude;
                x3 = attitude;
                goto L_2079714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B745) = 1;
            L_2079714:
            if (otherFaction == 0) goto L_20797B4;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(otherFaction);
            if (attitude == 0) {
                x0 = 0;
                goto L_207979C;
            }
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_207979C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAttitude.get_IsHostile(attitude);
            if ((t2 & 1) == 0) goto L_2079798;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_207975C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_207975C:
            t3 = UnityEngine.Object.op_Inequality(faction, otherFaction);
            if ((t3 & 1) == 0) goto L_2079798;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(otherFaction, 2);
            if (t4 < 1) goto L_2079798;
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(otherFaction);
            if ((t5 & 1) == 0) goto L_20797AC;
            L_2079798:
            x0 = 0;
            L_207979C:
            return x0;
            L_20797AC:
            x0 = 1;
            goto L_207979C;
            L_20797B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20797B8 Offset: 0x20797B8
        private UnitClass[] GetTargetShipsForFaction(EngineASX engine, Faction enemyFaction, out float enemyShipsPower)
        {
            if ((*(0x3B0B746) & 1) != 0) {
                x1 = engine;
                x19 = engine;
                x2 = enemyFaction;
                x21 = enemyShipsPower;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.<>c__DisplayClass12_0));
                x3 = enemyShipsPower;
                goto L_2079828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.<>c__DisplayClass12_0.<GetTargetShipsForFaction>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.<>c__DisplayClass12_0));
            *(0x3B0B746) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.<>c__DisplayClass12_0));
            L_2079828:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20798EC;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.GetRandomEnemyShipsPower(x0, engine);
            MEM32(enemyShipsPower) = t1;
            if (engine == 0) goto L_20798EC;
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_20798EC;
            }
            if (MEM64(t2 + 0x1D0) == 0) {
                x0 = t2;
                goto L_20798EC;
            }
            if (MEM64(MEM64(t2 + 0x1D0) + 0x20) == 0) {
                x0 = t2;
                goto L_20798EC;
            }
            MEM32(x0 + 0x10) = (t1 * MEM32(MEM64(MEM64(t2 + 0x1D0) + 0x20) + 0x20));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_20798EC;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.<>c__DisplayClass12_0.<GetTargetShipsForFaction>b__0()));
            System.Linq.Enumerable.Where<object>(MEM64(engine + 0x618), x0);
            return System.Linq.Enumerable.ToArray<object>(x0); // tail call
            L_20798EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20798F8 Offset: 0x20798F8
        private float GetRandomEnemyShipsPower(EngineASX engine)
        {
            if ((*(0x3B0B747) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = engine;
                goto L_2079928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B747) = 1;
            L_2079928:
            if (engine == 0) goto L_20799E0;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_20799E0;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_207995C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_207995C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                f8 = 0;
                goto L_2079994;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_20799E0;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_20799E0;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(t3);
            f8 = (float)(t4);
            L_2079994:
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_20799E0;
            }
            if (MEM64(t5 + 0x1D0) == 0) {
                x0 = t5;
                goto L_20799E0;
            }
            if (MEM64(MEM64(t5 + 0x1D0) + 0x20) == 0) {
                x0 = t5;
                goto L_20799E0;
            }
            t6 = UnityEngine.Random.Range(0, x1);
            return x0;
            L_20799E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2079540 Offset: 0x2079540
        private void GenerateTargetShips(FleetSpawnParams spawnParams, EngineASX engine, Faction enemyFaction, float enemyShipsPower, UnitClass[] possibleUnitClasses)
        {
            if ((*(0x3B0B748) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = spawnParams;
                x19 = enemyShipsPower;
                x2 = engine;
                x20 = spawnParams;
                x21 = this;
                x3 = enemyFaction;
                x4 = enemyShipsPower;
                x5 = possibleUnitClasses;
                goto L_20795AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.get_Count()));
            *(0x3B0B748) = 1;
            f8 = f0;
            L_20795AC:
            if (enemyShipsPower == 0) goto L_20796D8;
            if (MEM64(enemyShipsPower + 0x18) == 0) goto L_20796BC;
            if (f8 <= 0) goto L_20796BC;
            if (spawnParams == 0) goto L_20796D8;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
            x25 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            x26 = &slot(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.Add()));
            L_20795DC:
            if (MEM64(spawnParams + 0x38) == 0) goto L_20796D8;
            if (MEM32(MEM64(spawnParams + 0x38) + 0x18) >= this.MaxUnitCount) goto L_20796BC;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_20796D8;
            Pixelfactor.IP.Engine.FleetSpawnShipParams.ctor(x0);
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(enemyShipsPower);
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            MEM64(x0 + 0x10) = this.PilotPrefab;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.PilotPrefab);
            if (MEM64(spawnParams + 0x38) == 0) {
                x0 = MEM64(spawnParams + 0x38);
                goto L_20796D8;
            }
            MEM32(MEM64(spawnParams + 0x38) + 0x1C) = (MEM32(MEM64(spawnParams + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(spawnParams + 0x38) + 0x10) == 0) {
                x0 = MEM64(spawnParams + 0x38);
                goto L_20796D8;
            }
            if (MEM64(MEM64(spawnParams + 0x38) + 0x18) >= MEM32(MEM64(MEM64(spawnParams + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(spawnParams + 0x38);
                x22 = x0;
                x23 = (x0 + 0x20);
                x9 = MEM64(x26);
                goto L_207968C;
            }
            MEM32(MEM64(spawnParams + 0x38) + 0x18) = (MEM64(MEM64(spawnParams + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(spawnParams + 0x38) + 0x10) + MEM64(MEM64(spawnParams + 0x38) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(spawnParams + 0x38) + 0x10) + MEM64(MEM64(spawnParams + 0x38) + 0x18)) + 0x20), x0);
            x23 = (x0 + 0x20);
            goto L_20796A0;
            L_207968C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_20796A0:
            if (MEM64(x23) == 0) goto L_20796D8;
            if ((f8 - (float)(MEM32(MEM64(x23) + 0xC0))) > 0) {
                f8 = (f8 - (float)(MEM32(MEM64(x23) + 0xC0)));
                goto L_20795DC;
            }
            L_20796BC:
            return;
            L_20796D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20799E4 Offset: 0x20799E4
        private void PopulatePotentialEnemyFactions(EngineASX engine, Faction faction)
        {
            if ((*(0x3B0B749) & 1) != 0) {
                x1 = engine;
                x19 = faction;
                x2 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
                goto L_2079A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            *(0x3B0B749) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
            L_2079A6C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2079A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2079A88:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2079BDC;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_2079AB8;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_2079AB8:
            if (faction == 0) goto L_2079BDC;
            if (MEM64(faction + 0x170) == 0) {
                x0 = MEM64(faction + 0x170);
                goto L_2079BDC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_2079B00:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2079BAC;
            }
            if (local_18 == 0) {
                x0 = t2;
                x3 = local_18;
                goto L_2079BD0;
            }
            t3 = Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.CanGenerateEnemiesForFaction(t2, faction, MEM64(local_18 + 0x28), local_18);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2079B00;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x20 = MEM64(local_18 + 0x28);
                goto L_2079B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x20 = MEM64(local_18 + 0x28);
            L_2079B40:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2079BD8;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2079BD4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x9 = MEM64(x24);
                goto L_2079B94;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x20);
            goto L_2079B00;
            L_2079B94:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_2079B00;
            L_2079BAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2079BB8:
            return;
            L_2079BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2079BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2079BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2079BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2079BF4;
            L_2079BF4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2079C28;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_2079BB8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2079C28:
            x20 = 0;
            goto L_2079C34;
            L_2079C34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2079C4C;
            _Unwind_Resume(x19);
            L_2079C4C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2079184 Offset: 0x2079184
        private Faction GetEnemyFaction(Unit unit, Faction faction, EngineASX engine, out UnitClass[] unitClasses, out float enemyShipPower)
        {
            if ((*(0x3B0B74A) & 1) != 0) {
                x19 = enemyShipPower;
                x2 = faction;
                x20 = unitClasses;
                x22 = engine;
                x23 = faction;
                x24 = this;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
                x3 = engine;
                x4 = unitClasses;
                x5 = enemyShipPower;
                goto L_207920C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            *(0x3B0B74A) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
            L_207920C:
            MEM64(unitClasses) = 0;
            IL2CPP_WRITE_BARRIER(unitClasses, 0);
            MEM32(enemyShipPower) = 0;
            Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.PopulatePotentialEnemyFactions(x0, x1, faction);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_207923C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_207923C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20793DC;
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.Factions.Faction[]));
            if (x0 == 0) goto L_20793DC;
            local_0 = this;
            local_8 = engine;
            if (MEM64(x0 + 0x18) < 1) {
                x23 = x0;
                x8 = MEM64(x0 + 0x18);
                goto L_2079350;
            }
            x21 = &slot(methodof(System.Collections.Generic.List<Faction>.RemoveAt()));
            x22 = (x0 + 0x20);
            x23 = x0;
            x27 = 0;
            x28 = 0;
            L_2079290:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20792A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20792A4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20793DC;
            t1 = UnityEngine.Random.Range(0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = t1;
                goto L_20793DC;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x26) + 0xB8)), t1);
            if (t2 == 0) {
                x0 = t2;
                x24 = t1;
                x25 = t2;
                goto L_2079300;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_20793E4;
            x24 = t1;
            x25 = t2;
            L_2079300:
            if (x28 >= MEM32(x23 + 0x18)) goto L_20793E0;
            MEM64(x22) = x25;
            IL2CPP_WRITE_BARRIER((x22 + x27), x25);
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_20793DC;
            }
            System.Collections.Generic.List<object>.RemoveAt(MEM64(MEM64(MEM64(x26) + 0xB8)), x24);
            if ((x28 + 1) < MEM32(x23 + 0x18)) {
                x27 = (x27 + 8);
                x28 = (x28 + 1);
                goto L_2079290;
            }
            x8 = MEM32(x23 + 0x18);
            goto L_2079354;
            L_2079350:
            x8 = (x8 & 0xffffffff);
            L_2079354:
            if (x8 < 1) goto L_20793B4;
            x21 = 0;
            x22 = (x23 + 0x20);
            L_2079368:
            if (x21 >= x8) goto L_20793E0;
            t3 = Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator.GetTargetShipsForFaction(x26, x25, x2, enemyShipPower);
            MEM64(unitClasses) = t3;
            IL2CPP_WRITE_BARRIER(unitClasses, t3);
            if (MEM64(unitClasses) == 0) goto L_20793A4;
            if (MEM64(MEM64(unitClasses) + 0x18) != 0) {
                x24 = MEM64(x22[x21]);
                goto L_20793B8;
            }
            L_20793A4:
            if ((x21 + 1) < MEM32(x23 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_2079368;
            }
            L_20793B4:
            x24 = 0;
            L_20793B8:
            return x24;
            L_20793DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20793E0:
            il2cpp_helper_0xB0EBC8(x0);
            L_20793E4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2079C58 Offset: 0x2079C58
        public void .ctor()
        {
            this.MaxUnitCount = 5;
            this.MinGateDistanceMultiplier = *(0x2B44160);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x2079C74 Offset: 0x2079C74
        private static void .cctor()
        {
            if ((*(0x3B0B74B) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_2079CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0B74B) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_2079CBC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2079D08;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.MissionGenerators.DestroyShipsMissionGenerator) + 0xB8), x0); // tail call
            return;
            L_2079D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
