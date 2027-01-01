// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1711
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public class SaveGameModelImporter170 : ISaveGameImporter
    {
        // ---- Fields ----
        private List<FleetOrder> fleetOrderCache; // 0x10
        private List<ModdedComponent> moddedComponentCache; // 0x18
        private SavedGame savedGame; // 0x20
        private EngineASX engine; // 0x28
        private static Version version2050; // 0x0

        // ---- Methods ----

        // RVA: 0x204188C Offset: 0x204188C
        public void Import(ISavedGame _savedGame, EngineASX _engine)
        {
            if ((*(0x3B0B5D6) & 1) != 0) {
                x19 = _engine;
                x2 = _engine;
                x20 = this;
                x22 = _savedGame;
                goto L_2041940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B5D6) = 1;
            L_2041940:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            this.engine = _engine;
            IL2CPP_WRITE_BARRIER((this + 0x28), _engine);
            if (_savedGame == 0) {
                x21 = (this + 0x28);
                goto L_20419C4;
            }
            if (MEM8(MEM64(_savedGame) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                x21 = (this + 0x28);
                goto L_20419BC;
            }
            if (MEM64(MEM64(MEM64(_savedGame) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                x21 = (this + 0x28);
                goto L_20419BC;
            }
            this.savedGame = _savedGame;
            if (MEM8(MEM64(_savedGame) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                x21 = (this + 0x28);
                goto L_20419BC;
            }
            if (MEM64(MEM64(MEM64(_savedGame) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C) - 1)]) == typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame)) {
                x19 = (this + 0x20);
                x21 = (this + 0x28);
                goto L_20419CC;
            }
            x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
            x21 = (this + 0x28);
            L_20419BC:
            il2cpp_helper_0xB0EE7C(_savedGame);
            L_20419C4:
            this.savedGame = 0;
            x19 = (this + 0x20);
            L_20419CC:
            IL2CPP_WRITE_BARRIER(x19, _savedGame);
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) goto L_2042318;
            MEM32(MEM64(MEM64(x21) + 0x678) + 0x12C) = MEM32(MEM64(MEM64(x19) + 0x10) + 0x40);
            t1 = System.Version.op_Equality(MEM64(MEM64(MEM64(x19) + 0x10) + 0x20), 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2041A30;
            }
            if (MEM64(x19) == 0) {
                x0 = t1;
                goto L_2042318;
            }
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = MEM64(MEM64(x19) + 0x10);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x19) + 0x10) + 0x20) = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
            x0 = (MEM64(MEM64(x19) + 0x10) + 0x20);
            x1 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
            goto L_2041A58;
            L_2041A30:
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x21) + 0x678) + 0x60) = MEM64(MEM64(MEM64(x19) + 0x10) + 0x20);
            x0 = (MEM64(MEM64(x21) + 0x678) + 0x60);
            x1 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x20);
            L_2041A58:
            IL2CPP_WRITE_BARRIER(x0, x1);
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x21) + 0x678) + 0x40) = MEM64(MEM64(x19) + 0x18);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0x678) + 0x40), MEM64(MEM64(x19) + 0x18));
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x21) + 0x678) + 0x20) = MEM64(MEM64(MEM64(x19) + 0x10) + 0x88);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0x678) + 0x20), MEM64(MEM64(MEM64(x19) + 0x10) + 0x88));
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x21) + 0x678) + 0x28) = MEM64(MEM64(MEM64(x19) + 0x10) + 0x90);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0x678) + 0x28), MEM64(MEM64(MEM64(x19) + 0x10) + 0x90));
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x21) + 0x678) + 0x30) = MEM64(MEM64(MEM64(x19) + 0x10) + 0x98);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0x678) + 0x30), MEM64(MEM64(MEM64(x19) + 0x10) + 0x98));
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM64(MEM64(MEM64(x21) + 0x678) + 0x38) = MEM64(MEM64(MEM64(x19) + 0x10) + 0xA0);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0x678) + 0x38), MEM64(MEM64(MEM64(x19) + 0x10) + 0xA0));
            if (MEM64(x21) == 0) goto L_2042318;
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            local_38 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x78);
            t2 = System.DateTime.get_Year((sp + 0x38));
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = t2;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM32(MEM64(MEM64(x21) + 0x678) + 0x50) = t2;
            if (MEM64(x21) == 0) {
                x0 = t2;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(x19) == 0) {
                x0 = t2;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = t2;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            local_38 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x78);
            t3 = System.DateTime.get_Month((sp + 0x38));
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = t3;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM32(MEM64(MEM64(x21) + 0x678) + 0x4C) = t3;
            if (MEM64(x21) == 0) {
                x0 = t3;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(x19) == 0) {
                x0 = t3;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = t3;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            local_38 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x78);
            t4 = System.DateTime.get_Day((sp + 0x38));
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = t4;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM32(MEM64(MEM64(x21) + 0x678) + 0x48) = t4;
            if (MEM64(x21) == 0) {
                x0 = t4;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(x19) == 0) {
                x0 = t4;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = t4;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            local_38 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x78);
            t5 = System.DateTime.get_Hour((sp + 0x38));
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = t5;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM32(MEM64(MEM64(x21) + 0x678) + 0x58) = t5;
            if (MEM64(x21) == 0) {
                x0 = t5;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(x19) == 0) {
                x0 = t5;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = t5;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            local_38 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x78);
            t6 = System.DateTime.get_Minute((sp + 0x38));
            if (MEM64(MEM64(x21) + 0x678) == 0) {
                x0 = t6;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            MEM32(MEM64(MEM64(x21) + 0x678) + 0x54) = t6;
            if (MEM64(x19) == 0) {
                x0 = t6;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = t6;
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangeScenarioElapsedTime(MEM64(x21), 0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportSectors(this);
            if (this.engine == 0) {
                x22 = MEM64(MEM64(x21) + 0x678);
                goto L_2042318;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = MEM64(this.engine + 0x5A8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2041C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = MEM64(this.engine + 0x5A8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2041C98:
            if (*(0x3B07B16) != 0) goto L_2041CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2041CB8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2041CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2041CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2042318;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2042318;
            Pixelfactor.IP.Engine.SectorPositioner.PositionSectors(x22, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactions(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionAIs(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2041D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2041D18:
            if (local_b7fb != 0) goto L_2041D38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_2041D38:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_2041D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_2041D4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2042318;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_2042318;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(typeof(System.Version));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            L_2041DAC:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2041DD0;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_204231C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateTradeNetworkIfRequired(local_18);
            goto L_2041DAC;
            L_2041DD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPatrolPaths(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionRelations(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionOpinions(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportNamedUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitComponents(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportModdedComponents(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.RechargeComponents(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitCapacitorCharges(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitCloakStates(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPoweredDownComponents(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportAutoFireComponents(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitEngineThrottles(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitCargos(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDamagedUnitShields(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDamagedComponents(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportActiveUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDestructableUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionIntel(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPassengerGroups(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportWormholes(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportHangars(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleets(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerFleetSettings(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportNamedFleets(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDialog(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDialogOptionTargetLinks(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPeople(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDialogOwners(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetOrders(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.RepopulateTradeRouteEstimatedQuantities(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportNpcs(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionLeaders(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportJobs(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionAIExcludedUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionMercenaryData(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetSpawners(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportMissions(this);
            if (this.savedGame == 0) goto L_2042318;
            if (MEM64(this.savedGame + 0x58) == 0) {
                x2 = MEM64(this.savedGame + 0x58);
                x23 = x22;
                goto L_2041F30;
            }
            if (MEM64(x21) == 0) {
                x2 = MEM64(this.savedGame + 0x58);
                goto L_2042318;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportGamePlayer(this, MEM64(MEM64(x21) + 0x4B0), MEM64(this.savedGame + 0x58));
            x23 = x22;
            L_2041F30:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.SetFreelancerFactionNames(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportHudData(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionTransactions(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportWorld(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportMoons(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportSeedOptions(this);
            if (this.savedGame == 0) goto L_2042318;
            if (MEM64(this.savedGame + 0x10) == 0) goto L_2042318;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpPlanetsAndMoons(this, MEM64(MEM64(this.savedGame + 0x10) + 0x20));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionBountyBoards(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportTriggerGroups(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDitchedUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportEngineData(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerUnitFleetSettings(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDefaultPlayerFleetSettings(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportTractoringUnits(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportClaims(this);
            if (this.savedGame == 0) goto L_2042318;
            if (MEM64(this.savedGame + 0x10) == 0) goto L_2042318;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2042318;
            System.Version.ctor(x0, 2, 0, 13);
            t9 = System.Version.op_LessThan(MEM64(MEM64(this.savedGame + 0x10) + 0x10), x0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                x22 = x0;
                goto L_2042010;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpMissingPowerGenerators(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.EnsureNpcPeopleDestroyedWhenKilled(x0);
            x22 = x0;
            L_2042010:
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2042318;
            System.Version.ctor(x0, 2, 0, 13);
            t10 = System.Version.op_LessThan(MEM64(MEM64(MEM64(x19) + 0x10) + 0x10), x0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                x22 = x0;
                goto L_2042064;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpAIOrdersWithInfiniteMaxDuration(this);
            x22 = x0;
            L_2042064:
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2042318;
            System.Version.ctor(x0, 2, 0, 0x11);
            t11 = System.Version.op_LessThan(MEM64(MEM64(MEM64(x19) + 0x10) + 0x10), x0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                x22 = x0;
                goto L_20420B8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpInvalidCargo(this);
            x22 = x0;
            L_20420B8:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixNpcsPilottingInvalidUnits(x0);
            if (MEM64(x19) == 0) goto L_204232C;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042330;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
                goto L_204233C;
            }
            System.Version.ctor(x0, 2, 0, 0x12);
            t12 = System.Version.op_LessThanOrEqual(MEM64(MEM64(MEM64(x19) + 0x10) + 0x10), x0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
                goto L_204216C;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
                goto L_204211C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
            L_204211C:
            if (1 != 0) goto L_2042138;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_2042138:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_204214C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_204214C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2042344;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t13 == 0) {
                x0 = t13;
                goto L_2042350;
            }
            MEM8(t13 + 0x1F1) = 1;
            x0 = t13;
            L_204216C:
            if (MEM64(x19) == 0) goto L_2042318;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042318;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x18);
                goto L_2042318;
            }
            System.Version.ctor(x0, 2, 0, 0x3c);
            t14 = System.Version.op_Equality(MEM64(MEM64(MEM64(x19) + 0x10) + 0x18), x0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x18);
                goto L_20421BC;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpUnitMaxHealths(t14);
            x20 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x18);
            L_20421BC:
            if (MEM64(x19) == 0) goto L_2042334;
            if (MEM64(MEM64(x19) + 0x10) == 0) goto L_2042338;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x20 = x0;
                goto L_2042340;
            }
            System.Version.ctor(x0, 2, 0, 0x12);
            t15 = System.Version.op_LessThanOrEqual(MEM64(MEM64(MEM64(x19) + 0x10) + 0x10), x0);
            if ((t15 & 1) == 0) goto L_20422F8;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = x0;
                goto L_204221C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = x0;
            L_204221C:
            if (1 != 0) goto L_2042238;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            local_b7fb = 1;
            L_2042238:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_204224C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_204224C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2042348;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_204234C;
            }
            t16 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t16;
            L_2042284:
            t17 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_20422E4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
                goto L_20422A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = MEM64(MEM64(MEM64(x19) + 0x10) + 0x10);
            L_20422A8:
            t18 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_2042284;
            }
            if (x19 == 0) {
                x0 = t18;
                goto L_2042324;
            }
            t19 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x19);
            if ((t19 & 1) != 0) {
                x0 = t19;
                goto L_2042284;
            }
            if (MEM64(x19 + 0xF0) == 0) {
                x0 = MEM64(x19 + 0xF0);
                goto L_2042328;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(x19 + 0xF0));
            goto L_2042284;
            L_20422E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_2042354;
            }
            L_20422F8:
            return;
            L_2042318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204231C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = x22;
            L_2042324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204232C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204233C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204234C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042354:
            il2cpp_helper_0xAF5570(x20);
            goto L_20424E4;
            L_20424E4:
            local_0 = x0;
            x19 = x1;
            goto L_20425A4;
            L_2042594:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20425FC;
            L_20425A4:
            if (x19 != 1) goto L_2042674;
            t20 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t20;
                goto L_20425DC;
            }
            __cxa_end_catch(x0);
            goto L_20422F8;
            L_20425DC:
            t21 = __cxa_allocate_exception(8);
            MEM64(t21) = MEM64(x19);
            __cxa_throw(t21);
            L_20425FC:
            il2cpp_helper_0xAF5570(x20);
            local_0 = x0;
            x19 = x1;
            goto L_2042594;
            L_2042674:
            _Unwind_Resume(x0);
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204F058 Offset: 0x204F058
        private void FixUpUnitMaxHealths()
        {
            if ((*(0x3B0B5D7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204F0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<FixUpUnitMaxHealths>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            *(0x3B0B5D7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204F0B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204F0C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204F0C0:
            if (*(0x3B067FB) != 0) goto L_204F0E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_204F0E0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204F0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204F0F4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
                goto L_204F11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
            L_204F11C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_204F18C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_204F13C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x22);
            L_204F13C:
            il2cpp_helper_0xB0EBB0(typeof(System.Action<Unit>));
            if (x0 == 0) goto L_204F1B4;
            System.Action<object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<FixUpUnitMaxHealths>b__5_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_204F18C:
            if (x19 == 0) goto L_204F1B0;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(x19, x20);
            return;
            L_204F1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F1B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204F1C4;
            L_204F1C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_204F258;
            }
            t1 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t1;
                goto L_204F230;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t1);
                goto L_204F218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t1);
            L_204F218:
            UnityEngine.Debug.LogException(x19); // tail call
            return;
            L_204F230:
            t2 = __cxa_allocate_exception(8);
            MEM64(t2) = MEM64(x19);
            t3 = __cxa_throw(t2);
            __cxa_end_catch(t3);
            x19 = t3;
            L_204F258:
            t4 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t4);
        }

        // RVA: 0x2048D08 Offset: 0x2048D08
        private void ImportDialogOwners()
        {
            if ((*(0x3B0B5D8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2048D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5D8) = 1;
            L_2048D80:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2048F34;
            if (MEM64(this.savedGame + 0xC0) == 0) {
                x0 = MEM64(this.savedGame + 0xC0);
                goto L_2048F34;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0xC0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0x3b06000;
            x25 = 1;
            L_2048DE4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2048EF4;
            }
            if (x26 == 0) {
                x0 = t2;
                goto L_2048F1C;
            }
            if (MEM64(x26 + 0x30) == 0) {
                x0 = t2;
                goto L_2048DE4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2048E14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2048E14:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2048E28;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x25;
            L_2048E28:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2048E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2048E3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2048F20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2048F24;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.GetDialogById(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), MEM32(x26 + 0x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_2048E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_2048E70:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2048DE4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2048E94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2048E94:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2048EA8;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x25;
            L_2048EA8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2048EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2048EBC:
            if (MEM64(x26 + 0x30) == 0) goto L_2048F28;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2048F2C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetPersonById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(x26 + 0x30) + 0x20));
            if (x20 == 0) {
                x0 = t5;
                x1 = t5;
                goto L_2048F30;
            }
            MEM64(x20 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t5);
            goto L_2048DE4;
            L_2048EF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2048F00:
            return;
            L_2048F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048F70;
            L_2048F70:
            if (x1 != 1) {
                x19 = x0;
                goto L_2048FA4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2048F00;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2048FA4:
            x20 = 0;
            goto L_2048FB0;
            L_2048FB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2048FC8;
            _Unwind_Resume(x19);
            L_2048FC8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2047A64 Offset: 0x2047A64
        private void ImportDialog()
        {
            if ((*(0x3B0B5D9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2047C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<DialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogMessage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogMessage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogMessage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<DialogStage, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogMessage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DialogStage>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_0.<ImportDialog>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1.<ImportDialog>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1.<ImportDialog>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DialogBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DialogOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DialogStage>()));
            *(0x3B0B5D9) = 1;
            L_2047C30:
            local_98 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.savedGame == 0) goto L_2048494;
            if (MEM64(this.savedGame + 0xC0) == 0) {
                x0 = MEM64(this.savedGame + 0xC0);
                goto L_2048494;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0xC0));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogMessage>.MoveNext()));
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DialogMessage>()));
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DialogOption>()));
            L_2047CA4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20483E4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_0));
            if (x0 == 0) goto L_2048468;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_0.ctor(x0);
            local_8 = x0;
            MEM64(x0 + 0x10) = local_28;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), local_28);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = (x0 + 0x10);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2047D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = (x0 + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2047D0C:
            if (*(0x3B067FB) != 0) goto L_2047D2C;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B067FB) = 1;
            L_2047D2C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2047D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2047D40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204846C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2048470;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            t4 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t3);
            if (MEM64(x21) == 0) {
                x0 = t4;
                goto L_2048474;
            }
            if (t4 == 0) {
                x0 = t4;
                goto L_2048478;
            }
            local_10 = t4;
            MEM32(t4 + 0x38) = MEM32(MEM64(x21) + 0x20);
            MEM8(t4 + 0x18) = MEM8(MEM64(x21) + 0x10);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<DialogStage>));
            if (x0 == 0) goto L_204847C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM64(x21) == 0) goto L_2048480;
            if (MEM64(MEM64(x21) + 0x28) == 0) {
                x0 = MEM64(MEM64(x21) + 0x28);
                goto L_2048484;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x21) + 0x28));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t5;
            x23 = x0;
            L_2047DEC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20480A0;
            }
            t7 = UnityEngine.Component.get_transform(t4);
            t8 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t7);
            if (x28 == 0) {
                x0 = t8;
                goto L_2048354;
            }
            if (t8 == 0) {
                x0 = t8;
                x26 = t8;
                goto L_204835C;
            }
            MEM64(t8 + 0x38) = MEM64(x28 + 0x20);
            MEM8(t8 + 0x18) = MEM8(x28 + 0x30);
            if (MEM64(x28 + 0x10) == 0) {
                x0 = MEM64(x28 + 0x10);
                x26 = t8;
                goto L_2048364;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x28 + 0x10));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t9;
            x26 = t8;
            L_2047E70:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2047ED0;
            }
            t11 = UnityEngine.Component.get_transform(x26);
            t12 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t11);
            if (x25 == 0) {
                x0 = t12;
                goto L_204800C;
            }
            if (t12 == 0) {
                x0 = t12;
                goto L_2048014;
            }
            MEM32(t12 + 0x18) = MEM32(x25 + 0x10);
            MEM8(t12 + 0x2C) = MEM8(x25 + 0x24);
            MEM64(t12 + 0x20) = MEM64(x25 + 0x18);
            IL2CPP_WRITE_BARRIER((t12 + 0x20), MEM64(x25 + 0x18));
            MEM32(t12 + 0x28) = MEM32(x25 + 0x20);
            goto L_2047E70;
            L_2047ED0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (0 != 0) {
                x27 = 0;
                goto L_204832C;
            }
            if (MEM64(x28 + 0x18) == 0) {
                x0 = MEM64(x28 + 0x18);
                x27 = 0;
                goto L_2048344;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x28 + 0x18));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t13;
            x27 = 0;
            L_2047F18:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2047F78;
            }
            t15 = UnityEngine.Component.get_transform(x26);
            t16 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t15);
            if (x25 == 0) {
                x0 = t16;
                goto L_204801C;
            }
            if (t16 == 0) {
                x0 = t16;
                goto L_2048024;
            }
            MEM32(t16 + 0x3C) = MEM32(x25 + 0x2C);
            MEM64(t16 + 0x30) = MEM64(x25 + 0x20);
            IL2CPP_WRITE_BARRIER((t16 + 0x30), MEM64(x25 + 0x20));
            MEM32(t16 + 0x38) = MEM32(x25 + 0x28);
            MEM32(t16 + 0x18) = MEM32(x25 + 0x10);
            goto L_2047F18;
            L_2047F78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 != 0) {
                x27 = 0;
                goto L_2048338;
            }
            if (11 == 11) {
                x27 = 0;
                goto L_2047FA4;
            }
            if (11 != 0) {
                x24 = 11;
                x27 = 0;
                goto L_20480AC;
            }
            x27 = 0;
            L_2047FA4:
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) goto L_204834C;
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<DialogStage>.Add());
                goto L_2047FF0;
            }
            MEM32(x23 + 0x18) = (MEM64(x23 + 0x18) + 1);
            MEM64((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20) = x26;
            IL2CPP_WRITE_BARRIER(((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20), x26);
            goto L_2047DEC;
            L_2047FF0:
            System.Collections.Generic.List<object>.AddWithResize(x23, x26);
            goto L_2047DEC;
            L_204800C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204843C;
            L_2048014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204843C;
            L_204801C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204843C;
            L_2048024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204843C;
            L_20480A0:
            x24 = 12;
            x26 = 0;
            goto L_20480B0;
            L_20480AC:
            x26 = 0;
            L_20480B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x26 != 0) goto L_2048488;
            if (x24 == 12) goto L_20480D4;
            if (x24 != 0) goto L_20483E4;
            L_20480D4:
            if (MEM64(x21) == 0) goto L_2048440;
            x24 = 0;
            x8 = MEM64(x21);
            L_20480E0:
            if (MEM64(x8 + 0x28) == 0) goto L_204843C;
            if (x24 >= MEM32(MEM64(x8 + 0x28) + 0x18)) goto L_2048278;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1));
            if (x0 == 0) goto L_2048444;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1.ctor(x0);
            if (MEM64(x21) == 0) goto L_2048448;
            if (MEM64(MEM64(x21) + 0x28) == 0) {
                x0 = MEM64(MEM64(x21) + 0x28);
                goto L_204844C;
            }
            t17 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x21) + 0x28), x24);
            MEM64(x0 + 0x10) = t17;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t17);
            if (MEM64((x0 + 0x10)) == 0) {
                x26 = (x0 + 0x10);
                goto L_2048450;
            }
            if (MEM64(MEM64((x0 + 0x10)) + 0x38) == 0) {
                x25 = x0;
                x26 = (x0 + 0x10);
                x8 = MEM64((x0 + 0x10));
                goto L_20481E4;
            }
            t18 = System.Collections.Generic.List<object>.get_Item(x23, x24);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DialogStage, bool>));
            if (x0 == 0) {
                x26 = (x0 + 0x10);
                x27 = t18;
                goto L_2048464;
            }
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1.<ImportDialog>b__1()));
            t19 = System.Linq.Enumerable.FirstOrDefault<object>(x23, x0);
            if (t18 == 0) {
                x0 = t19;
                x1 = t19;
                x26 = (x0 + 0x10);
                x27 = t18;
                goto L_2048454;
            }
            MEM64(t18 + 0x28) = t19;
            IL2CPP_WRITE_BARRIER((t18 + 0x28), t19);
            if (MEM64((x0 + 0x10)) == 0) {
                x26 = (x0 + 0x10);
                x27 = (t18 + 0x28);
                goto L_2048458;
            }
            x25 = x0;
            x26 = (x0 + 0x10);
            x27 = (t18 + 0x28);
            x8 = MEM64((x0 + 0x10));
            L_20481E4:
            if (MEM64(x8 + 0x28) == 0) goto L_2048268;
            t20 = System.Collections.Generic.List<object>.get_Item(x23, x24);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DialogStage, bool>));
            if (x0 == 0) {
                x26 = t20;
                x27 = x0;
                goto L_204845C;
            }
            System.Func<object, bool>.ctor(x0, x25, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_1.<ImportDialog>b__2()));
            t21 = System.Linq.Enumerable.FirstOrDefault<object>(x23, x0);
            if (t20 == 0) {
                x0 = t21;
                x1 = t21;
                x26 = t20;
                x27 = x0;
                goto L_2048460;
            }
            MEM64(t20 + 0x30) = t21;
            IL2CPP_WRITE_BARRIER((t20 + 0x30), t21);
            x26 = (t20 + 0x30);
            x27 = x0;
            L_2048268:
            if (MEM64(x21) != 0) {
                x24 = (x24 + 1);
                x8 = MEM64(x21);
                goto L_20480E0;
            }
            goto L_2048440;
            L_2048278:
            if (MEM64(x8 + 0x18) == 0) goto L_20482DC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DialogStage, bool>));
            if (x0 == 0) goto L_2048490;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass7_0.<ImportDialog>b__0()));
            t22 = System.Linq.Enumerable.FirstOrDefault<object>(x23, x0);
            MEM64(t4 + 0x28) = t22;
            IL2CPP_WRITE_BARRIER((t4 + 0x28), t22);
            L_20482DC:
            Pixelfactor.IP.Engine.Comms.DialogBase.Init(t4);
            goto L_2047CA4;
            L_204832C:
            il2cpp_helper_0xAF5570(x27);
            goto L_2048468;
            L_2048338:
            il2cpp_helper_0xAF5570(x27);
            goto L_2048468;
            L_2048344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048468;
            L_204834C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048468;
            L_2048354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048468;
            L_204835C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048468;
            L_2048364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048468;
            L_20483E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_20483F8:
            return;
            L_204843C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204844C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204845C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048468:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204846C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204847C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048488:
            il2cpp_helper_0xAF5570(x26);
            L_2048490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xAF5570(x27);
            il2cpp_helper_0xAF5570(x27);
            goto L_2048558;
            L_2048558:
            if (x1 != 1) {
                x25 = x0;
                goto L_2048598;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t23) == 0) goto L_20483F8;
            il2cpp_helper_0xAF5570(MEM64(t23));
            x25 = x0;
            L_2048598:
            x19 = 0;
            goto L_20485A4;
            L_20485A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x19 != 0) goto L_20485C4;
            _Unwind_Resume(x25);
            L_20485C4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20485D0 Offset: 0x20485D0
        private void ImportDialogOptionTargetLinks()
        {
            if ((*(0x3B0B5DA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20486AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5DA) = 1;
            L_20486AC:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2048A80;
            if (MEM64(this.savedGame + 0xC0) == 0) {
                x0 = MEM64(this.savedGame + 0xC0);
                goto L_2048A80;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0xC0));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.Dispose()));
            x24 = 0x3b06000;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            x26 = 1;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            L_2048738:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2048A10;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2048A70;
            }
            if (MEM64(local_18 + 0x28) == 0) {
                x0 = MEM64(local_18 + 0x28);
                goto L_2048A74;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_18 + 0x28));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t3;
            L_204877C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2048978;
            }
            if (local_18 == 0) {
                x0 = t4;
                goto L_20489C4;
            }
            if (MEM64(local_18 + 0x18) == 0) {
                x0 = MEM64(local_18 + 0x18);
                goto L_20489CC;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_18 + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_20487B8:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20488D0;
            }
            if (0x3b0b000 == 0) {
                x0 = t6;
                goto L_20488E8;
            }
            if (*(0x3B0B018) == 0) {
                x0 = t6;
                goto L_20487B8;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20487E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = 0x3b0b000;
            L_20487E8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20487FC;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x26;
            L_20487FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2048810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2048810:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20488F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_20488F0;
            }
            t7 = Pixelfactor.IP.Engine.WorldBase.GetDialogOptionById(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), MEM32(x20 + 0x2C));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_2048844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_2048844:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20487B8;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2048868;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2048868:
            if (MEM8(x24 + 0x7FB) != 0) goto L_204887C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x26;
            L_204887C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2048890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2048890:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2048900;
            if (x20 == 0) goto L_2048918;
            if (MEM64(x20 + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2048908;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2048910;
            }
            t9 = Pixelfactor.IP.Engine.WorldBase.GetDialogStageById(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), MEM32(MEM64(x20 + 0x28) + 0x3C));
            MEM64((x20 + 0x28)) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t9);
            goto L_20487B8;
            L_20488D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_204877C;
            }
            x22 = 0;
            goto L_20489B8;
            L_20488E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_20488F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_20488F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_2048900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_2048908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_2048910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_2048918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_2048978:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (0 == 0) {
                x22 = 0;
                goto L_2048738;
            }
            x22 = 0;
            goto L_2048A78;
            L_20489B8:
            il2cpp_helper_0xAF5570(x22);
            goto L_2048A70;
            L_20489C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_20489CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2048A70;
            L_2048A10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_2048A24:
            return;
            L_2048A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048A78:
            il2cpp_helper_0xAF5570(x22);
            L_2048A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xAF5570(x22);
            goto L_2048AB0;
            L_2048AB0:
            if (x1 != 1) goto L_2048AE8;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t10) == 0) goto L_2048A24;
            il2cpp_helper_0xAF5570(MEM64(t10));
            L_2048AE8:
            x19 = 0;
            x20 = x0;
            goto L_2048AF8;
            L_2048AF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 != 0) goto L_2048B18;
            _Unwind_Resume(x20);
            L_2048B18:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204DB38 Offset: 0x204DB38
        private void ImportClaims()
        {
            if ((*(0x3B0B5DB) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_204DBF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Claiming.ClaimingFaction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5DB) = 1;
            x20 = 0x3b0b000;
            L_204DBF0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204E008;
            if (MEM64(this.savedGame + 0xB8) == 0) {
                x0 = MEM64(this.savedGame + 0xB8);
                goto L_204E008;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0xB8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.Dispose()));
            x23 = 0;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = 0x3b06000;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.MoveNext()));
            L_204DC70:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204DF94;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204DC94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204DC94:
            if (MEM8(x27 + 0x7FB) != 0) goto L_204DCAC;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x27 + 0x7FB) = 1;
            L_204DCAC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204DCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204DCC0:
            if (x21 == 0) goto L_204DFFC;
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x24 = (MEM64(x21 + 0x18) == 0 ? x24 : MEM64(x21 + 0x18));
                goto L_204DCEC;
            }
            if ((MEM64(x21 + 0x18) == 0 ? x24 : MEM64(x21 + 0x18)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_204E004;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM32((MEM64(x21 + 0x18) == 0 ? x24 : MEM64(x21 + 0x18)) + 0x10);
                x24 = (MEM64(x21 + 0x18) == 0 ? x24 : MEM64(x21 + 0x18));
                goto L_204DCF4;
            }
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x1 = MEM32((MEM64(x21 + 0x18) == 0 ? x24 : MEM64(x21 + 0x18)) + 0x10);
            goto L_204E000;
            L_204DCEC:
            if (x0 == 0) {
                x1 = -1;
                goto L_204E000;
            }
            x1 = -1;
            L_204DCF4:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t3;
                goto L_204DD10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t3;
            L_204DD10:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204DC70;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204DD34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204DD34:
            if (MEM8(x27 + 0x7FB) != 0) goto L_204DD4C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x27 + 0x7FB) = 1;
            L_204DD4C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204DD60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204DD60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204E00C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_204E010;
            }
            t5 = Pixelfactor.IP.Engine.Claiming.ClaimController.CreateClaim(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), x20);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x20 = t5;
                goto L_204E014;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x20 = t5;
            L_204DDA8:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_204DED4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204DDCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204DDCC:
            if (MEM8(x27 + 0x7FB) != 0) goto L_204DDE4;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x27 + 0x7FB) = 1;
            L_204DDE4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204DDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204DDF8:
            if (x29 == 0) goto L_204DF04;
            if (local_b18 == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x23 = (local_b18 == 0 ? x23 : local_b18);
                goto L_204DE24;
            }
            if ((local_b18 == 0 ? x23 : local_b18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_204DF14;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM32((local_b18 == 0 ? x23 : local_b18) + 0x10);
                x23 = (local_b18 == 0 ? x23 : local_b18);
                goto L_204DE2C;
            }
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x1 = MEM32((local_b18 == 0 ? x23 : local_b18) + 0x10);
            goto L_204DF0C;
            L_204DE24:
            if (x0 == 0) {
                x1 = -1;
                goto L_204DF0C;
            }
            x1 = -1;
            L_204DE2C:
            t8 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t8;
                goto L_204DE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t8;
            L_204DE48:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204DDA8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Claiming.ClaimingFaction));
            if (x0 == 0) goto L_204DF1C;
            Pixelfactor.IP.Engine.Claiming.ClaimingFaction.ctor(x0);
            MEM64(x0 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x21);
            MEM64(x0 + 0x28) = x20;
            MEM32((x0 + 0x28) - 0x8) = local_b14;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x20);
            MEM32(x0 + 0x10) = local_b10;
            if (x20 == 0) goto L_204DF24;
            Pixelfactor.IP.Engine.Claiming.Claim.AddClaimingFaction(x20, x0);
            Pixelfactor.IP.Engine.Claiming.ClaimingFaction.SetNextUpdateClaimRateMultiplierTime(x0);
            goto L_204DDA8;
            L_204DED4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.Dispose()));
                goto L_204DC70;
            }
            x20 = 0;
            goto L_204E018;
            L_204DF04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E004;
            L_204DF0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E004;
            L_204DF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E004;
            L_204DF1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E008;
            L_204DF24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E008;
            L_204DF94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204DFA0:
            return;
            L_204DFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E00C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E018:
            il2cpp_helper_0xAF5570(x20);
            goto L_204E054;
            L_204E054:
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.Dispose()));
            goto L_204E074;
            L_204E074:
            if (x1 != 1) goto L_204E0A0;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_204DFA0;
            il2cpp_helper_0xAF5570(MEM64(t10));
            L_204E0A0:
            x19 = 0;
            x20 = x0;
            goto L_204E0B0;
            L_204E0B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_204E0C8;
            _Unwind_Resume(x20);
            L_204E0C8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2049280 Offset: 0x2049280
        private void RepopulateTradeRouteEstimatedQuantities()
        {
            if ((*(0x3B0B5DC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2049328;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0B5DC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2049328:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2049348;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2049348:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_2049368;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_2049368:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204937C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204937C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2049520;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_2049520;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder));
            L_20493E4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20494C8;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_2049510;
            }
            if (MEM64(local_28 + 0x1A8) == 0) {
                x0 = MEM64(local_28 + 0x1A8);
                goto L_2049514;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_28 + 0x1A8));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            L_2049420:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2049488;
            }
            if (local_28 == 0) {
                x0 = t4;
                goto L_20494A0;
            }
            if (MEM64(local_28 + 0x110) == 0) {
                x0 = t4;
                x2 = MEM64(local_28 + 0x110);
                goto L_2049420;
            }
            if (MEM8(MEM64(MEM64(local_28 + 0x110)) + 0x12C) < MEM8(MEM64(x25) + 0x12C)) {
                x0 = t4;
                x2 = MEM64(local_28 + 0x110);
                goto L_2049420;
            }
            if (MEM64((MEM64(MEM64(MEM64(local_28 + 0x110)) + 0xC8) + MEM8(MEM64(x25) + 0x12C)) - 0x8) != MEM64(x25)) {
                x0 = t4;
                x2 = MEM64(local_28 + 0x110);
                goto L_2049420;
            }
            if (MEM64(MEM64(local_28 + 0x110) + 0x68) == 0) {
                x0 = t4;
                x19 = MEM64(MEM64(local_28 + 0x110) + 0x68);
                x2 = MEM64(local_28 + 0x110);
                goto L_2049420;
            }
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.CalculateEstimatedTradeRouteQuantity(t4, local_28, MEM64(local_28 + 0x110), MEM64(MEM64(local_28 + 0x110) + 0x68));
            MEM32(MEM64(MEM64(local_28 + 0x110) + 0x68) + 0x38) = t5;
            x0 = t5;
            x19 = MEM64(MEM64(local_28 + 0x110) + 0x68);
            goto L_2049420;
            L_2049488:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x19 = 0;
                goto L_20493E4;
            }
            x19 = 0;
            goto L_2049518;
            L_20494A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2049510;
            L_20494C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20494D4:
            return;
            L_2049510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049518:
            il2cpp_helper_0xAF5570(x19);
            L_2049520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2049540;
            L_2049540:
            local_10 = x0;
            if (x1 != 1) goto L_2049574;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t6) == 0) goto L_20494D4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_2049574:
            x19 = 0;
            goto L_2049580;
            L_2049580:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_2049598;
            _Unwind_Resume(x0);
            L_2049598:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204F264 Offset: 0x204F264
        private int CalculateEstimatedTradeRouteQuantity(Fleet fleet, ActiveTradeOrder activeTradeOrder, AITradeRoute tradeRoute)
        {
            if ((*(0x3B0B5DD) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = activeTradeOrder;
                x20 = tradeRoute;
                x21 = activeTradeOrder;
                x3 = tradeRoute;
                goto L_204F2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B5DD) = 1;
            L_204F2AC:
            if (tradeRoute == 0) goto L_204F440;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(tradeRoute + 0x20);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_204F2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(tradeRoute + 0x20);
            x23 = &slot(typeof(UnityEngine.Object));
            L_204F2CC:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_204F2F8;
            }
            L_204F2E0:
            x0 = 0;
            L_204F2E4:
            return x0;
            L_204F2F8:
            if (activeTradeOrder == 0) goto L_204F440;
            if ((MEM32(activeTradeOrder + 0x4C) - 1) < 2) goto L_204F364;
            if ((MEM32(activeTradeOrder + 0x4C) - 3) >= 2) goto L_204F2E0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(tradeRoute + 0x28);
                goto L_204F32C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(tradeRoute + 0x28);
            L_204F32C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_204F2E0;
            if (fleet == 0) {
                x0 = t2;
                goto L_204F440;
            }
            return Pixelfactor.IP.Engine.Fleet.GetCargoCount(fleet, MEM64(tradeRoute + 0x20)); // tail call
            L_204F364:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(tradeRoute + 0x10);
                goto L_204F378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(tradeRoute + 0x10);
            L_204F378:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_204F2E0;
            if (fleet == 0) {
                x0 = t3;
                goto L_204F440;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.GetCachedFreeCargoSpace(fleet);
            if (MEM64(tradeRoute + 0x20) == 0) goto L_204F440;
            if (MEM64(tradeRoute + 0x10) == 0) {
                x0 = MEM64(tradeRoute + 0x10);
                goto L_204F440;
            }
            t5 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(tradeRoute + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f8 = (t4 / MEM32(MEM64(tradeRoute + 0x20) + 0x64));
                x21 = MEM64(tradeRoute + 0x20);
                x22 = t5;
                goto L_204F3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f8 = (t4 / MEM32(MEM64(tradeRoute + 0x20) + 0x64));
            x21 = MEM64(tradeRoute + 0x20);
            x22 = t5;
            L_204F3E0:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x22, x21);
            if (MEM32(tradeRoute + 0x18) <= 0) {
                f0 = (f8 < 0 ? f8 : (float)(t6));
                goto L_204F424;
            }
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t6;
                goto L_204F440;
            }
            f0 = ((f8 < 0 ? f8 : (float)(t6)) < 0 ? (f8 < 0 ? f8 : (float)(t6)) : ((float)(MEM32(MEM64(fleet + 0x148) + 0x160)) / MEM32(tradeRoute + 0x18)));
            L_204F424:
            x0 = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            goto L_204F2E4;
            L_204F440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204EC54 Offset: 0x204EC54
        private void FixNpcsPilottingInvalidUnits()
        {
            if ((*(0x3B0B5DE) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204ED28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Removing {0} control of unit {1} as the unit is not pilottable" /* string literal */);
            *(0x3B0B5DE) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204ED28:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204ED48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204ED48:
            if (*(0x3B067FB) != 0) goto L_204ED68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_204ED68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204ED7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204ED7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204EFD8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_204EFD8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x27 = &slot("Removing {0} control of unit {1} as the unit is not pilottable" /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_204EDFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204EF78;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_204EFC8;
            }
            if (MEM64(local_28 + 0x208) == 0) {
                x0 = MEM64(local_28 + 0x208);
                goto L_204EFCC;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(local_28 + 0x208));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            L_204EE38:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204EF0C;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_204EF24;
            }
            t5 = Pixelfactor.IP.Engine.Person.get_IsPilot(x19);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204EE38;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x68);
                goto L_204EE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = MEM64(x19 + 0x68);
            L_204EE74:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(x20);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_204EE38;
            }
            t7 = System.String.Format(MEM64(x27), x19, MEM64(x19 + 0x68));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t7;
                goto L_204EEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t7;
            L_204EEAC:
            UnityEngine.Debug.LogError(x20, x19);
            Pixelfactor.IP.Engine.Person.set_IsPilot(x19, 0);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x58);
                goto L_204EEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = MEM64(x19 + 0x58);
            L_204EEE0:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204EE38;
            }
            if (MEM64(x19 + 0x58) == 0) {
                x0 = MEM64(x19 + 0x58);
                goto L_204EF2C;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64(x19 + 0x58), 0);
            goto L_204EE38;
            L_204EF0C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x19 = 0;
                goto L_204EDFC;
            }
            x19 = 0;
            goto L_204EFD0;
            L_204EF24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204EFC8;
            L_204EF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204EFC8;
            L_204EF78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_204EF84:
            return;
            L_204EFC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204EFCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204EFD0:
            il2cpp_helper_0xAF5570(x19);
            L_204EFD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204EFF8;
            L_204EFF8:
            if (x1 != 1) goto L_204F024;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t9) == 0) goto L_204EF84;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_204F024:
            local_10 = x0;
            x19 = 0;
            goto L_204F034;
            L_204F034:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_204F04C;
            _Unwind_Resume(x0);
            L_204F04C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2044270 Offset: 0x2044270
        private void RechargeComponents()
        {
            if ((*(0x3B0B5DF) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2044344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0B5DF) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2044344:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204436C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204436C:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_204438C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_204438C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20443A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20443A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20447FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_20447FC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            L_2044418:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204477C;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_20447E8;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x20, 1);
            if (t3 == 0) goto L_204454C;
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            L_2044460:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2044520;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_20446B8;
            }
            if (MEM64(local_18 + 0x88) == 0) {
                x0 = t5;
                goto L_20446C0;
            }
            if (MEM64(MEM64(local_18 + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(local_18 + 0x88) + 0x190);
                goto L_20446C8;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_18 + 0x88) + 0x190));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_20444A4:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20444C8;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_20444F0;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(local_18);
            goto L_20444A4;
            L_20444C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_20446AC;
            }
            if (5 == 5) {
                x22 = 0;
                goto L_2044460;
            }
            if (5 == 0) {
                x22 = 0;
                goto L_2044460;
            }
            x21 = 5;
            goto L_204452C;
            L_20444F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_2044520:
            x21 = 4;
            x22 = 0;
            goto L_2044530;
            L_204452C:
            x22 = 0;
            L_2044530:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_20447EC;
            if ((x21 | 4) != 4) goto L_204477C;
            L_204454C:
            t8 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x20, 2);
            if (t8 == 0) {
                x0 = t8;
                goto L_2044418;
            }
            t9 = System.Collections.Generic.HashSet<object>.GetEnumerator(t8);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t9;
            L_204457C:
            t10 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_204463C;
            }
            if (local_18 == 0) {
                x0 = t10;
                goto L_20446DC;
            }
            if (MEM64(local_18 + 0x88) == 0) {
                x0 = t10;
                goto L_20446E4;
            }
            if (MEM64(MEM64(local_18 + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(local_18 + 0x88) + 0x190);
                goto L_20446EC;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_18 + 0x88) + 0x190));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t11;
            L_20445C0:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_20445E4;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_204460C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(local_18);
            goto L_20445C0;
            L_20445E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_20446D0;
            }
            if (9 == 9) {
                x20 = 0;
                goto L_204457C;
            }
            if (9 == 0) {
                x20 = 0;
                goto L_204457C;
            }
            x21 = 9;
            goto L_2044648;
            L_204460C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_204463C:
            x20 = 0;
            x21 = 2;
            goto L_204464C;
            L_2044648:
            x20 = 0;
            L_204464C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_20447F4;
            if ((x21 | 2) == 2) goto L_2044418;
            goto L_204477C;
            L_20446AC:
            il2cpp_helper_0xAF5570(x22);
            goto L_20447E8;
            L_20446B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_20446C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_20446C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_20446D0:
            il2cpp_helper_0xAF5570(x20);
            goto L_20447E8;
            L_20446DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_20446E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_20446EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20447E8;
            L_204477C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_2044788:
            return;
            L_20447E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20447EC:
            il2cpp_helper_0xAF5570(x22);
            L_20447F4:
            il2cpp_helper_0xAF5570(x20);
            L_20447FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0xAF5570(x20);
            goto L_2044850;
            L_2044850:
            if (x1 != 1) {
                x19 = x0;
                goto L_2044888;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t13) == 0) goto L_2044788;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_2044888:
            x20 = 0;
            goto L_2044894;
            L_2044894:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_20448AC;
            _Unwind_Resume(x19);
            L_20448AC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204D7D8 Offset: 0x204D7D8
        private void ImportTractoringUnits()
        {
            if ((*(0x3B0B5E0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204D860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveTractorTurret));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTractorerDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTractorerDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTractorerDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B5E0) = 1;
            L_204D860:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204DA70;
            if (MEM64(this.savedGame + 0xB0) == 0) {
                x0 = MEM64(this.savedGame + 0xB0);
                goto L_204DA70;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0xB0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTractorerDataItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTractorerDataItem>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.ActiveTractorTurret));
            L_204D8C4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204DA38;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_204DA64;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetUnit(this, *(0x3B0B018));
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetUnit(this, *(0x3B0B010));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t4;
                x21 = t3;
                goto L_204D90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t4;
            x21 = t3;
            L_204D90C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204D8C4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_204D930;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_204D930:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204D8C4;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_204DA68;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_204DA6C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x20);
                x23 = MEM64(x20 + 0x20);
                goto L_204D964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0x20);
            x23 = MEM64(x20 + 0x20);
            L_204D964:
            t7 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_204D8C4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_204D988;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_204D988:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetTractorTurret(x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t8;
                goto L_204D9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t8;
            L_204D9A8:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204D8C4;
            }
            if (x21 == 0) {
                x0 = t9;
                goto L_204DA7C;
            }
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.PullUnit(x21, x20);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x60);
                goto L_204D9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = MEM64(x21 + 0x60);
            L_204D9E4:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_204D8C4;
            }
            if (MEM64(x21 + 0x60) == 0) {
                x0 = MEM64(x21 + 0x60);
                goto L_204DA74;
            }
            if (MEM8(MEM64(MEM64(x21 + 0x60)) + 0x12C) < MEM8(MEM64(x28) + 0x12C)) {
                x0 = MEM64(x21 + 0x60);
                x1 = MEM64(x28);
                goto L_204DA78;
            }
            if (MEM64((MEM64(MEM64(MEM64(x21 + 0x60)) + 0xC8) + MEM8(MEM64(x28) + 0x12C)) - 0x8) != MEM64(x28)) {
                x0 = MEM64(x21 + 0x60);
                x1 = MEM64(x28);
                goto L_204DA78;
            }
            Pixelfactor.IP.Engine.ActiveTractorTurret.RestoreTractorBeam(MEM64(x21 + 0x60));
            goto L_204D8C4;
            L_204DA38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204DA44:
            return;
            L_204DA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204DA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204DA6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204DA70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204DA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204DA78:
            il2cpp_helper_0xB0EE7C(x0);
            L_204DA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204DAD4;
            L_204DAD4:
            if (x1 != 1) {
                x19 = x0;
                goto L_204DB08;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_204DA44;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_204DB08:
            x20 = 0;
            goto L_204DB14;
            L_204DB14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204DB2C;
            _Unwind_Resume(x19);
            L_204DB2C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204E94C Offset: 0x204E94C
        private void FixUpInvalidCargo()
        {
            if ((*(0x3B0B5E1) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_204EA00;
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
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0B5E1) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_204EA00:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_204EBCC;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204EA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204EA48:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_204EA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_204EA68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_204EA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_204EA7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204EBCC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_204EBCC;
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
            L_204EADC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204EB74;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_204EBC0;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 2);
            if (t3 == 0) {
                x0 = t3;
                goto L_204EADC;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_204EB20:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204EB40;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpInvalidCargo(t5, local_18, x19);
            goto L_204EB20;
            L_204EB40:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_204EADC;
            }
            x20 = 0;
            goto L_204EBC4;
            L_204EB74:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204EB80:
            return;
            L_204EBC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204EBC4:
            il2cpp_helper_0xAF5570(x20);
            L_204EBCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204EBF0;
            L_204EBF0:
            if (x1 != 1) {
                x19 = x0;
                goto L_204EC24;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_204EB80;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_204EC24:
            x20 = 0;
            goto L_204EC30;
            L_204EC30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_204EC48;
            _Unwind_Resume(x19);
            L_204EC48:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204F470 Offset: 0x204F470
        private void FixUpInvalidCargo(Unit unit, List<CargoClass> cargoClassCache)
        {
            if ((*(0x3B0B5E2) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = cargoClassCache;
                x20 = cargoClassCache;
                x21 = 0x3b0b000;
                goto L_204F53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5E2) = 1;
            x21 = 0x3b0b000;
            L_204F53C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_204F8E8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_204F564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_204F564:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_204F8B8;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_204F8E8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x88) + 0xC8);
                goto L_204F594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(unit + 0x88) + 0xC8);
            L_204F594:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_204F8B8;
            if (cargoClassCache == 0) {
                x0 = t2;
                goto L_204F8E8;
            }
            MEM32(cargoClassCache + 0x18) = 0;
            MEM32(cargoClassCache + 0x1C) = (MEM32(cargoClassCache + 0x1C) + 1);
            if (MEM32(cargoClassCache + 0x18) < 1) {
                x0 = t2;
                x2 = MEM32(cargoClassCache + 0x18);
                goto L_204F5D0;
            }
            System.Array.Clear(MEM64(cargoClassCache + 0x10), 0, MEM32(cargoClassCache + 0x18));
            L_204F5D0:
            if (MEM64(unit + 0x88) == 0) goto L_204F8E8;
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                goto L_204F8E8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(MEM64(MEM64(unit + 0x88) + 0xC8));
            if (t3 == 0) {
                x0 = t3;
                goto L_204F8E8;
            }
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x21 = t3;
                goto L_204F628;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x21 = t3;
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_204F610:
            if (MEM64(x10 - 0x8) == x1) goto L_204F638;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_204F610;
            }
            L_204F628:
            il2cpp_helper_0xB00148(x21);
            goto L_204F644;
            L_204F638:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_204F644:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x21 = t4;
                x24 = &slot(typeof(System.IDisposable));
                goto L_204F8EC;
            }
            x0 = t4;
            x21 = t4;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            L_204F678:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_204F6A8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_204F690:
            if (MEM64(x10 - 0x8) == x1) goto L_204F6B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_204F690;
            }
            L_204F6A8:
            il2cpp_helper_0xB00148(x21);
            goto L_204F6C4;
            L_204F6B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_204F6C4:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204F7A4;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_204F704;
            }
            x0 = t5;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_204F6EC:
            if (MEM64(x10 - 0x8) == x1) goto L_204F714;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_204F6EC;
            }
            L_204F704:
            il2cpp_helper_0xB00148(x21);
            goto L_204F720;
            L_204F714:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_204F720:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_204F8D0;
            }
            if (x1 < 1) {
                x0 = t6;
                goto L_204F678;
            }
            if (MEM8(t6 + 0x25) == 0) {
                x0 = t6;
                goto L_204F678;
            }
            MEM32(cargoClassCache + 0x1C) = (MEM32(cargoClassCache + 0x1C) + 1);
            if (MEM64(cargoClassCache + 0x10) == 0) {
                x0 = t6;
                goto L_204F8E4;
            }
            if (MEM64(cargoClassCache + 0x18) >= MEM32(MEM64(cargoClassCache + 0x10) + 0x18)) {
                x10 = MEM64(x25);
                x8 = t6;
                goto L_204F788;
            }
            MEM32(cargoClassCache + 0x18) = (MEM64(cargoClassCache + 0x18) + 1);
            MEM64((MEM64(cargoClassCache + 0x10) + MEM64(cargoClassCache + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(cargoClassCache + 0x10) + MEM64(cargoClassCache + 0x18)) + 0x20), t6);
            goto L_204F678;
            L_204F788:
            System.Collections.Generic.List<object>.AddWithResize(cargoClassCache, x8);
            goto L_204F678;
            L_204F7A4:
            if (x21 == 0) {
                x22 = 0;
                x23 = 5;
                goto L_204F808;
            }
            x22 = 0;
            x23 = 5;
            L_204F7B0:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_204F7E0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_204F7C8:
            if (MEM64(x10 - 0x8) == x1) goto L_204F7F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_204F7C8;
            }
            L_204F7E0:
            il2cpp_helper_0xB00148(x21);
            goto L_204F7FC;
            L_204F7F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_204F7FC:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_204F808:
            if (x22 != 0) goto L_204F8F0;
            if (x23 == 5) goto L_204F818;
            if (x23 != 0) goto L_204F8B8;
            L_204F818:
            t8 = System.Collections.Generic.List<object>.GetEnumerator(cargoClassCache);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            L_204F850:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204F8AC;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t9;
                goto L_204F8D4;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                goto L_204F8D8;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(unit + 0x88) + 0xC8), cargoClassCache);
            if (MEM64(unit + 0x88) == 0) {
                x0 = t10;
                goto L_204F8DC;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = t10;
                goto L_204F8E0;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(MEM64(MEM64(unit + 0x88) + 0xC8), cargoClassCache, (-t10), 1);
            x0 = t11;
            goto L_204F850;
            L_204F8AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204F8B8:
            return;
            L_204F8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204F8F0:
            il2cpp_helper_0xAF5570(x22);
            goto L_204F97C;
            L_204F97C:
            if (x1 != 1) {
                x23 = x0;
                goto L_204F9A4;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            if (x21 != 0) {
                x0 = t13;
                x22 = MEM64(t12);
                x23 = 0;
                goto L_204F7B0;
            }
            x22 = MEM64(t12);
            x23 = 0;
            goto L_204F808;
            L_204F9A4:
            if (x21 == 0) {
                x22 = 0;
                goto L_204FA04;
            }
            x22 = 0;
            L_204F9AC:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_204F9DC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_204F9C4:
            if (MEM64(x10 - 0x8) == x1) goto L_204F9EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_204F9C4;
            }
            L_204F9DC:
            il2cpp_helper_0xB00148(x21);
            goto L_204F9F8;
            L_204F9EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_204F9F8:
            t14 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_204FA04:
            if (x22 != 0) goto L_204FA10;
            _Unwind_Resume(x23);
            L_204FA10:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_204F9AC;
            }
            x23 = x0;
            goto L_204FA04;
        }

        // RVA: 0x204E678 Offset: 0x204E678
        private void FixUpAIOrdersWithInfiniteMaxDuration()
        {
            if ((*(0x3B0B5E3) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204E714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0B5E3) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204E714:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204E734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204E734:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_204E754;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_204E754:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204E768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204E768:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204E8C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_204E8C0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_204E7C8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204E864;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_204E8B0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x19);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_204E7C8;
            }
            if (MEM64(x19 + 0x1A8) == 0) {
                x0 = MEM64(x19 + 0x1A8);
                goto L_204E8B4;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_204E814:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204E830;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpAIOrdersWithInfiniteMaxDuration(t5, local_18);
            goto L_204E814;
            L_204E830:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_204E7C8;
            x19 = 0;
            goto L_204E8B8;
            L_204E864:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204E870:
            return;
            L_204E8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E8B8:
            il2cpp_helper_0xAF5570(x19);
            L_204E8C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E8E8;
            L_204E8E8:
            local_68 = x0;
            if (x1 != 1) goto L_204E91C;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_204E870;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_204E91C:
            x19 = 0;
            goto L_204E928;
            L_204E928:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_204E940;
            _Unwind_Resume(x0);
            L_204E940:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204FA28 Offset: 0x204FA28
        private void FixUpAIOrdersWithInfiniteMaxDuration(Fleet fleet)
        {
            if ((*(0x3B0B5E4) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                goto L_204FA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5E4) = 1;
            L_204FA90:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_204FC34;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_204FAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            L_204FAB8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_204FB54;
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t1;
                goto L_204FC34;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) {
                x0 = MEM64(MEM64(fleet + 0x110) + 0x40);
                goto L_204FC34;
            }
            if (MEM32(MEM64(MEM64(fleet + 0x110) + 0x40) + 0x30) != 0) goto L_204FB54;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x178))(MEM64(MEM64(fleet + 0x110) + 0x40), MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (f0 <= 0) goto L_204FB54;
            if (MEM64(fleet + 0x110) == 0) {
                x0 = MEM64(fleet + 0x110);
                goto L_204FC34;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_TimeElapsed(MEM64(fleet + 0x110));
            if (MEM64(fleet + 0x110) == 0) goto L_204FC34;
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) goto L_204FC34;
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x178))(MEM64(MEM64(fleet + 0x110) + 0x40), MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x180), x2, x3, x4, x5, x6, x7);
            t5 = UnityEngine.Random.Range(0, x1);
            MEM32(MEM64(MEM64(fleet + 0x110) + 0x40) + 0x30) = ((f0 * t5) + ((int)(t3)));
            L_204FB54:
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_204FC34;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            L_204FB90:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_204FC08;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_204FBB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_204FBB4:
            t8 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204FB90;
            }
            if (fleet == 0) {
                x0 = t8;
                goto L_204FC2C;
            }
            if (MEM32(fleet + 0x30) != 0) {
                x0 = t8;
                goto L_204FB90;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x178))(fleet, MEM64(MEM64(fleet) + 0x180), x2, x3, x4, x5, x6, x7);
            if (f0 <= 0) {
                x0 = t9;
                goto L_204FB90;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x178))(fleet, MEM64(MEM64(fleet) + 0x180), x2, x3, x4, x5, x6, x7);
            MEM32(fleet + 0x30) = f0;
            x0 = t10;
            goto L_204FB90;
            L_204FC08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204FC14:
            return;
            L_204FC2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_204FC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204FC50;
            L_204FC50:
            if (x1 != 1) {
                x19 = x0;
                goto L_204FC84;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_204FC14;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_204FC84:
            x20 = 0;
            goto L_204FC90;
            L_204FC90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204FCA8;
            _Unwind_Resume(x19);
            L_204FCA8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204E398 Offset: 0x204E398
        private void EnsureNpcPeopleDestroyedWhenKilled()
        {
            if ((*(0x3B0B5E5) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204E434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            *(0x3B0B5E5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204E434:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204E454;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204E454:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_204E474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_204E474:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204E488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204E488:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204E5F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_204E5F8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x25 = 1;
            L_204E4EC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204E5A0;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_204E5E8;
            }
            if (MEM64(local_28 + 0x208) == 0) {
                x0 = MEM64(local_28 + 0x208);
                goto L_204E5EC;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(local_28 + 0x208));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            L_204E528:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204E560;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_204E578;
            }
            t5 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(x19);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_204E528;
            }
            if (MEM8(x19 + 0x70) != 0) {
                x0 = t5;
                goto L_204E528;
            }
            MEM8(x19 + 0x70) = x25;
            x0 = t5;
            goto L_204E528;
            L_204E560:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x19 = 0;
                goto L_204E4EC;
            }
            x19 = 0;
            goto L_204E5F0;
            L_204E578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E5E8;
            L_204E5A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_204E5AC:
            return;
            L_204E5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E5EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E5F0:
            il2cpp_helper_0xAF5570(x19);
            L_204E5F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E618;
            L_204E618:
            if (x1 != 1) goto L_204E644;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t6) == 0) goto L_204E5AC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_204E644:
            local_10 = x0;
            x19 = 0;
            goto L_204E654;
            L_204E654:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_204E66C;
            _Unwind_Resume(x0);
            L_204E66C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204E0D4 Offset: 0x204E0D4
        private void FixUpMissingPowerGenerators()
        {
            if ((*(0x3B0B5E6) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204E170;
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
            *(0x3B0B5E6) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204E170:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204E190;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204E190:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_204E1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_204E1B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204E1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204E1C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204E310;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_204E310;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_204E224:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204E2B8;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_204E304;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_204E224;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_204E268:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204E284;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.FixUpMissingComponents(t5, local_18);
            goto L_204E268;
            L_204E284:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x19 = 0;
                goto L_204E224;
            }
            x19 = 0;
            goto L_204E308;
            L_204E2B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204E2C4:
            return;
            L_204E304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204E308:
            il2cpp_helper_0xAF5570(x19);
            L_204E310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204E334;
            L_204E334:
            local_68 = x0;
            if (x1 != 1) goto L_204E368;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_204E2C4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_204E368:
            x19 = 0;
            goto L_204E374;
            L_204E374:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_204E38C;
            _Unwind_Resume(x0);
            L_204E38C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204FCB4 Offset: 0x204FCB4
        private void FixUpMissingComponents(Unit unit)
        {
            if ((*(0x3B0B5E7) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_204FD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<FixUpMissingComponents>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            *(0x3B0B5E7) = 1;
            L_204FD14:
            if (unit == 0) goto L_204FEA4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_204FD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_204FD34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_204FE94;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_204FEA4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x148);
                goto L_204FD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(unit + 0x88) + 0x148);
            L_204FD64:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_204FE94;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_204FEA4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
                x19 = MEM64(MEM64(unit + 0x88) + 0xB8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
                goto L_204FDA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
            x19 = MEM64(MEM64(unit + 0x88) + 0xB8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            L_204FDA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_204FE08;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, bool>));
                goto L_204FDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<ComponentBay, bool>));
            L_204FDC4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_204FEA4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<FixUpMissingComponents>b__21_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_204FE08:
            t3 = System.Linq.Enumerable.FirstOrDefault<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                goto L_204FE38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            L_204FE38:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_204FE94;
            if (x19 == 0) {
                x0 = t4;
                goto L_204FEA4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x30);
                goto L_204FE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19 + 0x30);
            L_204FE64:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_204FE94;
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(x19, MEM64(x19 + 0x30)); // tail call
            L_204FE94:
            return;
            L_204FEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204D694 Offset: 0x204D694
        private void ImportDefaultPlayerFleetSettings()
        {
            if ((*(0x3B0B5E8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204D6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B5E8) = 1;
            L_204D6CC:
            if (this.savedGame == 0) goto L_204D7D4;
            if (MEM64(this.savedGame + 0xA8) == 0) goto L_204D7C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204D6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204D6F4:
            if (*(0x3B067FB) != 0) goto L_204D714;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_204D714:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_204D728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_204D728:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D7D4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
            if (x0 == 0) goto L_204D7D4;
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem.ctor(x0);
            if (this.savedGame == 0) goto L_204D7D4;
            if (MEM64(this.savedGame + 0xA8) == 0) goto L_204D7D4;
            MEM64(x0 + 0x10) = MEM64(MEM64(this.savedGame + 0xA8) + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(MEM64(this.savedGame + 0xA8) + 0x18));
            if (this.savedGame == 0) goto L_204D7D4;
            if (MEM64(this.savedGame + 0xA8) == 0) goto L_204D7D4;
            MEM32(x0 + 0x20) = MEM32(MEM64(this.savedGame + 0xA8) + 0x20);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportSectorTarget(this, MEM64(MEM64(this.savedGame + 0xA8) + 0x10));
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_204D7D4;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18), x0); // tail call
            return;
            L_204D7C8:
            return;
            L_204D7D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204D390 Offset: 0x204D390
        private void ImportPlayerUnitFleetSettings()
        {
            if ((*(0x3B0B5E9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204D418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5E9) = 1;
            L_204D418:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204D5EC;
            if (MEM64(this.savedGame + 0xA0) == 0) {
                x0 = MEM64(this.savedGame + 0xA0);
                goto L_204D5EC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0xA0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
            x27 = 0x3b06000;
            x28 = 1;
            L_204D484:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204D5A4;
            }
            if (x29 == 0) {
                x0 = t2;
                goto L_204D5D0;
            }
            if (local_b10 == 0) {
                x0 = t2;
                goto L_204D484;
            }
            if (local_b18 == 0) {
                x0 = t2;
                goto L_204D484;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetUnit(this, local_b10);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_204D4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_204D4C8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204D484;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_204D5D4;
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem.ctor(x0);
            if (local_b18 == 0) goto L_204D5D8;
            MEM64(x0 + 0x10) = MEM64(local_b18 + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(local_b18 + 0x18));
            if (local_b18 == 0) goto L_204D5DC;
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportSectorTarget(this, MEM64(local_b18 + 0x10));
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            if (local_b18 == 0) goto L_204D5E0;
            MEM32(x0 + 0x20) = MEM32(local_b18 + 0x20);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = x0;
                goto L_204D554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = x0;
            L_204D554:
            if (MEM8(x27 + 0x7FB) != 0) goto L_204D568;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x27 + 0x7FB) = x28;
            L_204D568:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_204D57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_204D57C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D5E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_204D5E8;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.SetItem(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50), x21, x22);
            goto L_204D484;
            L_204D5A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204D5B0:
            return;
            L_204D5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204D5EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204D630;
            L_204D630:
            if (x1 != 1) {
                x19 = x0;
                goto L_204D664;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_204D5B0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_204D664:
            x20 = 0;
            goto L_204D670;
            L_204D670:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204D688;
            _Unwind_Resume(x19);
            L_204D688:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204CC10 Offset: 0x204CC10
        private void ImportDitchedUnits()
        {
            if ((*(0x3B0B5EA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204CC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5EA) = 1;
            L_204CC98:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204CED4;
            if (MEM64(this.savedGame + 0x98) == 0) {
                x0 = MEM64(this.savedGame + 0x98);
                goto L_204CED4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x98));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Add()));
            x26 = 0;
            x27 = 0x3b06000;
            x28 = 1;
            L_204CD08:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204CE8C;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204CD2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204CD2C:
            if (MEM8(x27 + 0x7FB) != 0) goto L_204CD40;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x27 + 0x7FB) = x28;
            L_204CD40:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204CD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204CD54:
            if (x21 == 0) goto L_204CEB8;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x26 = (MEM64(x21 + 0x10) == 0 ? x26 : MEM64(x21 + 0x10));
                goto L_204CD80;
            }
            if ((MEM64(x21 + 0x10) == 0 ? x26 : MEM64(x21 + 0x10)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_204CEC0;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM32((MEM64(x21 + 0x10) == 0 ? x26 : MEM64(x21 + 0x10)) + 0x10);
                x26 = (MEM64(x21 + 0x10) == 0 ? x26 : MEM64(x21 + 0x10));
                goto L_204CD88;
            }
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x1 = MEM32((MEM64(x21 + 0x10) == 0 ? x26 : MEM64(x21 + 0x10)) + 0x10);
            goto L_204CEBC;
            L_204CD80:
            if (x0 == 0) {
                x1 = -1;
                goto L_204CEBC;
            }
            x1 = -1;
            L_204CD88:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_204CDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_204CDA4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204CD08;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204CDC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204CDC8:
            if (MEM8(x27 + 0x7FB) != 0) goto L_204CDDC;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x27 + 0x7FB) = x28;
            L_204CDDC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204CDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204CDF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204CEC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) == 0) goto L_204CECC;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.DitchShip.DitchUnitCleanupModule.DitchedUnitCleanupItem.ctor((sp + 8), x20, 0);
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) == 0) goto L_204CEC8;
            MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_204CED0;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10);
                x9 = MEM64(x25);
                goto L_204CE74;
            }
            MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) + 0x18)) + 0x20), 0);
            goto L_204CD08;
            L_204CE74:
            System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.AddWithResize(x21, x1);
            goto L_204CD08;
            L_204CE8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204CE98:
            return;
            L_204CEB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CEBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CEC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CEC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CEC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204CF0C;
            L_204CF0C:
            if (x1 != 1) {
                x19 = x0;
                goto L_204CF44;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_204CE98;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_204CF44:
            x20 = 0;
            goto L_204CF50;
            L_204CF50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204CF68;
            _Unwind_Resume(x19);
            L_204CF68:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204CF74 Offset: 0x204CF74
        private void ImportEngineData()
        {
            if ((*(0x3B0B5EB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204CFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B5EB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204CFA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_204CFB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_204CFB8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_204CFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_204CFD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_204CFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_204CFEC:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x70) = MEM32(MEM64(this.savedGame + 0x90) + 0x10);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D02C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D02C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D03C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D03C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x74) = MEM32(MEM64(this.savedGame + 0x90) + 0x14);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D07C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D07C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D08C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D08C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x78) = MEM32(MEM64(this.savedGame + 0x90) + 0x18);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D0CC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D0CC:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D0DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D0DC:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x7C) = MEM32(MEM64(this.savedGame + 0x90) + 0x1C);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D11C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D11C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D12C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D12C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x80) = MEM32(MEM64(this.savedGame + 0x90) + 0x20);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D16C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D16C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D17C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D17C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x84) = MEM32(MEM64(this.savedGame + 0x90) + 0x24);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D1BC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D1BC:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D1CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D1CC:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x88) = MEM32(MEM64(this.savedGame + 0x90) + 0x28);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D20C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D20C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D21C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D21C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x8C) = MEM32(MEM64(this.savedGame + 0x90) + 0x2C);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D25C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D25C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D26C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D26C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x90) = MEM32(MEM64(this.savedGame + 0x90) + 0x30);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D2AC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D2AC:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D2BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D2BC:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x94) = MEM32(MEM64(this.savedGame + 0x90) + 0x34);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D2FC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D2FC:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D30C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D30C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x98) = MEM32(MEM64(this.savedGame + 0x90) + 0x38);
            if (MEM8(x21 + 0x7FB) != 0) goto L_204D34C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_204D34C:
            if (MEM32(x0 + 0xE0) != 0) goto L_204D35C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_204D35C:
            if (this.savedGame == 0) goto L_204D38C;
            if (MEM64(this.savedGame + 0x90) == 0) goto L_204D38C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204D38C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x9C) = MEM32(MEM64(this.savedGame + 0x90) + 0x3C);
            return;
            L_204D38C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204C918 Offset: 0x204C918
        private void ImportTriggerGroups()
        {
            if ((*(0x3B0B5EC) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_204C990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5EC) = 1;
            x20 = 0x3b0b000;
            L_204C990:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204CB2C;
            if (MEM64(this.savedGame + 0x88) == 0) {
                x0 = MEM64(this.savedGame + 0x88);
                goto L_204CB2C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x88));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.GetEnumerator()));
            L_204C9EC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204CA08;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportTriggerGroup(t2, local_18);
            goto L_204C9EC;
            L_204CA08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204CA14:
            if (this.savedGame == 0) goto L_204CB2C;
            if (MEM64(this.savedGame + 0x88) == 0) {
                x0 = MEM64(this.savedGame + 0x88);
                goto L_204CB2C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x88));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x26 = 0x3b06000;
            x27 = 1;
            L_204CA48:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204CAFC;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_204CA6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_204CA6C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_204CA80;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x27;
            L_204CA80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_204CA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_204CA94:
            if (x21 == 0) goto L_204CB24;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_204CB28;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetTriggerGroupById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(x21 + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t5;
                goto L_204CAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t5;
            L_204CAC4:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204CA48;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportTriggers(this, x22, x21);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportActions(this, x22, x21);
            goto L_204CA48;
            L_204CAFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204CB08:
            return;
            L_204CB24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204CB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204CB58;
            L_204CB58:
            if (x1 != 1) goto L_204CB84;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_204CB08;
            il2cpp_helper_0xAF5570(MEM64(t7));
            L_204CB84:
            x19 = 0;
            x21 = x0;
            goto L_204CB94;
            L_204CB94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_204CBFC;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_204CBE0;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) {
                x22 = MEM64(t9);
                goto L_204CA14;
            }
            il2cpp_helper_0xAF5570(MEM64(t9));
            x21 = x0;
            L_204CBE0:
            x22 = 0;
            goto L_204CBEC;
            L_204CBEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_204CC04;
            L_204CBFC:
            _Unwind_Resume(x21);
            L_204CC04:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204FFDC Offset: 0x204FFDC
        private void ImportTriggerGroup(ModelTriggerGroup modelTriggerGroup)
        {
            if ((*(0x3B0B5ED) & 1) != 0) {
                x1 = modelTriggerGroup;
                x19 = modelTriggerGroup;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_205004C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TriggerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT("Setting a trigger group evaluation frequency below {0:N2} is not allowed. Specified value: {1}" /* string literal */);
            *(0x3B0B5ED) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_205004C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_205005C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_205005C:
            if (*(0x3B067FB) != 0) goto L_205007C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_205007C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2050090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2050090:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20501D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_20501D0;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t1);
            if (modelTriggerGroup == 0) {
                x0 = t2;
                goto L_20501D0;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_20501D0;
            }
            MEM32(t2 + 0x40) = MEM32(modelTriggerGroup + 0x10);
            t3 = UnityEngine.Component.get_gameObject(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_20501D0;
            }
            UnityEngine.GameObject.SetActive(t3, MEM8(modelTriggerGroup + 0x19));
            MEM8(t2 + 0x2C) = MEM8(modelTriggerGroup + 0x18);
            MEM32(t2 + 0x28) = MEM32(modelTriggerGroup + 0x14);
            if (MEM32(modelTriggerGroup + 0x14) >= 0) {
                x20 = t2;
                goto L_2050194;
            }
            local_c = 0x3e4c;
            il2cpp_helper_0xB0EA88(typeof(float));
            local_8 = MEM32(t2 + 0x28);
            il2cpp_helper_0xB0EA88(typeof(float));
            t4 = System.String.Format("Setting a trigger group evaluation frequency below {0:N2} is not allowed. Specified value: {1}" /* string literal */, x0, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                x21 = t4;
                x22 = 0x3e4c;
                goto L_2050184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            x21 = t4;
            x22 = 0x3e4c;
            L_2050184:
            UnityEngine.Debug.LogWarning(x21);
            MEM32(x20 + 0x28) = x22;
            L_2050194:
            MEM64(x20 + 0x30) = MEM64(modelTriggerGroup + 0x20);
            MEM64(x20 + 0x48) = MEM64(modelTriggerGroup + 0x28);
            MEM32(x20 + 0x50) = MEM32(modelTriggerGroup + 0x30);
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.Init(x20);
            return;
            L_20501D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20501D4 Offset: 0x20501D4
        private void ImportTriggers(TriggerGroup triggerGroup, ModelTriggerGroup modelTriggerGroup)
        {
            if ((*(0x3B0B5EE) & 1) != 0) {
                x0 = this;
                x1 = triggerGroup;
                x19 = triggerGroup;
                x2 = modelTriggerGroup;
                x20 = this;
                x21 = modelTriggerGroup;
                x22 = 0x3b0b000;
                goto L_2050234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.GetEnumerator()));
            *(0x3B0B5EE) = 1;
            x22 = 0x3b0b000;
            L_2050234:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (modelTriggerGroup == 0) goto L_20502C0;
            if (MEM64(modelTriggerGroup + 0x38) == 0) {
                x0 = MEM64(modelTriggerGroup + 0x38);
                goto L_20502C0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelTriggerGroup + 0x38));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.Dispose()));
            L_205026C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2050290;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportTrigger(this, triggerGroup, 0);
            goto L_205026C;
            L_2050290:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_205029C:
            if (triggerGroup == 0) goto L_20502C0;
            Pixelfactor.IP.Engine.Triggers.TriggerGroup.FindAndInitTriggers(triggerGroup);
            return;
            L_20502C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20502C8:
            if (x1 != 1) {
                x21 = x0;
                goto L_20502FC;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_205029C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x21 = x0;
            L_20502FC:
            x20 = 0;
            goto L_2050308;
            L_2050308:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2050320;
            _Unwind_Resume(x21);
            L_2050320:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2050474 Offset: 0x2050474
        private void ImportTrigger(TriggerGroup triggerGroup, ModelTrigger modelTrigger)
        {
            if ((*(0x3B0B5EF) & 1) != 0) {
                x0 = this;
                x1 = triggerGroup;
                x19 = modelTrigger;
                x2 = modelTrigger;
                x20 = triggerGroup;
                x21 = this;
                goto L_2050564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Trigger_Always>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Trigger_Dialog_OptionConfirmed>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Trigger_Player_CurrentHudTarget>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Trigger_Player_IsPilotting>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Trigger_Player_NoHostileFactions>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Trigger_Scenario_TimeElapsed>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Always));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NoHostileFactions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Triggers.TriggerType));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown trigger type - cannot import - " /* string literal */);
            *(0x3B0B5EF) = 1;
            L_2050564:
            if (modelTrigger == 0) goto L_20508D8;
            if (MEM8(MEM64(modelTrigger) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Always) + 0x12C)) {
                x8 = MEM64(modelTrigger);
                x9 = MEM8(MEM64(modelTrigger) + 0x12C);
                goto L_205059C;
            }
            if (MEM64((MEM64(MEM64(modelTrigger) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Always) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Always)) goto L_20506F4;
            x8 = MEM64(modelTrigger);
            x9 = MEM8(MEM64(modelTrigger) + 0x12C);
            L_205059C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) goto L_20505C8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) goto L_2050714;
            L_20505C8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) goto L_20505F4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget)) goto L_2050748;
            L_20505F4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NoHostileFactions) + 0x12C)) goto L_2050620;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NoHostileFactions) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NoHostileFactions)) goto L_2050790;
            L_2050620:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) goto L_205064C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) goto L_20507C4;
            L_205064C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed) + 0x12C)) goto L_2050678;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed)) goto L_2050808;
            L_2050678:
            t1 = INDIRECT_CALL(MEM64(x8 + 0x178))(modelTrigger, MEM64(x8 + 0x180), x2, x3, x4, x5, x6, x7);
            local_18 = t1;
            local_8 = typeof(Pixelfactor.IP.Common.Triggers.TriggerType);
            local_10 = -1;
            t2 = System.Enum.ToString((sp + 8));
            t3 = System.String.Concat("Unknown trigger type - cannot import - " /* string literal */, t2);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t3;
                goto L_20506E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t3;
            L_20506E4:
            UnityEngine.Debug.LogError(x19);
            goto L_20507F4;
            L_20506F4:
            if (x20 == 0) goto L_20508D8;
            t4 = UnityEngine.Component.get_gameObject(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_20508D8;
            }
            x8 = &slot(methodof(UnityEngine.GameObject.AddComponent<Trigger_Always>()));
            goto L_20507AC;
            L_2050714:
            if (x20 == 0) goto L_20508D8;
            t5 = UnityEngine.Component.get_gameObject(x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_20508D8;
            }
            t6 = UnityEngine.GameObject.AddComponent<object>(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_20508D8;
            }
            MEM8(t6 + 0x28) = MEM8(x19 + 0x11);
            goto L_20507F4;
            L_2050748:
            if (x20 == 0) goto L_20508D8;
            t7 = UnityEngine.Component.get_gameObject(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_20508D8;
            }
            t8 = UnityEngine.GameObject.AddComponent<object>(t7);
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetUnit(x21, MEM64(x19 + 0x18));
            if (t8 == 0) {
                x0 = t9;
                goto L_20508D8;
            }
            MEM64(t8 + 0x28) = t9;
            goto L_20508C4;
            L_2050790:
            if (x20 == 0) goto L_20508D8;
            t10 = UnityEngine.Component.get_gameObject(x20);
            if (t10 == 0) {
                x0 = t10;
                goto L_20508D8;
            }
            x8 = &slot(methodof(UnityEngine.GameObject.AddComponent<Trigger_Player_NoHostileFactions>()));
            L_20507AC:
            return UnityEngine.GameObject.AddComponent<object>(t10); // tail call
            L_20507C4:
            if (x20 == 0) goto L_20508D8;
            t11 = UnityEngine.Component.get_gameObject(x20);
            if (t11 == 0) {
                x0 = t11;
                goto L_20508D8;
            }
            t12 = UnityEngine.GameObject.AddComponent<object>(t11);
            if (t12 == 0) {
                x0 = t12;
                goto L_20508D8;
            }
            MEM32(t12 + 0x38) = MEM32(x19 + 0x14);
            L_20507F4:
            return;
            L_2050808:
            if (x20 == 0) goto L_20508D8;
            t13 = UnityEngine.Component.get_gameObject(x20);
            if (t13 == 0) {
                x0 = t13;
                goto L_20508D8;
            }
            t14 = UnityEngine.GameObject.AddComponent<object>(t13);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t14;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_205084C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t14;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_205084C:
            if (*(0x3B067FB) != 0) goto L_205086C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_205086C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2050880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2050880:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20508D8;
            if (MEM64(x19 + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_20508A4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) != 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                x1 = MEM32(MEM64(x19 + 0x18) + 0x2C);
                goto L_20508AC;
            }
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            x1 = MEM32(MEM64(x19 + 0x18) + 0x2C);
            goto L_20508D8;
            L_20508A4:
            if (x0 == 0) {
                x1 = -1;
                goto L_20508D8;
            }
            x1 = -1;
            L_20508AC:
            t15 = Pixelfactor.IP.Engine.WorldBase.GetDialogOptionById(x0, x1);
            if (x20 == 0) {
                x0 = t15;
                goto L_20508D8;
            }
            MEM64(x20 + 0x30) = t15;
            L_20508C4:
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t15); // tail call
            return;
            L_20508D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205032C Offset: 0x205032C
        private void ImportActions(TriggerGroup triggerGroup, ModelTriggerGroup modelTriggerGroup)
        {
            if ((*(0x3B0B5F0) & 1) != 0) {
                x0 = this;
                x1 = triggerGroup;
                x19 = triggerGroup;
                x2 = modelTriggerGroup;
                x20 = this;
                x21 = modelTriggerGroup;
                goto L_205038C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.GetEnumerator()));
            *(0x3B0B5F0) = 1;
            L_205038C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (modelTriggerGroup == 0) goto L_2050408;
            if (MEM64(modelTriggerGroup + 0x40) == 0) {
                x0 = MEM64(modelTriggerGroup + 0x40);
                goto L_2050408;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelTriggerGroup + 0x40));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.MoveNext()));
            L_20503C4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20503E8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportAction(this, triggerGroup, 0);
            goto L_20503C4;
            L_20503E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20503F4:
            return;
            L_2050408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2050410:
            if (x1 != 1) {
                x20 = x0;
                goto L_2050444;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_20503F4;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_2050444:
            x19 = 0;
            goto L_2050450;
            L_2050450:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_2050468;
            _Unwind_Resume(x20);
            L_2050468:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20508DC Offset: 0x20508DC
        private void ImportAction(TriggerGroup triggerGroup, ModelAction modelAction)
        {
            if ((*(0x3B0B5F1) & 1) != 0) {
                x0 = this;
                x1 = triggerGroup;
                x19 = this;
                x2 = modelAction;
                x20 = triggerGroup;
                x21 = modelAction;
                goto L_2050A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_Mission_ActivateObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_Mission_Activate>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_Mission_ChangeStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_Mission_CompleteObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_Player_NewMessageSimple>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_Player_NewMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Action_TriggerGroup_Activate>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            *(0x3B0B5F1) = 1;
            L_2050A38:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelAction == 0) goto L_2051028;
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x8 = MEM64(modelAction);
                x9 = MEM8(MEM64(modelAction) + 0x12C);
                goto L_2050A78;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) goto L_2050BD4;
            x8 = MEM64(modelAction);
            x9 = MEM8(MEM64(modelAction) + 0x12C);
            L_2050A78:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage) + 0x12C)) goto L_2050AA4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage)) goto L_2050C48;
            L_2050AA4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate) + 0x12C)) goto L_2050AD0;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate)) goto L_2050CBC;
            L_2050AD0:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2050B04;
            }
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2050D08;
            }
            x25 = &slot(typeof(UnityEngine.Object));
            L_2050B04:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) goto L_2050B30;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) goto L_2050DDC;
            L_2050B30:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) goto L_2050B5C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) goto L_2050FD4;
            L_2050B5C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) goto L_2051028;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate)) goto L_2051028;
            if (triggerGroup == 0) {
                x21 = (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) ? modelAction : 0);
                goto L_2051048;
            }
            t1 = UnityEngine.Component.get_gameObject(triggerGroup);
            if (t1 == 0) {
                x0 = t1;
                x21 = (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) ? modelAction : 0);
                goto L_2051048;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if ((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) ? modelAction : 0) == 0) {
                x0 = t2;
                x21 = (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) ? modelAction : 0);
                goto L_2051048;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetTriggerGroup(this, MEM64((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) ? modelAction : 0) + 0x10));
            if (t2 == 0) {
                x0 = t3;
                x21 = (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) ? modelAction : 0);
                goto L_2051048;
            }
            x0 = t3;
            x20 = t2;
            L_2050BC8:
            MEM64(x20 + 0x20) = x0;
            x1 = x0;
            x20 = (x20 + 0x20);
            goto L_2050CFC;
            L_2050BD4:
            if (x20 == 0) goto L_2051048;
            t4 = UnityEngine.Component.get_gameObject(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_2051048;
            }
            t5 = UnityEngine.GameObject.AddComponent<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_2051048;
            }
            MEM64(t5 + 0x20) = MEM64(x21 + 0x18);
            IL2CPP_WRITE_BARRIER((t5 + 0x20), MEM64(x21 + 0x18));
            MEM64(t5 + 0x38) = MEM64(x21 + 0x30);
            IL2CPP_WRITE_BARRIER((t5 + 0x38), MEM64(x21 + 0x30));
            MEM64(t5 + 0x30) = MEM64(x21 + 0x28);
            IL2CPP_WRITE_BARRIER((t5 + 0x30), MEM64(x21 + 0x28));
            MEM64(t5 + 0x28) = MEM64(x21 + 0x20);
            IL2CPP_WRITE_BARRIER((t5 + 0x28), MEM64(x21 + 0x20));
            MEM8((t5 + 0x28) - 0x10) = MEM8(x21 + 0x10);
            goto L_2051028;
            L_2050C48:
            if (x20 == 0) goto L_2051048;
            t6 = UnityEngine.Component.get_gameObject(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_2051048;
            }
            t7 = UnityEngine.GameObject.AddComponent<object>(t6);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_2051048;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (t7 == 0) goto L_2051048;
            MEM64(t7 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((t7 + 0x20), x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerActiveMessage(x19, MEM64((t7 + 0x20)), MEM64(x21 + 0x10));
            goto L_2051028;
            L_2050CBC:
            if (x20 == 0) goto L_2051048;
            t8 = UnityEngine.Component.get_gameObject(x20);
            if (t8 == 0) {
                x0 = t8;
                goto L_2051048;
            }
            t9 = UnityEngine.GameObject.AddComponent<object>(t8);
            t10 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetMission(x19, MEM64(x21 + 0x10));
            if (t9 == 0) {
                x0 = t10;
                goto L_2051048;
            }
            MEM64(t9 + 0x18) = t10;
            x1 = t10;
            x20 = (t9 + 0x18);
            L_2050CFC:
            IL2CPP_WRITE_BARRIER(x20, x1);
            goto L_2051028;
            L_2050D08:
            if (x20 == 0) goto L_2051048;
            t11 = UnityEngine.Component.get_gameObject(x20);
            if (t11 == 0) {
                x0 = t11;
                goto L_2051048;
            }
            t12 = UnityEngine.GameObject.AddComponent<object>(t11);
            if (MEM64(x21 + 0x10) == 0) goto L_2051028;
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) goto L_2051028;
            t13 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetMission(x19, MEM64(MEM64(x21 + 0x10) + 0x10));
            if (t12 == 0) {
                x0 = t13;
                goto L_2051048;
            }
            MEM64(t12 + 0x18) = t13;
            IL2CPP_WRITE_BARRIER((t12 + 0x18), t13);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = (t12 + 0x18);
                x20 = t12;
                x22 = MEM64((t12 + 0x18));
                goto L_2050D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = (t12 + 0x18);
            x20 = t12;
            x22 = MEM64((t12 + 0x18));
            L_2050D74:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) goto L_2051028;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t14;
                x1 = MEM64(x21 + 0x10);
                goto L_2051048;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = t14;
                x1 = MEM64(x21 + 0x10);
                goto L_2051048;
            }
            if (MEM64(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x60);
                x1 = MEM64(x21 + 0x10);
                goto L_2051048;
            }
            t15 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x60), MEM64(x21 + 0x10));
            if (((t15 >> 31) & 1) != 0) goto L_2051028;
            if (MEM64(x19) == 0) {
                x0 = t15;
                goto L_2051048;
            }
            if (MEM64(MEM64(x19) + 0x68) == 0) {
                x0 = MEM64(MEM64(x19) + 0x68);
                x1 = t15;
                goto L_2051048;
            }
            t16 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x19) + 0x68), t15);
            x0 = t16;
            goto L_2050BC8;
            L_2050DDC:
            if (x20 == 0) goto L_2051048;
            t17 = UnityEngine.Component.get_gameObject(x20);
            if (t17 == 0) {
                x0 = t17;
                goto L_2051048;
            }
            t18 = UnityEngine.GameObject.AddComponent<object>(t17);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t18;
                goto L_2051048;
            }
            t19 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t19;
            x21 = t18;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<MissionObjective>.Add()));
            x28 = 0x3b06000;
            L_2050E5C:
            t20 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_2050F58;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2050E80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2050E80:
            if (MEM8(x28 + 0x7FB) != 0) goto L_2050E94;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x7FB) = x29;
            L_2050E94:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2050EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2050EA8:
            if (x23 == 0) goto L_2050F68;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2050F6C;
            }
            t21 = Pixelfactor.IP.Engine.EngineASX.GetMissionObjectiveByid(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(x23 + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t21;
                goto L_2050ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t21;
            L_2050ED8:
            t22 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_2050E5C;
            }
            if (x21 == 0) {
                x0 = t22;
                goto L_2050F70;
            }
            if (MEM64(x21 + 0x20) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_2050F74;
            }
            MEM32(MEM64(x21 + 0x20) + 0x1C) = (MEM32(MEM64(x21 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_2050F78;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x20);
                x9 = MEM64(x27);
                goto L_2050F40;
            }
            MEM32(MEM64(x21 + 0x20) + 0x18) = (MEM64(MEM64(x21 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20), x23);
            goto L_2050E5C;
            L_2050F40:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            goto L_2050E5C;
            L_2050F58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2051028;
            L_2050F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2050F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2050F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2050F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2050F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2050FA4;
            L_2050FA4:
            if (x1 != 1) {
                x21 = x0;
                goto L_205104C;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t23) != 0) {
                x22 = MEM64(t23);
                goto L_2051054;
            }
            x21 = 0;
            L_2050FD4:
            if (x20 == 0) goto L_2051048;
            t25 = UnityEngine.Component.get_gameObject(x20);
            if (t25 == 0) {
                x0 = t25;
                goto L_2051048;
            }
            t26 = UnityEngine.GameObject.AddComponent<object>(t25);
            if (x21 == 0) {
                x0 = t26;
                goto L_2051048;
            }
            t27 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetMissionObjective(x19, MEM64(x21 + 0x10));
            if (t26 == 0) {
                x0 = t27;
                goto L_2051048;
            }
            MEM64(t26 + 0x18) = t27;
            IL2CPP_WRITE_BARRIER((t26 + 0x18), t27);
            MEM8((t26 + 0x18) + 0x8) = MEM8(x21 + 0x18);
            L_2051028:
            return;
            L_2051048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205104C:
            x22 = 0;
            goto L_2051060;
            L_2051054:
            il2cpp_helper_0xAF5570(x22);
            x21 = x0;
            L_2051060:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_2051078;
            _Unwind_Resume(x21);
            L_2051078:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204C19C Offset: 0x204C19C
        private void FixUpPlanetsAndMoons(Version createdVersion)
        {
            if ((*(0x3B0B5F2) & 1) != 0) {
                x1 = createdVersion;
                x19 = this;
                x20 = createdVersion;
                x21 = &slot(typeof(System.Version));
                goto L_204C284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            *(0x3B0B5F2) = 1;
            x21 = &slot(typeof(System.Version));
            L_204C284:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_204C688;
            System.Version.ctor(x0, 1, 7, 0x16);
            t1 = System.Version.op_LessThan(createdVersion, x0);
            if ((t1 & 1) == 0) goto L_204C638;
            if (this.engine == 0) {
                x0 = t1;
                goto L_204C688;
            }
            if (MEM32(typeof(Pixelfactor.IP.Versioning) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Versioning);
                x19 = MEM64(this.engine + 0x678);
                x21 = x0;
                goto L_204C2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Versioning));
            x0 = typeof(Pixelfactor.IP.Versioning);
            x19 = MEM64(this.engine + 0x678);
            x21 = x0;
            L_204C2F4:
            if (x19 == 0) goto L_204C688;
            MEM64(x19 + 0x60) = MEM64(MEM64(x0 + 0xB8));
            IL2CPP_WRITE_BARRIER((x19 + 0x60), MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204C324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204C324:
            if (*(0x3B067FB) != 0) goto L_204C344;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_204C344:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_204C358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_204C358:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204C688;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_204C688;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = 1;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<Moon>()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_204C3D0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_204C624;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_204C67C;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 0x100);
            if (t4 == 0) {
                x0 = t4;
                goto L_204C3D0;
            }
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_204C414:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204C554;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_204C57C;
            }
            t7 = UnityEngine.Component.GetComponent<object>(x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t7;
                goto L_204C44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t7;
            L_204C44C:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_204C4C8;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204C470;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204C470:
            if (local_bb16 != 0) goto L_204C484;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            local_bb16 = x22;
            L_204C484:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204C498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204C498:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_204C594;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_204C59C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_204C5A4;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.RandomizeMoon(x20, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x88));
            goto L_204C414;
            L_204C4C8:
            t9 = UnityEngine.Component.get_transform(x21);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = t9;
                x21 = MEM64(x21 + 0x20);
                goto L_204C4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = t9;
            x21 = MEM64(x21 + 0x20);
            L_204C4EC:
            if (x22 != 0) goto L_204C500;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            local_bb16 = x22;
            L_204C500:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204C514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204C514:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_204C5B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_204C58C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_204C584;
            t10 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreatePlanetsSeeder.GetRandomPlanetLocalPosition(x21, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x88));
            if (x20 == 0) {
                x0 = t10;
                goto L_204C5AC;
            }
            UnityEngine.Transform.set_localPosition(x20, 0);
            goto L_204C414;
            L_204C554:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_204C680;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_204C3D0;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_204C3D0;
            }
            goto L_204C624;
            L_204C57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C58C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C59C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C5A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C5AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C67C;
            L_204C624:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204C638:
            return;
            L_204C67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204C680:
            il2cpp_helper_0xAF5570(x21);
            L_204C688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C6AC;
            L_204C6AC:
            if (x1 != 1) {
                x19 = x0;
                goto L_204C6EC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_204C638;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_204C6EC:
            x20 = 0;
            goto L_204C6F8;
            L_204C6F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_204C718;
            _Unwind_Resume(x19);
            L_204C718:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2047628 Offset: 0x2047628
        private void ImportNamedFleets()
        {
            if ((*(0x3B0B5F3) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_20476C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<ImportNamedFleets>b__33_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            *(0x3B0B5F3) = 1;
            x19 = 0x3b0b000;
            L_20476C0:
            if (this.savedGame == 0) goto L_2047990;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
                x19 = MEM64(this.savedGame + 0x48);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
                goto L_20476E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
            x19 = MEM64(this.savedGame + 0x48);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            L_20476E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_2047750;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFleet, bool>));
                goto L_204770C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFleet, bool>));
            L_204770C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2047990;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<ImportNamedFleets>b__33_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_2047750:
            t1 = System.Linq.Enumerable.Where<object>(x19, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_2047990;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
                x19 = t1;
                goto L_20477A8;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2047790:
            if (MEM64(x10 - 0x8) == x1) goto L_20477B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2047790;
            }
            L_20477A8:
            il2cpp_helper_0xB00148(x19);
            goto L_20477C4;
            L_20477B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20477C4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2047994;
            }
            x0 = t2;
            x19 = t2;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20477F8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2047828;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2047810:
            if (MEM64(x10 - 0x8) == x1) goto L_2047838;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2047810;
            }
            L_2047828:
            il2cpp_helper_0xB00148(x19);
            goto L_2047844;
            L_2047838:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2047844:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2047908;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2047884;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_204786C:
            if (MEM64(x10 - 0x8) == x1) goto L_2047894;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_204786C;
            }
            L_2047884:
            il2cpp_helper_0xB00148(x19);
            goto L_20478A0;
            L_2047894:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20478A0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_2047984;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2047988;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(this.engine, MEM32(t4 + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t4;
                x22 = t5;
                goto L_20478DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t4;
            x22 = t5;
            L_20478DC:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20477F8;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_204798C;
            }
            MEM64(x22 + 0x88) = MEM64(x21 + 0x18);
            IL2CPP_WRITE_BARRIER((x22 + 0x88), MEM64(x21 + 0x18));
            goto L_20477F8;
            L_2047908:
            x20 = 0;
            L_204790C:
            if (x19 == 0) goto L_2047968;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2047940;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2047928:
            if (MEM64(x10 - 0x8) == x1) goto L_2047950;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2047928;
            }
            L_2047940:
            il2cpp_helper_0xB00148(x19);
            goto L_204795C;
            L_2047950:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_204795C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2047968:
            if (x20 != 0) goto L_2047998;
            return;
            L_2047984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204798C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047998:
            il2cpp_helper_0xAF5570(x20);
            goto L_20479C4;
            L_20479C4:
            if (x1 != 1) goto L_20479DC;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x20 = MEM64(t8);
            goto L_204790C;
            L_20479DC:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2047A40;
            }
            x20 = 0;
            L_20479E8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2047A18;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2047A00:
            if (MEM64(x10 - 0x8) == x1) goto L_2047A28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2047A00;
            }
            L_2047A18:
            il2cpp_helper_0xB00148(x19);
            goto L_2047A34;
            L_2047A28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2047A34:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2047A40:
            if (x20 != 0) goto L_2047A4C;
            _Unwind_Resume(x0);
            L_2047A4C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_20479E8;
            goto L_2047A40;
        }

        // RVA: 0x204C0D4 Offset: 0x204C0D4
        private void ImportSeedOptions()
        {
            if (this.savedGame == 0) {
                x0 = this;
                goto L_204C198;
            }
            if (MEM64(this.savedGame + 0x80) == 0) goto L_204C190;
            if (this.engine == 0) goto L_204C198;
            if (MEM64(this.engine + 0x678) == 0) goto L_204C198;
            if (MEM64(MEM64(this.engine + 0x678) + 0x70) == 0) goto L_204C198;
            if (MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) == 0) goto L_204C198;
            if (MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) == 0) goto L_204C198;
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x18) = MEM8(MEM64(this.savedGame + 0x80) + 0x10);
            MEM64(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x1B) = MEM64(MEM64(this.savedGame + 0x80) + 0x11);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x23) = MEM8(MEM64(this.savedGame + 0x80) + 0x19);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x24) = MEM8(MEM64(this.savedGame + 0x80) + 0x1A);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x25) = MEM8(MEM64(this.savedGame + 0x80) + 0x1B);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x26) = MEM8(MEM64(this.savedGame + 0x80) + 0x1C);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x27) = MEM8(MEM64(this.savedGame + 0x80) + 0x1D);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x28) = MEM8(MEM64(this.savedGame + 0x80) + 0x1E);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2B) = MEM8(MEM64(this.savedGame + 0x80) + 0x1F);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2C) = MEM8(MEM64(this.savedGame + 0x80) + 0x20);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x29) = MEM8(MEM64(this.savedGame + 0x80) + 0x21);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2A) = MEM8(MEM64(this.savedGame + 0x80) + 0x22);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2D) = MEM8(MEM64(this.savedGame + 0x80) + 0x23);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2F) = MEM8(MEM64(this.savedGame + 0x80) + 0x25);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2E) = MEM8(MEM64(this.savedGame + 0x80) + 0x24);
            MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x30) = MEM8(MEM64(this.savedGame + 0x80) + 0x26);
            L_204C190:
            return;
            L_204C198:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x204A39C Offset: 0x204A39C
        private void ImportFactionMercenaryData()
        {
            if ((*(0x3B0B5F4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204A430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.MercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting mercenary faction to have FactionAI" /* string literal */);
            *(0x3B0B5F4) = 1;
            L_204A430:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204A674;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_204A674;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x24 = &slot("Expecting mercenary faction to have FactionAI" /* string literal */);
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x27 = 0;
            L_204A490:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204A640;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_204A66C;
            }
            if (MEM64(local_18 + 0xE0) == 0) {
                x0 = t2;
                goto L_204A490;
            }
            if (MEM64(MEM64(local_18 + 0xE0) + 0x50) == 0) {
                x0 = t2;
                goto L_204A490;
            }
            if (MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10) == 0) {
                x23 = MEM32(local_18 + 0x10);
                x27 = (MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10) == 0 ? x27 : MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10));
                x8 = MEM64(MEM64(local_18 + 0xE0) + 0x50);
                goto L_204A4D8;
            }
            if ((MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10) == 0 ? x27 : MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10)) == 0) {
                x0 = t2;
                goto L_204A68C;
            }
            x22 = MEM32((MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10) == 0 ? x27 : MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10)) + 0x10);
            x23 = MEM32(local_18 + 0x10);
            x27 = (MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10) == 0 ? x27 : MEM64(MEM64(MEM64(local_18 + 0xE0) + 0x50) + 0x10));
            x8 = MEM64(MEM64(local_18 + 0xE0) + 0x50);
            goto L_204A4DC;
            L_204A4D8:
            x22 = -1;
            L_204A4DC:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_204A67C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, x23);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_204A678;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, x22);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                x21 = t4;
                x26 = x21;
                x28 = MEM64(x8 + 0x18);
                goto L_204A52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            x21 = t4;
            x26 = x21;
            x28 = MEM64(x8 + 0x18);
            L_204A52C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204A5F8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_204A558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_204A558:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204A608;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_204A680;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0x1A0);
                goto L_204A58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(x20 + 0x1A0);
            L_204A58C:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_204A618;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.MercenaryHireInfo));
            if (x0 == 0) goto L_204A684;
            Pixelfactor.IP.Engine.Factions.MercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x10) = x21;
            MEM64((x0 + 0x10) + 0x8) = x28;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
            if (MEM64(x20 + 0x1A0) == 0) {
                x21 = x26;
                goto L_204A688;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.set_MercenaryHireInfo(MEM64(x20 + 0x1A0), x0);
            x21 = x26;
            goto L_204A490;
            L_204A5F8:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingFactionMessage(x0, x23);
            x21 = x26;
            goto L_204A490;
            L_204A608:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingFactionMessage(x0, x22);
            x21 = x26;
            goto L_204A490;
            L_204A618:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = x26;
                goto L_204A62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = x26;
            L_204A62C:
            UnityEngine.Debug.LogError(MEM64(x24), x20);
            goto L_204A490;
            L_204A640:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204A64C:
            return;
            L_204A66C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A68C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x26 = x21;
            goto L_204A6E8;
            L_204A6E8:
            if (x1 != 1) {
                x19 = x0;
                goto L_204A71C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_204A64C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_204A71C:
            x20 = 0;
            goto L_204A728;
            L_204A728:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204A740;
            _Unwind_Resume(x19);
            L_204A740:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2043A5C Offset: 0x2043A5C
        private void ImportNamedUnits()
        {
            if ((*(0x3B0B5F5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2043AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5F5) = 1;
            L_2043AC4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2043BE0;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2043BE0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2043B18:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2043BB0;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2043BD4;
            }
            t3 = System.String.IsNullOrWhiteSpace(MEM64(x24 + 0x70));
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_2043B18;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2043BD8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_2043B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_2043B68:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2043BA4;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_2043BDC;
            }
            MEM64(x20 + 0xE8) = MEM64(x24 + 0x70);
            IL2CPP_WRITE_BARRIER((x20 + 0xE8), MEM64(x24 + 0x70));
            MEM64(x20 + 0xF0) = MEM64(x24 + 0x78);
            IL2CPP_WRITE_BARRIER((x20 + 0xF0), MEM64(x24 + 0x78));
            goto L_2043B18;
            L_2043BA4:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_2043B18;
            L_2043BB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2043BBC:
            return;
            L_2043BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043C0C;
            L_2043C0C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2043C40;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2043BBC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2043C40:
            x20 = 0;
            goto L_2043C4C;
            L_2043C4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2043C64;
            _Unwind_Resume(x19);
            L_2043C64:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204BCDC Offset: 0x204BCDC
        private void ImportMoons()
        {
            if ((*(0x3B0B5F6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204BD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnitMoon>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMoon>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMoon>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMoon>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMoon>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5F6) = 1;
            L_204BD64:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204BFFC;
            if (MEM64(this.savedGame + 0x78) == 0) {
                x0 = MEM64(this.savedGame + 0x78);
                goto L_204BFFC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x78));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = 0;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMoon>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Moon>()));
            x28 = 0;
            L_204BDC8:
            local_0 = x20;
            L_204BDCC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204BFA4;
            }
            if (x27 == 0) {
                x0 = t2;
                goto L_204BFD8;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = this.engine;
                goto L_204BE08;
            }
            if (x29 == 0) {
                x0 = this.engine;
                goto L_204BFE8;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = local_b10;
                goto L_204BE10;
            }
            x0 = this.engine;
            x1 = local_b10;
            goto L_204BFDC;
            L_204BE08:
            if (x0 == 0) {
                x1 = -1;
                goto L_204BFDC;
            }
            x1 = -1;
            L_204BE10:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t3;
                goto L_204BE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t3;
            L_204BE2C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204BF78;
            }
            if (MEM64(x27 + 0x18) == 0) {
                x0 = this.engine;
                x23 = (MEM64(x27 + 0x18) == 0 ? x23 : MEM64(x27 + 0x18));
                goto L_204BE64;
            }
            if ((MEM64(x27 + 0x18) == 0 ? x23 : MEM64(x27 + 0x18)) == 0) {
                x0 = this.engine;
                goto L_204BFEC;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x27 + 0x18) == 0 ? x23 : MEM64(x27 + 0x18)) + 0x10);
                x23 = (MEM64(x27 + 0x18) == 0 ? x23 : MEM64(x27 + 0x18));
                goto L_204BE6C;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x27 + 0x18) == 0 ? x23 : MEM64(x27 + 0x18)) + 0x10);
            goto L_204BFE0;
            L_204BE64:
            if (x0 == 0) {
                x1 = -1;
                goto L_204BFE0;
            }
            x1 = -1;
            L_204BE6C:
            t5 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t5;
                goto L_204BE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t5;
            L_204BE88:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204BF50;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_204BFE4;
            }
            t7 = UnityEngine.Component.GetComponent<object>(x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t7;
                goto L_204BEC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t7;
            L_204BEC0:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204BDCC;
            }
            if (x22 == 0) {
                x0 = t8;
                goto L_204BFF0;
            }
            MEM64(x22 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x21);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64(x22 + 0x20) = f0;
            MEM64(x22 + 0x28) = f1;
            MEM32(x22 + 0x28) = f2;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x70);
                goto L_204BF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x20 + 0x70);
            L_204BF14:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204BDCC;
            }
            if (MEM64(x20 + 0x70) == 0) {
                x0 = MEM64(x20 + 0x70);
                goto L_204BFF4;
            }
            t10 = UnityEngine.Component.GetComponent<object>(MEM64(x20 + 0x70));
            if (t10 == 0) {
                x0 = t10;
                goto L_204BFF8;
            }
            Pixelfactor.IP.Engine.ActiveUnitMoon.Reposition(t10);
            goto L_204BDCC;
            L_204BF50:
            if (MEM64(x27 + 0x18) == 0) {
                x28 = (MEM64(x27 + 0x18) == 0 ? x28 : MEM64(x27 + 0x18));
                goto L_204BF6C;
            }
            if ((MEM64(x27 + 0x18) == 0 ? x28 : MEM64(x27 + 0x18)) == 0) goto L_204C004;
            x1 = MEM32((MEM64(x27 + 0x18) == 0 ? x28 : MEM64(x27 + 0x18)) + 0x10);
            x28 = (MEM64(x27 + 0x18) == 0 ? x28 : MEM64(x27 + 0x18));
            goto L_204BF70;
            L_204BF6C:
            x1 = -1;
            L_204BF70:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, x1);
            goto L_204BDCC;
            L_204BF78:
            if (MEM64(x27 + 0x10) == 0) {
                x20 = (MEM64(x27 + 0x10) == 0 ? x20 : MEM64(x27 + 0x10));
                goto L_204BF98;
            }
            if ((MEM64(x27 + 0x10) == 0 ? x20 : MEM64(x27 + 0x10)) == 0) goto L_204C000;
            x1 = MEM32((MEM64(x27 + 0x10) == 0 ? x20 : MEM64(x27 + 0x10)) + 0x10);
            x20 = (MEM64(x27 + 0x10) == 0 ? x20 : MEM64(x27 + 0x10));
            goto L_204BF9C;
            L_204BF98:
            x1 = -1;
            L_204BF9C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, x1);
            goto L_204BDC8;
            L_204BFA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204BFB8:
            return;
            L_204BFD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204C000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204C004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C060;
            L_204C060:
            if (x1 != 1) {
                x19 = x0;
                goto L_204C09C;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_204BFB8;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_204C09C:
            x20 = 0;
            goto L_204C0A8;
            L_204C0A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204C0C8;
            _Unwind_Resume(x19);
            L_204C0C8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204B2D0 Offset: 0x204B2D0
        private void SetFreelancerFactionNames()
        {
            if ((*(0x3B0B5F7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_204B344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5F7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_204B344:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_204B35C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_204B35C:
            if (*(0x3B067FB) != 0) goto L_204B37C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_204B37C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_204B390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_204B390:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204B498;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_204B498;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_204B3E0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204B470;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_204B490;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x1A0);
                goto L_204B40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0x1A0);
            L_204B40C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_204B3E0;
            }
            if (MEM64(x19 + 0x110) == 0) {
                x0 = MEM64(x19 + 0x110);
                goto L_204B494;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(x19 + 0x110));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204B3E0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_204B448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0x88);
            L_204B448:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204B3E0;
            }
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignFactionNameFromPilotName(x19, MEM64(x19 + 0x88));
            goto L_204B3E0;
            L_204B470:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204B47C:
            return;
            L_204B490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204B4BC;
            L_204B4BC:
            if (x1 != 1) {
                x19 = x0;
                goto L_204B4F0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_204B47C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_204B4F0:
            x20 = 0;
            goto L_204B4FC;
            L_204B4FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204B514;
            _Unwind_Resume(x19);
            L_204B514:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2043468 Offset: 0x2043468
        private void ImportFactionOpinions()
        {
            if ((*(0x3B0B5F8) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_2043508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5F8) = 1;
            x20 = 0x3b0b000;
            L_2043508:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_20437CC;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_20437CC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.MoveNext()));
            L_2043580:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204377C;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_20437C4;
            }
            if (MEM64(x21 + 0xD0) == 0) {
                x0 = t2;
                goto L_2043580;
            }
            if (MEM64(MEM64(x21 + 0xD0) + 0x10) == 0) {
                x0 = t2;
                goto L_2043580;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20437C8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, MEM32(x21 + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t3;
                goto L_20435D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t3;
            L_20435D0:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20435F0;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingFactionMessage(t4, MEM32(x21 + 0x10));
            goto L_2043580;
            L_20435F0:
            if (MEM64(x21 + 0xD0) == 0) goto L_20437D0;
            if (MEM64(MEM64(x21 + 0xD0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x21 + 0xD0) + 0x10);
                goto L_20437DC;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x21 + 0xD0) + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_204361C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20436EC;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_2043704;
            }
            if (MEM64(x22 + 0x10) == 0) {
                x0 = this.engine;
                goto L_2043658;
            }
            if (x29 == 0) {
                x0 = this.engine;
                goto L_2043714;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = local_b10;
                goto L_2043660;
            }
            x0 = this.engine;
            x1 = local_b10;
            goto L_204370C;
            L_2043658:
            if (x0 == 0) {
                x1 = -1;
                goto L_204370C;
            }
            x1 = -1;
            L_2043660:
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t7;
                goto L_204367C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t7;
            L_204367C:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204361C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20436A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20436A0:
            t9 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204361C;
            }
            if (x20 == 0) {
                x0 = t9;
                goto L_204371C;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x20, x21);
            if (t10 == 0) {
                x0 = t10;
                goto L_2043724;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.set_Opinion(t10, 0);
            MEM64(t10 + 0x30) = MEM64(x22 + 0x20);
            goto L_204361C;
            L_20436EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_2043580;
            }
            x20 = 0;
            goto L_20437D4;
            L_2043704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20437C8;
            L_204370C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20437C8;
            L_2043714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20437CC;
            L_204371C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20437D0;
            L_2043724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20437E0;
            L_204377C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2043788:
            return;
            L_20437C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20437C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20437CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20437D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20437D4:
            il2cpp_helper_0xAF5570(x20);
            L_20437DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20437E0:
            goto L_2043818;
            L_2043818:
            if (x1 != 1) {
                x22 = x0;
                goto L_2043850;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_2043788;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x22 = x0;
            L_2043850:
            x19 = 0;
            goto L_204385C;
            L_204385C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_2043874;
            _Unwind_Resume(x22);
            L_2043874:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2044C9C Offset: 0x2044C9C
        private void ImportUnitCloakStates()
        {
            if ((*(0x3B0B5F9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2044D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting to have cloak component on unit ID {0}" /* string literal */);
            *(0x3B0B5F9) = 1;
            L_2044D3C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2044F54;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2044F54;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(object[]));
            x26 = &slot(typeof(int));
            x27 = &slot(typeof(UnityEngine.Debug));
            x28 = &slot("Expecting to have cloak component on unit ID {0}" /* string literal */);
            L_2044DB0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2044F1C;
            }
            if (x29 == 0) {
                x0 = t2;
                goto L_2044F48;
            }
            if (local_b80 == 0) {
                x0 = t2;
                goto L_2044DB0;
            }
            if (MEM8(local_b80 + 0x68) == 0) {
                x0 = t2;
                goto L_2044DB0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2044F4C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, local_b10);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_2044E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_2044E00:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2044E90;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2044F50;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_2044E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x88);
            L_2044E2C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_2044E9C;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t5;
                goto L_2044F5C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0xD8);
                goto L_2044E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(x20 + 0x88) + 0xD8);
            L_2044E5C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_2044E9C;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_2044F60;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0xD8) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0xD8);
                goto L_2044F64;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(MEM64(MEM64(x20 + 0x88) + 0xD8), 2);
            goto L_2044DB0;
            L_2044E90:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, local_b10);
            goto L_2044DB0;
            L_2044E9C:
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            local_8 = local_b10;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            if (x0 == 0) goto L_2044F58;
            if (x0 == 0) {
                x20 = x0;
                x21 = x0;
                goto L_2044EE0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2044F6C;
            x20 = x0;
            x21 = x0;
            L_2044EE0:
            if (MEM32(x20 + 0x18) == 0) goto L_2044F68;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2044F08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2044F08:
            UnityEngine.Debug.LogErrorFormat(MEM64(x28), x20);
            goto L_2044DB0;
            L_2044F1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2044F28:
            return;
            L_2044F48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044F68:
            il2cpp_helper_0xB0EBC8(x0);
            L_2044F6C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2044FC0;
            L_2044FC0:
            if (x1 != 1) {
                x19 = x0;
                goto L_2044FF4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_2044F28;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_2044FF4:
            x20 = 0;
            goto L_2045000;
            L_2045000:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2045018;
            _Unwind_Resume(x19);
            L_2045018:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20448B8 Offset: 0x20448B8
        private void ImportUnitCapacitorCharges()
        {
            if ((*(0x3B0B5FA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2044974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting to have capacitor component on unit ID {0}" /* string literal */);
            *(0x3B0B5FA) = 1;
            L_2044974:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_48 = 0;
            if (this.savedGame == 0) goto L_2044BB8;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2044BB8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(methodof(System.Nullable<float>.get_Value()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(object[]));
            x27 = &slot(typeof(int));
            x28 = &slot(typeof(UnityEngine.Debug));
            L_20449EC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2044B74;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_2044BAC;
            }
            if (MEM64(x22 + 0x80) == 0) {
                x0 = t2;
                goto L_20449EC;
            }
            local_48 = MEM64(MEM64(x22 + 0x80) + 0x60);
            if ((MEM64(MEM64(x22 + 0x80) + 0x60) & 0xff) == 0) {
                x0 = t2;
                goto L_20449EC;
            }
            local_48 = MEM64(MEM64(x22 + 0x80) + 0x60);
            t3 = System.Nullable<float>.get_Value((sp + 0x48));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2044BB0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x22 + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t3;
                x20 = t4;
                goto L_2044A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t3;
            x20 = t4;
            L_2044A58:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2044AE8;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_2044BB4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_2044A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x20 + 0x88);
            L_2044A84:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_2044AF4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_2044BC0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0xC0);
                goto L_2044AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(x20 + 0x88) + 0xC0);
            L_2044AB4:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_2044AF4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t7;
                goto L_2044BC4;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0xC0) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0xC0);
                goto L_2044BC8;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_ChargeNormalized(MEM64(MEM64(x20 + 0x88) + 0xC0), 0);
            goto L_20449EC;
            L_2044AE8:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x22 + 0x10));
            goto L_20449EC;
            L_2044AF4:
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            local_8 = MEM32(x22 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x0 == 0) goto L_2044BBC;
            if (x0 == 0) {
                x20 = x0;
                x21 = x0;
                goto L_2044B38;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2044BD0;
            x20 = x0;
            x21 = x0;
            L_2044B38:
            if (MEM32(x20 + 0x18) == 0) goto L_2044BCC;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_2044B60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_2044B60:
            UnityEngine.Debug.LogErrorFormat(local_b0, x20);
            goto L_20449EC;
            L_2044B74:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2044B88:
            return;
            L_2044BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2044BCC:
            il2cpp_helper_0xB0EBC8(x0);
            L_2044BD0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2044C28;
            L_2044C28:
            if (x1 != 1) {
                x19 = x0;
                goto L_2044C64;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2044B88;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2044C64:
            x20 = 0;
            goto L_2044C70;
            L_2044C70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2044C90;
            _Unwind_Resume(x19);
            L_2044C90:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2045878 Offset: 0x2045878
        private void ImportUnitEngineThrottles()
        {
            if ((*(0x3B0B5FB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2045928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to apply throttle for unit {0}. No engine component" /* string literal */);
            *(0x3B0B5FB) = 1;
            L_2045928:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2045B48;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2045B48;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(methodof(System.Nullable<float>.get_Value()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(object[]));
            x27 = &slot(typeof(UnityEngine.Debug));
            x28 = &slot("Unable to apply throttle for unit {0}. No engine component" /* string literal */);
            L_204599C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2045B0C;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_2045B3C;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t2;
                goto L_204599C;
            }
            local_18 = MEM64(MEM64(x21 + 0x80) + 0x80);
            if ((MEM64(MEM64(x21 + 0x80) + 0x80) & 0xff) == 0) {
                x0 = t2;
                goto L_204599C;
            }
            local_18 = MEM64(MEM64(x21 + 0x80) + 0x80);
            t3 = System.Nullable<float>.get_Value((sp + 0x18));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2045B40;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x21 + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t3;
                x20 = t4;
                goto L_2045A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t3;
            x20 = t4;
            L_2045A08:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2045A98;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_2045B44;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_2045A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x20 + 0x88);
            L_2045A34:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_2045AA4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_2045B50;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0x100);
                goto L_2045A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(x20 + 0x88) + 0x100);
            L_2045A64:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_2045AA4;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t7;
                goto L_2045B54;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x100) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x100);
                goto L_2045B58;
            }
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.set_EngineThrottle(MEM64(MEM64(x20 + 0x88) + 0x100), 0);
            goto L_204599C;
            L_2045A98:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x21 + 0x10));
            goto L_204599C;
            L_2045AA4:
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            if (x0 == 0) goto L_2045B4C;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_2045B60;
            if (MEM32(x0 + 0x18) == 0) goto L_2045B5C;
            MEM64(x0 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x20);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = x0;
                goto L_2045AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = x0;
            L_2045AF4:
            UnityEngine.Debug.LogErrorFormat(x20, MEM64(x28), x21);
            goto L_204599C;
            L_2045B0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2045B18:
            return;
            L_2045B3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045B5C:
            il2cpp_helper_0xB0EBC8(x0);
            L_2045B60:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2045BB8;
            L_2045BB8:
            if (x1 != 1) {
                x19 = x0;
                goto L_2045BEC;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2045B18;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2045BEC:
            x20 = 0;
            goto L_2045BF8;
            L_2045BF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2045C10;
            _Unwind_Resume(x19);
            L_2045C10:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2051468 Offset: 0x2051468
        private void InstallModdedUnitComponents()
        {
            if ((*(0x3B0B5FC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = this;
                goto L_20514DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<InstallModdedUnitComponents>b__43_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<InstallModdedUnitComponents>b__43_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            *(0x3B0B5FC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20514DC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20514EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20514EC:
            if (*(0x3B067FB) != 0) goto L_205150C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_205150C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_2051528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(System.Action<Unit>));
            L_2051528:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2051600;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<InstallModdedUnitComponents>b__43_0()));
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x21 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
                goto L_2051574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c);
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x21 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            L_2051574:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_20515DC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_2051598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_2051598:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2051600;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<InstallModdedUnitComponents>b__43_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_20515DC:
            if (x19 == 0) goto L_2051600;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x19, x21, x20); // tail call
            return;
            L_2051600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2051604 Offset: 0x2051604
        private Nullable<ModdedComponent> GetModdedComponentClassId(Unit unit, ComponentBay bay)
        {
            if ((*(0x3B0B5FD) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x2 = bay;
                x20 = bay;
                x21 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass44_0));
                goto L_2051678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ModdedComponent>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModdedComponent, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<ModdedComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass44_0.<GetModdedComponentClassId>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass44_0));
            *(0x3B0B5FD) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass44_0));
            L_2051678:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2051744;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass44_0.ctor(x0);
            MEM64(x0 + 0x10) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), unit);
            MEM64(x0 + 0x18) = bay;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), bay);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModdedComponent, bool>));
            if (x0 == 0) goto L_2051744;
            System.Func<ModdedComponent, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass44_0.<GetModdedComponentClassId>b__0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<ModdedComponent>(this.moddedComponentCache, x0);
            if (t1 == 0) goto L_2051728;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<ModdedComponent>.ctor(sp, t1);
            goto L_205172C;
            L_2051728:
            local_0 = 0;
            local_8 = 0;
            L_205172C:
            return 0;
            L_2051744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2045024 Offset: 0x2045024
        private void ImportPoweredDownComponents()
        {
            if ((*(0x3B0B5FE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20450D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5FE) = 1;
            L_20450D0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204537C;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_204537C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            L_204513C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204531C;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2045374;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t2;
                goto L_204513C;
            }
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = t2;
                goto L_204513C;
            }
            if (MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) < 1) {
                x0 = t2;
                goto L_204513C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2045378;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t3;
                goto L_2045198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t3;
            L_2045198:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20451B8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(t4, MEM32(x24 + 0x10));
            goto L_204513C;
            L_20451B8:
            if (MEM64(x24 + 0x80) == 0) goto L_204538C;
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                goto L_2045380;
            }
            t5 = System.Collections.Generic.List<int>.GetEnumerator(MEM64(MEM64(x24 + 0x80) + 0x70));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_20451E4:
            t6 = System.Collections.Generic.List.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204529C;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_20452B4;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_20452BC;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.GetBayById(MEM64(x20 + 0x88), x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t7;
                goto L_2045224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t7;
            L_2045224:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204527C;
            }
            if (x22 == 0) {
                x0 = t8;
                goto L_20452C4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x38);
                goto L_2045250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x22 + 0x38);
            L_2045250:
            t9 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204528C;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = MEM64(x22 + 0x38);
                goto L_20452CC;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(MEM64(x22 + 0x38), 0);
            goto L_20451E4;
            L_204527C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayError(x0, MEM32(x24 + 0x10), x21);
            goto L_20451E4;
            L_204528C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayComponentError(x0, MEM32(x24 + 0x10), x21);
            goto L_20451E4;
            L_204529C:
            System.Collections.Generic.List.Enumerator<int>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_204513C;
            }
            x21 = 0;
            goto L_2045384;
            L_20452B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2045374;
            L_20452BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2045374;
            L_20452C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2045374;
            L_20452CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2045378;
            L_204531C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2045330:
            return;
            L_2045374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204537C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045384:
            il2cpp_helper_0xAF5570(x21);
            L_204538C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20453C8;
            L_20453C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_2045408;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_2045330;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_2045408:
            x20 = 0;
            goto L_2045414;
            L_2045414:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2045434;
            _Unwind_Resume(x19);
            L_2045434:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2045440 Offset: 0x2045440
        private void ImportAutoFireComponents()
        {
            if ((*(0x3B0B5FF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20454F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            *(0x3B0B5FF) = 1;
            L_20454F8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_20457B4;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_20457B4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            L_204556C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2045754;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_20457AC;
            }
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t2;
                goto L_204556C;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0x78) == 0) {
                x0 = t2;
                goto L_204556C;
            }
            if (MEM32(MEM64(MEM64(x23 + 0x80) + 0x78) + 0x18) < 1) {
                x0 = t2;
                goto L_204556C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20457B0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x23 + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t3;
                goto L_20455C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t3;
            L_20455C8:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20455E8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(t4, MEM32(x23 + 0x10));
            goto L_204556C;
            L_20455E8:
            if (MEM64(x23 + 0x80) == 0) goto L_20457C4;
            if (MEM64(MEM64(x23 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x23 + 0x80) + 0x78);
                goto L_20457B8;
            }
            t5 = System.Collections.Generic.List<int>.GetEnumerator(MEM64(MEM64(x23 + 0x80) + 0x78));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_2045614:
            t6 = System.Collections.Generic.List.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20456E4;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_20456FC;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_2045704;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.GetBayById(MEM64(x20 + 0x88), x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t7;
                goto L_2045654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t7;
            L_2045654:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20456C4;
            }
            if (x22 == 0) {
                x0 = t8;
                goto L_204570C;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = t8;
                goto L_20456D4;
            }
            if (MEM8(MEM64(MEM64(x22 + 0x38)) + 0x12C) < MEM8(local_b0 + 0x12C)) {
                x0 = t8;
                goto L_20456D4;
            }
            if (MEM64((MEM64(MEM64(MEM64(x22 + 0x38)) + 0xC8) + MEM8(local_b0 + 0x12C)) - 0x8) != local_b0) {
                x0 = t8;
                goto L_20456D4;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CanAutoFire(MEM64(x22 + 0x38));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20456D4;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_AutoFire(MEM64(x22 + 0x38), 1);
            goto L_2045614;
            L_20456C4:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayError(x0, MEM32(x23 + 0x10), x21);
            goto L_2045614;
            L_20456D4:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayComponentError(x0, MEM32(x23 + 0x10), x21);
            goto L_2045614;
            L_20456E4:
            System.Collections.Generic.List.Enumerator<int>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_204556C;
            }
            x21 = 0;
            goto L_20457BC;
            L_20456FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20457AC;
            L_2045704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20457AC;
            L_204570C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20457AC;
            L_2045754:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2045768:
            return;
            L_20457AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20457B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20457B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20457B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20457BC:
            il2cpp_helper_0xAF5570(x21);
            L_20457C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2045800;
            L_2045800:
            if (x1 != 1) {
                x19 = x0;
                goto L_2045840;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_2045768;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_2045840:
            x20 = 0;
            goto L_204584C;
            L_204584C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_204586C;
            _Unwind_Resume(x19);
            L_204586C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2043E64 Offset: 0x2043E64
        private void ImportModdedComponents()
        {
            if ((*(0x3B0B600) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2043F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModdedComponent>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<ImportModdedComponents>b__47_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<ImportModdedComponents>b__47_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            *(0x3B0B600) = 1;
            L_2043F28:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.moddedComponentCache == 0) goto L_20441DC;
            MEM32(this.moddedComponentCache + 0x18) = 0;
            MEM32(this.moddedComponentCache + 0x1C) = (MEM32(this.moddedComponentCache + 0x1C) + 1);
            if (this.savedGame == 0) goto L_20441DC;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_20441DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<ImportModdedComponents>b__47_0()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c));
            x25 = &slot(typeof(System.Func<Unit, bool>));
            x26 = &slot(typeof(System.Action<Unit>));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_2043FB8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2044044;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_20441CC;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t2;
                goto L_2043FB8;
            }
            if (MEM64(MEM64(x24 + 0x80) + 0x58) == 0) {
                x0 = t2;
                goto L_2043FB8;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20441D4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = t3;
                goto L_2044008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = t3;
            L_2044008:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2044038;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t4;
                goto L_20441E0;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportModdedComponents(this, x20, MEM64(MEM64(x24 + 0x80) + 0x58));
            goto L_2043FB8;
            L_2044038:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_2043FB8;
            L_2044044:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2044050:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.InstallModdedUnitComponents(this);
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2044068;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2044068:
            if (*(0x3B067FB) != 0) goto L_2044088;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2044088:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_204409C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_204409C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x8 = MEM64(x23);
                goto L_20440BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x8 = MEM64(x23);
            L_20440BC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_204411C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_20440DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_20440DC:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) {
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_20441DC;
            }
            System.Action<object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), MEM64(x22));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x20 = x0;
            x8 = MEM64(x23);
            L_204411C:
            if (MEM32(x8 + 0xE0) != 0) goto L_2044130;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_2044130:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_2044194;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_2044150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
            x8 = MEM64(x23);
            L_2044150:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_20441DC;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c.<ImportModdedComponents>b__47_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            x22 = MEM64(MEM64(x8 + 0xB8));
            L_2044194:
            if (x19 == 0) goto L_20441DC;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x19, x20, x21);
            return;
            L_20441CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20441D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20441DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20441E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x28 = x21;
            goto L_204420C;
            L_204420C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2044240;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2044050;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_2044240:
            x21 = 0;
            goto L_204424C;
            L_204424C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2044264;
            _Unwind_Resume(x20);
            L_2044264:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2051A10 Offset: 0x2051A10
        private void ImportModdedComponents(Unit unit, ModelComponentUnitModData modelComponentUnitModData)
        {
            if ((*(0x3B0B601) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = modelComponentUnitModData;
                x20 = this;
                x21 = modelComponentUnitModData;
                goto L_2051AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModdedComponent>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            *(0x3B0B601) = 1;
            L_2051AA0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelComponentUnitModData == 0) goto L_2051CE8;
            if (MEM64(modelComponentUnitModData + 0x10) == 0) {
                x0 = MEM64(modelComponentUnitModData + 0x10);
                goto L_2051CE8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelComponentUnitModData + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = 12;
            x25 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModdedComponent>.Add()));
            L_2051AFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2051CA4;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_2051CDC;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2051CE4;
            }
            if (this.savedGame == 0) {
                x0 = t2;
                goto L_2051C28;
            }
            if (MEM64(this.savedGame + 0x10) == 0) {
                x0 = t2;
                goto L_2051C30;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                x23 = MEM32(local_18 + 0x14);
                x24 = MEM64(MEM64(this.savedGame + 0x10) + 0x10);
                x26 = MEM32(local_18 + 0x10);
                goto L_2051B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            x23 = MEM32(local_18 + 0x14);
            x24 = MEM64(MEM64(this.savedGame + 0x10) + 0x10);
            x26 = MEM32(local_18 + 0x10);
            L_2051B48:
            t3 = System.Version.op_LessThan(x24, MEM64(MEM64(x0 + 0xB8)));
            if ((t3 & 1) == 0) goto L_2051BC0;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t3;
                goto L_2051C38;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(MEM64(unit + 0xE0) + 0xD8);
                goto L_2051B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(MEM64(unit + 0xE0) + 0xD8);
            L_2051B7C:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) goto L_2051BC0;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t4;
                goto L_2051C40;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0xC4) != 0x9470) goto L_2051BC0;
            if ((x26 - 6) >= 5) goto L_2051BC0;
            x26 = MEM64(0x2b43ea0[(x26 - 6)]);
            L_2051BC0:
            if (this.moddedComponentCache == 0) {
                x0 = this.moddedComponentCache;
                goto L_2051CD8;
            }
            MEM32(this.moddedComponentCache + 0x1C) = (MEM32(this.moddedComponentCache + 0x1C) + 1);
            if (MEM64(this.moddedComponentCache + 0x10) == 0) {
                x0 = this.moddedComponentCache;
                goto L_2051CE0;
            }
            if (MEM64(this.moddedComponentCache + 0x18) >= MEM32(MEM64(this.moddedComponentCache + 0x10) + 0x18)) {
                x0 = this.moddedComponentCache;
                x22 = MEM32(unit + 0xD8);
                x9 = MEM64(x28);
                goto L_2051C0C;
            }
            MEM32(this.moddedComponentCache + 0x18) = (MEM64(this.moddedComponentCache + 0x18) + 1);
            MEM64((MEM64(this.moddedComponentCache + 0x10) + (MEM64(this.moddedComponentCache + 0x18) * x21)) + 0x20) = MEM32(unit + 0xD8);
            MEM32((MEM64(this.moddedComponentCache + 0x10) + (MEM64(this.moddedComponentCache + 0x18) * x21)) + 0x28) = x23;
            x0 = this.moddedComponentCache;
            goto L_2051AFC;
            L_2051C0C:
            System.Collections.Generic.List<ModdedComponent>.AddWithResize(x0, x22);
            goto L_2051AFC;
            L_2051C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2051CE4;
            L_2051C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2051CD8;
            L_2051C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2051CE8;
            L_2051C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2051CE8;
            L_2051CA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2051CB8:
            return;
            L_2051CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051CDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x24);
            t6 = __cxa_throw(t5);
            x0 = t6;
            goto L_2051D20;
            L_2051D20:
            local_0 = x0;
            t7 = __cxa_end_catch(x0);
            x0 = t7;
            x24 = x1;
            goto L_2051D3C;
            L_2051D3C:
            if (x24 != 1) goto L_2051D74;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2051CB8;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_2051D74:
            x19 = 0;
            goto L_2051D80;
            L_2051D80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_2051DA0;
            _Unwind_Resume(x0);
            L_2051DA0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2045C1C Offset: 0x2045C1C
        private void ImportUnitCargos()
        {
            if ((*(0x3B0B602) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2045C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B602) = 1;
            L_2045C84:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2045D9C;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2045D9C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2045CD8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2045D68;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2045D8C;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t2;
                goto L_2045CD8;
            }
            if (MEM64(MEM64(x24 + 0x80) + 0x88) == 0) {
                x0 = t2;
                goto L_2045CD8;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2045D90;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_2045D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_2045D28:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2045D5C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2045D94;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t4;
                goto L_2045D98;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitCargo(this, MEM64(x20 + 0x88), MEM64(MEM64(x24 + 0x80) + 0x88));
            goto L_2045CD8;
            L_2045D5C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_2045CD8;
            L_2045D68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2045D74:
            return;
            L_2045D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2045D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2045DC4;
            L_2045DC4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2045DF8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2045D74;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2045DF8:
            x20 = 0;
            goto L_2045E04;
            L_2045E04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2045E1C;
            _Unwind_Resume(x19);
            L_2045E1C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204629C Offset: 0x204629C
        private void ImportDamagedComponents()
        {
            if ((*(0x3B0B603) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2046304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B603) = 1;
            L_2046304:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2046414;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2046414;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2046358:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20463E8;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_204640C;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t2;
                goto L_2046358;
            }
            if (MEM64(MEM64(x24 + 0x80) + 0x98) == 0) {
                x0 = t2;
                goto L_2046358;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x98) + 0x10) == 0) {
                x0 = t2;
                goto L_2046358;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2046410;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_20463B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_20463B0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20463DC;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t4;
                goto L_2046418;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDamagedComponents(t4, x20, MEM64(MEM64(x24 + 0x80) + 0x98));
            goto L_2046358;
            L_20463DC:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_2046358;
            L_20463E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20463F4:
            return;
            L_204640C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204643C;
            L_204643C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2046470;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20463F4;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2046470:
            x20 = 0;
            goto L_204647C;
            L_204647C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2046494;
            _Unwind_Resume(x19);
            L_2046494:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2051FA4 Offset: 0x2051FA4
        private void ImportDamagedComponents(Unit unit, ModelComponentUnitComponentHealthData modelComponentUnitComponentHealthData)
        {
            if ((*(0x3B0B604) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = modelComponentUnitComponentHealthData;
                x20 = modelComponentUnitComponentHealthData;
                goto L_2052014;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B604) = 1;
            L_2052014:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelComponentUnitComponentHealthData == 0) goto L_2052188;
            if (MEM64(modelComponentUnitComponentHealthData + 0x10) == 0) {
                x0 = MEM64(modelComponentUnitComponentHealthData + 0x10);
                goto L_2052188;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelComponentUnitComponentHealthData + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_2052064:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205214C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2052174;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = MEM32(local_18 + 0x14);
                x20 = MEM32(local_18 + 0x10);
                goto L_2052094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = MEM32(local_18 + 0x14);
            x20 = MEM32(local_18 + 0x10);
            L_2052094:
            t3 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2052064;
            }
            if (unit == 0) {
                x0 = t3;
                goto L_2052178;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_205217C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.GetBayById(MEM64(unit + 0x88), x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_20520D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_20520D4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_205212C;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_2052180;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x38);
                goto L_2052100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x38);
            L_2052100:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_205213C;
            }
            if (MEM64(x21 + 0x38) == 0) {
                x0 = MEM64(x21 + 0x38);
                goto L_2052184;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(MEM64(x21 + 0x38), 0);
            goto L_2052064;
            L_205212C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayError(x0, MEM32(unit + 0xD8), x20);
            goto L_2052064;
            L_205213C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayComponentError(x0, MEM32(unit + 0xD8), x20);
            goto L_2052064;
            L_205214C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2052158:
            return;
            L_2052174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205217C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20521C8;
            L_20521C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20521FC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_2052158;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_20521FC:
            x20 = 0;
            goto L_2052208;
            L_2052208:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2052220;
            _Unwind_Resume(x19);
            L_2052220:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2051748 Offset: 0x2051748
        private void MissingBayComponentError(int unitId, int bayId)
        {
            if ((*(0x3B0B605) & 1) != 0) {
                x2 = bayId;
                x20 = unitId;
                x21 = bayId;
                x22 = &slot(typeof(int));
                x23 = &slot(typeof(object[]));
                goto L_20517B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting to have component in bay ID:{0} on unit ID {1}" /* string literal */);
            *(0x3B0B605) = 1;
            x22 = &slot(typeof(int));
            x23 = &slot(typeof(object[]));
            L_20517B4:
            il2cpp_helper_0xB0E9F0(MEM64(x23));
            local_c = bayId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            if (x0 == 0) goto L_20518A8;
            if (x0 == 0) {
                x19 = x0;
                x21 = x0;
                goto L_20517F4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_205189C;
            x19 = x0;
            x21 = x0;
            L_20517F4:
            if (MEM32(x19 + 0x18) == 0) goto L_2051898;
            MEM64(x19 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            if (x0 == 0) {
                x20 = x0;
                goto L_2051838;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_205189C;
            x20 = x0;
            L_2051838:
            if (MEM32(x19 + 0x18) <= 1) goto L_2051898;
            MEM64(x19 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x20);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Expecting to have component in bay ID:{0} on unit ID {1}" /* string literal */);
                goto L_2051874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Expecting to have component in bay ID:{0} on unit ID {1}" /* string literal */);
            L_2051874:
            UnityEngine.Debug.LogErrorFormat(MEM64(x21), x19);
            return;
            L_2051898:
            il2cpp_helper_0xB0EBC8(x0);
            L_205189C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_20518A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20518AC Offset: 0x20518AC
        private void MissingBayError(int unitId, int bayId)
        {
            if ((*(0x3B0B606) & 1) != 0) {
                x2 = bayId;
                x20 = unitId;
                x21 = bayId;
                x22 = &slot(typeof(int));
                x23 = &slot(typeof(object[]));
                goto L_2051918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot find bay ID:{0} on unit ID {1}" /* string literal */);
            *(0x3B0B606) = 1;
            x22 = &slot(typeof(int));
            x23 = &slot(typeof(object[]));
            L_2051918:
            il2cpp_helper_0xB0E9F0(MEM64(x23));
            local_c = bayId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            if (x0 == 0) goto L_2051A0C;
            if (x0 == 0) {
                x19 = x0;
                x21 = x0;
                goto L_2051958;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2051A00;
            x19 = x0;
            x21 = x0;
            L_2051958:
            if (MEM32(x19 + 0x18) == 0) goto L_20519FC;
            MEM64(x19 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            if (x0 == 0) {
                x20 = x0;
                goto L_205199C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2051A00;
            x20 = x0;
            L_205199C:
            if (MEM32(x19 + 0x18) <= 1) goto L_20519FC;
            MEM64(x19 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x20);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Cannot find bay ID:{0} on unit ID {1}" /* string literal */);
                goto L_20519D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Cannot find bay ID:{0} on unit ID {1}" /* string literal */);
            L_20519D8:
            UnityEngine.Debug.LogErrorFormat(MEM64(x21), x19);
            return;
            L_20519FC:
            il2cpp_helper_0xB0EBC8(x0);
            L_2051A00:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_2051A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2043C70 Offset: 0x2043C70
        private void ImportUnitComponents()
        {
            if ((*(0x3B0B607) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2043CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B607) = 1;
            L_2043CD8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2043DDC;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2043DDC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2043D2C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2043DAC;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2043DD0;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t2;
                goto L_2043D2C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2043DD4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_2043D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_2043D74:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2043DA0;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2043DD8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitComponents(this, MEM64(x20 + 0x88), MEM64(x24 + 0x80));
            goto L_2043D2C;
            L_2043DA0:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_2043D2C;
            L_2043DAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2043DB8:
            return;
            L_2043DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043E00;
            L_2043E00:
            if (x1 != 1) {
                x19 = x0;
                goto L_2043E34;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2043DB8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2043E34:
            x20 = 0;
            goto L_2043E40;
            L_2043E40:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2043E58;
            _Unwind_Resume(x19);
            L_2043E58:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2045E28 Offset: 0x2045E28
        private void ImportDamagedUnitShields()
        {
            if ((*(0x3B0B608) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2045EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameImporter: Unit has shield damage data but does not have shield. Unit ID: " /* string literal */);
            *(0x3B0B608) = 1;
            L_2045EE0:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            local_2c = 0;
            if (this.savedGame == 0) goto L_20461B0;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_20461B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_50 = local_10;
            local_60 = local_20;
            x0 = t1;
            x22 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.MoveNext()));
            L_2045F60:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2046150;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_20461A4;
            }
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t2;
                goto L_2045F60;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0x90) == 0) {
                x0 = t2;
                goto L_2045F60;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20461A8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x23 + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t3;
                goto L_2045FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t3;
            L_2045FB0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2046090;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_20461AC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x88);
                goto L_2045FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x20 + 0x88);
            L_2045FDC:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20460B8;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t5;
                goto L_20461BC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0x158);
                goto L_204600C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(MEM64(x20 + 0x88) + 0x158);
            L_204600C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20460B8;
            }
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t6;
                goto L_20461C0;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0x90) == 0) {
                x0 = t6;
                goto L_20461C4;
            }
            if (MEM64(MEM64(MEM64(x23 + 0x80) + 0x90) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x23 + 0x80) + 0x90) + 0x10);
                goto L_20461C8;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x23 + 0x80) + 0x90) + 0x10));
            local_30 = local_10;
            local_40 = local_20;
            x0 = t7;
            L_2046054:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204609C;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t8;
                goto L_2046108;
            }
            if (local_20 == 0) {
                x0 = t8;
                goto L_2046110;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x158);
                goto L_2046100;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(MEM64(MEM64(x20 + 0x88) + 0x158), MEM32(local_20 + 0x10), 0);
            goto L_2046054;
            L_2046090:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x23 + 0x10));
            goto L_2045F60;
            L_204609C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 != 0) {
                x21 = 0;
                goto L_20461B4;
            }
            if (2 != 0) {
                x21 = 0;
                goto L_2045F60;
            }
            x21 = 0;
            L_20460B8:
            local_2c = MEM32(x23 + 0x10);
            t9 = System.Int32.ToString((sp + 0x2c));
            t10 = System.String.Concat(local_b0, t9);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                goto L_20460F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            L_20460F0:
            UnityEngine.Debug.LogError(x20);
            goto L_2045F60;
            L_2046100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20461A4;
            L_2046108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20461A8;
            L_2046110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20461A4;
            L_2046150:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_2046164:
            return;
            L_20461A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461B4:
            il2cpp_helper_0xAF5570(x21);
            L_20461BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20461C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2046228;
            L_2046228:
            local_8 = x0;
            if (x1 != 1) goto L_2046264;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t11) == 0) goto L_2046164;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_2046264:
            x19 = 0;
            goto L_2046270;
            L_2046270:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_2046290;
            _Unwind_Resume(x0);
            L_2046290:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2046684 Offset: 0x2046684
        private void ImportDestructableUnits()
        {
            if ((*(0x3B0B609) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20466EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B609) = 1;
            L_20466EC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_20468BC;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_20468BC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2046740:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2046888;
            }
            if (x25 == 0) {
                x0 = t2;
                goto L_20468AC;
            }
            if (MEM64(x25 + 0x88) != 0) goto L_204677C;
            if (MEM32(x25 + 0x94) > 0) goto L_204677C;
            if (MEM8(x25 + 0x90) != 0) goto L_204677C;
            if (MEM8(x25 + 0x91) == 0) {
                x0 = t2;
                goto L_2046740;
            }
            L_204677C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20468B0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x25 + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_20467A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_20467A4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204687C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_20468B4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x90);
                goto L_20467D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x90);
            L_20467D0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2046740;
            }
            if (MEM64(x25 + 0x88) == 0) {
                x0 = t5;
                x2 = MEM64(x25 + 0x88);
                goto L_20467F4;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDestructableUnit(t5, x20, MEM64(x25 + 0x88));
            L_20467F4:
            if (MEM32(x25 + 0x94) <= 0) goto L_204685C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2046810;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2046810:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204685C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x90);
                goto L_2046838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x90);
            L_2046838:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_204685C;
            }
            if (MEM64(x20 + 0x90) == 0) {
                x0 = t7;
                goto L_20468C0;
            }
            MEM32(MEM64(x20 + 0x90) + 0x28) = MEM32(x25 + 0x94);
            x0 = t7;
            L_204685C:
            if (MEM64(x20 + 0x90) == 0) goto L_20468B8;
            MEM8(MEM64(x20 + 0x90) + 0x18) = (MEM8(x25 + 0x91) ^ 1);
            MEM8(MEM64(x20 + 0x90) + 0x2C) = MEM8(x25 + 0x90);
            goto L_2046740;
            L_204687C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x25 + 0x10));
            goto L_2046740;
            L_2046888:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2046894:
            return;
            L_20468AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20468B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20468B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20468B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20468BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20468C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2046904;
            L_2046904:
            if (x1 != 1) {
                x19 = x0;
                goto L_2046938;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2046894;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2046938:
            x20 = 0;
            goto L_2046944;
            L_2046944:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204695C;
            _Unwind_Resume(x19);
            L_204695C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2052758 Offset: 0x2052758
        private void ImportDestructableUnit(Unit unit, ModelUnitHealthData modelUnitHealthData)
        {
            if ((*(0x3B0B60A) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = modelUnitHealthData;
                x2 = modelUnitHealthData;
                x20 = unit;
                goto L_20527B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B60A) = 1;
            L_20527B0:
            local_8 = 0;
            if (unit == 0) goto L_2052860;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x90);
                goto L_20527D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x90);
            L_20527D4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2052850;
            if (modelUnitHealthData == 0) {
                x0 = t1;
                goto L_2052860;
            }
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_2052860;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_IsDestroyed(MEM64(unit + 0x90), MEM8(modelUnitHealthData + 0x10));
            if (MEM64(unit + 0x90) == 0) goto L_2052860;
            MEM32(MEM64(unit + 0x90) + 0x38) = MEM32(modelUnitHealthData + 0x14);
            local_8 = MEM64(modelUnitHealthData + 0x18);
            if ((MEM64(modelUnitHealthData + 0x18) & 0xff) == 0) goto L_2052850;
            local_8 = MEM64(modelUnitHealthData + 0x18);
            if ((MEM64(modelUnitHealthData + 0x18) >> 32) <= 0) goto L_2052850;
            local_8 = MEM64(modelUnitHealthData + 0x18);
            t2 = System.Nullable<float>.get_Value((sp + 8));
            MEM32(MEM64(unit + 0x90) + 0x3C) = t2;
            L_2052850:
            return;
            L_2052860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20464A0 Offset: 0x20464A0
        private void ImportActiveUnits()
        {
            if ((*(0x3B0B60B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2046508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B60B) = 1;
            L_2046508:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2046600;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2046600;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_204655C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20465D4;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_20465F8;
            }
            if (MEM64(x24 + 0xB0) == 0) {
                x0 = t2;
                goto L_204655C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20465FC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_20465A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_20465A4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20465C8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportActiveUnit(t4, x20, MEM64(x24 + 0xB0));
            goto L_204655C;
            L_20465C8:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_204655C;
            L_20465D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20465E0:
            return;
            L_20465F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20465FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2046620;
            L_2046620:
            if (x1 != 1) {
                x19 = x0;
                goto L_2046654;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20465E0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2046654:
            x20 = 0;
            goto L_2046660;
            L_2046660:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2046678;
            _Unwind_Resume(x19);
            L_2046678:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2052864 Offset: 0x2052864
        private void ImportActiveUnit(Unit unit, ModelUnitActiveData modelUnitActiveData)
        {
            if ((*(0x3B0B60C) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = modelUnitActiveData;
                x20 = modelUnitActiveData;
                goto L_20528A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B60C) = 1;
            L_20528A4:
            if (unit == 0) goto L_2052A24;
            Pixelfactor.IP.Engine.Unit.set_IsActiveInEngine(unit, 1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x70);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20528D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x70);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20528D4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_205295C;
            if (MEM64(unit + 0x70) == 0) {
                x0 = MEM64(unit + 0x70);
                goto L_2052A24;
            }
            t2 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(unit + 0x70));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_2052910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_2052910:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_205295C;
            if (MEM64(unit + 0x70) == 0) {
                x0 = MEM64(unit + 0x70);
                goto L_2052A24;
            }
            t4 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(unit + 0x70));
            if (modelUnitActiveData == 0) {
                x0 = t4;
                goto L_2052A24;
            }
            t5 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            if (t4 == 0) {
                x0 = t5;
                goto L_2052A24;
            }
            UnityEngine.Rigidbody.set_velocity(t4, 0);
            L_205295C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x70);
                goto L_2052970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0x70);
            L_2052970:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_20529D0;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t6;
                goto L_2052A24;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x70) + 0xC8);
                goto L_20529A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(unit + 0x70) + 0xC8);
            L_20529A0:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_20529D0;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t7;
                goto L_2052A24;
            }
            if (modelUnitActiveData == 0) {
                x0 = t7;
                goto L_2052A24;
            }
            if (MEM64(MEM64(unit + 0x70) + 0xC8) == 0) {
                x0 = t7;
                goto L_2052A24;
            }
            MEM32(MEM64(MEM64(unit + 0x70) + 0xC8) + 0x18) = MEM32(modelUnitActiveData + 0x1C);
            L_20529D0:
            t8 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t8 != 0x100) goto L_2052A14;
            if (MEM64(unit + 0x70) == 0) {
                x0 = MEM64(unit + 0x70);
                goto L_2052A24;
            }
            t9 = UnityEngine.Component.GetComponent<object>(MEM64(unit + 0x70));
            if (t9 == 0) {
                x0 = t9;
                goto L_2052A24;
            }
            Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitPlanet.Rotate(t9); // tail call
            return;
            L_2052A14:
            return;
            L_2052A24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20513C8 Offset: 0x20513C8
        private void MissingUnitMessage(int unitId)
        {
            local_c = unitId;
            if ((*(0x3B0B60D) & 1) != 0) {
                x0 = this;
                x19 = &slot(typeof(UnityEngine.Debug));
                x20 = &slot("SaveGameReader: Cannot find unit ID: " /* string literal */);
                goto L_2051414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Cannot find unit ID: " /* string literal */);
            *(0x3B0B60D) = 1;
            x19 = &slot(typeof(UnityEngine.Debug));
            x20 = &slot("SaveGameReader: Cannot find unit ID: " /* string literal */);
            L_2051414:
            t1 = System.Int32.ToString((sp + 12));
            t2 = System.String.Concat(MEM64(x20), t1);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t2;
                goto L_205144C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t2;
            L_205144C:
            UnityEngine.Debug.LogError(x19);
            return;
        }

        // RVA: 0x2051328 Offset: 0x2051328
        private void MissingFactionMessage(int factionId)
        {
            local_c = factionId;
            if ((*(0x3B0B60E) & 1) != 0) {
                x0 = this;
                x19 = &slot(typeof(UnityEngine.Debug));
                x20 = &slot("SaveGameReader: Cannot find faction ID: " /* string literal */);
                goto L_2051374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Cannot find faction ID: " /* string literal */);
            *(0x3B0B60E) = 1;
            x19 = &slot(typeof(UnityEngine.Debug));
            x20 = &slot("SaveGameReader: Cannot find faction ID: " /* string literal */);
            L_2051374:
            t1 = System.Int32.ToString((sp + 12));
            t2 = System.String.Concat(MEM64(x20), t1);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t2;
                goto L_20513AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t2;
            L_20513AC:
            UnityEngine.Debug.LogError(x19);
            return;
        }

        // RVA: 0x2049F60 Offset: 0x2049F60
        private void ImportFactionAIExcludedUnits()
        {
            if ((*(0x3B0B60F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204A018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B60F) = 1;
            L_204A018:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204A2C8;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_204A2C8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x26 = &slot(methodof(System.Linq.Enumerable.Any<ModelUnit>()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            L_204A094:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204A26C;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_204A2C0;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t2;
                goto L_204A094;
            }
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                goto L_204A094;
            }
            t3 = System.Linq.Enumerable.Any<object>(MEM64(MEM64(x22 + 0xE0) + 0x48));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_204A094;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_204A2C4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, MEM32(x22 + 0x10));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t4;
                goto L_204A0F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t4;
            L_204A0F0:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_204A094;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_204A2CC;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x1A0);
                goto L_204A11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(x20 + 0x1A0);
            L_204A11C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_204A094;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t6;
                goto L_204A2D0;
            }
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                goto L_204A2D4;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x22 + 0xE0) + 0x48));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            L_204A15C:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_204A1E8;
            }
            if (local_18 == 0) {
                x0 = this.engine;
                goto L_204A184;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_18 + 0x10);
                goto L_204A18C;
            }
            x0 = this.engine;
            x1 = MEM32(local_18 + 0x10);
            goto L_204A200;
            L_204A184:
            if (x0 == 0) {
                x1 = -1;
                goto L_204A200;
            }
            x1 = -1;
            L_204A18C:
            t9 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t9;
                goto L_204A1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t9;
            L_204A1A8:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_204A15C;
            }
            if (MEM64(x20 + 0x1A0) == 0) {
                x0 = t10;
                goto L_204A208;
            }
            if (MEM64(MEM64(x20 + 0x1A0) + 0xE0) == 0) {
                x0 = t10;
                goto L_204A210;
            }
            if (x21 == 0) {
                x0 = t10;
                goto L_204A218;
            }
            if (MEM64(MEM64(MEM64(x20 + 0x1A0) + 0xE0) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x1A0) + 0xE0) + 0x20);
                goto L_204A220;
            }
            t11 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x20 + 0x1A0) + 0xE0) + 0x20), MEM32(x21 + 0xD8));
            x0 = t11;
            goto L_204A15C;
            L_204A1E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_204A094;
            x22 = 0;
            goto L_204A2D8;
            L_204A200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204A2C4;
            L_204A208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204A2C4;
            L_204A210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204A2C4;
            L_204A218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204A2C4;
            L_204A220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204A2C4;
            L_204A26C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204A280:
            return;
            L_204A2C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A2C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A2D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A2D8:
            il2cpp_helper_0xAF5570(x22);
            goto L_204A324;
            L_204A324:
            if (x1 != 1) {
                x21 = x0;
                goto L_204A364;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_204A280;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_204A364:
            x19 = 0;
            goto L_204A370;
            L_204A370:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_204A390;
            _Unwind_Resume(x21);
            L_204A390:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20497B0 Offset: 0x20497B0
        private void ImportFactionLeaders()
        {
            if ((*(0x3B0B610) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2049844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot assign person to be leader of faction as person doesn't belong to faction. Person ID: {0}. Faction ID: {1}" /* string literal */);
            *(0x3B0B610) = 1;
            L_2049844:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2049A28;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_2049A28;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(int));
            x27 = &slot("Cannot assign person to be leader of faction as person doesn't belong to faction. Person ID: {0}. Faction ID: {1}" /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_20498B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20499E4;
            }
            if (x29 == 0) {
                x0 = this.engine;
                goto L_20498D8;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = local_b10;
                goto L_20498E0;
            }
            x0 = this.engine;
            x1 = local_b10;
            goto L_2049A10;
            L_20498D8:
            if (x0 == 0) {
                x1 = -1;
                goto L_2049A10;
            }
            x1 = -1;
            L_20498E0:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t3;
                goto L_20498FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t3;
            L_20498FC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20498B0;
            }
            if (x29 == 0) {
                x0 = t4;
                goto L_2049A14;
            }
            if (local_bd8 == 0) {
                x0 = t4;
                goto L_20498B0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2049A18;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetPersonById(this.engine, MEM32(local_bd8 + 0x20));
            if (t5 == 0) {
                x0 = t5;
                goto L_2049A1C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t5;
                x22 = MEM64(t5 + 0x88);
                goto L_204994C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t5;
            x22 = MEM64(t5 + 0x88);
            L_204994C:
            t6 = UnityEngine.Object.op_Inequality(x22, x20);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20499CC;
            }
            if (local_bd8 == 0) {
                x0 = t6;
                goto L_2049A20;
            }
            local_8 = MEM32(local_bd8 + 0x20);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            local_4 = local_b10;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t7 = System.String.Format(MEM64(x27), x0, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t7;
                goto L_20499BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t7;
            L_20499BC:
            UnityEngine.Debug.LogError(x20);
            goto L_20498B0;
            L_20499CC:
            if (x20 == 0) goto L_2049A24;
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(x20, x21);
            goto L_20498B0;
            L_20499E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20499F0:
            return;
            L_2049A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049A20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049A24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2049A68;
            L_2049A68:
            if (x1 != 1) {
                x19 = x0;
                goto L_2049AA0;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20499F0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2049AA0:
            x20 = 0;
            goto L_2049AAC;
            L_2049AAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2049AC4;
            _Unwind_Resume(x19);
            L_2049AC4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2046968 Offset: 0x2046968
        private void ImportFactionIntel()
        {
            if ((*(0x3B0B611) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20469D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B611) = 1;
            L_20469D0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2046AC4;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_2046AC4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2046A24:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2046A94;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2046AB8;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2046ABC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_2046A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_2046A64:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2046A24;
            }
            if (MEM64(x24 + 0xB8) == 0) {
                x0 = t4;
                x2 = MEM64(x24 + 0xB8);
                goto L_2046A24;
            }
            if (x20 == 0) {
                x0 = t4;
                x2 = MEM64(x24 + 0xB8);
                goto L_2046AC0;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionIntel(this, MEM64(x20 + 0xA0), MEM64(x24 + 0xB8));
            goto L_2046A24;
            L_2046A94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2046AA0:
            return;
            L_2046AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046AC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2046AE4;
            L_2046AE4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2046B18;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2046AA0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2046B18:
            x20 = 0;
            goto L_2046B24;
            L_2046B24:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2046B3C;
            _Unwind_Resume(x19);
            L_2046B3C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204B724 Offset: 0x204B724
        private void ImportWorld()
        {
            if ((*(0x3B0B612) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_204B760;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld));
            *(0x3B0B612) = 1;
            x20 = 0x3b0b000;
            L_204B760:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportRandomEventsController(this);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionSpawner(this);
            if (this.savedGame == 0) goto L_204BCD0;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_204BCD0;
            if (MEM64(MEM64(this.savedGame + 0x70) + 0x28) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_204B878;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_204B7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_204B7A4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_204B7C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204B7C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204B7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204B7D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204B81C;
            }
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD4;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld)) {
                x1 = typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD4;
            }
            x1 = typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            L_204B81C:
            if (this.savedGame == 0) goto L_204BCD0;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_204BCD0;
            if (MEM64(MEM64(this.savedGame + 0x70) + 0x28) == 0) goto L_204BCD0;
            if (x20 == 0) goto L_204BCD0;
            MEM32(x20 + 0x1AC) = MEM32(MEM64(MEM64(this.savedGame + 0x70) + 0x28) + 0x10);
            if (MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x28) + 0x18) == 0) {
                x0 = this.engine;
                goto L_204B858;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x28) + 0x18) + 0x10);
                goto L_204B860;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x28) + 0x18) + 0x10);
            goto L_204BCD0;
            L_204B858:
            if (x0 == 0) {
                x1 = -1;
                goto L_204BCD0;
            }
            x1 = -1;
            L_204B860:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(x20 + 0x1B0) = t1;
            IL2CPP_WRITE_BARRIER((x20 + 0x1b0), t1);
            L_204B878:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_204B888;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_204B888:
            if (MEM8(x22 + 0x7FB) != 0) goto L_204B8A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204B8A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204B8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204B8B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t2;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t2;
                goto L_204BCD0;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_204BCD0;
            }
            MEM32(t2 + 0x20) = MEM32(MEM64(this.savedGame + 0x70) + 0x30);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204B90C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204B90C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204B920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204B920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t3;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t3;
                goto L_204BCD0;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_204BCD0;
            }
            MEM8(t3 + 0x25) = MEM8(MEM64(this.savedGame + 0x70) + 0x35);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204B974;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204B974:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204B988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204B988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t4 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t4;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t4;
                goto L_204BCD0;
            }
            if (t4 == 0) {
                x0 = t4;
                goto L_204BCD0;
            }
            MEM8(t4 + 0x24) = MEM8(MEM64(this.savedGame + 0x70) + 0x34);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204B9DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204B9DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204B9F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204B9F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t5 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t5;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t5;
                goto L_204BCD0;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_204BCD0;
            }
            MEM8(t5 + 0x19) = MEM8(MEM64(this.savedGame + 0x70) + 0x36);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204BA44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204BA44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204BA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204BA58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t6 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t6;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t6;
                goto L_204BCD0;
            }
            if (t6 == 0) {
                x0 = t6;
                goto L_204BCD0;
            }
            MEM32(t6 + 0x1C) = (MEM32(MEM64(this.savedGame + 0x70) + 0x38) >= 0 ? min(MEM32(MEM64(this.savedGame + 0x70) + 0x38), ?) : 0);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204BAC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204BAC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204BAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204BAD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t7 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t7;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t7;
                goto L_204BCD0;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_204BCD0;
            }
            MEM8(t7 + 0x27) = MEM8(MEM64(this.savedGame + 0x70) + 0x40);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204BB28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204BB28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204BB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204BB3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t8 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t8;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t8;
                goto L_204BCD0;
            }
            if (t8 == 0) {
                x0 = t8;
                goto L_204BCD0;
            }
            MEM8(t8 + 0x28) = MEM8(MEM64(this.savedGame + 0x70) + 0x41);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204BB90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204BB90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204BBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204BBA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t9 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t9;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t9;
                goto L_204BCD0;
            }
            if (t9 == 0) {
                x0 = t9;
                goto L_204BCD0;
            }
            MEM8(t9 + 0x29) = MEM8(MEM64(this.savedGame + 0x70) + 0x42);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204BBF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204BBF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204BC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204BC0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_204BCD0;
            }
            t10 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (this.savedGame == 0) {
                x0 = t10;
                goto L_204BCD0;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t10;
                goto L_204BCD0;
            }
            if (t10 == 0) {
                x0 = t10;
                goto L_204BCD0;
            }
            MEM8(t10 + 0x26) = MEM8(MEM64(this.savedGame + 0x70) + 0x43);
            if (MEM8(x22 + 0x7FB) != 0) goto L_204BC60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_204BC60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_204BC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_204BC74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_204BCD0;
            if (this.savedGame == 0) goto L_204BCD0;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_204BCD0;
            if (MEM64(this.savedGame + 0x10) == 0) goto L_204BCD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_204BCD0;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x5E) = ((MEM64(MEM64(this.savedGame + 0x10) + 0x80) + ?) <= ((int)(MEM32(MEM64(this.savedGame + 0x70) + 0x3C))) ? 1 : 0);
            return;
            L_204BCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204BCD4:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x2053258 Offset: 0x2053258
        private void ImportRandomEventsController()
        {
            if ((*(0x3B0B613) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_205328C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B613) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_205328C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_205329C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_205329C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20532BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20532BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20532D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20532D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053374;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188);
                goto L_2053374;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188));
            if (this.savedGame == 0) {
                x0 = t1;
                goto L_2053374;
            }
            if (MEM64(this.savedGame + 0x70) == 0) {
                x0 = t1;
                goto L_2053374;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2053374;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(MEM64(this.savedGame + 0x70) + 0x18));
            if (MEM8(x21 + 0x7FB) != 0) goto L_2053328;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2053328:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_205333C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_205333C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053374;
            if (this.savedGame == 0) goto L_2053374;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_2053374;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188) == 0) goto L_2053374;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188) + 0x20) = MEM64(MEM64(this.savedGame + 0x70) + 0x10);
            return;
            L_2053374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2053378 Offset: 0x2053378
        private void ImportFactionSpawner()
        {
            if ((*(0x3B0B614) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_2053458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTypeSpawnSetting>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTypeSpawnSetting>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTypeSpawnSetting>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionTypeSpawnSetting));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionTypeSpawnSetting>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WorldFactionSpawnSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT("FactionSpawnSettings" /* string literal */);
            *(0x3B0B614) = 1;
            x19 = 0x3b0b000;
            L_2053458:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2053C80;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_2053C80;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = MEM64(MEM64(this.savedGame + 0x70) + 0x20);
                x22 = (MEM64(MEM64(this.savedGame + 0x70) + 0x20) != 0 ? 1 : 0);
                goto L_2053494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(MEM64(this.savedGame + 0x70) + 0x20);
            x22 = (MEM64(MEM64(this.savedGame + 0x70) + 0x20) != 0 ? 1 : 0);
            L_2053494:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_20534B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_20534B4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20534C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20534C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2053C80;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_2053C80;
            }
            MEM8(t1 + 0x18) = x22;
            if (x21 == 0) goto L_2053C5C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2053500;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2053500:
            if (MEM8(x23 + 0x7FB) != 0) goto L_205351C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_205351C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053530:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (this.savedGame == 0) goto L_2053C80;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_2053C80;
            if (MEM64(MEM64(this.savedGame + 0x70) + 0x20) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_2053C80;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x20) = MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x10);
            if (MEM8(x23 + 0x7FB) != 0) goto L_2053580;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_2053580:
            if (MEM32(x0 + 0xE0) != 0) goto L_2053590;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2053590:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (this.savedGame == 0) goto L_2053C80;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_2053C80;
            if (MEM64(MEM64(this.savedGame + 0x70) + 0x20) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_2053C80;
            MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x28) = MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x18);
            if (MEM8(x23 + 0x7FB) != 0) goto L_20535E0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            L_20535E0:
            if (MEM32(x0 + 0xE0) != 0) goto L_20535F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_20535F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x28) >= 0) goto L_2053708;
            if (MEM32(x0 + 0xE0) != 0) goto L_205361C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_205361C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2053638;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2053638:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_205364C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_205364C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_2053678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            L_2053678:
            if (MEM32(x0 + 0xE0) != 0) goto L_2053688;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2053688:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            t2 = UnityEngine.Random.get_value();
            if (MEM8(x23 + 0x7FB) != 0) {
                f8 = t2;
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_20536C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f8 = t2;
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_20536C0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20536D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20536D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) == 0) goto L_2053C80;
            if (x21 == 0) goto L_2053C80;
            MEM64(x21 + 0x28) = (f9 + ((int)((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x24)))));
            L_2053708:
            if (this.savedGame == 0) goto L_2053C80;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_2053C80;
            if (MEM64(MEM64(this.savedGame + 0x70) + 0x20) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x20) == 0) goto L_2053C5C;
            if (MEM32(MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x20) + 0x18) < 1) goto L_2053C5C;
            if (MEM32(x0 + 0xE0) != 0) goto L_2053740;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2053740:
            if (MEM8(x23 + 0x7FB) != 0) goto L_205375C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_205375C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053770:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2053C80;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160);
                goto L_20537A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160);
            L_20537A0:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_20538D0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20537C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20537C4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20537E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20537E0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20537F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20537F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2053820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            L_2053820:
            if (MEM32(x0 + 0xE0) != 0) goto L_2053830;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2053830:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2053C80;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t4);
            if (x21 == 0) {
                x0 = t5;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WorldFactionSpawnSettings>()));
                goto L_2053C80;
            }
            MEM64(x21 + 0x160) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x160), t5);
            if (MEM8(x23 + 0x7FB) != 0) {
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WorldFactionSpawnSettings>()));
                goto L_205388C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WorldFactionSpawnSettings>()));
            L_205388C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20538A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20538A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160);
                goto L_2053C80;
            }
            UnityEngine.Object.set_name(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160), "FactionSpawnSettings" /* string literal */);
            L_20538D0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20538E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20538E0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20538FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20538FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053910:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) != 0) goto L_20539C8;
            if (MEM32(x0 + 0xE0) != 0) goto L_2053940;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2053940:
            if (MEM8(x23 + 0x7FB) != 0) goto L_205395C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_205395C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053970:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2053C80;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FactionTypeSpawnSetting>));
            if (x0 == 0) goto L_2053C80;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) {
                x22 = x0;
                goto L_2053C80;
            }
            MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18), x0);
            x0 = MEM64(x19);
            x22 = x0;
            L_20539C8:
            if (MEM32(x0 + 0xE0) != 0) goto L_20539D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20539D4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20539F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20539F0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053A04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) == 0) goto L_2053C80;
            MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18);
                goto L_2053A4C;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18));
            L_2053A4C:
            if (this.savedGame == 0) goto L_2053C80;
            if (MEM64(this.savedGame + 0x70) == 0) goto L_2053C80;
            if (MEM64(MEM64(this.savedGame + 0x70) + 0x20) == 0) goto L_2053C80;
            if (MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x20);
                goto L_2053C80;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(this.savedGame + 0x70) + 0x20) + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTypeSpawnSetting>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTypeSpawnSetting>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.FactionTypeSpawnSetting));
            x26 = &slot(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.Add()));
            x27 = 1;
            L_2053AB4:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2053BB4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2053AD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2053AD8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2053AEC;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x27;
            L_2053AEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053B00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2053C88;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) goto L_2053C8C;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_2053C90;
            Pixelfactor.IP.Engine.FactionTypeSpawnSetting.ctor(x0);
            if (x28 == 0) goto L_2053C94;
            MEM64(x0 + 0x10) = MEM64(x28 + 0x10);
            MEM8(x0 + 0x18) = MEM8(x28 + 0x18);
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) == 0) goto L_2053C98;
            MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x10) == 0) goto L_2053C9C;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x10) + 0x18)) {
                x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18);
                x21 = x0;
                x9 = MEM64(x26);
                goto L_2053B98;
            }
            MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18) = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x10) + MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x10) + MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18)) + 0x20), x0);
            goto L_2053AB4;
            L_2053B98:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_2053AB4;
            L_2053BB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2053BC0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2053BD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2053BD0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2053BEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2053BEC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2053C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2053C00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_2053C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            L_2053C2C:
            if (MEM32(x0 + 0xE0) != 0) goto L_2053C3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2053C3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2053C80;
            if (x20 == 0) goto L_2053C80;
            Pixelfactor.IP.Scenarios.FactionSpawner.CompileFactionTypeSettings(x20, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            L_2053C5C:
            return;
            L_2053C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2053CC8;
            L_2053CC8:
            if (x1 != 1) {
                x20 = x0;
                goto L_2053CFC;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2053BC0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_2053CFC:
            x21 = 0;
            goto L_2053D08;
            L_2053D08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2053D20;
            _Unwind_Resume(x20);
            L_2053D20:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2042C5C Offset: 0x2042C5C
        private void ImportPatrolPaths()
        {
            if ((*(0x3B0B615) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2042CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPath>.GetEnumerator()));
            *(0x3B0B615) = 1;
            L_2042CB0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_2042D28;
            if (MEM64(this.savedGame + 0x38) == 0) {
                x0 = MEM64(this.savedGame + 0x38);
                goto L_2042D28;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x38));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.Dispose()));
            L_2042CEC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2042D0C;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPatrolPath(this, 0);
            goto L_2042CEC;
            L_2042D0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2042D18:
            return;
            L_2042D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042D30:
            if (x1 != 1) {
                x20 = x0;
                goto L_2042D64;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2042D18;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_2042D64:
            x19 = 0;
            goto L_2042D70;
            L_2042D70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_2042D88;
            _Unwind_Resume(x20);
            L_2042D88:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2053D2C Offset: 0x2053D2C
        private void ImportPatrolPath(ModelSectorPatrolPath modelSectorPatrolPath)
        {
            if ((*(0x3B0B616) & 1) != 0) {
                x1 = modelSectorPatrolPath;
                x19 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AIPatrolPath>()));
                x20 = modelSectorPatrolPath;
                x21 = this;
                x22 = 0x3b0b000;
                goto L_2053DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AIPatrolPathNodeBehaviour>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AIPatrolPath>()));
            IL2CPP_RUNTIME_CLASS_INIT("AIPatrolPath" /* string literal */);
            *(0x3B0B616) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AIPatrolPath>()));
            x22 = 0x3b0b000;
            L_2053DB8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (modelSectorPatrolPath == 0) {
                x0 = t1;
                goto L_2053F54;
            }
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                goto L_2053F54;
            }
            MEM32(t1 + 0x38) = MEM32(modelSectorPatrolPath + 0x10);
            if (MEM64(modelSectorPatrolPath + 0x18) == 0) {
                x0 = this.engine;
                x19 = t1;
                goto L_2053DF4;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelSectorPatrolPath + 0x18) + 0x10);
                x19 = t1;
                goto L_2053DFC;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelSectorPatrolPath + 0x18) + 0x10);
            x19 = t1;
            goto L_2053F54;
            L_2053DF4:
            if (x0 == 0) {
                x1 = -1;
                goto L_2053F54;
            }
            x1 = -1;
            L_2053DFC:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x19 + 0x30) = t2;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t2);
            MEM8(x19 + 0x20) = MEM8(modelSectorPatrolPath + 0x20);
            UnityEngine.Object.set_name(x19, "AIPatrolPath" /* string literal */);
            if (MEM64(modelSectorPatrolPath + 0x28) == 0) {
                x0 = MEM64(modelSectorPatrolPath + 0x28);
                goto L_2053F54;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelSectorPatrolPath + 0x28));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.MoveNext()));
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AIPatrolPathNodeBehaviour>()));
            L_2053E78:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2053F14;
            }
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(x19);
            if (t5 == 0) {
                x0 = t5;
                goto L_2053F44;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            t7 = UnityEngine.Component.get_transform(x19);
            if (t6 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_2053F48;
            }
            UnityEngine.Transform.SetParent(t6, t7, 0);
            t8 = UnityEngine.Component.get_transform(t5);
            if (x25 == 0) {
                x0 = t8;
                goto L_2053F4C;
            }
            t9 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            if (t8 == 0) {
                x0 = t9;
                goto L_2053F50;
            }
            UnityEngine.Transform.set_localPosition(t8, 0);
            MEM32(t5 + 0x18) = MEM32(x25 + 0x1C);
            goto L_2053E78;
            L_2053F14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2053F20:
            Pixelfactor.IP.Engine.AIPatrolPath.Init(x19);
            return;
            L_2053F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053F48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2053F80;
            L_2053F80:
            if (x1 != 1) {
                x20 = x0;
                goto L_2053FB4;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_2053F20;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_2053FB4:
            x21 = 0;
            goto L_2053FC0;
            L_2053FC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2053FD8;
            _Unwind_Resume(x20);
            L_2053FD8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2053FE4 Offset: 0x2053FE4
        public void ImportFleetOrders(Fleet fleet, ModelFleet modelFleet)
        {
            if ((*(0x3B0B617) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x2 = modelFleet;
                x20 = fleet;
                x21 = modelFleet;
                goto L_20540D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Invalid Queued objective index {0} for Fleet {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Invalid Current fleet order index {0} for Fleet ID {1}" /* string literal */);
            *(0x3B0B617) = 1;
            L_20540D4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_20540F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_20540F4:
            t1 = UnityEngine.Object.op_Equality(fleet, 0);
            if ((t1 & 1) != 0) goto L_205477C;
            if (this.fleetOrderCache == 0) {
                x0 = t1;
                goto L_205476C;
            }
            MEM32(this.fleetOrderCache + 0x18) = 0;
            MEM32(this.fleetOrderCache + 0x1C) = (MEM32(this.fleetOrderCache + 0x1C) + 1);
            if (MEM32(this.fleetOrderCache + 0x18) < 1) {
                x0 = t1;
                x2 = MEM32(this.fleetOrderCache + 0x18);
                goto L_2054134;
            }
            System.Array.Clear(MEM64(this.fleetOrderCache + 0x10), 0, MEM32(this.fleetOrderCache + 0x18));
            L_2054134:
            if (modelFleet == 0) goto L_205476C;
            if (MEM64(modelFleet + 0x68) == 0) goto L_205476C;
            if (MEM64(MEM64(modelFleet + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(modelFleet + 0x68) + 0x10);
                goto L_205476C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(modelFleet + 0x68) + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(typeof(UnityEngine.Vector3));
            x25 = 0x3b06000;
            x26 = 1;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            x28 = &slot(typeof(int));
            L_2054194:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20542D4;
            }
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetOrder(this, local_18, fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t4;
                goto L_20541D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t4;
            L_20541D0:
            t5 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t5 & 1) != 0) goto L_20546D8;
            if (x23 == 0) {
                x0 = t5;
                goto L_20546F4;
            }
            t6 = UnityEngine.Component.get_transform(x23);
            if (fleet == 0) {
                x0 = t6;
                goto L_20546F8;
            }
            t7 = UnityEngine.Component.get_transform(fleet);
            if (t6 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_20546FC;
            }
            UnityEngine.Transform.SetParent(t6, t7);
            t8 = UnityEngine.Component.get_transform(x23);
            if (MEM8(x25 + 0x66F) != 0) {
                x0 = t8;
                x24 = t8;
                goto L_2054240;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x25 + 0x66F) = x26;
            x24 = t8;
            L_2054240:
            if (x24 == 0) goto L_2054700;
            UnityEngine.Transform.set_localPosition(x24, 0);
            if (this.fleetOrderCache == 0) {
                x0 = this.fleetOrderCache;
                goto L_2054704;
            }
            MEM32(this.fleetOrderCache + 0x1C) = (MEM32(this.fleetOrderCache + 0x1C) + 1);
            if (MEM64(this.fleetOrderCache + 0x10) == 0) {
                x0 = this.fleetOrderCache;
                goto L_2054708;
            }
            if (MEM64(this.fleetOrderCache + 0x18) >= MEM32(MEM64(this.fleetOrderCache + 0x10) + 0x18)) {
                x0 = this.fleetOrderCache;
                x9 = local_b0;
                goto L_20542B0;
            }
            MEM32(this.fleetOrderCache + 0x18) = (MEM64(this.fleetOrderCache + 0x18) + 1);
            MEM64((MEM64(this.fleetOrderCache + 0x10) + MEM64(this.fleetOrderCache + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(this.fleetOrderCache + 0x10) + MEM64(this.fleetOrderCache + 0x18)) + 0x20), x23);
            goto L_20542C4;
            L_20542B0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_20542C4:
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.Init(x23);
            goto L_2054194;
            L_20542D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(modelFleet + 0x68) == 0) goto L_205476C;
            if (MEM64(MEM64(modelFleet + 0x68) + 0x18) == 0) {
                x0 = MEM64(MEM64(modelFleet + 0x68) + 0x18);
                goto L_205476C;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(modelFleet + 0x68) + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot(typeof(object[]));
            x26 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            L_2054334:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20544D4;
            }
            if (MEM64(modelFleet + 0x68) == 0) {
                x0 = t10;
                goto L_20546D0;
            }
            if (MEM64(MEM64(modelFleet + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(modelFleet + 0x68) + 0x10);
                goto L_20546D4;
            }
            t11 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(modelFleet + 0x68) + 0x10), local_18);
            if (((t11 >> 31) & 1) != 0) {
                x23 = t11;
                goto L_20543E4;
            }
            if (this.fleetOrderCache == 0) {
                x0 = t11;
                goto L_205471C;
            }
            if (t11 >= MEM32(this.fleetOrderCache + 0x18)) {
                x23 = t11;
                goto L_20543E4;
            }
            if (fleet == 0) {
                x0 = t11;
                goto L_2054770;
            }
            t12 = System.Collections.Generic.List<object>.get_Item(this.fleetOrderCache, t11);
            if (MEM64(fleet + 0x180) == 0) {
                x0 = t12;
                x1 = t12;
                goto L_2054774;
            }
            MEM32(MEM64(fleet + 0x180) + 0x1C) = (MEM32(MEM64(fleet + 0x180) + 0x1C) + 1);
            if (MEM64(MEM64(fleet + 0x180) + 0x10) == 0) {
                x0 = t12;
                x1 = t12;
                goto L_2054778;
            }
            if (MEM64(MEM64(fleet + 0x180) + 0x18) >= MEM32(MEM64(MEM64(fleet + 0x180) + 0x10) + 0x18)) {
                x1 = t12;
                x22 = MEM64(fleet + 0x180);
                x9 = local_b0;
                goto L_20544BC;
            }
            MEM32(MEM64(fleet + 0x180) + 0x18) = (MEM64(MEM64(fleet + 0x180) + 0x18) + 1);
            MEM64((MEM64(MEM64(fleet + 0x180) + 0x10) + MEM64(MEM64(fleet + 0x180) + 0x18)) + 0x20) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(fleet + 0x180) + 0x10) + MEM64(MEM64(fleet + 0x180) + 0x18)) + 0x20), t12);
            x22 = MEM64(fleet + 0x180);
            goto L_2054334;
            L_20543E4:
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            local_8 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) {
                x22 = x0;
                goto L_205470C;
            }
            if (x0 == 0) {
                x22 = x0;
                x23 = x0;
                goto L_2054424;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2054760;
            x22 = x0;
            x23 = x0;
            L_2054424:
            if (MEM32(x22 + 0x18) == 0) goto L_2054710;
            MEM64(x22 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x23);
            if (fleet == 0) goto L_2054714;
            local_4 = MEM32(fleet + 0x198);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) {
                x23 = x0;
                goto L_2054470;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2054754;
            x23 = x0;
            L_2054470:
            if (MEM32(x22 + 0x18) <= 1) goto L_2054718;
            MEM64(x22 + 0x28) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_205449C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_205449C:
            UnityEngine.Debug.LogErrorFormat(fleet, "Invalid Queued objective index {0} for Fleet {1}" /* string literal */, x22);
            goto L_2054334;
            L_20544BC:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            goto L_2054334;
            L_20544D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20544E8:
            if (MEM64(modelFleet + 0x68) == 0) goto L_205476C;
            if (MEM64(MEM64(modelFleet + 0x68) + 0x20) == 0) goto L_2054684;
            if (MEM64(MEM64(modelFleet + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(modelFleet + 0x68) + 0x10);
                goto L_205476C;
            }
            t13 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(modelFleet + 0x68) + 0x10), MEM64(MEM64(MEM64(modelFleet + 0x68) + 0x20) + 0x20));
            if (((t13 >> 31) & 1) != 0) {
                x22 = t13;
                goto L_20545B0;
            }
            if (this.fleetOrderCache == 0) {
                x0 = this.fleetOrderCache;
                goto L_205476C;
            }
            if (t13 >= MEM32(this.fleetOrderCache + 0x18)) {
                x22 = t13;
                goto L_20545B0;
            }
            t14 = System.Collections.Generic.List<object>.get_Item(this.fleetOrderCache, t13);
            if (MEM64(modelFleet + 0x68) == 0) {
                x0 = t14;
                goto L_205476C;
            }
            t15 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportActiveFleetOrder(this, fleet, t14, MEM64(MEM64(modelFleet + 0x68) + 0x20));
            if (fleet == 0) {
                x0 = t15;
                goto L_205476C;
            }
            Pixelfactor.IP.Engine.Fleet.set_ActiveOrder(fleet, t15);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x110);
                goto L_2054588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x110);
            L_2054588:
            t16 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_2054684;
            }
            if (MEM64(fleet + 0x110) == 0) {
                x0 = MEM64(fleet + 0x110);
                goto L_205476C;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(MEM64(fleet + 0x110));
            goto L_2054684;
            L_20545B0:
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) {
                x21 = x0;
                goto L_205476C;
            }
            if (x0 == 0) {
                x21 = x0;
                x22 = x0;
                goto L_20545F0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) {
                x21 = x0;
                goto L_20547CC;
            }
            x21 = x0;
            x22 = x0;
            L_20545F0:
            if (MEM32(x21 + 0x18) == 0) goto L_20547C8;
            MEM64(x21 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
            if (fleet == 0) goto L_205476C;
            local_4 = MEM32(fleet + 0x198);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) {
                x22 = x0;
                goto L_205463C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_20547CC;
            x22 = x0;
            L_205463C:
            if (MEM32(x21 + 0x18) <= 1) goto L_20547C8;
            MEM64(x21 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2054668;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2054668:
            UnityEngine.Debug.LogErrorFormat(fleet, "Invalid Current fleet order index {0} for Fleet ID {1}" /* string literal */, x21);
            L_2054684:
            if (this.fleetOrderCache == 0) goto L_205476C;
            MEM32(this.fleetOrderCache + 0x18) = 0;
            MEM32(this.fleetOrderCache + 0x1C) = (MEM32(this.fleetOrderCache + 0x1C) + 1);
            if (MEM32(this.fleetOrderCache + 0x18) < 1) goto L_20546B0;
            System.Array.Clear(MEM64(this.fleetOrderCache + 0x10), 0, MEM32(this.fleetOrderCache + 0x18));
            L_20546B0:
            return;
            L_20546D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20546D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20546D8:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x22 = x0;
                goto L_2054720;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x0;
            L_20546F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20546F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20546FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205470C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054710:
            il2cpp_helper_0xB0EBC8(x0);
            L_2054714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054718:
            il2cpp_helper_0xB0EBC8(x0);
            L_205471C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054720:
            il2cpp_helper_0xB0E95C("Failed to read fleet order" /* string literal */);
            System.Exception.ctor(x22, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetOrders()));
            il2cpp_helper_0xB0EA70(x22);
            L_2054754:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_2054760:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_205476C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2054778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205477C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentNullException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("fleet" /* string literal */);
            System.ArgumentNullException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetOrders()));
            il2cpp_helper_0xB0EA70(x0);
            x19 = x0;
            L_20547C8:
            il2cpp_helper_0xB0EBC8(x0);
            L_20547CC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2054848;
            L_2054848:
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot(typeof(object[]));
            x26 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            goto L_20548DC;
            L_20548DC:
            if (x1 != 1) {
                x2 = x0;
                goto L_205491C;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t17) == 0) goto L_20544E8;
            il2cpp_helper_0xAF5570(MEM64(t17));
            L_205491C:
            x19 = x2;
            x22 = 0;
            goto L_205492C;
            L_205492C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_205494C;
            _Unwind_Resume(x19);
            L_205494C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2054958 Offset: 0x2054958
        public FleetOrder ImportFleetOrder(ModelFleetOrder modelFleetOrder, Fleet fleet)
        {
            if ((*(0x3B0B618) & 1) != 0) {
                x0 = this;
                x1 = modelFleetOrder;
                x19 = 0x3b0b000;
                x2 = fleet;
                x20 = modelFleetOrder;
                x21 = this;
                x22 = fleet;
                goto L_2054D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.CollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.DockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPatrolPathNode>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPatrolPathNode>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPatrolPathNode>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPatrolPathNode>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairAtNearestStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT("Could not read fleet order of type: {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unable to read data for fleet order of type {0}. Does it have any data" /* string literal */);
            *(0x3B0B618) = 1;
            x19 = 0x3b0b000;
            L_2054D6C:
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelFleetOrder == 0) goto L_205667C;
            t1 = INDIRECT_CALL(MEM64(MEM64(modelFleetOrder) + 0x178))(modelFleetOrder, MEM64(MEM64(modelFleetOrder) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities) + 0xE0) != 0) {
                x23 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2054DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            x23 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2054DC4:
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CreateFleetOrderFromType(x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t2;
                goto L_2054DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t2;
            L_2054DE8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x28 = &slot(typeof(UnityEngine.Debug));
                goto L_2054E8C;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_205667C;
            }
            MEM32(x19 + 0x50) = MEM32(modelFleetOrder + 0x18);
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.Init(x19);
            MEM32(x19 + 0x38) = MEM32(modelFleetOrder + 0x1C);
            MEM8(x19 + 0x34) = MEM8(modelFleetOrder + 0x20);
            MEM64(x19 + 0x48) = MEM64(modelFleetOrder + 0x24);
            MEM8(x19 + 0x28) = MEM8(modelFleetOrder + 0x2C);
            MEM64(x19 + 0x2C) = MEM64(modelFleetOrder + 0x30);
            MEM32(x19 + 0x24) = MEM32(modelFleetOrder + 0x14);
            MEM8(x19 + 0x18) = MEM8(modelFleetOrder + 0x38);
            if (MEM32(modelFleetOrder + 0x10) < 1) {
                x0 = x19;
                x28 = &slot(typeof(UnityEngine.Debug));
                goto L_2054EE4;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Credits(x19, MEM32(modelFleetOrder + 0x10));
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SetAsRestrictedCreditsSpend(x19, fleet);
            x28 = &slot(typeof(UnityEngine.Debug));
            goto L_2054EF8;
            L_2054E8C:
            local_8 = x23;
            il2cpp_helper_0xB0EA88(local_b0);
            t4 = System.String.Format("Could not read fleet order of type: {0}" /* string literal */, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x19 = t4;
                goto L_2054ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x19 = t4;
            L_2054ED0:
            UnityEngine.Debug.LogError(x19);
            x19 = 0;
            goto L_2056650;
            L_2054EE4:
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Credits(x0, 0);
            MEM8(x19 + 0x20) = 1;
            L_2054EF8:
            t5 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x198))(x19, MEM64(MEM64(x19) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if ((t5 - 1) > 0x25) goto L_2056168;
            goto (0x2054f54 + MEM16(0x2b43e06[(t5 - 1)])); // indirect jump / switch
            L_2056168:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t6 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x198))(x19, MEM64(MEM64(x19) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_8 = t6;
            il2cpp_helper_0xB0EA88(local_b0);
            if (x0 == 0) {
                x20 = x0;
                goto L_205667C;
            }
            if (x0 == 0) {
                x20 = x0;
                x21 = x0;
                goto L_20561C4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) {
                x20 = x0;
                goto L_205650C;
            }
            x20 = x0;
            x21 = x0;
            L_20561C4:
            if (MEM32(x20 + 0x18) == 0) goto L_2056508;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = &slot("Unable to read data for fleet order of type {0}. Does it have any data" /* string literal */);
                goto L_20561F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = &slot("Unable to read data for fleet order of type {0}. Does it have any data" /* string literal */);
            L_20561F4:
            UnityEngine.Debug.LogErrorFormat(MEM64(x22), x20);
            goto L_2056650;
            L_2056214:
            MEM8(x19 + 0x78) = MEM8(x20 + 0x60);
            goto L_2056650;
            L_205623C:
            MEM8(x19 + 0x5C) = MEM8(x20 + 0x50);
            goto L_2056650;
            L_2056508:
            il2cpp_helper_0xB0EBC8(x0);
            L_205650C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_2056714;
            L_2056650:
            return x19;
            L_205667C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x19);
            il2cpp_helper_0xB0EE7C(x20);
            x23 = 0;
            goto L_20566A4;
            L_20566A4:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x50));
            if (x23 == 0) goto L_2056764;
            il2cpp_helper_0xAF5570(x23);
            if (x1 != 1) {
                x22 = x0;
                goto L_20566EC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x50));
            if (MEM64(t7) == 0) goto L_2056214;
            x21 = MEM64(t7);
            x22 = x0;
            goto L_2056740;
            L_20566EC:
            x21 = 0;
            goto L_20566F8;
            L_20566F8:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x50));
            if (x21 == 0) goto L_2056764;
            il2cpp_helper_0xAF5570(x21);
            L_2056714:
            if (x1 != 1) {
                x22 = x0;
                goto L_2056748;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (MEM64(t9) == 0) goto L_205623C;
            x21 = MEM64(t9);
            x22 = x0;
            L_2056740:
            il2cpp_helper_0xAF5570(x21);
            L_2056748:
            x21 = 0;
            goto L_2056754;
            L_2056754:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x21 != 0) goto L_205676C;
            L_2056764:
            _Unwind_Resume(x22);
            L_205676C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2057B84 Offset: 0x2057B84
        private CustomUnitVariant GetCustomUnitVariant(ModelCustomUnitVariant modelCustomUnitVariant, UnitType expectedUnitType)
        {
            if ((*(0x3B0B619) & 1) != 0) {
                x1 = modelCustomUnitVariant;
                x2 = expectedUnitType;
                x20 = expectedUnitType;
                x23 = modelCustomUnitVariant;
                goto L_2057CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantBayMod>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantCargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantBayMod>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantCargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantBayMod>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantCargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown custom variant unit class id: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Imported custom variant is not valid" /* string literal */);
            *(0x3B0B619) = 1;
            L_2057CA0:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (modelCustomUnitVariant == 0) goto L_205818C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2057CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2057CCC:
            if (*(0x3B067FB) != 0) {
                x28 = 0x3b06000;
                goto L_2057CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x28 = 0x3b06000;
            L_2057CEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2057D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2057D00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20581C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(modelCustomUnitVariant + 0x20));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t1;
                goto L_2057D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t1;
            L_2057D38:
            t2 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t2 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_2057DB8;
            }
            local_18 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            local_20 = -1;
            local_28 = MEM32(modelCustomUnitVariant + 0x20);
            t3 = System.Enum.ToString((sp + 0x18));
            t4 = System.String.Concat("Unknown custom variant unit class id: " /* string literal */, t3);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t4;
                goto L_2057DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t4;
            L_2057DB0:
            x0 = x19;
            goto L_2058184;
            L_2057DB8:
            local_14 = expectedUnitType;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            if (x0 == 0) goto L_20581C8;
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(modelCustomUnitVariant + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(modelCustomUnitVariant + 0x10));
            MEM64(x0 + 0x18) = MEM64(modelCustomUnitVariant + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(modelCustomUnitVariant + 0x18));
            MEM64(x0 + 0x20) = x24;
            local_8 = (x0 + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x24);
            if (MEM64(modelCustomUnitVariant + 0x28) == 0) {
                x20 = x0;
                goto L_2057FA0;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelCustomUnitVariant + 0x28));
            local_50 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            local_60 = MEM32(modelCustomUnitVariant + 0x20);
            x0 = t5;
            x20 = x0;
            x21 = &slot(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantBayMod>.MoveNext()));
            L_2057E4C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2057F84;
            }
            if (x19 == 0) {
                x0 = t6;
                goto L_2057E4C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2057E74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2057E74:
            if (MEM8(x28 + 0x7FB) != 0) goto L_2057E8C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x7FB) = 1;
            L_2057E8C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2057EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2057EA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20581B8;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetComponentClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(x19 + 0x14));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x26 = t7;
                goto L_2057ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x26 = t7;
            L_2057ECC:
            t8 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2057E4C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            if (x0 == 0) goto L_20581BC;
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod.ctor(x0);
            MEM64(x0 + 0x18) = x26;
            MEM32((x0 + 0x18) - 0x8) = MEM32(x19 + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x26);
            if (MEM64(x20 + 0x28) == 0) goto L_20581C0;
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) goto L_20581C4;
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x24 = MEM64(x20 + 0x28);
                x25 = x0;
                x9 = MEM64(x21);
                goto L_2057F68;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_2057E4C;
            L_2057F68:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_2057E4C;
            L_2057F84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            x21 = &slot(typeof(UnityEngine.Debug));
            L_2057FA0:
            if (MEM64(modelCustomUnitVariant + 0x30) == 0) goto L_205813C;
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelCustomUnitVariant + 0x30));
            local_30 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            local_40 = MEM32(modelCustomUnitVariant + 0x20);
            x0 = t9;
            x19 = &slot(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            x21 = 1;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelCustomUnitVariantCargoBayItem>.MoveNext()));
            L_2057FE0:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2058120;
            }
            if (x27 == 0) {
                x0 = t10;
                goto L_2057FE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2058008;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2058008:
            if (MEM8(x28 + 0x7FB) != 0) goto L_205801C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x7FB) = x21;
            L_205801C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2058030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2058030:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20581B4;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(x27 + 0x10));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = t11;
                goto L_205805C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = t11;
            L_205805C:
            t12 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2057FE0;
            }
            if (MEM32(x27 + 0x14) < 1) {
                x0 = t12;
                goto L_2057FE0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_20581CC;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x23);
            MEM32(x0 + 0x18) = MEM32(x27 + 0x14);
            if (MEM64(x20 + 0x30) == 0) goto L_20581D0;
            MEM32(MEM64(x20 + 0x30) + 0x1C) = (MEM32(MEM64(x20 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x30) + 0x10) == 0) goto L_20581D4;
            if (MEM64(MEM64(x20 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x30) + 0x10) + 0x18)) {
                x24 = MEM64(x20 + 0x30);
                x25 = x0;
                x9 = MEM64(x19);
                goto L_2058104;
            }
            MEM32(MEM64(x20 + 0x30) + 0x18) = (MEM64(MEM64(x20 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x30) + 0x10) + MEM64(MEM64(x20 + 0x30) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x30) + 0x10) + MEM64(MEM64(x20 + 0x30) + 0x18)) + 0x20), x0);
            goto L_2057FE0;
            L_2058104:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_2057FE0;
            L_2058120:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            x21 = &slot(typeof(UnityEngine.Debug));
            L_205813C:
            t13 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.IsValid(x20);
            if ((t13 & 1) == 0) goto L_2058168;
            if (MEM64((x0 + 0x20)) == 0) {
                x0 = t13;
                goto L_20581C8;
            }
            if (MEM32(MEM64((x0 + 0x20)) + 0xE0) == expectedUnitType) goto L_2058190;
            L_2058168:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("Imported custom variant is not valid" /* string literal */);
                goto L_2058180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = &slot("Imported custom variant is not valid" /* string literal */);
            L_2058180:
            x0 = MEM64(x19);
            L_2058184:
            UnityEngine.Debug.LogError(x0);
            L_205818C:
            x20 = 0;
            L_2058190:
            return x20;
            L_20581B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20581D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205829C;
            L_205829C:
            if (x1 != 1) {
                x24 = x0;
                goto L_20582E0;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t14) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_205813C;
            }
            il2cpp_helper_0xAF5570(MEM64(t14));
            x24 = x0;
            L_20582E0:
            x22 = 0;
            goto L_20582EC;
            L_20582EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 != 0) goto L_205830C;
            _Unwind_Resume(x24);
            L_205830C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20579A8 Offset: 0x20579A8
        public AITradeRoute ImportTradeRoute(ModelCustomTradeRoute modelCustomTradeRoute)
        {
            if ((*(0x3B0B61A) & 1) != 0) {
                x1 = modelCustomTradeRoute;
                x19 = modelCustomTradeRoute;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
                goto L_20579F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B61A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            L_20579F0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2057AB8;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute.ctor(x0);
            if (modelCustomTradeRoute == 0) goto L_2057AB8;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2057AB8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(this.engine, MEM32(modelCustomTradeRoute + 0x10));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetCargoTraderFromUnit(this, MEM64(modelCustomTradeRoute + 0x18));
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetCargoTraderFromUnit(this, MEM64(modelCustomTradeRoute + 0x20));
            MEM64(x0 + 0x28) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t3);
            MEM32((x0 + 0x28) - 0x10) = MEM32(modelCustomTradeRoute + 0x28);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64((x0 + 0x20));
                x20 = x0;
                goto L_2057A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64((x0 + 0x20));
            x20 = x0;
            L_2057A94:
            UnityEngine.Object.op_Equality(x19, 0);
            return x20;
            L_2057AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2057ABC Offset: 0x2057ABC
        public CargoTrader GetCargoTraderFromUnit(ModelUnit modelUnit)
        {
            if ((*(0x3B0B61B) & 1) != 0) {
                x19 = modelUnit;
                x20 = this;
                goto L_2057AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B61B) = 1;
            L_2057AF8:
            if (modelUnit == 0) {
                x0 = this.engine;
                goto L_2057B0C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(modelUnit + 0x10);
                goto L_2057B14;
            }
            x0 = this.engine;
            x1 = MEM32(modelUnit + 0x10);
            goto L_2057B80;
            L_2057B0C:
            if (x0 == 0) {
                x1 = -1;
                goto L_2057B80;
            }
            x1 = -1;
            L_2057B14:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_2057B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_2057B3C:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2057B60;
            }
            return 0;
            L_2057B60:
            if (x19 == 0) goto L_2057B80;
            return UnityEngine.Component.GetComponent<object>(x19); // tail call
            L_2057B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2042D94 Offset: 0x2042D94
        public void ImportFactionRelations()
        {
            if ((*(0x3B0B61C) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_2042E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<object>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("EngineIO: Cannot apply attitude to non-existant faction" /* string literal */);
            *(0x3B0B61C) = 1;
            x20 = 0x3b0b000;
            L_2042E88:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2043380;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_2043380;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t1;
            x23 = 0;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.MoveNext()));
            L_2042EFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20432F0;
            }
            if (x24 == 0) {
                x0 = this.engine;
                goto L_2042F24;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(x24 + 0x10);
                goto L_2042F2C;
            }
            x0 = this.engine;
            x1 = MEM32(x24 + 0x10);
            goto L_204337C;
            L_2042F24:
            if (x0 == 0) {
                x1 = -1;
                goto L_204337C;
            }
            x1 = -1;
            L_2042F2C:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t3;
                goto L_2042F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t3;
            L_2042F48:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2042EFC;
            }
            if (x24 == 0) {
                x0 = t4;
                goto L_204338C;
            }
            if (MEM64(x24 + 0xC0) == 0) {
                x0 = t4;
                goto L_2043390;
            }
            if (MEM64(MEM64(x24 + 0xC0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0xC0) + 0x10);
                goto L_2043394;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x24 + 0xC0) + 0x10));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t5;
            L_2042F94:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2043100;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_2043214;
            }
            if (MEM64(x22 + 0x10) == 0) {
                x0 = this.engine;
                x25 = (MEM64(x22 + 0x10) == 0 ? x25 : MEM64(x22 + 0x10));
                goto L_2042FD0;
            }
            if ((MEM64(x22 + 0x10) == 0 ? x25 : MEM64(x22 + 0x10)) == 0) {
                x0 = this.engine;
                goto L_2043234;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x22 + 0x10) == 0 ? x25 : MEM64(x22 + 0x10)) + 0x10);
                x25 = (MEM64(x22 + 0x10) == 0 ? x25 : MEM64(x22 + 0x10));
                goto L_2042FD8;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x22 + 0x10) == 0 ? x25 : MEM64(x22 + 0x10)) + 0x10);
            goto L_204321C;
            L_2042FD0:
            if (x0 == 0) {
                x1 = -1;
                goto L_204321C;
            }
            x1 = -1;
            L_2042FD8:
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t7;
                goto L_2042FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t7;
            L_2042FF4:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_2043068;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2043018;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2043018:
            t9 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t9 & 1) == 0) goto L_2043068;
            if (x20 == 0) {
                x0 = t9;
                goto L_2043254;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x20, x21);
            if (t10 == 0) {
                x0 = t10;
                goto L_2042F94;
            }
            MEM8(t10 + 0x20) = MEM8(x22 + 0x18);
            MEM8(t10 + 0x21) = MEM8(x22 + 0x19);
            MEM32(t10 + 0x18) = MEM32(x22 + 0x1C);
            MEM64(t10 + 0x10) = MEM64(x22 + 0x20);
            x0 = t10;
            goto L_2042F94;
            L_2043068:
            if (MEM64(methodof(System.Array.Empty<object>()) + 0x38) != 0) {
                x21 = methodof(System.Array.Empty<object>());
                x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
                goto L_2043088;
            }
            il2cpp_helper_0xAFFFA8(methodof(System.Array.Empty<object>()));
            x21 = methodof(System.Array.Empty<object>());
            x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
            L_2043088:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_2043098;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_2043098:
            if (MEM32(x0 + 0xE0) != 0) goto L_20430A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20430A4:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                goto L_20430B8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_20430B8:
            t11 = System.String.Format("EngineIO: Cannot apply attitude to non-existant faction" /* string literal */, MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t11;
                goto L_20430F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t11;
            L_20430F0:
            UnityEngine.Debug.LogWarning(x21);
            goto L_2042F94;
            L_2043100:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (0 != 0) {
                x22 = 0;
                goto L_2043384;
            }
            if (11 == 11) {
                x22 = 0;
                goto L_204312C;
            }
            if (11 != 0) goto L_20432F0;
            x22 = 0;
            L_204312C:
            if (MEM64(x24 + 0xC8) == 0) {
                x0 = MEM64(x24 + 0xC8);
                goto L_2043398;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0xC8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t12;
            L_2043158:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20431F4;
            }
            if (x22 == 0) {
                x0 = t13;
                goto L_2043224;
            }
            if (MEM64(x22 + 0x10) == 0) {
                x0 = this.engine;
                x23 = (MEM64(x22 + 0x10) == 0 ? x23 : MEM64(x22 + 0x10));
                goto L_2043194;
            }
            if ((MEM64(x22 + 0x10) == 0 ? x23 : MEM64(x22 + 0x10)) == 0) {
                x0 = this.engine;
                goto L_204323C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x22 + 0x10) == 0 ? x23 : MEM64(x22 + 0x10)) + 0x10);
                x23 = (MEM64(x22 + 0x10) == 0 ? x23 : MEM64(x22 + 0x10));
                goto L_204319C;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x22 + 0x10) == 0 ? x23 : MEM64(x22 + 0x10)) + 0x10);
            goto L_204322C;
            L_2043194:
            if (x0 == 0) {
                x1 = -1;
                goto L_204322C;
            }
            x1 = -1;
            L_204319C:
            t14 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t14;
                goto L_20431B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t14;
            L_20431B8:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_2043158;
            }
            if (x20 == 0) {
                x0 = t15;
                goto L_2043244;
            }
            t16 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateRecentDamageItem(x20, x21);
            if (t16 == 0) {
                x0 = t16;
                goto L_204324C;
            }
            Pixelfactor.IP.Engine.Factions.FactionRecentDamage.set_RecentDamageReceived(t16, 0);
            goto L_2043158;
            L_20431F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_2042EFC;
            }
            x20 = 0;
            goto L_204339C;
            L_2043214:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_204321C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_2043224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_204322C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_2043234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_204323C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_2043244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_204324C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_2043254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2043380;
            L_20432F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_2043304:
            return;
            L_204337C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043384:
            il2cpp_helper_0xAF5570(x22);
            L_204338C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2043398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204339C:
            il2cpp_helper_0xAF5570(x20);
            goto L_20433F4;
            L_20433F4:
            if (x1 != 1) {
                x21 = x0;
                goto L_2043430;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t17) == 0) goto L_2043304;
            il2cpp_helper_0xAF5570(MEM64(t17));
            x21 = x0;
            L_2043430:
            x19 = 0;
            goto L_204343C;
            L_204343C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 != 0) goto L_204345C;
            _Unwind_Resume(x21);
            L_204345C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204B520 Offset: 0x204B520
        private void ImportHudData()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_204B570;
            }
            if (this.savedGame == 0) {
                x0 = this.engine;
                goto L_204B570;
            }
            if (MEM64(this.savedGame + 0x68) == 0) {
                x0 = this.engine;
                x19 = MEM64(this.engine + 0x480);
                goto L_204B54C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(this.savedGame + 0x68) + 0x10);
            x19 = MEM64(this.engine + 0x480);
            goto L_204B550;
            L_204B54C:
            x1 = -1;
            L_204B550:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (x19 == 0) {
                x0 = t1;
                goto L_204B570;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(x19, t1); // tail call
            return;
            L_204B570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204A9BC Offset: 0x204A9BC
        private void ImportGamePlayer(GamePlayer gamePlayer, ModelPlayer modelPlayer)
        {
            if ((*(0x3B0B61D) & 1) != 0) {
                x0 = this;
                x1 = gamePlayer;
                x19 = gamePlayer;
                x2 = modelPlayer;
                x20 = this;
                x21 = 0x3b0b000;
                x22 = modelPlayer;
                goto L_204AB0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Nullable<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("GamePlayer.LoadBinary: Attempting to activate guidance on completed mission. MissionId: {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("GamePlayer.LoadBinary: MissionId: {0} is invalid" /* string literal */);
            *(0x3B0B61D) = 1;
            x21 = 0x3b0b000;
            L_204AB0C:
            local_88 = 0;
            local_90 = 0;
            local_80 = 0;
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            if (modelPlayer == 0) goto L_204B120;
            local_8 = modelPlayer;
            if (MEM64(modelPlayer + 0x10) == 0) {
                x0 = MEM64(modelPlayer + 0x10);
                goto L_204B120;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelPlayer + 0x10));
            local_80 = local_c0;
            local_90 = local_d0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Add()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.Add()));
            L_204AB9C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204AC14;
            }
            if (local_d0 == 0) {
                x0 = this.engine;
                goto L_204ABC4;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_d0 + 0x10);
                goto L_204ABCC;
            }
            x0 = this.engine;
            x1 = MEM32(local_d0 + 0x10);
            goto L_204B0F0;
            L_204ABC4:
            if (x0 == 0) {
                x1 = -1;
                goto L_204B0F0;
            }
            x1 = -1;
            L_204ABCC:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = t3;
                goto L_204ABE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = t3;
            L_204ABE8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_204AB9C;
            }
            if (gamePlayer == 0) {
                x0 = t4;
                goto L_204B11C;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.RegisterUnitVisited(gamePlayer, x22);
            x0 = t5;
            goto L_204AB9C;
            L_204AC14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            L_204AC28:
            if (MEM64(modelPlayer + 0x18) == 0) {
                x0 = MEM64(modelPlayer + 0x18);
                goto L_204B120;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelPlayer + 0x18));
            local_60 = local_c0;
            local_70 = local_d0;
            x0 = t6;
            L_204AC58:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_204AD1C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_204B0F8;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerActiveMessage(this, x0, x23);
            if (gamePlayer == 0) goto L_204B0FC;
            if (MEM64(gamePlayer + 0x40) == 0) {
                x0 = MEM64(gamePlayer + 0x40);
                goto L_204B100;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(MEM64(gamePlayer + 0x40), MEM32(x0 + 0x98), x0);
            if (MEM64(gamePlayer + 0x38) == 0) {
                x0 = MEM64(gamePlayer + 0x38);
                goto L_204B104;
            }
            MEM32(MEM64(gamePlayer + 0x38) + 0x1C) = (MEM32(MEM64(gamePlayer + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(gamePlayer + 0x38) + 0x10) == 0) {
                x0 = MEM64(gamePlayer + 0x38);
                goto L_204B0F4;
            }
            if (MEM64(MEM64(gamePlayer + 0x38) + 0x18) >= MEM32(MEM64(MEM64(gamePlayer + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(gamePlayer + 0x38);
                x22 = x0;
                x9 = MEM64(x21);
                goto L_204AD04;
            }
            MEM32(MEM64(gamePlayer + 0x38) + 0x18) = (MEM64(MEM64(gamePlayer + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(gamePlayer + 0x38) + 0x10) + MEM64(MEM64(gamePlayer + 0x38) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(gamePlayer + 0x38) + 0x10) + MEM64(MEM64(gamePlayer + 0x38) + 0x18)) + 0x20), x0);
            goto L_204AC58;
            L_204AD04:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_204AC58;
            L_204AD1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_204AD30:
            if (MEM64(modelPlayer + 0x20) == 0) {
                x0 = MEM64(modelPlayer + 0x20);
                goto L_204B120;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelPlayer + 0x20));
            local_40 = local_c0;
            local_50 = local_d0;
            x0 = t8;
            x22 = 0x18;
            L_204AD64:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_204AE84;
            }
            local_28 = 0;
            local_30 = 0;
            local_38 = 0;
            if (x23 == 0) {
                x0 = t9;
                goto L_204B108;
            }
            local_30 = MEM64(x23 + 0x18);
            local_38 = MEM8(x23 + 0x20);
            local_39 = MEM8(x23 + 0x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x21 = x0;
                goto L_204B10C;
            }
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerActiveMessage(this, x0, MEM64(x23 + 0x10));
            local_28 = x0;
            IL2CPP_WRITE_BARRIER((sp + 0x28), x0);
            if (gamePlayer == 0) {
                x21 = x0;
                goto L_204B110;
            }
            local_10 = x0;
            local_20 = MEM8(x23 + 0x20);
            if (MEM64(gamePlayer + 0x28) == 0) {
                x0 = MEM64(gamePlayer + 0x28);
                x21 = x0;
                goto L_204B114;
            }
            local_a0 = x0;
            local_b0 = MEM8(x23 + 0x20);
            MEM32(MEM64(gamePlayer + 0x28) + 0x1C) = (MEM32(MEM64(gamePlayer + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(gamePlayer + 0x28) + 0x10) == 0) {
                x0 = MEM64(gamePlayer + 0x28);
                x21 = x0;
                goto L_204B118;
            }
            if (MEM64(MEM64(gamePlayer + 0x28) + 0x18) >= MEM32(MEM64(MEM64(gamePlayer + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(gamePlayer + 0x28);
                x10 = MEM64(x28);
                x21 = x0;
                goto L_204AE5C;
            }
            MEM32(MEM64(gamePlayer + 0x28) + 0x18) = (MEM64(MEM64(gamePlayer + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(gamePlayer + 0x28) + 0x10) + (MEM64(MEM64(gamePlayer + 0x28) + 0x18) * x22)) + 0x30) = MEM8(x23 + 0x20);
            MEM64((MEM64(MEM64(gamePlayer + 0x28) + 0x10) + (MEM64(MEM64(gamePlayer + 0x28) + 0x18) * x22)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(gamePlayer + 0x28) + 0x10) + (MEM64(MEM64(gamePlayer + 0x28) + 0x18) * x22)) + 0x20), 0);
            x21 = x0;
            goto L_204AD64;
            L_204AE5C:
            local_c0 = x0;
            local_d0 = MEM8(x23 + 0x20);
            System.Collections.Generic.List<GamePlayer.delayedMessage>.AddWithResize(x0, (sp + 0xc0));
            goto L_204AD64;
            L_204AE84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_204AE98:
            if (gamePlayer == 0) goto L_204B120;
            t10 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(gamePlayer);
            if (this.savedGame == 0) {
                x0 = t10;
                goto L_204B120;
            }
            if (MEM64(this.savedGame + 0x58) == 0) {
                x0 = t10;
                goto L_204B120;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerWaypointController(this, t10, MEM64(MEM64(this.savedGame + 0x58) + 0x30));
            if (this.savedGame == 0) goto L_204B120;
            if (MEM64(this.savedGame + 0x58) == 0) goto L_204B120;
            if (MEM64(MEM64(this.savedGame + 0x58) + 0x28) == 0) goto L_204B098;
            local_10 = 0;
            System.Nullable<int>.ctor((sp + 0x10), MEM32(MEM64(MEM64(this.savedGame + 0x58) + 0x28) + 0x14));
            if (this.savedGame == 0) goto L_204B120;
            if (MEM64(this.savedGame + 0x58) == 0) goto L_204B120;
            if (MEM64(MEM64(this.savedGame + 0x58) + 0x28) == 0) {
                x0 = this.engine;
                goto L_204AF28;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(MEM64(this.savedGame + 0x58) + 0x28) + 0x14);
                goto L_204AF30;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(MEM64(this.savedGame + 0x58) + 0x28) + 0x14);
            goto L_204B120;
            L_204AF28:
            if (x0 == 0) {
                x1 = -1;
                goto L_204B120;
            }
            x1 = -1;
            L_204AF30:
            t11 = Pixelfactor.IP.Engine.EngineASX.GetMissionById(x0, x1);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = t11;
                goto L_204AF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = t11;
            L_204AF50:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) goto L_204AFFC;
            if (x21 == 0) {
                x0 = t12;
                goto L_204B120;
            }
            if (MEM8(x21 + 0x54) == 0) goto L_204B0DC;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            local_10 = x22;
            il2cpp_helper_0xB0EA88(typeof(System.Nullable<int>));
            if (x0 == 0) {
                x21 = x0;
                goto L_204B120;
            }
            if (x0 == 0) {
                x21 = x0;
                x22 = x0;
                goto L_204AFC0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) {
                x21 = x0;
                goto L_204B128;
            }
            x21 = x0;
            x22 = x0;
            L_204AFC0:
            if (MEM32(x21 + 0x18) == 0) goto L_204B124;
            MEM64(x21 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_204AFF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_204AFF0:
            x8 = &slot("GamePlayer.LoadBinary: Attempting to activate guidance on completed mission. MissionId: {0}" /* string literal */);
            goto L_204B084;
            L_204AFFC:
            il2cpp_helper_0x205F4F4(x0); // tail call
            return;
            L_204B084:
            UnityEngine.Debug.LogWarningFormat(gamePlayer, MEM64(x8), x21);
            L_204B098:
            if (this.savedGame == 0) goto L_204B120;
            if (MEM64(this.savedGame + 0x58) == 0) goto L_204B120;
            if (MEM64(MEM64(this.savedGame + 0x58) + 0x40) == 0) goto L_204B0BC;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerStats(this, gamePlayer, MEM64(MEM64(this.savedGame + 0x58) + 0x40));
            L_204B0BC:
            return;
            L_204B0DC:
            Pixelfactor.IP.Engine.GamePlayer.set_ActiveMission(gamePlayer, x21);
            goto L_204B098;
            L_204B0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B0F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B0F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B0FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B10C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B11C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B124:
            il2cpp_helper_0xB0EBC8(x0);
            L_204B128:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_204B18C;
            L_204B18C:
            if (x1 != 1) {
                x22 = x0;
                goto L_204B1C4;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (MEM64(t13) == 0) goto L_204AC28;
            x22 = x0;
            x23 = MEM64(t13);
            goto L_204B290;
            L_204B1C4:
            x23 = 0;
            goto L_204B1D0;
            L_204B1D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (x23 == 0) goto L_204B2BC;
            il2cpp_helper_0xAF5570(x23);
            if (x1 != 1) {
                x22 = x0;
                goto L_204B230;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t15) == 0) {
                x21 = MEM64(t15);
                goto L_204AE98;
            }
            il2cpp_helper_0xAF5570(MEM64(t15));
            x22 = x0;
            L_204B230:
            x21 = 0;
            goto L_204B23C;
            L_204B23C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 == 0) goto L_204B2BC;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x22 = x0;
                goto L_204B298;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t17) == 0) goto L_204AD30;
            x22 = x0;
            x23 = MEM64(t17);
            L_204B290:
            il2cpp_helper_0xAF5570(x23);
            L_204B298:
            x23 = 0;
            goto L_204B2A4;
            L_204B2A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x23 != 0) goto L_204B2C4;
            L_204B2BC:
            _Unwind_Resume(x22);
            L_204B2C4:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20583EC Offset: 0x20583EC
        private void ImportPlayerStats(GamePlayer gamePlayer, ModelPlayerStats modelPlayerStats)
        {
            if ((*(0x3B0B61E) & 1) != 0) {
                x0 = this;
                x1 = gamePlayer;
                x19 = modelPlayerStats;
                x2 = modelPlayerStats;
                x20 = gamePlayer;
                x21 = this;
                goto L_205845C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B61E) = 1;
            L_205845C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (gamePlayer == 0) goto L_205857C;
            if (MEM64(gamePlayer + 0x18) == 0) {
                x0 = MEM64(gamePlayer + 0x18);
                goto L_205857C;
            }
            Pixelfactor.IP.Engine.Core.GamePlayerStats.ClearVisitedSectors(MEM64(gamePlayer + 0x18));
            if (modelPlayerStats == 0) goto L_205857C;
            if (MEM64(modelPlayerStats + 0x10) == 0) {
                x0 = MEM64(modelPlayerStats + 0x10);
                goto L_205857C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelPlayerStats + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20584C0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2058538;
            }
            if (local_18 == 0) {
                x0 = this.engine;
                goto L_20584E8;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_18 + 0x10);
                goto L_20584F0;
            }
            x0 = this.engine;
            x1 = MEM32(local_18 + 0x10);
            goto L_2058574;
            L_20584E8:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058574;
            }
            x1 = -1;
            L_20584F0:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t3;
                goto L_205850C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t3;
            L_205850C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20584C0;
            }
            if (MEM64(gamePlayer + 0x18) == 0) {
                x0 = MEM64(gamePlayer + 0x18);
                goto L_2058578;
            }
            Pixelfactor.IP.Engine.Core.GamePlayerStats.AddVisitedSector(MEM64(gamePlayer + 0x18), x22);
            goto L_20584C0;
            L_2058538:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2058544:
            if (MEM64(gamePlayer + 0x18) == 0) goto L_205857C;
            MEM64(MEM64(gamePlayer + 0x18) + 0x20) = MEM64(modelPlayerStats + 0x18);
            MEM32(MEM64(gamePlayer + 0x18) + 0x28) = MEM32(modelPlayerStats + 0x20);
            return;
            L_2058574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205857C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2058598;
            L_2058598:
            if (x1 != 1) {
                x21 = x0;
                goto L_20585CC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2058544;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x21 = x0;
            L_20585CC:
            x22 = 0;
            goto L_20585D8;
            L_20585D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_20585F0;
            _Unwind_Resume(x21);
            L_20585F0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2051084 Offset: 0x2051084
        public void ImportPlayerActiveMessage(PlayerActiveMessage playerActiveMessage, ModelPlayerMessage modelPlayerMessage)
        {
            if (modelPlayerMessage == 0) {
                x0 = this;
                x1 = playerActiveMessage;
                x2 = modelPlayerMessage;
                goto L_20512A0;
            }
            if (playerActiveMessage == 0) goto L_20512A0;
            MEM32(playerActiveMessage + 0x98) = MEM32(modelPlayerMessage + 0x10);
            MEM64(playerActiveMessage + 0x18) = MEM64(modelPlayerMessage + 0x18);
            MEM8(playerActiveMessage + 0x10) = MEM8(modelPlayerMessage + 0x20);
            MEM8(playerActiveMessage + 0x38) = MEM8(modelPlayerMessage + 0x21);
            if (MEM64(modelPlayerMessage + 0x28) == 0) {
                x0 = this.engine;
                x19 = playerActiveMessage;
                x20 = modelPlayerMessage;
                x21 = this;
                goto L_20510DC;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerMessage + 0x28) + 0x10);
                goto L_20510E4;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerMessage + 0x28) + 0x10);
            goto L_20512A0;
            L_20510DC:
            if (x0 == 0) {
                x1 = -1;
                goto L_20512A0;
            }
            x1 = -1;
            L_20510E4:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(playerActiveMessage + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x40), t1);
            if (MEM64(modelPlayerMessage + 0x60) == 0) {
                x0 = this.engine;
                goto L_2051114;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerMessage + 0x60) + 0x10);
                goto L_205111C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerMessage + 0x60) + 0x10);
            goto L_20512A0;
            L_2051114:
            if (x0 == 0) {
                x1 = -1;
                goto L_20512A0;
            }
            x1 = -1;
            L_205111C:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(playerActiveMessage + 0x48) = t2;
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x48), t2);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64((playerActiveMessage + 0x48) + 0x8) = f0;
            MEM64((playerActiveMessage + 0x48) + 0x10) = f1;
            MEM32((playerActiveMessage + 0x48) + 0x10) = f2;
            if (MEM64(modelPlayerMessage + 0x30) == 0) {
                x0 = this.engine;
                goto L_2051168;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerMessage + 0x30) + 0x10);
                goto L_2051170;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerMessage + 0x30) + 0x10);
            goto L_20512A0;
            L_2051168:
            if (x0 == 0) {
                x1 = -1;
                goto L_20512A0;
            }
            x1 = -1;
            L_2051170:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(playerActiveMessage + 0x68) = t3;
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x68), t3);
            if (MEM64(modelPlayerMessage + 0x78) == 0) {
                x0 = this.engine;
                goto L_20511A0;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerMessage + 0x78) + 0x10);
                goto L_20511A8;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerMessage + 0x78) + 0x10);
            goto L_20512A0;
            L_20511A0:
            if (x0 == 0) {
                x1 = -1;
                goto L_20512A0;
            }
            x1 = -1;
            L_20511A8:
            t4 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(playerActiveMessage + 0x70) = t4;
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x70), t4);
            t5 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64((playerActiveMessage + 0x70) + 0x10) = f0;
            MEM64((playerActiveMessage + 0x70) + 0x18) = f1;
            MEM32((playerActiveMessage + 0x70) + 0x18) = f2;
            if (this.engine == 0) {
                x0 = t5;
                goto L_20512A0;
            }
            if (MEM64(playerActiveMessage + 0x28) == 0) {
                x0 = MEM64(this.engine + 0x678);
                x22 = (playerActiveMessage + 0x28);
                goto L_2051200;
            }
            if (MEM64(this.engine + 0x678) != 0) {
                x0 = MEM64(this.engine + 0x678);
                x1 = MEM32(MEM64(playerActiveMessage + 0x28) + 0x38);
                x22 = (playerActiveMessage + 0x28);
                goto L_2051208;
            }
            x0 = MEM64(this.engine + 0x678);
            x1 = MEM32(MEM64(playerActiveMessage + 0x28) + 0x38);
            goto L_20512A0;
            L_2051200:
            if (x0 == 0) {
                x1 = -1;
                goto L_20512A0;
            }
            x1 = -1;
            L_2051208:
            t6 = Pixelfactor.IP.Engine.WorldBase.GetMessageDataById(x0, x1);
            MEM64(playerActiveMessage + 0x28) = t6;
            IL2CPP_WRITE_BARRIER(x22, t6);
            MEM64(playerActiveMessage + 0x90) = MEM64(modelPlayerMessage + 0x40);
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x90), MEM64(modelPlayerMessage + 0x40));
            MEM64(playerActiveMessage + 0x20) = MEM64(modelPlayerMessage + 0x48);
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x20), MEM64(modelPlayerMessage + 0x48));
            MEM64(playerActiveMessage + 0x30) = MEM64(modelPlayerMessage + 0x50);
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x30), MEM64(modelPlayerMessage + 0x50));
            MEM64(playerActiveMessage + 0x60) = MEM64(modelPlayerMessage + 0x58);
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x60), MEM64(modelPlayerMessage + 0x58));
            if (MEM64(modelPlayerMessage + 0x90) == 0) {
                x0 = this.engine;
                goto L_2051298;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerMessage + 0x90) + 0x20);
                goto L_20512A0;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerMessage + 0x90) + 0x20);
            L_2051274:
            t7 = Pixelfactor.IP.Engine.EngineASX.GetPersonById(x0, x1);
            MEM64(playerActiveMessage + 0x78) = t7;
            IL2CPP_WRITE_BARRIER((playerActiveMessage + 0x78), t7); // tail call
            return;
            L_2051298:
            if (x0 != 0) {
                x1 = -1;
                goto L_2051274;
            }
            x1 = -1;
            L_20512A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2058318 Offset: 0x2058318
        private void ImportPlayerWaypointController(PlayerWaypointController waypointController, ModelPlayerWaypoint modelPlayerWaypoint)
        {
            if ((*(0x3B0B61F) & 1) != 0) {
                x19 = waypointController;
                x2 = modelPlayerWaypoint;
                x20 = modelPlayerWaypoint;
                x21 = this;
                x8 = *(0x3B0B61F);
                goto L_2058354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>..ctor()));
            *(0x3B0B61F) = 1;
            x8 = 1;
            L_2058354:
            local_80 = 0;
            local_60 = f0;
            local_68 = f0;
            if (modelPlayerWaypoint == 0) goto L_20583D4;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerWaypoint(this, modelPlayerWaypoint);
            if (waypointController == 0) {
                x0 = t1;
                goto L_20583E8;
            }
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            local_90 = f0;
            local_98 = f0;
            local_b0 = 0;
            System.Nullable<PlayerWaypoint>.ctor((sp + 0x30), (sp + 0x90));
            if (MEM64(waypointController + 0x18) == 0) goto L_20583E8;
            local_0 = f0;
            local_8 = local_38;
            local_20 = local_50;
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(MEM64(waypointController + 0x18), sp);
            L_20583D4:
            return;
            L_20583E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20585FC Offset: 0x20585FC
        private PlayerWaypoint ImportPlayerWaypoint(ModelPlayerWaypoint modelPlayerWaypoint)
        {
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            if (modelPlayerWaypoint == 0) {
                x0 = this;
                x1 = modelPlayerWaypoint;
                goto L_20586D8;
            }
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            if (MEM64(modelPlayerWaypoint + 0x20) == 0) {
                x0 = this.engine;
                x19 = x8;
                x20 = modelPlayerWaypoint;
                x21 = this;
                goto L_2058654;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerWaypoint + 0x20) + 0x10);
                x19 = x8;
                goto L_205865C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerWaypoint + 0x20) + 0x10);
            goto L_20586D8;
            L_2058654:
            if (x0 == 0) {
                x1 = -1;
                goto L_20586D8;
            }
            x1 = -1;
            L_205865C:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            local_8 = t1;
            IL2CPP_WRITE_BARRIER((sp | 8), t1);
            if (MEM64(modelPlayerWaypoint + 0x28) == 0) {
                x0 = this.engine;
                goto L_20586D0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPlayerWaypoint + 0x28) + 0x10);
                goto L_20586D8;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPlayerWaypoint + 0x28) + 0x10);
            L_205868C:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            local_20 = t2;
            IL2CPP_WRITE_BARRIER((sp + 0x20), t2);
            local_0 = MEM8(modelPlayerWaypoint + 0x30);
            MEM64(x19 + 0x20) = t2;
            MEM64(x19) = MEM8(modelPlayerWaypoint + 0x30);
            MEM64(x19 + 0x8) = t1;
            return x0;
            L_20586D0:
            if (x0 != 0) {
                x1 = -1;
                goto L_205868C;
            }
            x1 = -1;
            L_20586D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204A74C Offset: 0x204A74C
        private void ImportFleetSpawners()
        {
            if ((*(0x3B0B620) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204A7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawner>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawner>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawner>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawner>.GetEnumerator()));
            *(0x3B0B620) = 1;
            L_204A7A0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_204A818;
            if (MEM64(this.savedGame + 0x50) == 0) {
                x0 = MEM64(this.savedGame + 0x50);
                goto L_204A818;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x50));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawner>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawner>.Dispose()));
            L_204A7DC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204A7FC;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetSpawner(this, 0);
            x0 = t3;
            goto L_204A7DC;
            L_204A7FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_204A808:
            return;
            L_204A818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A820:
            if (x1 != 1) {
                x20 = x0;
                goto L_204A854;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_204A808;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_204A854:
            x19 = 0;
            goto L_204A860;
            L_204A860:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_204A878;
            _Unwind_Resume(x20);
            L_204A878:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20586DC Offset: 0x20586DC
        private FleetSpawner ImportFleetSpawner(ModelFleetSpawner modelFleetSpawner)
        {
            if ((*(0x3B0B621) & 1) != 0) {
                x1 = modelFleetSpawner;
                x19 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FleetSpawner>()));
                x20 = this;
                x21 = modelFleetSpawner;
                goto L_20587F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FleetSpawner>()));
            *(0x3B0B621) = 1;
            x19 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FleetSpawner>()));
            L_20587F0:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (modelFleetSpawner == 0) {
                x0 = t1;
                goto L_2058ED4;
            }
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                goto L_2058ED4;
            }
            UnityEngine.Object.set_name(t1, MEM64(modelFleetSpawner + 0x10));
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            t2 = UnityEngine.Component.get_transform(t1);
            t3 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToQuaternion(0);
            if (t2 == 0) {
                x0 = t3;
                x19 = t1;
                goto L_2058ED4;
            }
            UnityEngine.Transform.set_rotation(t2, 0);
            MEM32(t1 + 0x4C) = MEM32(modelFleetSpawner + 0x34);
            MEM32(t1 + 0xC0) = MEM32(modelFleetSpawner + 0x38);
            MEM64(t1 + 0x98) = MEM64(modelFleetSpawner + 0x40);
            IL2CPP_WRITE_BARRIER((t1 + 0x98), MEM64(modelFleetSpawner + 0x40));
            MEM64(t1 + 0xA0) = MEM64(modelFleetSpawner + 0x48);
            IL2CPP_WRITE_BARRIER((t1 + 0xA0), MEM64(modelFleetSpawner + 0x48));
            MEM64(t1 + 0x60) = MEM64(modelFleetSpawner + 0x50);
            IL2CPP_WRITE_BARRIER((t1 + 0x60), MEM64(modelFleetSpawner + 0x50));
            MEM32((t1 + 0x60) + 0x48) = MEM32(modelFleetSpawner + 0x58);
            MEM8((t1 + 0x60) + 0x28) = MEM8(modelFleetSpawner + 0x5C);
            MEM8((t1 + 0x60) + 0x29) = MEM8(modelFleetSpawner + 0x5D);
            MEM8((t1 + 0x60) - 0x48) = MEM8(modelFleetSpawner + 0x5E);
            if (MEM64(modelFleetSpawner + 0x60) == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = this.engine;
                x19 = t1;
                goto L_20588F4;
            }
            if (this.engine != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawner + 0x60) + 0x10);
                x19 = t1;
                goto L_20588FC;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawner + 0x60) + 0x10);
            x19 = t1;
            goto L_2058ED4;
            L_20588F4:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058ED4;
            }
            x1 = -1;
            L_20588FC:
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x19 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t4);
            if (MEM64(modelFleetSpawner + 0x68) == 0) {
                x0 = this.engine;
                goto L_205892C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawner + 0x68) + 0x10);
                goto L_2058934;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawner + 0x68) + 0x10);
            goto L_2058ED4;
            L_205892C:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058ED4;
            }
            x1 = -1;
            L_2058934:
            t5 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x19 + 0x38) = t5;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), t5);
            if (MEM64(modelFleetSpawner + 0x70) == 0) {
                x0 = this.engine;
                goto L_2058964;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawner + 0x70) + 0x10);
                goto L_205896C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawner + 0x70) + 0x10);
            goto L_2058ED4;
            L_2058964:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058ED4;
            }
            x1 = -1;
            L_205896C:
            t6 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(x19 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t6);
            if (MEM64(modelFleetSpawner + 0x78) == 0) {
                x0 = this.engine;
                goto L_205899C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawner + 0x78) + 0x10);
                goto L_20589A4;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawner + 0x78) + 0x10);
            goto L_2058ED4;
            L_205899C:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058ED4;
            }
            x1 = -1;
            L_20589A4:
            t7 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x19 + 0x90) = t7;
            IL2CPP_WRITE_BARRIER((x19 + 0x90), t7);
            if (MEM64(modelFleetSpawner + 0x80) == 0) {
                x0 = this.engine;
                x22 = (x19 + 0x90);
                goto L_20589D8;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawner + 0x80) + 0x10);
                x22 = (x19 + 0x90);
                goto L_20589E0;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawner + 0x80) + 0x10);
            goto L_2058ED4;
            L_20589D8:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058ED4;
            }
            x1 = -1;
            L_20589E0:
            t8 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x19 + 0xB0) = t8;
            IL2CPP_WRITE_BARRIER((x19 + 0xB0), t8);
            MEM64((x19 + 0xB0) - 0x40) = MEM64(modelFleetSpawner + 0x88);
            MEM64((x19 + 0xB0) - 0x60) = MEM64(modelFleetSpawner + 0x90);
            if (MEM64(modelFleetSpawner + 0xA0) == 0) {
                x0 = this.engine;
                goto L_2058A30;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawner + 0xA0) + 0x10);
                goto L_2058A38;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawner + 0xA0) + 0x10);
            goto L_2058ED4;
            L_2058A30:
            if (x0 == 0) {
                x1 = -1;
                goto L_2058ED4;
            }
            x1 = -1;
            L_2058A38:
            t9 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(x0, x1);
            Pixelfactor.IP.Engine.FleetSpawner.set_SpawnedGroup(x19, t9);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(x19 + 0xB0);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2058A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(x19 + 0xB0);
            x26 = &slot(typeof(UnityEngine.Object));
            L_2058A6C:
            t10 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t10 & 1) == 0) goto L_2058A98;
            t11 = UnityEngine.Component.get_transform(x19);
            if (MEM64(x19 + 0xB0) != 0) {
                x0 = t11;
                x8 = MEM64(x19 + 0xB0);
                goto L_2058AD4;
            }
            x0 = t11;
            goto L_2058ED4;
            L_2058A98:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x22);
                goto L_2058AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x22);
            L_2058AAC:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) goto L_2058AF8;
            t13 = UnityEngine.Component.get_transform(x19);
            if (MEM64(x19 + 0x90) == 0) {
                x0 = t13;
                goto L_2058ED4;
            }
            x0 = t13;
            x8 = MEM64(x19 + 0x90);
            L_2058AD4:
            t14 = UnityEngine.Component.get_transform(x8);
            if (x0 == 0) {
                x0 = t14;
                goto L_2058ED4;
            }
            UnityEngine.Transform.SetParent(x0, t14);
            L_2058AF8:
            t15 = UnityEngine.Component.get_transform(x19);
            if (MEM64(x19 + 0x90) == 0) {
                x0 = t15;
                goto L_2058ED4;
            }
            t16 = Pixelfactor.IP.Engine.Sector.ToWorldPosition(MEM64(x19 + 0x90), 0);
            if (t15 == 0) {
                x0 = t16;
                goto L_2058ED4;
            }
            UnityEngine.Transform.set_localPosition(t15, 0);
            if (MEM64(modelFleetSpawner + 0xA8) == 0) {
                x0 = MEM64(modelFleetSpawner + 0xA8);
                goto L_2058ED4;
            }
            t17 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(MEM64(modelFleetSpawner + 0xA8));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t17;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<Person>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(methodof(System.Collections.Generic.List<UnitClass>.Add()));
            L_2058B94:
            t18 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 0x60));
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_2058C48;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2058EB4;
            }
            t19 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(this.engine, local_18);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t19;
                goto L_2058BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t19;
            L_2058BCC:
            t20 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_2058B94;
            }
            if (MEM64(x19 + 0xC8) == 0) {
                x0 = MEM64(x19 + 0xC8);
                goto L_2058EC4;
            }
            MEM32(MEM64(x19 + 0xC8) + 0x1C) = (MEM32(MEM64(x19 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0xC8) + 0x10) == 0) {
                x0 = MEM64(x19 + 0xC8);
                goto L_2058EC8;
            }
            if (MEM64(MEM64(x19 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0xC8) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0xC8);
                x9 = MEM64(x28);
                goto L_2058C30;
            }
            MEM32(MEM64(x19 + 0xC8) + 0x18) = (MEM64(MEM64(x19 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0xC8) + 0x10) + MEM64(MEM64(x19 + 0xC8) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0xC8) + 0x10) + MEM64(MEM64(x19 + 0xC8) + 0x18)) + 0x20), x22);
            goto L_2058B94;
            L_2058C30:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_2058B94;
            L_2058C48:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x60));
            if (MEM64(modelFleetSpawner + 0xB0) == 0) {
                x0 = MEM64(modelFleetSpawner + 0xB0);
                goto L_2058ED4;
            }
            t21 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFleetSpawner + 0xB0));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t21;
            L_2058C88:
            t22 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_2058D48;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2058CAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2058CAC:
            t23 = Pixelfactor.IP.Engine.EngineASX.LoadPerson(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t23;
                goto L_2058CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t23;
            L_2058CCC:
            t24 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t24 & 1) == 0) {
                x0 = t24;
                goto L_2058C88;
            }
            if (MEM64(x19 + 0x80) == 0) {
                x0 = MEM64(x19 + 0x80);
                goto L_2058ECC;
            }
            MEM32(MEM64(x19 + 0x80) + 0x1C) = (MEM32(MEM64(x19 + 0x80) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x80) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x80);
                goto L_2058ED0;
            }
            if (MEM64(MEM64(x19 + 0x80) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x80) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x80);
                x9 = MEM64(x24);
                goto L_2058D30;
            }
            MEM32(MEM64(x19 + 0x80) + 0x18) = (MEM64(MEM64(x19 + 0x80) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x80) + 0x10) + MEM64(MEM64(x19 + 0x80) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x80) + 0x10) + MEM64(MEM64(x19 + 0x80) + 0x18)) + 0x20), x22);
            goto L_2058C88;
            L_2058D30:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_2058C88;
            L_2058D48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(modelFleetSpawner + 0xB8);
                goto L_2058D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(modelFleetSpawner + 0xB8);
            L_2058D70:
            t25 = Pixelfactor.IP.Engine.EngineASX.LoadFleet(x22);
            MEM64(x19 + 0x40) = t25;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), t25);
            if (MEM64(modelFleetSpawner + 0xC0) == 0) {
                x0 = MEM64(modelFleetSpawner + 0xC0);
                goto L_2058ED4;
            }
            t26 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFleetSpawner + 0xC0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t26;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x24 = 0x3b06000;
            x26 = 1;
            L_2058DC8:
            t27 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t27 & 1) == 0) {
                x0 = t27;
                goto L_2058E68;
            }
            t28 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetOrder(this, local_18, 0);
            if (t28 == 0) {
                x0 = t28;
                goto L_2058EB8;
            }
            t29 = UnityEngine.Component.get_transform(t28);
            t30 = UnityEngine.Component.get_transform(x19);
            if (t29 == 0) {
                x0 = t30;
                x1 = t30;
                goto L_2058EBC;
            }
            UnityEngine.Transform.SetParent(t29, t30);
            t31 = UnityEngine.Component.get_transform(t28);
            if (MEM8(x24 + 0x66F) != 0) {
                x0 = t31;
                x22 = t31;
                goto L_2058E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x66F) = x26;
            x22 = t31;
            L_2058E44:
            if (x22 == 0) goto L_2058EC0;
            UnityEngine.Transform.set_localPosition(x22, 0);
            goto L_2058DC8;
            L_2058E68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2058E7C:
            Pixelfactor.IP.Engine.FleetSpawner.Init(x19);
            return x19;
            L_2058EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058ED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2058ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2058FF4;
            L_2058FF4:
            if (x1 != 1) goto L_2059028;
            t32 = __cxa_begin_catch(x0);
            t33 = __cxa_end_catch(t32);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t32) == 0) goto L_2058E7C;
            il2cpp_helper_0xAF5570(MEM64(t32));
            L_2059028:
            local_88 = x0;
            x20 = 0;
            goto L_2059038;
            L_2059038:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2059058;
            _Unwind_Resume(x0);
            L_2059058:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204729C Offset: 0x204729C
        private void ImportFleets()
        {
            if ((*(0x3B0B622) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2047300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Fleet>()));
            *(0x3B0B622) = 1;
            L_2047300:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_2047394;
            if (MEM64(this.savedGame + 0x48) == 0) {
                x0 = MEM64(this.savedGame + 0x48);
                goto L_2047394;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x48));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Fleet>()));
            L_2047344:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2047374;
            }
            t3 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleet(this, t3, 0x3b0b000);
            goto L_2047344;
            L_2047374:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2047380:
            return;
            L_2047394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20473A0;
            L_20473A0:
            if (x1 != 1) {
                x19 = x0;
                goto L_20473D4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_2047380;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20473D4:
            x20 = 0;
            goto L_20473E0;
            L_20473E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20473F8;
            _Unwind_Resume(x19);
            L_20473F8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2047404 Offset: 0x2047404
        private void ImportPlayerFleetSettings()
        {
            if ((*(0x3B0B623) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2047478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            *(0x3B0B623) = 1;
            L_2047478:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_20475A0;
            if (MEM64(this.savedGame + 0x48) == 0) {
                x0 = MEM64(this.savedGame + 0x48);
                goto L_20475A0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x48));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            L_20474D4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204756C;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_2047590;
            }
            if (MEM64(x21 + 0x60) == 0) {
                x0 = t2;
                goto L_20474D4;
            }
            if (MEM64(MEM64(x21 + 0x60) + 0x38) == 0) {
                x0 = t2;
                goto L_20474D4;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2047594;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(this.engine, MEM32(x21 + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_2047524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_2047524:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20474D4;
            }
            if (MEM64(x21 + 0x60) == 0) {
                x0 = t4;
                goto L_204759C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2047598;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0xC8);
                x21 = MEM64(MEM64(x21 + 0x60) + 0x38);
                goto L_204755C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(x20 + 0xC8);
            x21 = MEM64(MEM64(x21 + 0x60) + 0x38);
            L_204755C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerFleetSettings(x21, x20);
            goto L_20474D4;
            L_204756C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2047578:
            return;
            L_2047590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204759C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20475A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20475C4;
            L_20475C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20475F8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2047578;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20475F8:
            x20 = 0;
            goto L_2047604;
            L_2047604:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204761C;
            _Unwind_Resume(x19);
            L_204761C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20593D8 Offset: 0x20593D8
        public static void ImportPlayerFleetSettings(ModelPlayerFleetSettings modelPlayerFleetSettings, FleetSettings fleetSettings)
        {
            if (modelPlayerFleetSettings == 0) {
                x0 = modelPlayerFleetSettings;
                x1 = fleetSettings;
                goto L_205940C;
            }
            if (fleetSettings == 0) goto L_205940C;
            MEM8(fleetSettings + 0x18) = MEM8(modelPlayerFleetSettings + 0x10);
            MEM8(fleetSettings + 0x19) = MEM8(modelPlayerFleetSettings + 0x11);
            MEM8(fleetSettings + 0x1A) = MEM8(modelPlayerFleetSettings + 0x12);
            MEM8(fleetSettings + 0x1B) = MEM8(modelPlayerFleetSettings + 0x13);
            return;
            L_205940C:
            IL2CPP_THROW_NULL_REFERENCE(modelPlayerFleetSettings);
        }

        // RVA: 0x2048FD4 Offset: 0x2048FD4
        private void ImportFleetOrders()
        {
            if ((*(0x3B0B624) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2049074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Nullable<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown fleet. Id: {0}" /* string literal */);
            *(0x3B0B624) = 1;
            L_2049074:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_20491F8;
            if (MEM64(this.savedGame + 0x48) == 0) {
                x0 = MEM64(this.savedGame + 0x48);
                goto L_20491F8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x48));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot("Unknown fleet. Id: {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<int>..ctor()));
            x27 = &slot(typeof(System.Nullable<int>));
            x28 = &slot(typeof(UnityEngine.Debug));
            L_20490E8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20491C8;
            }
            if (0x3b0b000 == 0) {
                x0 = this.engine;
                x20 = 0x3b0b000;
                goto L_2049110;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = *(0x3B0B010);
                x20 = 0x3b0b000;
                goto L_2049118;
            }
            x0 = this.engine;
            x1 = *(0x3B0B010);
            goto L_20491F4;
            L_2049110:
            if (x0 == 0) {
                x1 = -1;
                goto L_20491F4;
            }
            x1 = -1;
            L_2049118:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(x0, x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                goto L_2049134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            L_2049134:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_204916C;
            if (x20 == 0) {
                x21 = MEM64(x25);
                goto L_2049180;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(x20 + 0x10));
            x21 = MEM64(x25);
            x8 = 0;
            goto L_2049184;
            L_204916C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetOrders(this, x21, x20);
            goto L_20490E8;
            L_2049180:
            x8 = 0;
            L_2049184:
            local_8 = x8;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t5 = System.String.Format(x21, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t5;
                goto L_20491B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t5;
            L_20491B8:
            UnityEngine.Debug.LogError(x20);
            goto L_20490E8;
            L_20491C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20491D4:
            return;
            L_20491F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20491F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204921C;
            L_204921C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2049250;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20491D4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2049250:
            x20 = 0;
            goto L_204925C;
            L_204925C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2049274;
            _Unwind_Resume(x19);
            L_2049274:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2059064 Offset: 0x2059064
        private void ImportFleet(Fleet fleet, ModelFleet modelFleet)
        {
            if ((*(0x3B0B625) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = modelFleet;
                x2 = modelFleet;
                x20 = fleet;
                x21 = this;
                goto L_20590D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<FleetSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            *(0x3B0B625) = 1;
            L_20590D0:
            if (fleet == 0) goto L_20593D4;
            t1 = UnityEngine.Component.get_gameObject(fleet);
            if (modelFleet == 0) {
                x0 = t1;
                goto L_20593D4;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_20593D4;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(modelFleet + 0x70));
            MEM32(fleet + 0x198) = MEM32(modelFleet + 0x10);
            MEM32(fleet + 0x90) = MEM32(modelFleet + 0x80);
            Pixelfactor.IP.Engine.Fleet.Init(fleet);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToQuaternion(0);
            if (MEM64(modelFleet + 0x40) == 0) {
                f10 = f2;
                f11 = f3;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f8 = f0;
                f9 = f1;
                x0 = this.engine;
                goto L_2059168;
            }
            if (this.engine != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f8 = f0;
                f9 = f1;
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleet + 0x40) + 0x10);
                goto L_2059170;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleet + 0x40) + 0x10);
            goto L_20593D4;
            L_2059168:
            if (x0 == 0) {
                x1 = -1;
                goto L_20593D4;
            }
            x1 = -1;
            L_2059170:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(fleet, t2);
            t3 = UnityEngine.Component.get_transform(fleet);
            if (t3 == 0) {
                x0 = t3;
                goto L_20593D4;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            t4 = UnityEngine.Component.get_transform(fleet);
            if (t4 == 0) {
                x0 = t4;
                goto L_20593D4;
            }
            UnityEngine.Transform.set_localRotation(t4, 0);
            if (MEM64(modelFleet + 0x48) == 0) {
                x0 = this.engine;
                goto L_20591EC;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleet + 0x48) + 0x10);
                goto L_20591F4;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleet + 0x48) + 0x10);
            goto L_20593D4;
            L_20591EC:
            if (x0 == 0) {
                x1 = -1;
                goto L_20593D4;
            }
            x1 = -1;
            L_20591F4:
            t5 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            Pixelfactor.IP.Engine.Fleet.set_Faction(fleet, t5);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportSectorTarget(this, MEM64(modelFleet + 0x50));
            MEM64(fleet + 0x158) = t6;
            IL2CPP_WRITE_BARRIER((fleet + 0x158), t6);
            MEM8(fleet + 0xB8) = MEM8(modelFleet + 0x58);
            MEM32(fleet + 0x40) = MEM32(modelFleet + 0x84);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2059250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2059250:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2059270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2059270:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2059284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2059284:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20593D4;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(modelFleet + 0x88));
            MEM64(fleet + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((fleet + 0x30), t7);
            if (MEM64((fleet + 0x30)) != 0) goto L_2059314;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = (fleet + 0x30);
                goto L_20592C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = (fleet + 0x30);
            L_20592C8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20592E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20592E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20592F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20592F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20593D4;
            MEM64(x21) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xE0);
            IL2CPP_WRITE_BARRIER(x21, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xE0));
            L_2059314:
            if (MEM64(modelFleet + 0x60) == 0) goto L_20593B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0xC8);
                goto L_2059338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0xC8);
            L_2059338:
            t8 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t8 & 1) == 0) goto L_2059370;
            t9 = UnityEngine.Component.get_gameObject(fleet);
            if (t9 == 0) {
                x0 = t9;
                goto L_20593D4;
            }
            t10 = UnityEngine.GameObject.AddComponent<object>(t9);
            x21 = t10;
            L_2059370:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170) + 0xE0) != 0) {
                x19 = MEM64(modelFleet + 0x60);
                goto L_205938C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            x19 = MEM64(modelFleet + 0x60);
            L_205938C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetSettings(x21, x19); // tail call
            return;
            L_20593B4:
            return;
            L_20593D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2059410 Offset: 0x2059410
        public static void ImportFleetSettings(FleetSettings fleetSettings, ModelFleetSettings modelFleetSettings)
        {
            if (modelFleetSettings == 0) {
                x0 = fleetSettings;
                x1 = modelFleetSettings;
                goto L_2059464;
            }
            if (fleetSettings == 0) goto L_2059464;
            MEM8(fleetSettings + 0x2C) = MEM8(modelFleetSettings + 0x20);
            MEM8(fleetSettings + 0x1D) = MEM8(modelFleetSettings + 0x11);
            MEM64(fleetSettings + 0x20) = MEM64(modelFleetSettings + 0x14);
            MEM32(fleetSettings + 0x28) = MEM32(modelFleetSettings + 0x1C);
            MEM64(fleetSettings + 0x30) = MEM64(modelFleetSettings + 0x24);
            MEM8(fleetSettings + 0x1C) = MEM8(modelFleetSettings + 0x10);
            MEM8(fleetSettings + 0x38) = MEM8(modelFleetSettings + 0x2C);
            MEM64(fleetSettings + 0x3C) = MEM64(modelFleetSettings + 0x30);
            return;
            L_2059464:
            IL2CPP_THROW_NULL_REFERENCE(fleetSettings);
        }

        // RVA: 0x2056778 Offset: 0x2056778
        private ActiveFleetOrder ImportActiveFleetOrder(Fleet fleet, FleetOrder fleetOrder, ModelActiveFleetOrder modelActiveFleetOrder)
        {
            if ((*(0x3B0B626) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleetOrder;
                x2 = fleetOrder;
                x20 = modelActiveFleetOrder;
                x21 = this;
                x22 = fleet;
                x3 = modelActiveFleetOrder;
                goto L_20569E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Vec3>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Vec3>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Vec3>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vec3>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Vector3>.Enqueue()));
            *(0x3B0B626) = 1;
            L_20569E4:
            local_40 = 0;
            local_48 = 0;
            local_20 = f0;
            local_28 = f0;
            if (fleetOrder == 0) goto L_2057954;
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.CreateActiveFleetOrder(fleetOrder);
            if (t1 == 0) {
                x0 = t1;
                goto L_2057954;
            }
            MEM64(t1 + 0x30) = this.engine;
            IL2CPP_WRITE_BARRIER((t1 + 0x30), this.engine);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_Fleet(t1, fleet);
            if (modelActiveFleetOrder == 0) {
                x19 = t1;
                goto L_2057954;
            }
            MEM64(t1 + 0x18) = MEM64(modelActiveFleetOrder + 0x10);
            if (MEM64(t1 + 0x40) == 0) {
                x0 = MEM64(t1 + 0x40);
                x19 = t1;
                goto L_2057954;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(t1 + 0x40)) + 0x198))(MEM64(t1 + 0x40), MEM64(MEM64(MEM64(t1 + 0x40)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if ((t2 - 3) > 0x23) {
                x19 = t1;
                goto L_2057938;
            }
            goto (0x2056a74 + MEM16(0x2b43e52[(t2 - 3)])); // indirect jump / switch
            L_2057938:
            return x19;
            L_2057954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x19);
            il2cpp_helper_0xB0EE7C(modelActiveFleetOrder);
            x23 = 0;
            goto L_205797C;
            L_205797C:
            System.Collections.Generic.List.Enumerator<Vec3>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_205799C;
            _Unwind_Resume(x22);
            L_205799C:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2048B24 Offset: 0x2048B24
        private void ImportPeople()
        {
            if ((*(0x3B0B627) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2048BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("EngineIO Reading {0} people..." /* string literal */);
            *(0x3B0B627) = 1;
            L_2048BA8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_2048C9C;
            if (MEM64(this.savedGame + 0x20) == 0) goto L_2048C9C;
            local_4 = MEM32(MEM64(this.savedGame + 0x20) + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("EngineIO Reading {0} people..." /* string literal */, x0);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2048C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2048C18:
            Pixelfactor.IP.LogWrapper.Log(x20, 0, 2);
            if (this.savedGame == 0) goto L_2048C9C;
            if (MEM64(this.savedGame + 0x20) == 0) {
                x0 = MEM64(this.savedGame + 0x20);
                goto L_2048C9C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x20));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.Dispose()));
            L_2048C60:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2048C80;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPerson(this, 0);
            goto L_2048C60;
            L_2048C80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2048C8C:
            return;
            L_2048C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2048CA4:
            if (x1 != 1) {
                x20 = x0;
                goto L_2048CD8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_2048C8C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_2048CD8:
            x19 = 0;
            goto L_2048CE4;
            L_2048CE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_2048CFC;
            _Unwind_Resume(x20);
            L_2048CFC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20495A4 Offset: 0x20495A4
        private void ImportNpcs()
        {
            if ((*(0x3B0B628) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204960C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.GetEnumerator()));
            *(0x3B0B628) = 1;
            L_204960C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2049720;
            if (MEM64(this.savedGame + 0x20) == 0) {
                x0 = MEM64(this.savedGame + 0x20);
                goto L_2049720;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.MoveNext()));
            x24 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            L_2049660:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20496E8;
            }
            if (x25 == 0) {
                x0 = t2;
                goto L_204970C;
            }
            if (MEM64(x25 + 0x78) == 0) {
                x0 = t2;
                goto L_2049660;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2049710;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetPersonById(this.engine, MEM32(x25 + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_2049714;
            }
            t4 = UnityEngine.Component.get_gameObject(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_2049718;
            }
            t5 = UnityEngine.GameObject.AddComponent<object>(t4);
            Pixelfactor.IP.Engine.Person.FindNpcPilot(t3);
            if (t5 == 0) goto L_204971C;
            Pixelfactor.IP.Engine.NpcPilot.Init(t5);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportNpcPilot(this, t5, MEM64(x25 + 0x78));
            goto L_2049660;
            L_20496E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20496F4:
            return;
            L_204970C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204971C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204974C;
            L_204974C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2049780;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20496F4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2049780:
            x20 = 0;
            goto L_204978C;
            L_204978C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20497A4;
            _Unwind_Resume(x19);
            L_20497A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2059468 Offset: 0x2059468
        private void ImportPerson(ModelPerson modelPerson)
        {
            if ((*(0x3B0B629) & 1) != 0) {
                x0 = this;
                x1 = modelPerson;
                x19 = modelPerson;
                x20 = this;
                goto L_2059530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<GamePlayer>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilotSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT("Pilot id: {0} ({1}) is assigned as pilot but does not have a unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Pilot id: {0} ({1}) is assigned to non-existant unit (id: {2})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Pilot: {0} - Read unknown first ({1}) or last ({2}) name index. Generating new name..." /* string literal */);
            *(0x3B0B629) = 1;
            L_2059530:
            if (modelPerson == 0) goto L_2059B9C;
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2059B9C;
            }
            MEM32(t1 + 0xBC) = MEM32(modelPerson + 0x20);
            Pixelfactor.IP.Engine.Person.Init(t1);
            if (((MEM32(modelPerson + 0x24) >> 31) & 1) != 0) {
                x21 = t1;
                x26 = &slot(typeof(UnityEngine.Debug));
                x27 = MEM32(modelPerson + 0x20);
                x28 = &slot(typeof(int));
                goto L_20595AC;
            }
            if (this.engine == 0) goto L_2059B9C;
            if (MEM64(this.engine + 0x390) == 0) {
                x0 = MEM64(this.engine + 0x390);
                goto L_2059B9C;
            }
            t2 = Pixelfactor.IP.Engine.CharacterNames.GetName(MEM64(this.engine + 0x390), MEM32(modelPerson + 0x24), MEM32(modelPerson + 0x28));
            if (t2 == 0) {
                x21 = t1;
                x23 = MEM32(modelPerson + 0x28);
                x24 = MEM32(modelPerson + 0x24);
                x26 = &slot(typeof(UnityEngine.Debug));
                x27 = MEM32(modelPerson + 0x20);
                x28 = &slot(typeof(int));
                goto L_2059604;
            }
            MEM8(t1 + 0xB0) = 1;
            MEM32(t1 + 0xB4) = MEM32(modelPerson + 0x24);
            MEM32(t1 + 0xB8) = MEM32(modelPerson + 0x28);
            x21 = t1;
            x26 = &slot(typeof(UnityEngine.Debug));
            x27 = MEM32(modelPerson + 0x20);
            x28 = &slot(typeof(int));
            goto L_2059740;
            L_20595AC:
            MEM64(x21 + 0xA0) = MEM64(modelPerson + 0x30);
            IL2CPP_WRITE_BARRIER((x21 + 0xA0), MEM64(modelPerson + 0x30));
            MEM64(x21 + 0xA8) = MEM64(modelPerson + 0x38);
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), MEM64(modelPerson + 0x38));
            t3 = System.String.IsNullOrWhiteSpace(MEM64((x21 + 0xA0)));
            if ((t3 & 1) == 0) goto L_2059740;
            t4 = System.String.IsNullOrWhiteSpace(MEM64((x21 + 0xA8)));
            if ((t4 & 1) == 0) goto L_2059740;
            Pixelfactor.IP.Engine.Person.AutoAssignName(x21);
            goto L_2059740;
            L_2059604:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            local_c = MEM32(x21 + 0xBC);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) goto L_2059B9C;
            if (x0 == 0) {
                x22 = x0;
                x25 = x0;
                goto L_2059650;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2059BA4;
            x22 = x0;
            x25 = x0;
            L_2059650:
            if (MEM32(x22 + 0x18) == 0) goto L_2059BA0;
            MEM64(x22 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x25);
            local_8 = x24;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) {
                x24 = x0;
                goto L_2059694;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2059BA4;
            x24 = x0;
            L_2059694:
            if (MEM32(x22 + 0x18) <= 1) goto L_2059BA0;
            MEM64(x22 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x24);
            local_4 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (x0 == 0) {
                x23 = x0;
                goto L_20596DC;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2059BA4;
            x23 = x0;
            L_20596DC:
            if (MEM32(x22 + 0x18) <= 2) goto L_2059BA0;
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = &slot("Pilot: {0} - Read unknown first ({1}) or last ({2}) name index. Generating new name..." /* string literal */);
                goto L_2059710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = &slot("Pilot: {0} - Read unknown first ({1}) or last ({2}) name index. Generating new name..." /* string literal */);
            L_2059710:
            UnityEngine.Debug.LogWarningFormat(x21, MEM64(x24), x22);
            if (this.engine == 0) goto L_2059B9C;
            if (MEM64(this.engine + 0x390) == 0) {
                x0 = MEM64(this.engine + 0x390);
                goto L_2059B9C;
            }
            Pixelfactor.IP.Engine.CharacterNames.GenerateName(MEM64(this.engine + 0x390), x21);
            L_2059740:
            Pixelfactor.IP.Engine.Person.RefreshName(x21);
            MEM64(x21 + 0x18) = MEM64(modelPerson + 0x40);
            IL2CPP_WRITE_BARRIER((x21 + 0x18), MEM64(modelPerson + 0x40));
            if (MEM64(modelPerson + 0x48) == 0) goto L_2059790;
            if (this.engine == 0) goto L_2059B9C;
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = MEM64(this.engine + 0x678);
                goto L_2059B9C;
            }
            t5 = Pixelfactor.IP.Engine.WorldBase.GetDialogById(MEM64(this.engine + 0x678), MEM32(MEM64(modelPerson + 0x48) + 0x20));
            MEM64(x21 + 0x60) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t5);
            L_2059790:
            MEM8(x21 + 0x91) = MEM8(modelPerson + 0x14);
            MEM8(x21 + 0xC0) = MEM8(modelPerson + 0x15);
            if (MEM64(modelPerson + 0x50) == 0) {
                x0 = this.engine;
                goto L_20597B8;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPerson + 0x50) + 0x10);
                goto L_20597C0;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPerson + 0x50) + 0x10);
            goto L_2059B9C;
            L_20597B8:
            if (x0 == 0) {
                x1 = -1;
                goto L_2059B9C;
            }
            x1 = -1;
            L_20597C0:
            t6 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            Pixelfactor.IP.Engine.Person.set_Faction(x21, t6);
            MEM8(x21 + 0x70) = MEM8(modelPerson + 0x58);
            if (MEM64(modelPerson + 0x68) == 0) goto L_20598C4;
            if (((MEM32(MEM64(modelPerson + 0x68) + 0x10) >> 31) & 1) != 0) goto L_20598C4;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2059B9C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(MEM64(modelPerson + 0x68) + 0x10));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = t7;
                x23 = MEM32(MEM64(modelPerson + 0x68) + 0x10);
                goto L_2059824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = t7;
            x23 = MEM32(MEM64(modelPerson + 0x68) + 0x10);
            L_2059824:
            t8 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t8 & 1) == 0) goto L_20598B4;
            local_c = x27;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            local_8 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t9 = System.String.Format("Pilot id: {0} ({1}) is assigned to non-existant unit (id: {2})" /* string literal */, x0, MEM64(x21 + 0xC8), x0);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t9;
                goto L_205989C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t9;
            L_205989C:
            UnityEngine.Debug.LogError(x23, x21);
            x28 = &slot(typeof(int));
            L_20598B4:
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(x21, x22);
            L_20598C4:
            if (MEM8(modelPerson + 0x70) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = MEM8(modelPerson + 0x70);
                goto L_2059958;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x68);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = MEM8(modelPerson + 0x70);
                goto L_20598E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x21 + 0x68);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = MEM8(modelPerson + 0x70);
            L_20598E8:
            t10 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t10 & 1) == 0) goto L_2059958;
            local_c = x27;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t11 = System.String.Format("Pilot id: {0} ({1}) is assigned as pilot but does not have a unit" /* string literal */, x0, MEM64(x21 + 0xC8));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t11;
                goto L_2059944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t11;
            L_2059944:
            UnityEngine.Debug.LogError(x22, x21);
            goto L_205996C;
            L_2059958:
            Pixelfactor.IP.Engine.Person.set_IsPilot(x21, (x24 != 0 ? 1 : 0));
            L_205996C:
            MEM32(x21 + 0x20) = MEM32(modelPerson + 0x10);
            MEM32(x21 + 0x50) = MEM32(modelPerson + 0x5C);
            MEM32(x21 + 0x40) = MEM32(modelPerson + 0x60);
            MEM64(x21 + 0x94) = MEM64(modelPerson + 0x80);
            MEM32(x21 + 0x9C) = MEM32(modelPerson + 0x88);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20599A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20599A4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20599C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20599C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20599D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20599D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2059B9C;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.GetPilotRankById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(modelPerson + 0x8C));
            Pixelfactor.IP.Engine.Person.ChangeRank(x21, t12);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2059A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2059A18:
            if (*(0x3B07B16) != 0) goto L_2059A38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2059A38:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2059A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2059A4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2059B9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88);
                goto L_2059B9C;
            }
            t13 = Pixelfactor.IP.Engine.Core.AvatarController.GetAvatarProfileById(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88), MEM32(modelPerson + 0x90));
            MEM64(x21 + 0x28) = t13;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t13);
            if (MEM8(x22 + 0x7FB) != 0) goto L_2059A98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2059A98:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2059AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2059AAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2059B9C;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.GetDialogProfileById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM8(modelPerson + 0x94));
            MEM64(x21 + 0x78) = t14;
            IL2CPP_WRITE_BARRIER((x21 + 0x78), t14);
            Pixelfactor.IP.Engine.Person.AutoAssignDialogProfileIfNone(x21);
            if (this.savedGame == 0) goto L_2059B9C;
            if (MEM64(this.savedGame + 0x58) == 0) goto L_2059B9C;
            if (MEM64(MEM64(this.savedGame + 0x58) + 0x38) != modelPerson) goto L_2059B48;
            t15 = UnityEngine.Component.get_gameObject(x21);
            if (t15 == 0) {
                x0 = t15;
                goto L_2059B9C;
            }
            t16 = UnityEngine.GameObject.AddComponent<object>(t15);
            if (this.engine == 0) {
                x0 = t16;
                goto L_2059B9C;
            }
            Pixelfactor.IP.Engine.EngineASX.set_LocalPlayer(this.engine, t16);
            if (t16 == 0) goto L_2059B9C;
            Pixelfactor.IP.Engine.GamePlayer.CreateStatsIfNull(t16);
            L_2059B48:
            if (MEM64(modelPerson + 0x18) == 0) goto L_2059B7C;
            t17 = UnityEngine.Component.get_gameObject(x21);
            if (t17 == 0) {
                x0 = t17;
                goto L_2059B9C;
            }
            t18 = UnityEngine.GameObject.AddComponent<object>(t17);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportNpcPilotSettings(t18, t18, MEM64(modelPerson + 0x18));
            L_2059B7C:
            return;
            L_2059B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2059BA0:
            il2cpp_helper_0xB0EBC8(x0);
            L_2059BA4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2059BB0 Offset: 0x2059BB0
        private void ImportNpcPilot(NpcPilot npcPilot, ModelNpcPilot modelNpcPilot)
        {
            if ((*(0x3B0B62A) & 1) != 0) {
                x0 = this;
                x1 = npcPilot;
                x19 = npcPilot;
                x2 = modelNpcPilot;
                x20 = modelNpcPilot;
                x21 = this;
                goto L_2059C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot assign pilot id: {0} ({1}) to Fleet: {2} as no ControlledUnit assigned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown Fleet id: {0}" /* string literal */);
            *(0x3B0B62A) = 1;
            L_2059C20:
            if (modelNpcPilot == 0) goto L_2059DC8;
            if (npcPilot == 0) goto L_2059DC8;
            MEM8(npcPilot + 0x45) = MEM8(modelNpcPilot + 0x18);
            MEM8(npcPilot + 0x44) = MEM8(modelNpcPilot + 0x19);
            if (MEM64(modelNpcPilot + 0x10) == 0) goto L_2059DB0;
            if (((MEM32(MEM64(modelNpcPilot + 0x10) + 0x10) >> 31) & 1) != 0) goto L_2059DB0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM32(MEM64(modelNpcPilot + 0x10) + 0x10);
                x22 = MEM64(npcPilot + 0x18);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2059C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM32(MEM64(modelNpcPilot + 0x10) + 0x10);
            x22 = MEM64(npcPilot + 0x18);
            x25 = &slot(typeof(UnityEngine.Object));
            L_2059C64:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot(typeof(int));
                goto L_2059D10;
            }
            if (MEM64(npcPilot + 0x58) == 0) {
                x0 = t1;
                goto L_2059DC8;
            }
            local_c = MEM32(MEM64(npcPilot + 0x58) + 0xBC);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (MEM64(npcPilot + 0x58) == 0) goto L_2059DC8;
            local_8 = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("Cannot assign pilot id: {0} ({1}) to Fleet: {2} as no ControlledUnit assigned" /* string literal */, x0, MEM64(MEM64(npcPilot + 0x58) + 0xC8), x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_2059D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_2059D00:
            UnityEngine.Debug.LogError(x19);
            goto L_2059DB0;
            L_2059D10:
            if (MEM64(x21 + 0x28) == 0) {
                x0 = MEM64(x21 + 0x28);
                goto L_2059DC8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(MEM64(x21 + 0x28), x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_2059D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_2059D3C:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_2059DA0;
            local_4 = x20;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format("Unknown Fleet id: {0}" /* string literal */, x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                goto L_2059D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            L_2059D94:
            UnityEngine.Debug.LogError(x20);
            L_2059DA0:
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x19, x21);
            L_2059DB0:
            return;
            L_2059DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2059DCC Offset: 0x2059DCC
        private void ImportNpcPilotSettings(NpcPilotSettings profile, ModelNpcPilotSettings modelNpcPilotSettings)
        {
            if (modelNpcPilotSettings == 0) {
                x0 = this;
                x1 = profile;
                x2 = modelNpcPilotSettings;
                goto L_2059DFC;
            }
            if (profile == 0) goto L_2059DFC;
            MEM64(profile + 0x18) = MEM64(modelNpcPilotSettings + 0x10);
            MEM8(profile + 0x25) = MEM8(modelNpcPilotSettings + 0x18);
            MEM8(profile + 0x26) = MEM8(modelNpcPilotSettings + 0x19);
            return;
            L_2059DFC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20428F8 Offset: 0x20428F8
        private void ImportFactionAIs()
        {
            if ((*(0x3B0B62B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2042998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionAIType));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown faction ai type loaded: " /* string literal */);
            *(0x3B0B62B) = 1;
            L_2042998:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2042B9C;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_2042B9C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x26 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionAIType));
            x27 = &slot("Unknown faction ai type loaded: " /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_2042A08:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2042B58;
            }
            if (x22 == 0) {
                x0 = this.engine;
                goto L_2042A30;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(x22 + 0x10);
                goto L_2042A38;
            }
            x0 = this.engine;
            x1 = MEM32(x22 + 0x10);
            goto L_2042B8C;
            L_2042A30:
            if (x0 == 0) {
                x1 = -1;
                goto L_2042B8C;
            }
            x1 = -1;
            L_2042A38:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                goto L_2042A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            L_2042A54:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2042A08;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_2042B90;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = MEM64(x22 + 0xE0);
                goto L_2042A08;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(x22 + 0xE0)) + 0x178))(MEM64(x22 + 0xE0), MEM64(MEM64(MEM64(x22 + 0xE0)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t5;
                goto L_2042B94;
            }
            t6 = UnityEngine.Component.get_transform(x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t5;
                x21 = t6;
                goto L_2042AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t5;
            x21 = t6;
            L_2042AA8:
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFactionAIType(x21, x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t7;
                goto L_2042ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t7;
            L_2042ACC:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2042B0C;
            }
            if (x21 == 0) {
                x0 = t8;
                goto L_2042B98;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x258))(x21, MEM64(MEM64(x21) + 0x260), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionAI(this, x21, MEM64(x22 + 0xE0));
            goto L_2042A08;
            L_2042B0C:
            local_18 = x20;
            local_8 = MEM64(x26);
            local_10 = x29;
            t10 = System.Enum.ToString((sp + 8));
            t11 = System.String.Concat(MEM64(x27), t10);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = t11;
                goto L_2042B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = t11;
            L_2042B48:
            UnityEngine.Debug.LogError(x20);
            goto L_2042A08;
            L_2042B58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2042B6C:
            return;
            L_2042B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042B98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2042BE4;
            L_2042BE4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2042C24;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_2042B6C;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_2042C24:
            x20 = 0;
            goto L_2042C30;
            L_2042C30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2042C50;
            _Unwind_Resume(x19);
            L_2042C50:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204C724 Offset: 0x204C724
        private void ImportFactionBountyBoards()
        {
            if ((*(0x3B0B62C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204C78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B62C) = 1;
            L_204C78C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204C890;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_204C890;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_204C7E0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204C860;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_204C884;
            }
            if (MEM64(x24 + 0xE8) == 0) {
                x0 = t2;
                goto L_204C7E0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_204C888;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_204C828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_204C828:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_204C7E0;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_204C88C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.FindOrCreateBountyBoard(x20);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionBountyBoard(this, MEM64(x20 + 0x108), MEM64(x24 + 0xE8));
            goto L_204C7E0;
            L_204C860:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204C86C:
            return;
            L_204C884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204C888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204C88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204C890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204C8B4;
            L_204C8B4:
            if (x1 != 1) {
                x19 = x0;
                goto L_204C8E8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_204C86C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_204C8E8:
            x20 = 0;
            goto L_204C8F4;
            L_204C8F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204C90C;
            _Unwind_Resume(x19);
            L_204C90C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204B574 Offset: 0x204B574
        private void ImportFactionTransactions()
        {
            if ((*(0x3B0B62D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204B5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ModelFactionTransaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            *(0x3B0B62D) = 1;
            L_204B5D8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204B6A8;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_204B6A8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x23 = &slot(methodof(System.Linq.Enumerable.Any<ModelFactionTransaction>()));
            L_204B62C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204B680;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_204B6A0;
            }
            if (*(0x3B0B0F0) == 0) {
                x0 = *(0x3B0B0F0);
                goto L_204B62C;
            }
            t3 = System.Linq.Enumerable.Any<object>(*(0x3B0B0F0));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_204B62C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_204B6A4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(this.engine, *(0x3B0B010));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionTransactions(this, t4, 0x3b0b000);
            goto L_204B62C;
            L_204B680:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_204B68C:
            return;
            L_204B6A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204B6A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204B6C0;
            L_204B6C0:
            if (x1 != 1) {
                x19 = x0;
                goto L_204B6F4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_204B68C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_204B6F4:
            x20 = 0;
            goto L_204B700;
            L_204B700:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_204B718;
            _Unwind_Resume(x19);
            L_204B718:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2059E00 Offset: 0x2059E00
        private void ImportFactionAI(FactionAIBase factionAI, ModelFactionAI modelFactionAI)
        {
            if ((*(0x3B0B62E) & 1) != 0) {
                x0 = this;
                x1 = factionAI;
                x19 = factionAI;
                x2 = modelFactionAI;
                x20 = this;
                x21 = modelFactionAI;
                x22 = 0x3b0b000;
                goto L_2059EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B62E) = 1;
            x22 = 0x3b0b000;
            L_2059EE4:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelFactionAI == 0) goto L_205A210;
            if (factionAI == 0) goto L_205A210;
            MEM64(factionAI + 0xB0) = MEM64(modelFactionAI + 0x10);
            MEM64(factionAI + 0xB8) = MEM64(modelFactionAI + 0x18);
            MEM8(factionAI + 0xC4) = MEM8(modelFactionAI + 0x20);
            MEM64(factionAI + 0x88) = MEM64(modelFactionAI + 0x28);
            MEM32(factionAI + 0xC0) = MEM32(modelFactionAI + 0x38);
            if (MEM64(modelFactionAI + 0x40) == 0) {
                x0 = MEM64(modelFactionAI + 0x40);
                goto L_205A210;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFactionAI + 0x40));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
            L_2059F8C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205A054;
            }
            if (local_18 == 0) {
                x0 = this.engine;
                goto L_2059FB4;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_18 + 0x10);
                goto L_2059FBC;
            }
            x0 = this.engine;
            x1 = MEM32(local_18 + 0x10);
            goto L_205A1F8;
            L_2059FB4:
            if (x0 == 0) {
                x1 = -1;
                goto L_205A1F8;
            }
            x1 = -1;
            L_2059FBC:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t3;
                goto L_2059FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t3;
            L_2059FD8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2059F8C;
            }
            if (MEM64(factionAI + 0xC8) == 0) {
                x0 = MEM64(factionAI + 0xC8);
                goto L_205A200;
            }
            MEM32(MEM64(factionAI + 0xC8) + 0x1C) = (MEM32(MEM64(factionAI + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(factionAI + 0xC8) + 0x10) == 0) {
                x0 = MEM64(factionAI + 0xC8);
                goto L_205A1FC;
            }
            if (MEM64(MEM64(factionAI + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(factionAI + 0xC8) + 0x10) + 0x18)) {
                x0 = MEM64(factionAI + 0xC8);
                x9 = MEM64(x28);
                goto L_205A03C;
            }
            MEM32(MEM64(factionAI + 0xC8) + 0x18) = (MEM64(MEM64(factionAI + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(factionAI + 0xC8) + 0x10) + MEM64(MEM64(factionAI + 0xC8) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(factionAI + 0xC8) + 0x10) + MEM64(MEM64(factionAI + 0xC8) + 0x18)) + 0x20), x22);
            goto L_2059F8C;
            L_205A03C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_2059F8C;
            L_205A054:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_205A060:
            t5 = INDIRECT_CALL(MEM64(MEM64(factionAI) + 0x238))(factionAI, MEM64(MEM64(factionAI) + 0x240), x2, x3, x4, x5, x6, x7);
            if (t5 != 1) goto L_205A1D8;
            if (MEM8(MEM64(factionAI) + 0x12C) < MEM8(local_b0 + 0x12C)) {
                x1 = local_b0;
                goto L_205A214;
            }
            if (MEM64((MEM64(MEM64(factionAI) + 0xC8) + MEM8(local_b0 + 0x12C)) - 0x8) != local_b0) {
                x1 = local_b0;
                goto L_205A214;
            }
            if (MEM8(MEM64(modelFactionAI) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader);
                goto L_205A21C;
            }
            if (MEM64((MEM64(MEM64(modelFactionAI) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader);
                goto L_205A21C;
            }
            MEM8(factionAI + 0x114) = MEM8(modelFactionAI + 0x58);
            if (MEM64(factionAI + 0x118) == 0) {
                x0 = t5;
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader);
                goto L_205A210;
            }
            MEM32(MEM64(factionAI + 0x118) + 0x18) = 0;
            MEM32(MEM64(factionAI + 0x118) + 0x1C) = (MEM32(MEM64(factionAI + 0x118) + 0x1C) + 1);
            if (MEM32(MEM64(factionAI + 0x118) + 0x18) < 1) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader);
                x2 = MEM32(MEM64(factionAI + 0x118) + 0x18);
                goto L_205A110;
            }
            System.Array.Clear(MEM64(MEM64(factionAI + 0x118) + 0x10), 0, MEM32(MEM64(factionAI + 0x118) + 0x18));
            L_205A110:
            if (MEM64(modelFactionAI + 0x60) == 0) {
                x0 = MEM64(modelFactionAI + 0x60);
                goto L_205A210;
            }
            t6 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(MEM64(modelFactionAI + 0x60));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_205A13C:
            t7 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_205A1C4;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205A208;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(this.engine, local_18);
            if (MEM64(factionAI + 0x118) == 0) {
                x0 = MEM64(factionAI + 0x118);
                x1 = t8;
                goto L_205A20C;
            }
            MEM32(MEM64(factionAI + 0x118) + 0x1C) = (MEM32(MEM64(factionAI + 0x118) + 0x1C) + 1);
            if (MEM64(MEM64(factionAI + 0x118) + 0x10) == 0) {
                x0 = MEM64(factionAI + 0x118);
                x1 = t8;
                goto L_205A204;
            }
            if (MEM64(MEM64(factionAI + 0x118) + 0x18) >= MEM32(MEM64(MEM64(factionAI + 0x118) + 0x10) + 0x18)) {
                x0 = MEM64(factionAI + 0x118);
                x1 = t8;
                x9 = MEM64(x26);
                goto L_205A1B0;
            }
            MEM32(MEM64(factionAI + 0x118) + 0x18) = (MEM64(MEM64(factionAI + 0x118) + 0x18) + 1);
            MEM64((MEM64(MEM64(factionAI + 0x118) + 0x10) + MEM64(MEM64(factionAI + 0x118) + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(factionAI + 0x118) + 0x10) + MEM64(MEM64(factionAI + 0x118) + 0x18)) + 0x20), t8);
            goto L_205A13C;
            L_205A1B0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_205A13C;
            L_205A1C4:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            L_205A1D8:
            return;
            L_205A1F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A20C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A214:
            il2cpp_helper_0xB0EE7C(factionAI);
            L_205A21C:
            il2cpp_helper_0xB0EE7C(modelFactionAI);
            goto L_205A244;
            L_205A244:
            if (x1 != 1) {
                x24 = x0;
                goto L_205A280;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_205A1D8;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x24 = x0;
            L_205A280:
            x19 = 0;
            goto L_205A28C;
            L_205A28C:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_205A304;
            il2cpp_helper_0xAF5570(x19);
            goto L_205A2B4;
            L_205A2B4:
            if (x1 != 1) {
                x24 = x0;
                goto L_205A2E8;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) {
                x22 = MEM64(t11);
                goto L_205A060;
            }
            il2cpp_helper_0xAF5570(MEM64(t11));
            x24 = x0;
            L_205A2E8:
            x22 = 0;
            goto L_205A2F4;
            L_205A2F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_205A30C;
            L_205A304:
            _Unwind_Resume(x24);
            L_205A30C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2042688 Offset: 0x2042688
        private void ImportSectors()
        {
            if ((*(0x3B0B62F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20426DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            *(0x3B0B62F) = 1;
            L_20426DC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_2042754;
            if (MEM64(this.savedGame + 0x28) == 0) {
                x0 = MEM64(this.savedGame + 0x28);
                goto L_2042754;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x28));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            L_2042718:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2042738;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportSector(this, 0);
            goto L_2042718;
            L_2042738:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2042744:
            return;
            L_2042754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204275C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2042790;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2042744;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_2042790:
            x19 = 0;
            goto L_204279C;
            L_204279C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20427B4;
            _Unwind_Resume(x20);
            L_20427B4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205AB30 Offset: 0x205AB30
        private void ImportSector(ModelSector modelSector)
        {
            if ((*(0x3B0B630) & 1) != 0) {
                x1 = modelSector;
                x19 = modelSector;
                x21 = this;
                goto L_205AB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B630) = 1;
            L_205AB84:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205ADE4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_205ADE4;
            }
            t2 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(t1 + 0x300), 0);
            if (modelSector == 0) {
                x0 = t2;
                goto L_205ADE4;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_205ADE4;
            }
            MEM32(t2 + 0x70) = MEM32(modelSector + 0x10);
            Pixelfactor.IP.Engine.Sector.Init(t2);
            MEM64(t2 + 0xB0) = MEM64(modelSector + 0x18);
            IL2CPP_WRITE_BARRIER((t2 + 0xB0), MEM64(modelSector + 0x18));
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64(t2 + 0xA0) = f0;
            MEM64(t2 + 0xA8) = f1;
            MEM32(t2 + 0xA8) = f2;
            MEM64(t2 + 0x88) = MEM64(modelSector + 0x30);
            IL2CPP_WRITE_BARRIER((t2 + 0x88), MEM64(modelSector + 0x30));
            MEM32((t2 + 0x88) + 0x10) = MEM32(modelSector + 0x38);
            MEM32((t2 + 0x88) - 0x28) = MEM32(modelSector + 0x3C);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            MEM64((t2 + 0x88) - 0x3C) = f0;
            MEM64((t2 + 0x88) - 0x34) = f1;
            MEM64((t2 + 0x88) - 0x34) = f2;
            MEM64((t2 + 0x88) - 0x2C) = f3;
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToColor(0);
            MEM64((t2 + 0x88) + 0x5C) = f0;
            MEM64((t2 + 0x88) + 0x64) = f1;
            MEM64((t2 + 0x88) + 0x64) = f2;
            MEM64((t2 + 0x88) + 0x6C) = f3;
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToColor(0);
            MEM64((t2 + 0x88) + 0x6C) = f0;
            MEM64((t2 + 0x88) + 0x74) = f1;
            MEM64((t2 + 0x88) + 0x74) = f2;
            MEM64((t2 + 0x88) + 0x7C) = f3;
            MEM32((t2 + 0x88) + 0x7C) = MEM32(modelSector + 0x64);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            t3 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            MEM64((t2 + 0x88) - 0x14) = f0;
            MEM64((t2 + 0x88) - 0xC) = f1;
            MEM64((t2 + 0x88) - 0xC) = f2;
            MEM64((t2 + 0x88) - 0x4) = f3;
            MEM64((t2 + 0x88) - 0x50) = MEM64(modelSector + 0x78);
            MEM32((t2 + 0x88) - 0x58) = MEM32(modelSector + 0x80);
            if (MEM32((t2 + 0x88) - 0x28) != 0x53) {
                x20 = t2;
                goto L_205AD84;
            }
            if (this.savedGame == 0) {
                x0 = t3;
                goto L_205ADE4;
            }
            if (MEM64(this.savedGame + 0x10) == 0) {
                x0 = t3;
                goto L_205ADE4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_205ADE4;
            System.Version.ctor(x0, 2, 0, 10);
            t4 = System.Version.op_Equality(MEM64(MEM64(this.savedGame + 0x10) + 0x20), x0);
            if ((t4 & 1) != 0) {
                x20 = t2;
                goto L_205AD78;
            }
            if (this.savedGame == 0) {
                x0 = t4;
                goto L_205ADE4;
            }
            if (MEM64(this.savedGame + 0x10) == 0) {
                x0 = t4;
                goto L_205ADE4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_205ADE4;
            System.Version.ctor(x0, 2, 0, 11);
            t5 = System.Version.op_Equality(MEM64(MEM64(this.savedGame + 0x10) + 0x20), x0);
            if ((t5 & 1) == 0) {
                x20 = t2;
                goto L_205AD84;
            }
            x20 = t2;
            L_205AD78:
            Pixelfactor.IP.Engine.Sector.AssignRandomSeed(x20);
            L_205AD84:
            if (MEM64(modelSector + 0x88) == 0) goto L_205ADCC;
            t6 = UnityEngine.Component.get_gameObject(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_205ADE4;
            }
            t7 = UnityEngine.GameObject.AddComponent<object>(t6);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportCustomSectorAppearance(t7, t7, MEM64(modelSector + 0x88)); // tail call
            return;
            L_205ADCC:
            return;
            L_205ADE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205ADE8 Offset: 0x205ADE8
        private void ImportCustomSectorAppearance(CustomSectorAppearance customSectorAppearance, ModelSectorAppearance modelSectorAppearance)
        {
            if ((*(0x3B0B631) & 1) != 0) {
                x1 = customSectorAppearance;
                x19 = modelSectorAppearance;
                x2 = modelSectorAppearance;
                x20 = customSectorAppearance;
                x22 = &slot(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
                goto L_205AE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
            *(0x3B0B631) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
            L_205AE24:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_205AEA4;
            Pixelfactor.IP.SpaceUnity.SpaceConstructorParams.ctor(x0);
            if (customSectorAppearance == 0) goto L_205AEA4;
            MEM64(customSectorAppearance + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((customSectorAppearance + 0x18), x0);
            if (modelSectorAppearance == 0) goto L_205AEA4;
            if (MEM64((customSectorAppearance + 0x18)) == 0) goto L_205AEA4;
            MEM32(MEM64((customSectorAppearance + 0x18)) + 0x20) = MEM32(modelSectorAppearance + 0x20);
            MEM32(MEM64((customSectorAppearance + 0x18)) + 0x24) = MEM32(modelSectorAppearance + 0x24);
            MEM64(MEM64((customSectorAppearance + 0x18)) + 0x10) = MEM64(modelSectorAppearance + 0x10);
            MEM32(MEM64((customSectorAppearance + 0x18)) + 0x2C) = MEM32(modelSectorAppearance + 0x2C);
            MEM32(MEM64((customSectorAppearance + 0x18)) + 0x28) = MEM32(modelSectorAppearance + 0x28);
            if (MEM32(modelSectorAppearance + 0x20) < 0x41) goto L_205AE94;
            MEM32(MEM64((customSectorAppearance + 0x18)) + 0x20) = 0x40;
            L_205AE94:
            return;
            L_205AEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20427C0 Offset: 0x20427C0
        private void ImportFactions()
        {
            if ((*(0x3B0B632) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2042814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            *(0x3B0B632) = 1;
            L_2042814:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_204288C;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_204288C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x30));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            L_2042850:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2042870;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFaction(this, 0);
            goto L_2042850;
            L_2042870:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_204287C:
            return;
            L_204288C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2042894:
            if (x1 != 1) {
                x20 = x0;
                goto L_20428C8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_204287C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_20428C8:
            x19 = 0;
            goto L_20428D4;
            L_20428D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20428EC;
            _Unwind_Resume(x20);
            L_20428EC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205AEA8 Offset: 0x205AEA8
        private void ImportFaction(ModelFaction modelFaction)
        {
            if ((*(0x3B0B633) & 1) != 0) {
                x1 = modelFaction;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass105_0));
                x20 = modelFaction;
                x21 = 0x3b0b000;
                x22 = this;
                goto L_205B008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<FleetFormationStyle>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<byte>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<byte>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<byte>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetFormationStyle, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<FactionStats>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass105_0.<ImportFaction>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass105_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Faction>()));
            *(0x3B0B633) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass105_0));
            x21 = 0x3b0b000;
            L_205B008:
            local_60 = 0;
            local_68 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_205B788;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass105_0.ctor(x0);
            MEM64(x0 + 0x10) = modelFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), modelFaction);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = (x0 + 0x10);
                x23 = x0;
                goto L_205B060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = (x0 + 0x10);
            x23 = x0;
            L_205B060:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_205B080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_205B080:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_205B094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_205B094:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_205B788;
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xD0), 0);
            if (MEM64(x21) == 0) {
                x0 = t1;
                goto L_205B788;
            }
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                goto L_205B788;
            }
            MEM32(t1 + 0x1F4) = MEM32(MEM64(x21) + 0x10);
            Pixelfactor.IP.Engine.Factions.Faction.Init(t1);
            if (MEM64(x21) == 0) {
                x20 = t1;
                goto L_205B788;
            }
            MEM64(t1 + 0x1C0) = MEM64(MEM64(x21) + 0x38);
            IL2CPP_WRITE_BARRIER((t1 + 0x1c0), MEM64(MEM64(x21) + 0x38));
            if (MEM64(x21) == 0) {
                x20 = t1;
                goto L_205B788;
            }
            MEM64(t1 + 0x1E8) = MEM64(MEM64(x21) + 0x40);
            IL2CPP_WRITE_BARRIER((t1 + 0x1e8), MEM64(MEM64(x21) + 0x40));
            t2 = System.String.IsNullOrWhiteSpace(MEM64(t1 + 0x1C0));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_205B228;
            }
            if (MEM64(x21) == 0) {
                x0 = t2;
                x20 = t1;
                x25 = 0x3b06000;
                goto L_205B788;
            }
            MEM32(t1 + 0x218) = MEM32(MEM64(x21) + 0x30);
            MEM32(t1 + 0x21C) = MEM32(MEM64(x21) + 0x34);
            if (((MEM32(MEM64(x21) + 0x30) >> 31) & 1) != 0) {
                x20 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                x8 = MEM32(MEM64(x21) + 0x34);
                goto L_205B1A8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_205B154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_205B154:
            if (MEM8(x25 + 0x7FB) != 0) goto L_205B170;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_205B170:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_205B184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_205B184:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_205B788;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398);
                goto L_205B788;
            }
            Pixelfactor.IP.Engine.Factions.FactionNames.ReserveName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398), MEM32(x20 + 0x218));
            x8 = MEM32(x20 + 0x21C);
            L_205B1A8:
            if (((x8 >> 31) & 1) != 0) goto L_205B20C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_205B1BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_205B1BC:
            if (MEM8(x25 + 0x7FB) != 0) goto L_205B1D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_205B1D8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_205B1EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_205B1EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_205B788;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398);
                goto L_205B788;
            }
            Pixelfactor.IP.Engine.Factions.FactionNames.ReserveSuffix(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x398), MEM32(x20 + 0x21C));
            L_205B20C:
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_HasGeneratedName(x20);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_205B228;
            }
            Pixelfactor.IP.Engine.Factions.Faction.UpdateGeneratedName(x20);
            L_205B228:
            if (MEM64(x21) == 0) goto L_205B788;
            if (MEM64(MEM64(x21) + 0x18) == 0) {
                x0 = this.engine;
                goto L_205B248;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(MEM64(x21) + 0x18) + 0x10);
                goto L_205B250;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(MEM64(x21) + 0x18) + 0x10);
            goto L_205B788;
            L_205B248:
            if (x0 == 0) {
                x1 = -1;
                goto L_205B788;
            }
            x1 = -1;
            L_205B250:
            t4 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(x20, t4);
            if (MEM64(x21) == 0) goto L_205B788;
            local_60 = MEM64(MEM64(x21) + 0x20);
            if ((MEM64(MEM64(x21) + 0x20) & 0xff) == 0) goto L_205B2C0;
            t5 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            local_8 = 0;
            local_10 = 0;
            System.Nullable<Vector3>.ctor((sp + 8), methodof(System.Nullable<Vector3>..ctor()));
            x27 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            x8 = 0;
            x9 = 0;
            goto L_205B2C8;
            L_205B2C0:
            x8 = 0;
            x9 = 0;
            L_205B2C8:
            MEM64(x20 + 0x78) = x9;
            MEM64(x20 + 0x80) = x8;
            if (MEM64(x21) == 0) goto L_205B788;
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(x20, MEM32(MEM64(x21) + 0x48));
            if (MEM64(x21) == 0) goto L_205B788;
            MEM64(x20 + 0x188) = MEM64(MEM64(x21) + 0x50);
            IL2CPP_WRITE_BARRIER((x20 + 0x188), MEM64(MEM64(x21) + 0x50));
            if (MEM64(x21) == 0) goto L_205B788;
            MEM8(x20 + 0x1B0) = MEM8(MEM64(x21) + 0x58);
            MEM32(x20 + 0x1B4) = MEM32(MEM64(x21) + 0x5C);
            MEM64((x20 + 0x14c)) = MEM64(MEM64(x21) + 0x60);
            MEM32(x20 + 0x148) = MEM32(MEM64(x21) + 0x70);
            MEM8(x20 + 0x15C) = MEM8(MEM64(x21) + 0x74);
            MEM8(x20 + 0x1F0) = MEM8(MEM64(x21) + 0x75);
            MEM8(x20 + 0x180) = MEM8(MEM64(x21) + 0x76);
            MEM32(x20 + 0x1D8) = MEM32(MEM64(x21) + 0x78);
            MEM8(x20 + 0x190) = MEM8(MEM64(x21) + 0x7C);
            MEM64(x20 + 0xE4) = MEM64(MEM64(x21) + 0x80);
            MEM32(x20 + 0xE0) = MEM32(MEM64(x21) + 0x88);
            MEM8(x20 + 0x1F1) = MEM8(MEM64(x21) + 0x8C);
            MEM64(x20 + 0xD0) = MEM64(MEM64(x21) + 0x90);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_205B384;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_205B384:
            if (MEM8(x25 + 0x7FB) != 0) goto L_205B3A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_205B3A0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_205B3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_205B3B4:
            if (MEM64(x21) == 0) goto L_205B788;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_205B788;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetPilotRankingSystemById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(x21) + 0xF8));
            MEM64(x20 + 0x1D0) = t6;
            IL2CPP_WRITE_BARRIER((x20 + 0x1d0), t6);
            if (MEM64(x21) == 0) goto L_205B788;
            if (((MEM32(MEM64(x21) + 0xFC) >> 31) & 1) != 0) {
                x8 = MEM64(x21);
                goto L_205B4B4;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_205B404;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_205B404:
            if (MEM8(x26 + 0xB16) != 0) goto L_205B420;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_205B420:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_205B434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_205B434:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_205B788;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_205B788;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) == 0) goto L_205B788;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FleetFormationStyle, bool>));
            if (x0 == 0) goto L_205B788;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.<>c__DisplayClass105_0.<ImportFaction>b__0()));
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) + 0x20), x0);
            MEM64(x20 + 0x38) = t7;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), t7);
            if (MEM64(x23 + 0x10) == 0) {
                x25 = x0;
                x27 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<FleetFormationStyle>()));
                goto L_205B788;
            }
            x25 = x0;
            x27 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<FleetFormationStyle>()));
            x8 = MEM64(x23 + 0x10);
            L_205B4B4:
            if (MEM64(x8 + 0xA0) == 0) goto L_205B4E4;
            Pixelfactor.IP.Engine.Factions.Faction.CreateAISettingsIfNull(x20);
            if (MEM64(x21) == 0) goto L_205B788;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionAISettings(x0, MEM64(x20 + 0x110), MEM64(MEM64(x21) + 0xA0));
            if (MEM64(x21) == 0) goto L_205B788;
            x8 = MEM64(x21);
            L_205B4E4:
            if (MEM64(x8 + 0xA8) == 0) goto L_205B538;
            t8 = UnityEngine.Component.get_gameObject(x20);
            if (t8 == 0) {
                x0 = t8;
                goto L_205B788;
            }
            t9 = UnityEngine.GameObject.AddComponent<object>(t8);
            MEM64(x20 + 0x140) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x140), t9);
            if (MEM64(x21) == 0) {
                x23 = (x20 + 0x140);
                goto L_205B788;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionStats(this, MEM64((x20 + 0x140)), MEM64(MEM64(x21) + 0xA8));
            x23 = (x20 + 0x140);
            L_205B538:
            if (MEM64(x20 + 0xF0) == 0) {
                x0 = MEM64(x20 + 0xF0);
                goto L_205B788;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(x20 + 0xF0));
            if (MEM64(x21) == 0) goto L_205B788;
            if (MEM64(MEM64(x21) + 0xB0) == 0) {
                x0 = MEM64(MEM64(x21) + 0xB0);
                goto L_205B788;
            }
            t10 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x21) + 0xB0));
            local_40 = 0;
            local_50 = local_18;
            x0 = t10;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<byte>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<AvatarProfile>.Add()));
            L_205B5BC:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_205B5EC;
            }
            if (local_18 == 0) {
                x0 = t11;
                goto L_205B780;
            }
            if (MEM64(x20 + 0xF0) == 0) {
                x0 = MEM64(x20 + 0xF0);
                goto L_205B784;
            }
            t12 = System.Collections.Generic.HashSet<int>.Add(MEM64(x20 + 0xF0), MEM32(local_18 + 0x10));
            x0 = t12;
            goto L_205B5BC;
            L_205B5EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_205B5F8:
            t13 = Pixelfactor.IP.Engine.Factions.Faction.FindFactionTypeInfo(x20);
            MEM64(x20 + 0x68) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), t13);
            if (MEM64(x21) == 0) goto L_205B788;
            if (MEM64(MEM64(x21) + 0x100) == 0) goto L_205B760;
            if (MEM32(MEM64(MEM64(x21) + 0x100) + 0x18) < 1) goto L_205B760;
            t14 = System.Collections.Generic.List<byte>.GetEnumerator(MEM64(MEM64(x21) + 0x100));
            local_20 = 0;
            local_30 = local_18;
            x0 = t14;
            x22 = 1;
            L_205B650:
            t15 = System.Collections.Generic.List.Enumerator<byte>.MoveNext((sp + 0x20));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_205B74C;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_205B674;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_205B674:
            if (MEM8(x26 + 0xB16) != 0) goto L_205B688;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0xB16) = x22;
            L_205B688:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_205B69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_205B69C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_205B78C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88);
                goto L_205B790;
            }
            t16 = Pixelfactor.IP.Engine.Core.AvatarController.GetAvatarProfileById(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88), x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t16;
                goto L_205B6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t16;
            L_205B6D0:
            t17 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_205B650;
            }
            if (MEM64(x20 + 0x28) == 0) {
                x0 = MEM64(x20 + 0x28);
                goto L_205B794;
            }
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x28);
                goto L_205B798;
            }
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x28);
                x9 = MEM64(x28);
                goto L_205B734;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x21);
            goto L_205B650;
            L_205B734:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_205B650;
            L_205B74C:
            System.Collections.Generic.List.Enumerator<byte>.Dispose((sp + 0x20));
            L_205B760:
            return;
            L_205B780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205B784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205B788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205B78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205B790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205B794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205B798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205B7C8;
            L_205B7C8:
            if (x1 != 1) {
                x24 = x0;
                goto L_205B804;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<byte>.Dispose((sp + 0x20));
            if (MEM64(t18) == 0) goto L_205B760;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x24 = x0;
            L_205B804:
            x19 = 0;
            goto L_205B810;
            L_205B810:
            System.Collections.Generic.List.Enumerator<byte>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_205B884;
            il2cpp_helper_0xAF5570(x19);
            L_205B834:
            if (x1 != 1) {
                x24 = x0;
                goto L_205B868;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t20) == 0) {
                x23 = MEM64(t20);
                goto L_205B5F8;
            }
            il2cpp_helper_0xAF5570(MEM64(t20));
            x24 = x0;
            L_205B868:
            x23 = 0;
            goto L_205B874;
            L_205B874:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x23 != 0) goto L_205B88C;
            L_205B884:
            _Unwind_Resume(x24);
            L_205B88C:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2052A28 Offset: 0x2052A28
        private void ImportFactionIntel(FactionIntel factionIntel, ModelFactionIntel modelFactionIntel)
        {
            if ((*(0x3B0B634) & 1) != 0) {
                x0 = this;
                x1 = factionIntel;
                x19 = factionIntel;
                x2 = modelFactionIntel;
                x20 = this;
                x22 = modelFactionIntel;
                goto L_2052B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B634) = 1;
            L_2052B20:
            local_f8 = 0;
            local_100 = 0;
            local_f0 = 0;
            local_d8 = 0;
            local_e0 = 0;
            local_d0 = 0;
            local_b0 = f0;
            local_b8 = f0;
            local_90 = f0;
            local_98 = f0;
            local_70 = f0;
            local_78 = f0;
            if (modelFactionIntel == 0) goto L_205301C;
            if (MEM64(modelFactionIntel + 0x10) == 0) {
                x0 = MEM64(modelFactionIntel + 0x10);
                goto L_205301C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFactionIntel + 0x10));
            local_f0 = local_40;
            local_100 = local_50;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_2052BA8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xf0));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2052C20;
            }
            if (local_50 == 0) {
                x0 = this.engine;
                goto L_2052BD0;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_50 + 0x10);
                goto L_2052BD8;
            }
            x0 = this.engine;
            x1 = MEM32(local_50 + 0x10);
            goto L_2052FF8;
            L_2052BD0:
            if (x0 == 0) {
                x1 = -1;
                goto L_2052FF8;
            }
            x1 = -1;
            L_2052BD8:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t3;
                goto L_2052BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t3;
            L_2052BF4:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2052BA8;
            }
            if (factionIntel == 0) {
                x0 = t4;
                goto L_2053008;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(factionIntel, x23);
            x0 = t5;
            goto L_2052BA8;
            L_2052C20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xf0));
            if (MEM64(modelFactionIntel + 0x18) == 0) {
                x0 = MEM64(modelFactionIntel + 0x18);
                goto L_205301C;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFactionIntel + 0x18));
            local_d0 = local_40;
            local_e0 = local_50;
            x0 = t6;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            L_2052C58:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2052CD4;
            }
            if (local_50 == 0) {
                x0 = this.engine;
                goto L_2052C80;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_50 + 0x10);
                goto L_2052C88;
            }
            x0 = this.engine;
            x1 = MEM32(local_50 + 0x10);
            goto L_2052FFC;
            L_2052C80:
            if (x0 == 0) {
                x1 = -1;
                goto L_2052FFC;
            }
            x1 = -1;
            L_2052C88:
            t8 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t8;
                goto L_2052CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t8;
            L_2052CA4:
            t9 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2052C58;
            }
            if (factionIntel == 0) {
                x0 = t9;
                goto L_205300C;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(factionIntel, x23, 0);
            x0 = t10;
            goto L_2052C58;
            L_2052CD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            if (MEM64(modelFactionIntel + 0x20) == 0) {
                x0 = MEM64(modelFactionIntel + 0x20);
                goto L_205301C;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFactionIntel + 0x20));
            local_d0 = local_40;
            local_e0 = local_50;
            x0 = t11;
            L_2052D04:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2052DAC;
            }
            if (local_50 == 0) {
                x0 = this.engine;
                goto L_2052D2C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(local_50 + 0x10);
                goto L_2052D34;
            }
            x0 = this.engine;
            x1 = MEM32(local_50 + 0x10);
            goto L_2053000;
            L_2052D2C:
            if (x0 == 0) {
                x1 = -1;
                goto L_2053000;
            }
            x1 = -1;
            L_2052D34:
            t13 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t13;
                goto L_2052D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t13;
            L_2052D50:
            t14 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2052D04;
            }
            if (x23 == 0) {
                x0 = t14;
                goto L_2053010;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0xB8);
                goto L_2052D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(x23 + 0xB8);
            L_2052D7C:
            t15 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_2052D04;
            }
            if (factionIntel == 0) {
                x0 = t15;
                goto L_2053014;
            }
            if (MEM64(factionIntel + 0x40) == 0) {
                x0 = MEM64(factionIntel + 0x40);
                goto L_2053018;
            }
            t16 = System.Collections.Generic.HashSet<int>.Add(MEM64(factionIntel + 0x40), MEM32(x23 + 0xD8));
            x0 = t16;
            goto L_2052D04;
            L_2052DAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            if (MEM64(modelFactionIntel + 0x28) == 0) {
                x0 = MEM64(modelFactionIntel + 0x28);
                goto L_205301C;
            }
            t17 = System.Collections.Generic.List<ModelFactionShipIntel>.GetEnumerator(MEM64(modelFactionIntel + 0x28));
            local_a0 = local_40;
            local_a8 = local_48;
            local_c0 = local_60;
            x0 = t17;
            x22 = ((sp + 0x70) + 0x28);
            x23 = ((sp + 0x70) | 8);
            x25 = 0;
            x28 = 0;
            L_2052DF8:
            t18 = System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.MoveNext((sp + 0xa0));
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_2052FB8;
            }
            if (f0 == 0) {
                x0 = this.engine;
                x28 = (f0 == 0 ? x28 : f0);
                goto L_2052E38;
            }
            if ((f0 == 0 ? x28 : f0) == 0) {
                x0 = this.engine;
                goto L_2053004;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((f0 == 0 ? x28 : f0) + 0x10);
                x28 = (f0 == 0 ? x28 : f0);
                goto L_2052E40;
            }
            x0 = this.engine;
            x1 = MEM32((f0 == 0 ? x28 : f0) + 0x10);
            goto L_2052FF4;
            L_2052E38:
            if (x0 == 0) {
                x1 = -1;
                goto L_2052FF4;
            }
            x1 = -1;
            L_2052E40:
            t19 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t19;
                goto L_2052E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t19;
            L_2052E5C:
            t20 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_2052DF8;
            }
            local_80 = f0;
            local_88 = f0;
            local_70 = f0;
            t21 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsStaticOrTreatAsStatic(x24);
            local_90 = (t21 & 1);
            local_98 = x24;
            IL2CPP_WRITE_BARRIER(x22, x24);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) goto L_2052EB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2052EB8:
            if (*(0x3B067FB) != 0) goto L_2052EDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2052EDC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_2052F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_2052F00:
            if (x29 == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x25 = (x29 == 0 ? x25 : x29);
                goto L_2052F24;
            }
            if ((x29 == 0 ? x25 : x29) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_205302C;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM32((x29 == 0 ? x25 : x29) + 0x10);
                x25 = (x29 == 0 ? x25 : x29);
                goto L_2052F2C;
            }
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x1 = MEM32((x29 == 0 ? x25 : x29) + 0x10);
            goto L_2053020;
            L_2052F24:
            if (x0 == 0) {
                x1 = -1;
                goto L_2053020;
            }
            x1 = -1;
            L_2052F2C:
            t22 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            local_78 = t22;
            IL2CPP_WRITE_BARRIER(x23, t22);
            if (x24 == 0) goto L_2053024;
            t23 = Pixelfactor.IP.Engine.Unit.get_UnitType(x24);
            local_8c = t23;
            t24 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            local_80 = f0;
            local_88 = f1;
            local_88 = f2;
            local_70 = (float)(x21);
            local_40 = (float)(x21);
            local_48 = t22;
            local_60 = (t21 & 1);
            if (factionIntel == 0) {
                x0 = t24;
                goto L_2053028;
            }
            local_10 = (float)(x21);
            local_18 = t22;
            local_30 = (t21 & 1);
            Pixelfactor.IP.Engine.Factions.FactionIntel.ManualSetDiscoveryData(factionIntel, x24, (sp + 0x10));
            goto L_2052DF8;
            L_2052FB8:
            System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose((sp + 0xa0));
            L_2052FCC:
            return;
            L_2052FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205300C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205301C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2053028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205302C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20531E0;
            L_20531E0:
            if (x1 != 1) goto L_2053220;
            t25 = __cxa_begin_catch(x29);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose((sp + 0xa0));
            if (MEM64(t25) == 0) goto L_2052FCC;
            il2cpp_helper_0xAF5570(MEM64(t25));
            L_2053220:
            x19 = 0;
            goto L_205322C;
            L_205322C:
            System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose((sp + 0xa0));
            if (x19 != 0) goto L_205324C;
            _Unwind_Resume(x29);
            L_205324C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205A880 Offset: 0x205A880
        private void ImportFactionTransactions(Faction faction, ModelFaction modelFaction)
        {
            if ((*(0x3B0B635) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x2 = modelFaction;
                x20 = this;
                x21 = modelFaction;
                goto L_205A91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTransaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTransaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionTransaction>));
            *(0x3B0B635) = 1;
            L_205A91C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelFaction == 0) goto L_205AAA8;
            if (MEM64(modelFaction + 0xF0) == 0) {
                x0 = MEM64(modelFaction + 0xF0);
                goto L_205AAA8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFaction + 0xF0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = (faction + 0x120);
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionTransaction));
            x27 = &slot(typeof(System.Collections.Generic.List<FactionTransaction>));
            x28 = &slot(methodof(System.Collections.Generic.List<FactionTransaction>..ctor()));
            L_205A988:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205AA68;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_205AA94;
            Pixelfactor.IP.Engine.Factions.FactionTransaction.ctor(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFactionTransaction(this, x0, x23);
            if (faction == 0) goto L_205AA98;
            if (MEM64(x21) != 0) {
                x0 = MEM64(x21);
                x22 = x0;
                goto L_205AA08;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_205AAA0;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(x21) = x0;
            IL2CPP_WRITE_BARRIER(x21, x0);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_205AAA4;
            }
            x0 = MEM64(x21);
            x22 = x0;
            L_205AA08:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_205AA9C;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_205AA50;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x22);
            goto L_205A988;
            L_205AA50:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_205A988;
            L_205AA68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_205AA74:
            return;
            L_205AA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205AA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205AA9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205AAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205AAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205AAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205AACC;
            L_205AACC:
            if (x1 != 1) {
                x19 = x0;
                goto L_205AB00;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_205AA74;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_205AB00:
            x20 = 0;
            goto L_205AB0C;
            L_205AB0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_205AB24;
            _Unwind_Resume(x19);
            L_205AB24:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205BBF0 Offset: 0x205BBF0
        private void ImportFactionTransaction(FactionTransaction transaction, ModelFactionTransaction modelFactionTransaction)
        {
            if (modelFactionTransaction == 0) {
                x0 = this;
                x1 = transaction;
                x2 = modelFactionTransaction;
                goto L_205BCF8;
            }
            if (transaction == 0) goto L_205BCF8;
            MEM32(transaction + 0x18) = MEM32(modelFactionTransaction + 0x10);
            MEM64(transaction + 0x1C) = MEM64(modelFactionTransaction + 0x18);
            if (MEM64(modelFactionTransaction + 0x20) == 0) {
                x0 = this.engine;
                x19 = transaction;
                x20 = modelFactionTransaction;
                x21 = this;
                goto L_205BC34;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFactionTransaction + 0x20) + 0x10);
                goto L_205BC3C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFactionTransaction + 0x20) + 0x10);
            goto L_205BCF8;
            L_205BC34:
            if (x0 == 0) {
                x1 = -1;
                goto L_205BCF8;
            }
            x1 = -1;
            L_205BC3C:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(transaction + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((transaction + 0x28), t1);
            if (MEM64(modelFactionTransaction + 0x28) == 0) {
                x0 = this.engine;
                goto L_205BC6C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFactionTransaction + 0x28) + 0x10);
                goto L_205BC74;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFactionTransaction + 0x28) + 0x10);
            goto L_205BCF8;
            L_205BC6C:
            if (x0 == 0) {
                x1 = -1;
                goto L_205BCF8;
            }
            x1 = -1;
            L_205BC74:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(transaction + 0x30) = t2;
            IL2CPP_WRITE_BARRIER((transaction + 0x30), t2);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205BCF8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(this.engine, MEM32(modelFactionTransaction + 0x30));
            MEM64(transaction + 0x38) = t3;
            IL2CPP_WRITE_BARRIER((transaction + 0x38), t3);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205BCF8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(this.engine, MEM32(modelFactionTransaction + 0x34));
            MEM64(transaction + 0x40) = t4;
            IL2CPP_WRITE_BARRIER((transaction + 0x40), t4);
            MEM64((transaction + 0x40) - 0x30) = MEM64(modelFactionTransaction + 0x38);
            MEM32((transaction + 0x40) + 0x8) = MEM32(modelFactionTransaction + 0x14);
            MEM64((transaction + 0x40) + 0xC) = MEM64(modelFactionTransaction + 0x40);
            return;
            L_205BCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205B898 Offset: 0x205B898
        private void ImportFactionAISettings(FactionAISettings settings, ModelFactionCustomSettings modelSettings)
        {
            if (modelSettings == 0) {
                x0 = this;
                x1 = settings;
                x2 = modelSettings;
                goto L_205B93C;
            }
            if (settings == 0) goto L_205B93C;
            MEM8(settings + 0x35) = MEM8(modelSettings + 0x11);
            MEM8(settings + 0x36) = MEM8(modelSettings + 0x10);
            MEM8(settings + 0x32) = MEM8(modelSettings + 0x12);
            MEM8(settings + 0x33) = MEM8(modelSettings + 0x13);
            MEM8(settings + 0x34) = MEM8(modelSettings + 0x14);
            MEM64(settings + 0x38) = MEM64(modelSettings + 0x18);
            MEM32(settings + 0x48) = MEM32(modelSettings + 0x28);
            MEM8(settings + 0x4C) = MEM8(modelSettings + 0x2C);
            MEM64(settings + 0x50) = MEM64(modelSettings + 0x30);
            MEM32(settings + 0x58) = MEM32(modelSettings + 0x38);
            MEM8(settings + 0x31) = MEM8(modelSettings + 0x3C);
            MEM32(settings + 0x60) = MEM32(modelSettings + 0x40);
            MEM32(settings + 0x5C) = MEM32(modelSettings + 0x44);
            MEM32(settings + 0x74) = MEM32(modelSettings + 0x60);
            MEM8(settings + 0x30) = MEM8(modelSettings + 0x48);
            MEM64(settings + 0x64) = MEM64(modelSettings + 0x4C);
            MEM32(settings + 0x18) = MEM32(modelSettings + 0x5C);
            return;
            L_205B93C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x205A318 Offset: 0x205A318
        private void ImportFactionBountyBoard(FactionBountyBoard bountyBoard, ModelFactionBountyBoard modelFactionBountyBoard)
        {
            if ((*(0x3B0B636) & 1) != 0) {
                x0 = this;
                x1 = bountyBoard;
                x2 = modelFactionBountyBoard;
                x20 = this;
                x21 = modelFactionBountyBoard;
                x22 = bountyBoard;
                goto L_205A3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("FactionBounty item for {0} is invalid. There is no source faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FactionBounty item for {0} is invalid. Bounty is zero of pilot null" /* string literal */);
            *(0x3B0B636) = 1;
            L_205A3F0:
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            if (modelFactionBountyBoard == 0) goto L_205A7B4;
            if (MEM64(modelFactionBountyBoard + 0x10) == 0) {
                x0 = MEM64(modelFactionBountyBoard + 0x10);
                goto L_205A7B4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFactionBountyBoard + 0x10));
            local_50 = local_28;
            local_60 = local_38;
            local_0 = this;
            local_8 = bountyBoard;
            x0 = t1;
            x19 = 0;
            x26 = 0;
            x27 = 0;
            x28 = 0;
            L_205A444:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205A750;
            }
            if (x25 == 0) {
                x0 = t2;
                goto L_205A784;
            }
            if (MEM64(x25 + 0x10) == 0) {
                x0 = this.engine;
                x19 = (MEM64(x25 + 0x10) == 0 ? x19 : MEM64(x25 + 0x10));
                goto L_205A488;
            }
            if ((MEM64(x25 + 0x10) == 0 ? x19 : MEM64(x25 + 0x10)) == 0) {
                x0 = this.engine;
                goto L_205A7A4;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x25 + 0x10) == 0 ? x19 : MEM64(x25 + 0x10)) + 0x20);
                x19 = (MEM64(x25 + 0x10) == 0 ? x19 : MEM64(x25 + 0x10));
                goto L_205A490;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x25 + 0x10) == 0 ? x19 : MEM64(x25 + 0x10)) + 0x20);
            goto L_205A788;
            L_205A488:
            if (x0 == 0) {
                x1 = -1;
                goto L_205A788;
            }
            x1 = -1;
            L_205A490:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetPersonById(x0, x1);
            local_1c = MEM32(x25 + 0x18);
            if (MEM64(x25 + 0x20) == 0) {
                x0 = this.engine;
                x21 = t3;
                goto L_205A4C8;
            }
            if (x29 == 0) {
                x0 = this.engine;
                goto L_205A79C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = local_b10;
                x21 = t3;
                goto L_205A4D0;
            }
            x0 = this.engine;
            x1 = local_b10;
            goto L_205A78C;
            L_205A4C8:
            if (x0 == 0) {
                x1 = -1;
                goto L_205A78C;
            }
            x1 = -1;
            L_205A4D0:
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM64(x25 + 0x28) == 0) {
                x0 = this.engine;
                x23 = t4;
                x27 = (MEM64(x25 + 0x28) == 0 ? x27 : MEM64(x25 + 0x28));
                goto L_205A500;
            }
            if ((MEM64(x25 + 0x28) == 0 ? x27 : MEM64(x25 + 0x28)) == 0) {
                x0 = this.engine;
                goto L_205A798;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x25 + 0x28) == 0 ? x27 : MEM64(x25 + 0x28)) + 0x10);
                x23 = t4;
                x27 = (MEM64(x25 + 0x28) == 0 ? x27 : MEM64(x25 + 0x28));
                goto L_205A508;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x25 + 0x28) == 0 ? x27 : MEM64(x25 + 0x28)) + 0x10);
            goto L_205A790;
            L_205A500:
            if (x0 == 0) {
                x1 = -1;
                goto L_205A790;
            }
            x1 = -1;
            L_205A508:
            t5 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            local_40 = MEM64(x25 + 0x30);
            local_20 = ((MEM64(x25 + 0x30) & 0xff) != 0 ? (sp + 0x40) : x26);
            if ((MEM64(x25 + 0x30) & 0xff) == 0) {
                x24 = t5;
                goto L_205A56C;
            }
            t6 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            local_28 = 0;
            local_30 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x28), methodof(System.Nullable<Vector3>..ctor()));
            x24 = t5;
            x26 = ((MEM64(x25 + 0x30) & 0xff) != 0 ? (sp + 0x40) : x26);
            x9 = x28;
            goto L_205A578;
            L_205A56C:
            x22 = 0;
            x26 = 0;
            x9 = x28;
            L_205A578:
            local_10 = MEM64(x25 + 0x40);
            if (MEM64(x25 + 0x50) == 0) {
                x0 = this.engine;
                x28 = MEM64(x25 + 0x48);
                x9 = (MEM64(x25 + 0x50) == 0 ? x9 : MEM64(x25 + 0x50));
                goto L_205A5A8;
            }
            if ((MEM64(x25 + 0x50) == 0 ? x9 : MEM64(x25 + 0x50)) == 0) {
                x0 = this.engine;
                goto L_205A7A0;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x25 + 0x50) == 0 ? x9 : MEM64(x25 + 0x50)) + 0x10);
                x20 = (MEM64(x25 + 0x50) == 0 ? x9 : MEM64(x25 + 0x50));
                x28 = MEM64(x25 + 0x48);
                goto L_205A5B4;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x25 + 0x50) == 0 ? x9 : MEM64(x25 + 0x50)) + 0x10);
            goto L_205A794;
            L_205A5A8:
            if (x0 == 0) {
                x1 = -1;
                goto L_205A794;
            }
            x1 = -1;
            x20 = x9;
            L_205A5B4:
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = t7;
                goto L_205A5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = t7;
            L_205A5D8:
            t8 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_205A6A0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_205A604;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_205A604:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if (MEM32(x25 + 0x18) < 1) {
                x0 = t9;
                goto L_205A6F8;
            }
            if (((t9 ^ 1) & 1) != 0) {
                x0 = t9;
                goto L_205A6F8;
            }
            t10 = Pixelfactor.IP.Engine.BountyHelper.AddBounty(x25, bountyBoard, x21, MEM32(x25 + 0x18), ((((MEM64(x25 + 0x40) & 0xff) != 0 ? 1 : 0) & (x28 >= 0 ? 1 : 0)) != 0 ? MEM64(x25 + 0x40) : 0), ((((MEM64(x25 + 0x40) & 0xff) != 0 ? 1 : 0) & (x28 >= 0 ? 1 : 0)) != 0 ? x28 : 0));
            if (t10 == 0) {
                x0 = t10;
                goto L_205A7AC;
            }
            MEM64(t10 + 0x40) = x23;
            IL2CPP_WRITE_BARRIER((t10 + 0x40), x23);
            MEM64(t10 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((t10 + 0x28), x24);
            MEM64(t10 + 0x30) = x22;
            MEM64(t10 + 0x38) = x26;
            x28 = x20;
            goto L_205A444;
            L_205A6A0:
            if (bountyBoard == 0) goto L_205A7A8;
            t11 = System.String.Format("FactionBounty item for {0} is invalid. There is no source faction" /* string literal */, MEM64(bountyBoard + 0x20));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t11;
                x28 = x20;
                goto L_205A6E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t11;
            x28 = x20;
            L_205A6E8:
            UnityEngine.Debug.LogWarning(x21);
            goto L_205A444;
            L_205A6F8:
            if (bountyBoard == 0) goto L_205A7B0;
            t12 = System.String.Format("FactionBounty item for {0} is invalid. Bounty is zero of pilot null" /* string literal */, MEM64(bountyBoard + 0x20));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t12;
                x28 = x20;
                goto L_205A740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t12;
            x28 = x20;
            L_205A740:
            UnityEngine.Debug.LogWarning(x21);
            goto L_205A444;
            L_205A750:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_205A764:
            return;
            L_205A784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A79C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A7A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A7A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205A7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205A808;
            L_205A808:
            if (x1 != 1) {
                x19 = x0;
                goto L_205A848;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t13) == 0) goto L_205A764;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_205A848:
            x20 = 0;
            goto L_205A854;
            L_205A854:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_205A874;
            _Unwind_Resume(x19);
            L_205A874:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205B940 Offset: 0x205B940
        private void ImportFactionStats(FactionStats factionStats, ModelFactionStats modelFactionStats)
        {
            if ((*(0x3B0B637) & 1) != 0) {
                x0 = this;
                x1 = factionStats;
                x19 = factionStats;
                x2 = modelFactionStats;
                x20 = modelFactionStats;
                x21 = this;
                goto L_205B9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Value()));
            *(0x3B0B637) = 1;
            L_205B9CC:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (modelFactionStats == 0) goto L_205BB20;
            if (factionStats == 0) goto L_205BB20;
            Pixelfactor.IP.Engine.Factions.FactionStats.set_TotalShipsClaimed(factionStats, MEM32(modelFactionStats + 0x10));
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ReadFactionStatsUnitCounts(this, MEM64(modelFactionStats + 0x18));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ReadFactionStatsUnitCounts(this, MEM64(modelFactionStats + 0x20));
            if (t1 == 0) {
                x0 = t2;
                goto L_205BB20;
            }
            t3 = System.Collections.Generic.Dictionary<object, int>.GetEnumerator(t1);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t3;
            x21 = t2;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.GetEnumerator()));
            L_205BA58:
            t4 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_205BA84;
            }
            if (MEM64(factionStats + 0x38) == 0) {
                x0 = MEM64(factionStats + 0x38);
                goto L_205BB18;
            }
            System.Collections.Generic.Dictionary<object, int>.Add(MEM64(factionStats + 0x38), local_40, local_48);
            goto L_205BA58;
            L_205BA84:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            L_205BA90:
            if (x21 == 0) goto L_205BB20;
            t5 = System.Collections.Generic.Dictionary<object, int>.GetEnumerator(x21);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t5;
            L_205BAB8:
            t6 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext((sp + 0x30));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_205BAE4;
            }
            if (MEM64(factionStats + 0x30) == 0) {
                x0 = MEM64(factionStats + 0x30);
                goto L_205BB1C;
            }
            System.Collections.Generic.Dictionary<object, int>.Add(MEM64(factionStats + 0x30), local_40, local_48);
            goto L_205BAB8;
            L_205BAE4:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            L_205BAF0:
            MEM64(factionStats + 0x28) = MEM64(modelFactionStats + 0x28);
            return;
            L_205BB18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205BB1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205BB20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205BB34;
            L_205BB34:
            if (x1 != 1) {
                x22 = x0;
                goto L_205BB68;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_205BAF0;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x22 = x0;
            L_205BB68:
            x21 = 0;
            goto L_205BB74;
            L_205BB74:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            if (x21 == 0) goto L_205BBDC;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x22 = x0;
                goto L_205BBC0;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            if (MEM64(t9) == 0) {
                x23 = MEM64(t9);
                goto L_205BA90;
            }
            il2cpp_helper_0xAF5570(MEM64(t9));
            x22 = x0;
            L_205BBC0:
            x23 = 0;
            goto L_205BBCC;
            L_205BBCC:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            if (x23 != 0) goto L_205BBE4;
            L_205BBDC:
            _Unwind_Resume(x22);
            L_205BBE4:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205BCFC Offset: 0x205BCFC
        private Dictionary<UnitClass, int> ReadFactionStatsUnitCounts(Dictionary<ModelUnitClass, int> counts)
        {
            if ((*(0x3B0B638) & 1) != 0) {
                x1 = counts;
                x19 = &slot(typeof(System.Collections.Generic.Dictionary<UnitClass, int>));
                x20 = this;
                x21 = counts;
                goto L_205BDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<UnitClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<ModelUnitClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<ModelUnitClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<ModelUnitClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<ModelUnitClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<ModelUnitClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown unit class found in faction stats: " /* string literal */);
            *(0x3B0B638) = 1;
            x19 = &slot(typeof(System.Collections.Generic.Dictionary<UnitClass, int>));
            L_205BDCC:
            local_20 = f0;
            local_28 = f0;
            local_4c = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_205BF34;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0, 8);
            if (counts == 0) {
                x19 = x0;
                goto L_205BF34;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, int>.GetEnumerator(counts);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x19 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<ModelUnitClass, int>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<ModelUnitClass, int>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.Add()));
            x27 = &slot("Unknown unit class found in faction stats: " /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_205BE50:
            t2 = System.Collections.Generic.Dictionary.Enumerator<Int32Enum, int>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205BF00;
            }
            local_4c = local_30;
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = local_30;
                goto L_205BF30;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(this.engine, local_30);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = local_34;
                x22 = t3;
                goto L_205BE8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = local_34;
            x22 = t3;
            L_205BE8C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_205BEC0;
            }
            if (x21 < 1) {
                x0 = t4;
                goto L_205BE50;
            }
            System.Collections.Generic.Dictionary<object, int>.Add(x19, x22, x21);
            goto L_205BE50;
            L_205BEC0:
            t5 = System.Int32.ToString((sp + 0x4c));
            t6 = System.String.Concat(MEM64(x27), t5);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t6;
                goto L_205BEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t6;
            L_205BEF0:
            UnityEngine.Debug.LogWarning(x21);
            goto L_205BE50;
            L_205BF00:
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, int>.Dispose((sp + 0x20));
            L_205BF0C:
            return x19;
            L_205BF30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205BF34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205BF54;
            L_205BF54:
            if (x1 != 1) {
                x20 = x0;
                goto L_205BF88;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, int>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_205BF0C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_205BF88:
            x21 = 0;
            goto L_205BF94;
            L_205BF94:
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, int>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_205BFAC;
            _Unwind_Resume(x20);
            L_205BFAC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2046B48 Offset: 0x2046B48
        private void ImportPassengerGroups()
        {
            if ((*(0x3B0B639) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_2046C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ModelPassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerGroup));
            *(0x3B0B639) = 1;
            x20 = 0x3b0b000;
            L_2046C00:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2046E00;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2046E00;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x25 = &slot(methodof(System.Linq.Enumerable.Any<ModelPassengerGroup>()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelPassengerGroup>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.MoveNext()));
            L_2046C84:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2046D98;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_2046DEC;
            }
            if (MEM64(x21 + 0x98) == 0) {
                x0 = MEM64(x21 + 0x98);
                goto L_2046C84;
            }
            t3 = System.Linq.Enumerable.Any<object>(MEM64(x21 + 0x98));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2046C84;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2046DF0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x21 + 0x10));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t4;
                goto L_2046CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t4;
            L_2046CD8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2046C84;
            }
            if (MEM64(x21 + 0x98) == 0) {
                x0 = MEM64(x21 + 0x98);
                goto L_2046DF4;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x98));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_2046D10:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2046D54;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_2046D6C;
            Pixelfactor.IP.Engine.PassengerGroup.ctor(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPassengerGroup(this, x0, x20);
            goto L_2046D10;
            L_2046D54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_2046C84;
            }
            x20 = 0;
            goto L_2046DF8;
            L_2046D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2046DEC;
            L_2046D98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2046DA4:
            return;
            L_2046DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046DF8:
            il2cpp_helper_0xAF5570(x20);
            L_2046E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2046E34;
            L_2046E34:
            if (x1 != 1) {
                x19 = x0;
                goto L_2046E68;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_2046DA4;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2046E68:
            x20 = 0;
            goto L_2046E74;
            L_2046E74:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2046E8C;
            _Unwind_Resume(x19);
            L_2046E8C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205BFB8 Offset: 0x205BFB8
        private void ImportPassengerGroup(PassengerGroup passengerGroup, ModelPassengerGroup modelPassengerGroup)
        {
            if ((*(0x3B0B63A) & 1) != 0) {
                x0 = this;
                x1 = passengerGroup;
                x19 = passengerGroup;
                x2 = modelPassengerGroup;
                x20 = modelPassengerGroup;
                x21 = this;
                goto L_205BFF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B63A) = 1;
            L_205BFF0:
            if (modelPassengerGroup == 0) goto L_205C0EC;
            if (passengerGroup == 0) goto L_205C0EC;
            MEM32(passengerGroup + 0x48) = MEM32(modelPassengerGroup + 0x10);
            Pixelfactor.IP.Engine.PassengerGroup.Init(passengerGroup);
            if (MEM64(modelPassengerGroup + 0x18) == 0) {
                x0 = this.engine;
                goto L_205C024;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPassengerGroup + 0x18) + 0x10);
                goto L_205C02C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPassengerGroup + 0x18) + 0x10);
            goto L_205C0EC;
            L_205C024:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C0EC;
            }
            x1 = -1;
            L_205C02C:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            Pixelfactor.IP.Engine.PassengerGroup.set_CurrentUnit(passengerGroup, t1);
            if (MEM64(modelPassengerGroup + 0x20) == 0) {
                x0 = this.engine;
                goto L_205C05C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPassengerGroup + 0x20) + 0x10);
                goto L_205C064;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPassengerGroup + 0x20) + 0x10);
            goto L_205C0EC;
            L_205C05C:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C0EC;
            }
            x1 = -1;
            L_205C064:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(passengerGroup + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((passengerGroup + 0x40), t2);
            if (MEM64(modelPassengerGroup + 0x28) == 0) {
                x0 = this.engine;
                goto L_205C0E4;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelPassengerGroup + 0x28) + 0x10);
                goto L_205C0EC;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelPassengerGroup + 0x28) + 0x10);
            L_205C090:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(passengerGroup + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((passengerGroup + 0x20), t3);
            MEM32((passengerGroup + 0x20) + 0x1C) = MEM32(modelPassengerGroup + 0x30);
            MEM64((passengerGroup + 0x20) + 0x10) = MEM64(modelPassengerGroup + 0x38);
            if (((MEM32(modelPassengerGroup + 0x40) >> 31) & 1) != 0) goto L_205C0F0;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(modelPassengerGroup + 0x40));
            x8 = 0;
            goto L_205C0F4;
            L_205C0E4:
            if (x0 != 0) {
                x1 = -1;
                goto L_205C090;
            }
            x1 = -1;
            L_205C0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205C0F0:
            x8 = 0;
            L_205C0F4:
            MEM64(passengerGroup + 0x10) = x8;
            return;
        }

        // RVA: 0x2049AD0 Offset: 0x2049AD0
        private void ImportJobs()
        {
            if ((*(0x3B0B63B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2049B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ModelJob>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B63B) = 1;
            L_2049B7C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2049EB4;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2049EB4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(methodof(System.Linq.Enumerable.Any<ModelJob>()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelJob>.GetEnumerator()));
            L_2049BF0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2049E44;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_2049EA0;
            }
            if (*(0x3B0B0A8) == 0) {
                x0 = *(0x3B0B0A8);
                goto L_2049BF0;
            }
            t3 = System.Linq.Enumerable.Any<object>(*(0x3B0B0A8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2049BF0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2049EA4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, *(0x3B0B010));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x27 = t4;
                goto L_2049C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = 0x3b0b000;
            x27 = t4;
            L_2049C44:
            t5 = UnityEngine.Object.op_Equality(x27, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_2049BF0;
            }
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = MEM64(x20 + 0xA8);
                goto L_2049EA8;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0xA8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_2049C7C:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2049CF4;
            }
            if (x29 == 0) {
                x0 = t7;
                goto L_2049D0C;
            }
            t8 = INDIRECT_CALL(MEM64(local_b0 + 0x178))(x29, MEM64(local_b0 + 0x180), x2, x3, x4, x5, x6, x7);
            t9 = Pixelfactor.IP.Engine.SaveGame.MissionSpecCreator.CreateMissionSpecFromType(t8, x27);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t9;
                x28 = t8;
                goto L_2049CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t9;
            x28 = t8;
            L_2049CC8:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_2049D14;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportJob(this, x20, x29, x27);
            goto L_2049C7C;
            L_2049CF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x27 = 0;
                goto L_2049BF0;
            }
            x27 = 0;
            goto L_2049EAC;
            L_2049D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2049EA0;
            L_2049D14:
            il2cpp_helper_0xB0E95C(typevar(Pixelfactor.IP.Common.JobType));
            il2cpp_helper_0xB0E95C(typeof(System.Type));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = x0;
                goto L_2049D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = x0;
            L_2049D3C:
            t11 = System.Type.GetTypeFromHandle(x20);
            local_8 = x28;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.JobType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Enum));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = x0;
                x27 = t11;
                goto L_2049D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = x0;
            x27 = t11;
            L_2049D80:
            t12 = System.Enum.GetName(x27, x20);
            il2cpp_helper_0xB0E95C("Failed to create mission spec for type: " /* string literal */);
            t13 = System.String.Concat(x0, t12);
            il2cpp_helper_0xB0E95C(typeof(System.ApplicationException));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x20 = x0;
                x27 = t13;
                goto L_2049DD0;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x27 = t13;
            goto L_2049EA0;
            L_2049DD0:
            System.ApplicationException.ctor(x20, x27);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportJobs()));
            il2cpp_helper_0xB0EA70(x20);
            goto L_2049EA0;
            L_2049E44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2049E58:
            return;
            L_2049EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049EA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2049EAC:
            il2cpp_helper_0xAF5570(x27);
            L_2049EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2049EEC;
            L_2049EEC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2049F28;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t14) == 0) goto L_2049E58;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x19 = x0;
            L_2049F28:
            x20 = 0;
            goto L_2049F34;
            L_2049F34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2049F54;
            _Unwind_Resume(x19);
            L_2049F54:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205C108 Offset: 0x205C108
        private void ImportJob(MissionSpec job, ModelJob modelJob, Unit unit)
        {
            if ((*(0x3B0B63C) & 1) != 0) {
                x0 = this;
                x1 = job;
                x19 = job;
                x2 = modelJob;
                x20 = modelJob;
                x21 = this;
                x22 = unit;
                x3 = unit;
                goto L_205C1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob));
            *(0x3B0B63C) = 1;
            L_205C1A4:
            if (modelJob == 0) goto L_205C624;
            if (job == 0) goto L_205C624;
            MEM32(job + 0x48) = MEM32(modelJob + 0x10);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetUnit(job, unit, 0);
            t1 = INDIRECT_CALL(MEM64(MEM64(modelJob) + 0x178))(modelJob, MEM64(MEM64(modelJob) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.engine == 0) {
                x0 = t1;
                goto L_205C624;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetMissionPrefab(this.engine, t1);
            MEM64(job + 0x38) = t2;
            IL2CPP_WRITE_BARRIER((job + 0x38), t2);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.Init(job);
            if (MEM64(modelJob + 0x28) == 0) {
                x0 = this.engine;
                goto L_205C224;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelJob + 0x28) + 0x10);
                goto L_205C22C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelJob + 0x28) + 0x10);
            goto L_205C624;
            L_205C224:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C624;
            }
            x1 = -1;
            L_205C22C:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetFaction(job, t3, 0);
            MEM64(job + 0x28) = MEM64(modelJob + 0x18);
            MEM64(job + 0x40) = MEM64(modelJob + 0x20);
            t4 = INDIRECT_CALL(MEM64(MEM64(job) + 0x228))(job, MEM64(MEM64(job) + 0x230), x2, x3, x4, x5, x6, x7);
            if ((t4 - 1) > 3) goto L_205C560;
            goto (0x205c294 + MEM8(0x2b43e9a[(t4 - 1)])); // indirect jump / switch
            L_205C560:
            return;
            L_205C624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(modelJob);
            il2cpp_helper_0xB0EE7C(job);
        }

        // RVA: 0x205C638 Offset: 0x205C638
        private FleetSpawnParams ImportFleetSpawnParams(ModelFleetSpawnParams modelFleetSpawnParams)
        {
            if ((*(0x3B0B63D) & 1) != 0) {
                x1 = modelFleetSpawnParams;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
                x20 = this;
                x21 = modelFleetSpawnParams;
                x22 = 0x3b0b000;
                goto L_205C6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>.GetEnumerator()));
            *(0x3B0B63D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
            x22 = 0x3b0b000;
            L_205C6C0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_205C940;
            Pixelfactor.IP.Engine.FleetSpawnParams.ctor(x0);
            if (modelFleetSpawnParams == 0) {
                x19 = x0;
                goto L_205C940;
            }
            if (MEM64(modelFleetSpawnParams + 0x58) == 0) {
                x0 = this.engine;
                x19 = x0;
                goto L_205C6FC;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawnParams + 0x58) + 0x10);
                x19 = x0;
                goto L_205C704;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawnParams + 0x58) + 0x10);
            x19 = x0;
            goto L_205C940;
            L_205C6FC:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C940;
            }
            x1 = -1;
            L_205C704:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x19 + 0x58) = t1;
            IL2CPP_WRITE_BARRIER((x19 + 0x58), t1);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64((x19 + 0x58) - 0x10) = f0;
            MEM64((x19 + 0x58) - 0x8) = f1;
            MEM32((x19 + 0x58) - 0x8) = f2;
            if (MEM64(modelFleetSpawnParams + 0x40) == 0) {
                x0 = this.engine;
                x22 = (x19 + 0x58);
                goto L_205C750;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawnParams + 0x40) + 0x10);
                goto L_205C758;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawnParams + 0x40) + 0x10);
            x22 = (x19 + 0x58);
            goto L_205C940;
            L_205C750:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C940;
            }
            x1 = -1;
            L_205C758:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x19 + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = MEM64(modelFleetSpawnParams + 0x18);
                goto L_205C78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = MEM64(modelFleetSpawnParams + 0x18);
            L_205C78C:
            t3 = Pixelfactor.IP.Engine.EngineASX.LoadFleet(x22);
            MEM64(x19 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), t3);
            if (MEM64(modelFleetSpawnParams + 0x10) == 0) {
                x0 = this.engine;
                goto L_205C7C0;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawnParams + 0x10) + 0x10);
                goto L_205C7C8;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawnParams + 0x10) + 0x10);
            goto L_205C940;
            L_205C7C0:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C940;
            }
            x1 = -1;
            L_205C7C8:
            t4 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(x19 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t4);
            MEM64(x19 + 0x30) = MEM64(modelFleetSpawnParams + 0x30);
            IL2CPP_WRITE_BARRIER((x19 + 0x30), MEM64(modelFleetSpawnParams + 0x30));
            if (MEM64(modelFleetSpawnParams + 0x28) == 0) {
                x0 = this.engine;
                goto L_205C808;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawnParams + 0x28) + 0x10);
                goto L_205C810;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawnParams + 0x28) + 0x10);
            goto L_205C940;
            L_205C808:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C940;
            }
            x1 = -1;
            L_205C810:
            t5 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x19 + 0x28) = t5;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t5);
            if (MEM64(modelFleetSpawnParams + 0x20) == 0) {
                x0 = this.engine;
                goto L_205C840;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelFleetSpawnParams + 0x20) + 0x10);
                goto L_205C848;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelFleetSpawnParams + 0x20) + 0x10);
            goto L_205C940;
            L_205C840:
            if (x0 == 0) {
                x1 = -1;
                goto L_205C940;
            }
            x1 = -1;
            L_205C848:
            t6 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x19 + 0x20) = t6;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), t6);
            if (MEM64(modelFleetSpawnParams + 0x38) == 0) {
                x0 = MEM64(modelFleetSpawnParams + 0x38);
                goto L_205C940;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelFleetSpawnParams + 0x38));
            x0 = t7;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.Add()));
            L_205C894:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_205C914;
            }
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetSpawnShipParams(this, 0);
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                x1 = t9;
                goto L_205C938;
            }
            MEM32(MEM64(x19 + 0x38) + 0x1C) = (MEM32(MEM64(x19 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x38);
                x1 = t9;
                goto L_205C93C;
            }
            if (MEM64(MEM64(x19 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x38);
                x1 = t9;
                x9 = MEM64(x23);
                goto L_205C900;
            }
            MEM32(MEM64(x19 + 0x38) + 0x18) = (MEM64(MEM64(x19 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x38) + 0x10) + MEM64(MEM64(x19 + 0x38) + 0x18)) + 0x20) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x38) + 0x10) + MEM64(MEM64(x19 + 0x38) + 0x18)) + 0x20), t9);
            goto L_205C894;
            L_205C900:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_205C894;
            L_205C914:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_205C920:
            return x19;
            L_205C938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205C93C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205C940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205C950;
            L_205C950:
            if (x1 != 1) {
                x20 = x0;
                goto L_205C984;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t10) == 0) goto L_205C920;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_205C984:
            x21 = 0;
            goto L_205C990;
            L_205C990:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_205C9A8;
            _Unwind_Resume(x20);
            L_205C9A8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205C9B4 Offset: 0x205C9B4
        private FleetSpawnShipParams ImportFleetSpawnShipParams(ModelFleetSpawnParamsItem modelFleetSpawnParamsItem)
        {
            if ((*(0x3B0B63E) & 1) != 0) {
                x1 = modelFleetSpawnParamsItem;
                x19 = modelFleetSpawnParamsItem;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
                goto L_205C9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
            *(0x3B0B63E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
            L_205C9FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_205CA98;
            Pixelfactor.IP.Engine.FleetSpawnShipParams.ctor(x0);
            if (modelFleetSpawnParamsItem == 0) goto L_205CA98;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205CA98;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(this.engine, MEM32(modelFleetSpawnParamsItem + 0x20));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(modelFleetSpawnParamsItem + 0x10);
                goto L_205CA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = MEM64(modelFleetSpawnParamsItem + 0x10);
            L_205CA58:
            t2 = Pixelfactor.IP.Engine.EngineASX.LoadPerson(x21);
            MEM64(x20 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            MEM64(x20 + 0x18) = MEM64(modelFleetSpawnParamsItem + 0x18);
            IL2CPP_WRITE_BARRIER((x20 + 0x18), MEM64(modelFleetSpawnParamsItem + 0x18));
            return x20;
            L_205CA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204A884 Offset: 0x204A884
        private void ImportMissions()
        {
            if ((*(0x3B0B63F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_204A8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMission>.GetEnumerator()));
            *(0x3B0B63F) = 1;
            L_204A8D8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_204A950;
            if (MEM64(this.savedGame + 0x60) == 0) {
                x0 = MEM64(this.savedGame + 0x60);
                goto L_204A950;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x60));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.Dispose()));
            L_204A914:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_204A934;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportMission(this, 0);
            goto L_204A914;
            L_204A934:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_204A940:
            return;
            L_204A950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204A958:
            if (x1 != 1) {
                x20 = x0;
                goto L_204A98C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_204A940;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_204A98C:
            x19 = 0;
            goto L_204A998;
            L_204A998:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_204A9B0;
            _Unwind_Resume(x20);
            L_204A9B0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205CA9C Offset: 0x205CA9C
        private void ImportMission(ModelMission modelMission)
        {
            if ((*(0x3B0B640) & 1) != 0) {
                x1 = modelMission;
                x19 = &slot(typevar(Pixelfactor.IP.Common.MissionType));
                x20 = modelMission;
                x21 = &slot(typeof(System.Type));
                x23 = this;
                goto L_205CC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.ItemOrDefault<MissionStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.CourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.MissionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.MissionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MissionObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MissionStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Mission>()));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Unknown/mission mission stage imported" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Unknown/mission mission objective imported" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Undefined mission type: {0}" /* string literal */);
            *(0x3B0B640) = 1;
            x19 = &slot(typevar(Pixelfactor.IP.Common.MissionType));
            x21 = &slot(typeof(System.Type));
            L_205CC94:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x19);
                goto L_205CCB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x19);
            L_205CCB0:
            t1 = System.Type.GetTypeFromHandle(x21);
            if (modelMission == 0) {
                x0 = t1;
                goto L_205D274;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(modelMission) + 0x178))(modelMission, MEM64(MEM64(modelMission) + 0x180), x2, x3, x4, x5, x6, x7);
            local_18 = t2;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.MissionType));
            if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Common.MissionType));
                x21 = t1;
                x22 = x0;
                goto L_205CD10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
            x19 = &slot(typeof(Pixelfactor.IP.Common.MissionType));
            x21 = t1;
            x22 = x0;
            L_205CD10:
            t3 = System.Enum.IsDefined(x21, x22);
            if ((t3 & 1) == 0) {
                x26 = &slot(typeof(UnityEngine.Debug));
                goto L_205CDC0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(modelMission) + 0x178))(modelMission, MEM64(MEM64(modelMission) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x19 = MEM32(modelMission + 0x14);
                x26 = &slot(typeof(UnityEngine.Debug));
                goto L_205CE28;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM32(modelMission + 0x14);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = &slot(typeof(UnityEngine.Debug));
                goto L_205CD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM32(modelMission + 0x14);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(typeof(UnityEngine.Debug));
            L_205CD5C:
            if (*(0x3B067FB) != 0) goto L_205CD7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_205CD7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_205CD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_205CD90:
            t5 = INDIRECT_CALL(MEM64(MEM64(modelMission) + 0x178))(modelMission, MEM64(MEM64(modelMission) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t5;
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_205D274;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.InstantiateMission(MEM64(MEM64(x0 + 0xB8) + 0x10), t5);
            x0 = t6;
            goto L_205CE38;
            L_205CDC0:
            t7 = INDIRECT_CALL(MEM64(MEM64(modelMission) + 0x178))(modelMission, MEM64(MEM64(modelMission) + 0x180), x2, x3, x4, x5, x6, x7);
            local_18 = t7;
            il2cpp_helper_0xB0EA88(MEM64(x19));
            t8 = System.String.Format("Undefined mission type: {0}" /* string literal */, x0);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = t8;
                goto L_205CE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = t8;
            L_205CE18:
            UnityEngine.Debug.LogError(x19);
            goto L_205D814;
            L_205CE28:
            t9 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            x0 = t9;
            L_205CE38:
            if (x0 == 0) {
                x21 = x0;
                goto L_205D274;
            }
            MEM32(x0 + 0x84) = x19;
            MEM64(x0 + 0x20) = MEM64(modelMission + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(modelMission + 0x18));
            MEM8(x0 + 0x19) = MEM8(modelMission + 0x20);
            MEM8(x0 + 0x18) = MEM8(modelMission + 0x21);
            t10 = UnityEngine.Component.get_gameObject(x0);
            if (t10 == 0) {
                x0 = t10;
                x21 = x0;
                goto L_205D274;
            }
            UnityEngine.GameObject.SetActive(t10, MEM8(modelMission + 0x28));
            Pixelfactor.IP.Engine.Mission.Init(x0);
            MEM8(x0 + 0x54) = MEM8(modelMission + 0x29);
            MEM8(x0 + 0x2C) = MEM8(modelMission + 0x2A);
            MEM8(x0 + 0x70) = MEM8(modelMission + 0x2B);
            if (MEM64(modelMission + 0x30) == 0) {
                x0 = this.engine;
                x19 = MEM32(modelMission + 0x24);
                x21 = x0;
                goto L_205CEC0;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelMission + 0x30) + 0x10);
                x19 = MEM32(modelMission + 0x24);
                x21 = x0;
                goto L_205CEC8;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelMission + 0x30) + 0x10);
            x19 = MEM32(modelMission + 0x24);
            x21 = x0;
            goto L_205D274;
            L_205CEC0:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205CEC8:
            t11 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(x21 + 0x48) = t11;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t11);
            if (MEM64(modelMission + 0x38) == 0) {
                x0 = this.engine;
                goto L_205CEF4;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelMission + 0x38) + 0x10);
            goto L_205CEF8;
            L_205CEF4:
            x1 = -1;
            L_205CEF8:
            local_c = x19;
            local_10 = this;
            if (x0 == 0) goto L_205D274;
            t12 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(x21 + 0x40) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t12);
            MEM32((x21 + 0x40) - 0x18) = MEM32(modelMission + 0x40);
            MEM32((x21 + 0x40) + 0x10) = MEM32(modelMission + 0x44);
            MEM64((x21 + 0x40) + 0x38) = MEM64(modelMission + 0x48);
            MEM64((x21 + 0x40) + 0x18) = MEM64(modelMission + 0x50);
            if (MEM64(modelMission + 0x60) == 0) goto L_205D274;
            x19 = &slot("{0}: Unknown/mission mission stage imported" /* string literal */);
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MissionStage>()));
            x23 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<MissionStage>.get_Item()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Item()));
            x8 = MEM64(modelMission + 0x60);
            L_205CF7C:
            if (x23 >= MEM32(x8 + 0x18)) goto L_205D0C0;
            t13 = INDIRECT_CALL(MEM64(MEM64(modelMission) + 0x178))(modelMission, MEM64(MEM64(modelMission) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t13 == 0) goto L_205CFB8;
            if (MEM64(x21 + 0x68) == 0) {
                x0 = MEM64(x21 + 0x68);
                goto L_205D274;
            }
            t14 = System.Collections.Generic.List<object>.get_Item(MEM64(x21 + 0x68), x23);
            x24 = t14;
            goto L_205D034;
            L_205CFB8:
            t15 = UnityEngine.Component.get_transform(x21);
            t16 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t15);
            if (MEM64(x21 + 0x68) == 0) {
                x0 = t16;
                goto L_205D274;
            }
            MEM32(MEM64(x21 + 0x68) + 0x1C) = (MEM32(MEM64(x21 + 0x68) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x68) + 0x10) == 0) {
                x0 = t16;
                goto L_205D274;
            }
            if (MEM64(MEM64(x21 + 0x68) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x68) + 0x10) + 0x18)) {
                x10 = local_b0;
                x24 = t16;
                x8 = MEM64(x21 + 0x68);
                goto L_205D01C;
            }
            MEM32(MEM64(x21 + 0x68) + 0x18) = (MEM64(MEM64(x21 + 0x68) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x68) + 0x10) + MEM64(MEM64(x21 + 0x68) + 0x18)) + 0x20) = t16;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x68) + 0x10) + MEM64(MEM64(x21 + 0x68) + 0x18)) + 0x20), t16);
            x24 = t16;
            goto L_205D034;
            L_205D01C:
            System.Collections.Generic.List<object>.AddWithResize(x8, x24);
            L_205D034:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_205D044;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_205D044:
            t17 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t17 & 1) == 0) goto L_205D07C;
            if (MEM64(modelMission + 0x60) == 0) {
                x0 = MEM64(modelMission + 0x60);
                goto L_205D274;
            }
            t18 = System.Collections.Generic.List<object>.get_Item(MEM64(modelMission + 0x60), x23);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportMissionStage(t18, x24, t18);
            goto L_205D0B0;
            L_205D07C:
            t19 = System.String.Format(MEM64(x19), x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t19;
                goto L_205D0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t19;
            L_205D0A4:
            UnityEngine.Debug.LogError(x24);
            L_205D0B0:
            if (MEM64(modelMission + 0x60) != 0) {
                x23 = (x23 + 1);
                x8 = MEM64(modelMission + 0x60);
                goto L_205CF7C;
            }
            goto L_205D274;
            L_205D0C0:
            t20 = Pixelfactor.Unity.Utils.CollectionExtensions.ItemOrDefault<object>(MEM64(x21 + 0x68), x19);
            MEM64(x21 + 0x30) = t20;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t20);
            if (MEM64(modelMission + 0x58) == 0) goto L_205D274;
            x22 = 0;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MissionObjective>()));
            x25 = &slot(methodof(System.Collections.Generic.List<MissionObjective>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Item()));
            x8 = MEM64(modelMission + 0x58);
            L_205D118:
            if (x22 >= MEM32(x8 + 0x18)) goto L_205D278;
            t21 = INDIRECT_CALL(MEM64(MEM64(modelMission) + 0x178))(modelMission, MEM64(MEM64(modelMission) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t21 == 0) goto L_205D15C;
            if (MEM64(x21 + 0x60) == 0) {
                x0 = MEM64(x21 + 0x60);
                goto L_205D274;
            }
            t22 = System.Collections.Generic.List<object>.get_Item(MEM64(x21 + 0x60), x22);
            x23 = t22;
            goto L_205D1D8;
            L_205D15C:
            t23 = UnityEngine.Component.get_transform(x21);
            t24 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t23);
            if (MEM64(x21 + 0x60) == 0) {
                x0 = t24;
                goto L_205D274;
            }
            MEM32(MEM64(x21 + 0x60) + 0x1C) = (MEM32(MEM64(x21 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x60) + 0x10) == 0) {
                x0 = t24;
                goto L_205D274;
            }
            if (MEM64(MEM64(x21 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x60) + 0x10) + 0x18)) {
                x10 = MEM64(x25);
                x23 = t24;
                x8 = MEM64(x21 + 0x60);
                goto L_205D1C0;
            }
            MEM32(MEM64(x21 + 0x60) + 0x18) = (MEM64(MEM64(x21 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x60) + 0x10) + MEM64(MEM64(x21 + 0x60) + 0x18)) + 0x20) = t24;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x60) + 0x10) + MEM64(MEM64(x21 + 0x60) + 0x18)) + 0x20), t24);
            x23 = t24;
            goto L_205D1D8;
            L_205D1C0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x23);
            L_205D1D8:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_205D1E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_205D1E8:
            t25 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t25 & 1) == 0) goto L_205D234;
            if (MEM64(modelMission + 0x58) == 0) {
                x0 = MEM64(modelMission + 0x58);
                goto L_205D274;
            }
            t26 = System.Collections.Generic.List<object>.get_Item(MEM64(modelMission + 0x58), x22);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportMissionObjective(t26, x23, t26);
            if (x23 == 0) goto L_205D274;
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Init(x23, x21);
            goto L_205D268;
            L_205D234:
            t27 = System.String.Format(local_b0, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t27;
                goto L_205D25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t27;
            L_205D25C:
            UnityEngine.Debug.LogError(x23);
            L_205D268:
            if (MEM64(modelMission + 0x58) != 0) {
                x22 = (x22 + 1);
                x8 = MEM64(modelMission + 0x58);
                goto L_205D118;
            }
            L_205D274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205D278:
            if (MEM8(MEM64(x21) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Missions.CourierMission) + 0x12C)) {
                x8 = MEM64(x21);
                x9 = MEM8(MEM64(x21) + 0x12C);
                goto L_205D2AC;
            }
            if (MEM64((MEM64(MEM64(x21) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.CourierMission) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Missions.CourierMission)) goto L_205D37C;
            x8 = MEM64(x21);
            x9 = MEM8(MEM64(x21) + 0x12C);
            L_205D2AC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission) + 0x12C)) goto L_205D2D8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission)) goto L_205D3C8;
            L_205D2D8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission) + 0x12C)) goto L_205D304;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission)) goto L_205D534;
            L_205D304:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission) + 0x12C)) goto L_205D780;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission)) goto L_205D780;
            if (MEM8(MEM64(modelMission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission);
                goto L_205D840;
            }
            if (MEM64((MEM64(MEM64(modelMission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission);
                goto L_205D840;
            }
            if (MEM64(modelMission + 0x68) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D728;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x68) + 0x10);
                goto L_205D730;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x68) + 0x10);
            goto L_205D274;
            L_205D37C:
            if (MEM8(MEM64(modelMission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission);
                goto L_205D840;
            }
            if (MEM64((MEM64(MEM64(modelMission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission);
                goto L_205D840;
            }
            if (MEM64(modelMission + 0x68) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D5A4;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x68) + 0x10);
                goto L_205D5AC;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x68) + 0x10);
            goto L_205D274;
            L_205D3C8:
            if (MEM8(MEM64(modelMission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission);
                goto L_205D840;
            }
            if (MEM64((MEM64(MEM64(modelMission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission);
                goto L_205D840;
            }
            if (MEM64(modelMission + 0x68) == 0) {
                x0 = MEM64(modelMission + 0x68);
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission);
                goto L_205D274;
            }
            t28 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelMission + 0x68));
            local_30 = t7;
            local_40 = local_28;
            x0 = t28;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_205D438:
            t29 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t29 & 1) == 0) {
                x0 = t29;
                goto L_205D500;
            }
            if (local_28 == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D460;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(local_28 + 0x10);
                goto L_205D468;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(local_28 + 0x10);
            goto L_205D834;
            L_205D460:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D834;
            }
            x1 = -1;
            L_205D468:
            t30 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t30;
                goto L_205D484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t30;
            L_205D484:
            t31 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t31 & 1) == 0) {
                x0 = t31;
                goto L_205D438;
            }
            if (MEM64(x21 + 0xC0) == 0) {
                x0 = MEM64(x21 + 0xC0);
                goto L_205D838;
            }
            MEM32(MEM64(x21 + 0xC0) + 0x1C) = (MEM32(MEM64(x21 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xC0) + 0x10) == 0) {
                x0 = MEM64(x21 + 0xC0);
                goto L_205D83C;
            }
            if (MEM64(MEM64(x21 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0xC0);
                x9 = MEM64(x24);
                goto L_205D4E8;
            }
            MEM32(MEM64(x21 + 0xC0) + 0x18) = (MEM64(MEM64(x21 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xC0) + 0x10) + MEM64(MEM64(x21 + 0xC0) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xC0) + 0x10) + MEM64(MEM64(x21 + 0xC0) + 0x18)) + 0x20), x22);
            goto L_205D438;
            L_205D4E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_205D438;
            L_205D500:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_205D514:
            MEM8(x21 + 0x90) = MEM8(modelMission + 0x70);
            if (MEM64(modelMission + 0x78) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D678;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x78) + 0x10);
                goto L_205D680;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x78) + 0x10);
            goto L_205D274;
            L_205D534:
            if (MEM8(MEM64(modelMission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission);
                goto L_205D840;
            }
            if (MEM64((MEM64(MEM64(modelMission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission);
                goto L_205D840;
            }
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission);
                goto L_205D274;
            }
            t32 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(MEM64(x19 + 0x28), MEM32(modelMission + 0x68));
            MEM64(x21 + 0x98) = t32;
            IL2CPP_WRITE_BARRIER((x21 + 0x98), t32);
            if (MEM64(modelMission + 0x70) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D708;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x70) + 0x10);
                goto L_205D710;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x70) + 0x10);
            goto L_205D274;
            L_205D5A4:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D5AC:
            t33 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x21 + 0xB0) = t33;
            IL2CPP_WRITE_BARRIER((x21 + 0xB0), t33);
            if (MEM64(modelMission + 0x70) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D5DC;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x70) + 0x10);
                goto L_205D5E4;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x70) + 0x10);
            goto L_205D274;
            L_205D5DC:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D5E4:
            t34 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x21 + 0x98) = t34;
            IL2CPP_WRITE_BARRIER((x21 + 0x98), t34);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_205D274;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            if (MEM64(modelMission + 0x78) == 0) goto L_205D274;
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D274;
            }
            t35 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(x19 + 0x28), MEM32(MEM64(modelMission + 0x78) + 0x10));
            MEM64(x0 + 0x10) = t35;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t35);
            if (MEM64(modelMission + 0x78) == 0) goto L_205D274;
            MEM32(x0 + 0x18) = MEM32(MEM64(modelMission + 0x78) + 0x14);
            MEM64(x21 + 0x88) = x0;
            IL2CPP_WRITE_BARRIER((x21 + 0x88), x0);
            MEM8((x21 + 0x88) + 0x18) = MEM8(modelMission + 0x80);
            goto L_205D780;
            L_205D678:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D680:
            t36 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            MEM64(x21 + 0xA8) = t36;
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), t36);
            if (MEM64(modelMission + 0x80) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D6B0;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x80) + 0x10);
                goto L_205D6B8;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x80) + 0x10);
            goto L_205D274;
            L_205D6B0:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D6B8:
            t37 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x21 + 0xB8) = t37;
            IL2CPP_WRITE_BARRIER((x21 + 0xB8), t37);
            if (MEM64(modelMission + 0x88) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D6E8;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x88) + 0x10);
                goto L_205D6F0;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x88) + 0x10);
            goto L_205D274;
            L_205D6E8:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D6F0:
            t38 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(x0, x1);
            MEM64(x21 + 0xB0) = t38;
            x0 = (x21 + 0xB0);
            x1 = t38;
            goto L_205D77C;
            L_205D708:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D710:
            t39 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x21 + 0x90) = t39;
            x0 = (x21 + 0x90);
            x1 = t39;
            goto L_205D77C;
            L_205D728:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D730:
            t40 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x21 + 0xA0) = t40;
            IL2CPP_WRITE_BARRIER((x21 + 0xA0), t40);
            if (MEM64(modelMission + 0x70) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_205D760;
            }
            if (MEM64(x19 + 0x28) != 0) {
                x0 = MEM64(x19 + 0x28);
                x1 = MEM32(MEM64(modelMission + 0x70) + 0x10);
                goto L_205D768;
            }
            x0 = MEM64(x19 + 0x28);
            x1 = MEM32(MEM64(modelMission + 0x70) + 0x10);
            goto L_205D274;
            L_205D760:
            if (x0 == 0) {
                x1 = -1;
                goto L_205D274;
            }
            x1 = -1;
            L_205D768:
            t41 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x21 + 0x98) = t41;
            x0 = (x21 + 0x98);
            x1 = t41;
            L_205D77C:
            IL2CPP_WRITE_BARRIER(x0, x1);
            L_205D780:
            t42 = UnityEngine.Component.get_transform(x21);
            if (MEM64(x19 + 0x28) == 0) {
                x0 = t42;
                goto L_205D274;
            }
            if (MEM64(MEM64(x19 + 0x28) + 0x678) == 0) {
                x0 = MEM64(MEM64(x19 + 0x28) + 0x678);
                x19 = t42;
                goto L_205D274;
            }
            t43 = UnityEngine.Component.get_transform(MEM64(MEM64(x19 + 0x28) + 0x678));
            if (t42 == 0) {
                x0 = t43;
                x19 = t42;
                goto L_205D274;
            }
            UnityEngine.Transform.SetParent(t42, t43);
            t44 = UnityEngine.Component.get_transform(x21);
            if (*(0x3B0666F) != 0) {
                x0 = t44;
                x19 = t44;
                x20 = 0x3b06000;
                goto L_205D7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t44;
            x20 = 0x3b06000;
            L_205D7EC:
            if (x19 == 0) goto L_205D274;
            UnityEngine.Transform.set_localPosition(x19, 0);
            L_205D814:
            return;
            L_205D834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205D838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205D83C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205D840:
            il2cpp_helper_0xB0EE7C(x20);
            goto L_205D860;
            L_205D860:
            if (x1 != 1) {
                x22 = x0;
                goto L_205D8A0;
            }
            t45 = __cxa_begin_catch(x0);
            t46 = __cxa_end_catch(t45);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t45) == 0) goto L_205D514;
            il2cpp_helper_0xAF5570(MEM64(t45));
            x22 = x0;
            L_205D8A0:
            x23 = 0;
            goto L_205D8AC;
            L_205D8AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x23 != 0) goto L_205D8CC;
            _Unwind_Resume(x22);
            L_205D8CC:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205D8D8 Offset: 0x205D8D8
        private void ImportMissionStage(MissionStage missionStage, ModelMissionStage modelMissionStage)
        {
            if (modelMissionStage == 0) {
                x0 = this;
                x1 = missionStage;
                x2 = modelMissionStage;
                goto L_205D91C;
            }
            if (missionStage == 0) goto L_205D91C;
            MEM8(missionStage + 0x18) = MEM8(modelMissionStage + 0x18);
            MEM64(missionStage + 0x20) = MEM64(modelMissionStage + 0x20);
            IL2CPP_WRITE_BARRIER((missionStage + 0x20), MEM64(modelMissionStage + 0x20));
            MEM8((missionStage + 0x20) + 0x8) = MEM8(modelMissionStage + 0x28);
            return;
            L_205D91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205D920 Offset: 0x205D920
        private void ImportMissionObjective(MissionObjective objective, ModelMissionObjective modelActiveJobObjective)
        {
            if (modelActiveJobObjective == 0) {
                x0 = this;
                x1 = objective;
                x2 = modelActiveJobObjective;
                goto L_205D9A8;
            }
            if (objective == 0) goto L_205D9A8;
            MEM64(objective + 0x30) = MEM64(modelActiveJobObjective + 0x18);
            IL2CPP_WRITE_BARRIER((objective + 0x30), MEM64(modelActiveJobObjective + 0x18));
            MEM64(objective + 0x20) = MEM64(modelActiveJobObjective + 0x20);
            IL2CPP_WRITE_BARRIER((objective + 0x20), MEM64(modelActiveJobObjective + 0x20));
            MEM8(objective + 0x28) = MEM8(modelActiveJobObjective + 0x28);
            MEM32(objective + 0x2C) = MEM32(modelActiveJobObjective + 0x2C);
            t1 = UnityEngine.Component.get_gameObject(objective);
            if (t1 == 0) {
                x0 = t1;
                goto L_205D9A8;
            }
            UnityEngine.GameObject.SetActive(t1, MEM8(modelActiveJobObjective + 0x30));
            MEM8(objective + 0x48) = MEM8(modelActiveJobObjective + 0x31);
            MEM8(objective + 0x5D) = MEM8(modelActiveJobObjective + 0x32);
            MEM8(objective + 0x5C) = MEM8(modelActiveJobObjective + 0x33);
            return;
            L_205D9A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2043880 Offset: 0x2043880
        private void ImportUnits()
        {
            if ((*(0x3B0B641) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2043904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("Importing {0} units" /* string literal */);
            *(0x3B0B641) = 1;
            L_2043904:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.savedGame == 0) goto L_20439F0;
            if (MEM64(this.savedGame + 0x40) == 0) goto L_20439F0;
            local_4 = MEM32(MEM64(this.savedGame + 0x40) + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("Importing {0} units" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_2043974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Debug));
            L_2043974:
            UnityEngine.Debug.Log(x20);
            if (this.savedGame == 0) goto L_20439F0;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_20439F0;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            L_20439B4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20439D4;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnit(this, 0);
            goto L_20439B4;
            L_20439D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20439E0:
            return;
            L_20439F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20439F8:
            if (x1 != 1) {
                x20 = x0;
                goto L_2043A2C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20439E0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_2043A2C:
            x19 = 0;
            goto L_2043A38;
            L_2043A38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_2043A50;
            _Unwind_Resume(x20);
            L_2043A50:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205D9AC Offset: 0x205D9AC
        private void ImportUnit(ModelUnit modelUnit)
        {
            if ((*(0x3B0B642) & 1) != 0) {
                x0 = this;
                x1 = modelUnit;
                x19 = modelUnit;
                x20 = this;
                goto L_205DA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<UnitShipTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            *(0x3B0B642) = 1;
            L_205DA3C:
            local_c = 0;
            local_0 = 0;
            if (modelUnit == 0) goto L_205DE74;
            if (MEM64(modelUnit + 0x20) == 0) {
                x21 = this.engine;
                x22 = MEM32(modelUnit + 0x10);
                x23 = MEM32(modelUnit + 0x18);
                x8 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_205DA6C;
            }
            x21 = this.engine;
            x22 = MEM32(modelUnit + 0x10);
            x23 = MEM32(modelUnit + 0x18);
            x24 = MEM32(MEM64(modelUnit + 0x20) + 0x10);
            x8 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            goto L_205DA70;
            L_205DA6C:
            x24 = -1;
            L_205DA70:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_205DA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x25 = &slot(typeof(UnityEngine.Object));
            L_205DA88:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.CreateUnit(x21, x22, x23, x24);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t1;
                goto L_205DAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t1;
            L_205DAB8:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_205DE78;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_205DE74;
            }
            MEM32(x21 + 0x48) = MEM32(modelUnit + 0x14);
            t3 = UnityEngine.Component.get_transform(x21);
            t4 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            if (t3 == 0) {
                x0 = t4;
                goto L_205DE74;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(x21);
            if (t5 != 0x100) goto L_205DB54;
            t6 = UnityEngine.Component.GetComponent<object>(x21);
            t7 = Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            if (t6 == 0) {
                x0 = t7;
                goto L_205DE74;
            }
            MEM64(t6 + 0x18) = f0;
            MEM64(t6 + 0x20) = f1;
            MEM32(t6 + 0x20) = f2;
            goto L_205DBA0;
            L_205DB54:
            t8 = UnityEngine.Component.get_transform(x21);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            t9 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t8 == 0) {
                x0 = t9;
                goto L_205DE74;
            }
            UnityEngine.Transform.set_localRotation(t8, 0);
            L_205DBA0:
            if (MEM64(modelUnit + 0x40) == 0) {
                x0 = this.engine;
                goto L_205DBB8;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelUnit + 0x40) + 0x10);
                goto L_205DBC0;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelUnit + 0x40) + 0x10);
            goto L_205DE74;
            L_205DBB8:
            if (x0 == 0) {
                x1 = -1;
                goto L_205DE74;
            }
            x1 = -1;
            L_205DBC0:
            t10 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(x0, x1);
            Pixelfactor.IP.Engine.Unit.set_Faction(x21, t10);
            if (MEM64(modelUnit + 0x48) == 0) goto L_205DC18;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x80);
                goto L_205DBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x80);
            L_205DBF4:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) goto L_205DC18;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportCargoComponent(this, MEM64(x21 + 0x80), MEM64(modelUnit + 0x48));
            L_205DC18:
            if (MEM64(modelUnit + 0x50) == 0) goto L_205DC58;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x98);
                goto L_205DC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x98);
            L_205DC34:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) goto L_205DC58;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDebrisComponent(this, MEM64(x21 + 0x98), MEM64(modelUnit + 0x50));
            L_205DC58:
            if (MEM64(modelUnit + 0x68) == 0) goto L_205DCA0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x78);
                goto L_205DC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x78);
            L_205DC74:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_205DCA0;
            if (MEM64(modelUnit + 0x68) == 0) {
                x0 = t13;
                goto L_205DE74;
            }
            if (MEM64(x21 + 0x78) == 0) {
                x0 = t13;
                goto L_205DE74;
            }
            MEM32(MEM64(x21 + 0x78) + 0x18) = MEM32(MEM64(modelUnit + 0x68) + 0x10);
            L_205DCA0:
            if (MEM64(modelUnit + 0x58) == 0) goto L_205DD54;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x88);
                goto L_205DCBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x88);
            L_205DCBC:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) goto L_205DD54;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_205DE74;
            }
            t15 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CustomShipTrader(MEM64(x21 + 0x88));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t15;
                goto L_205DCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t15;
            L_205DCF8:
            t16 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t16 & 1) == 0) goto L_205DD34;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_205DE74;
            }
            t17 = UnityEngine.Component.get_gameObject(MEM64(x21 + 0x88));
            if (t17 == 0) {
                x0 = t17;
                goto L_205DE74;
            }
            t18 = UnityEngine.GameObject.AddComponent<object>(t17);
            x22 = t18;
            L_205DD34:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportShipTrader(this, x22, MEM64(modelUnit + 0x58));
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_205DE74;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateShipTraderReference(MEM64(x21 + 0x88));
            L_205DD54:
            if (MEM64(modelUnit + 0x60) == 0) goto L_205DDAC;
            t19 = UnityEngine.Component.GetComponent<object>(x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t19;
                goto L_205DD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t19;
            L_205DD88:
            t20 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t20 & 1) == 0) goto L_205DDAC;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnitProjectile(this, x22, MEM64(modelUnit + 0x60));
            L_205DDAC:
            local_0 = MEM64(modelUnit + 0xB8);
            if ((MEM64(modelUnit + 0xB8) & 0xff) == 0) {
                x20 = &slot(methodof(System.Nullable<float>.get_Value()));
                goto L_205DDD8;
            }
            local_0 = MEM64(modelUnit + 0xB8);
            t21 = System.Nullable<float>.get_Value(sp);
            MEM32(x21 + 0x60) = t21;
            x20 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_205DDD8:
            local_0 = MEM64(modelUnit + 0xC0);
            if ((MEM64(modelUnit + 0xC0) & 0xff) == 0) goto L_205DE08;
            local_0 = MEM64(modelUnit + 0xC0);
            t22 = System.Nullable<float>.get_Value(sp);
            MEM32(x21 + 0x38) = t22;
            if (t22 >= 0) goto L_205DE08;
            MEM32(x21 + 0x38) = 0;
            L_205DE08:
            t23 = Pixelfactor.IP.Engine.Unit.get_UnitType(x21);
            if (t23 != 0x400) goto L_205DE3C;
            t24 = UnityEngine.Component.GetComponent<object>(x21);
            if (t24 == 0) {
                x0 = t24;
                goto L_205DE74;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitGasCloud.ApplyRadius(t24);
            L_205DE3C:
            t25 = System.String.IsNullOrWhiteSpace(MEM64(modelUnit + 0xC8));
            if ((t25 & 1) != 0) goto L_205DE5C;
            MEM64(x21 + 0x28) = MEM64(modelUnit + 0xC8);
            IL2CPP_WRITE_BARRIER((x21 + 0x28), MEM64(modelUnit + 0xC8));
            L_205DE5C:
            return;
            L_205DE74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205DE78:
            local_c = MEM32(modelUnit + 0x18);
            t26 = System.Int32.ToString((sp + 12));
            il2cpp_helper_0xB0E95C("Couldn't import unit with unknown class Id: " /* string literal */);
            t27 = System.String.Concat(x0, t26);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.EngineLoadException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            Pixelfactor.IP.Engine.SaveGame.EngineLoadException.ctor(x0, t27);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x205E224 Offset: 0x205E224
        private void ImportUnitProjectile(Projectile projectile, ModelUnitProjectileData modelUnitProjectileData)
        {
            if (modelUnitProjectileData == 0) {
                x0 = this;
                x1 = projectile;
                x2 = modelUnitProjectileData;
                goto L_205E2DC;
            }
            if (MEM64(modelUnitProjectileData + 0x10) == 0) {
                x0 = this.engine;
                x19 = projectile;
                x20 = modelUnitProjectileData;
                x21 = this;
                goto L_205E254;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelUnitProjectileData + 0x10) + 0x10);
                goto L_205E25C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelUnitProjectileData + 0x10) + 0x10);
            goto L_205E2DC;
            L_205E254:
            if (x0 == 0) {
                x1 = -1;
                goto L_205E2DC;
            }
            x1 = -1;
            L_205E25C:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (projectile == 0) {
                x0 = t1;
                goto L_205E2DC;
            }
            MEM64(projectile + 0x50) = t1;
            IL2CPP_WRITE_BARRIER((projectile + 0x50), t1);
            if (MEM64(modelUnitProjectileData + 0x18) == 0) {
                x0 = this.engine;
                goto L_205E2D4;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelUnitProjectileData + 0x18) + 0x10);
                goto L_205E2DC;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelUnitProjectileData + 0x18) + 0x10);
            L_205E28C:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            Pixelfactor.IP.Engine.Projectile.set_Target(projectile, t2);
            MEM64(projectile + 0x30) = MEM64(modelUnitProjectileData + 0x20);
            MEM32(projectile + 0x48) = MEM32(modelUnitProjectileData + 0x28);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportDamageType(x0, MEM64(modelUnitProjectileData + 0x30));
            MEM64(projectile + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((projectile + 0x20), t3); // tail call
            return;
            L_205E2D4:
            if (x0 != 0) {
                x1 = -1;
                goto L_205E28C;
            }
            x1 = -1;
            L_205E2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205E2E0 Offset: 0x205E2E0
        private DamageType ImportDamageType(ModelDamageType modelDamageType)
        {
            if ((*(0x3B0B643) & 1) != 0) {
                x1 = modelDamageType;
                x19 = modelDamageType;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_205E314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            *(0x3B0B643) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_205E314:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_205E350;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            if (modelDamageType == 0) goto L_205E350;
            MEM64(x0 + 0x10) = MEM64(modelDamageType + 0x10);
            MEM32(x0 + 0x18) = MEM32(modelDamageType + 0x18);
            return x0;
            L_205E350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205DFD8 Offset: 0x205DFD8
        private void ImportShipTrader(UnitShipTrader unitShipTrader, ModelUnitShipTraderData modelUnitShipTraderData)
        {
            if ((*(0x3B0B644) & 1) != 0) {
                x0 = this;
                x1 = unitShipTrader;
                x19 = unitShipTrader;
                x2 = modelUnitShipTraderData;
                x20 = this;
                x21 = modelUnitShipTraderData;
                goto L_205E058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B644) = 1;
            L_205E058:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelUnitShipTraderData == 0) goto L_205E1A0;
            if (MEM64(modelUnitShipTraderData + 0x10) == 0) {
                x0 = MEM64(modelUnitShipTraderData + 0x10);
                goto L_205E1A0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelUnitShipTraderData + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.List<UnitShipTraderItem>.Add()));
            L_205E0B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205E168;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportShipTraderItem(this, local_18);
            if (t3 == 0) {
                x0 = t3;
                goto L_205E190;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                x22 = MEM64(t3 + 0x18);
                goto L_205E0E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            x22 = MEM64(t3 + 0x18);
            L_205E0E8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_205E0B0;
            }
            if (unitShipTrader == 0) {
                x0 = t4;
                goto L_205E194;
            }
            if (MEM64(unitShipTrader + 0x20) == 0) {
                x0 = MEM64(unitShipTrader + 0x20);
                goto L_205E198;
            }
            MEM32(MEM64(unitShipTrader + 0x20) + 0x1C) = (MEM32(MEM64(unitShipTrader + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(unitShipTrader + 0x20) + 0x10) == 0) {
                x0 = MEM64(unitShipTrader + 0x20);
                goto L_205E19C;
            }
            if (MEM64(MEM64(unitShipTrader + 0x20) + 0x18) >= MEM32(MEM64(MEM64(unitShipTrader + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(unitShipTrader + 0x20);
                x9 = MEM64(x26);
                goto L_205E150;
            }
            MEM32(MEM64(unitShipTrader + 0x20) + 0x18) = (MEM64(MEM64(unitShipTrader + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(unitShipTrader + 0x20) + 0x10) + MEM64(MEM64(unitShipTrader + 0x20) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(unitShipTrader + 0x20) + 0x10) + MEM64(MEM64(unitShipTrader + 0x20) + 0x18)) + 0x20), x21);
            goto L_205E0B0;
            L_205E150:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_205E0B0;
            L_205E168:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_205E174:
            return;
            L_205E190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E19C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E1A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205E1C0;
            L_205E1C0:
            if (x1 != 1) {
                x19 = x0;
                goto L_205E1F4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_205E174;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_205E1F4:
            x20 = 0;
            goto L_205E200;
            L_205E200:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_205E218;
            _Unwind_Resume(x19);
            L_205E218:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205E354 Offset: 0x205E354
        private UnitShipTraderItem ImportShipTraderItem(ModelUnitShipTraderItem modelUnitShipTraderItem)
        {
            if ((*(0x3B0B645) & 1) != 0) {
                x1 = modelUnitShipTraderItem;
                x19 = modelUnitShipTraderItem;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitShipTraderItem));
                goto L_205E390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitShipTraderItem));
            *(0x3B0B645) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitShipTraderItem));
            L_205E390:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_205E3EC;
            Pixelfactor.IP.Engine.UnitShipTraderItem.ctor(x0);
            if (modelUnitShipTraderItem == 0) goto L_205E3EC;
            MEM32(x0 + 0x10) = MEM32(modelUnitShipTraderItem + 0x10);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205E3EC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(this.engine, MEM32(modelUnitShipTraderItem + 0x14));
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            return x0;
            L_205E3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2046E98 Offset: 0x2046E98
        private void ImportWormholes()
        {
            if ((*(0x3B0B646) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2046F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B646) = 1;
            L_2046F00:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_2046FFC;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_2046FFC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2046F54:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2046FD0;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2046FF4;
            }
            if (MEM64(x24 + 0xA0) == 0) {
                x0 = t2;
                goto L_2046F54;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2046FF8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_2046F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_2046F9C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2046FC4;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportWormhole(this, x20, MEM64(x24 + 0xA0));
            goto L_2046F54;
            L_2046FC4:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_2046F54;
            L_2046FD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2046FDC:
            return;
            L_2046FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2046FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_204701C;
            L_204701C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2047050;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2046FDC;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2047050:
            x20 = 0;
            goto L_204705C;
            L_204705C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2047074;
            _Unwind_Resume(x19);
            L_2047074:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205E3F0 Offset: 0x205E3F0
        private void ImportWormhole(Unit unit, ModelUnitWormholeData modelUnitWormholeData)
        {
            if ((*(0x3B0B647) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = modelUnitWormholeData;
                x2 = modelUnitWormholeData;
                x20 = unit;
                x21 = this;
                goto L_205E434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B647) = 1;
            L_205E434:
            if (unit == 0) goto L_205E55C;
            if (modelUnitWormholeData == 0) goto L_205E55C;
            if (MEM64(modelUnitWormholeData + 0x10) == 0) {
                x0 = this.engine;
                x20 = MEM64(unit + 0xB8);
                goto L_205E458;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelUnitWormholeData + 0x10) + 0x10);
                x20 = MEM64(unit + 0xB8);
                goto L_205E460;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelUnitWormholeData + 0x10) + 0x10);
            goto L_205E55C;
            L_205E458:
            if (x0 == 0) {
                x1 = -1;
                goto L_205E55C;
            }
            x1 = -1;
            L_205E460:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_205E488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_205E488:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205E4D8;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_205E55C;
            }
            t3 = UnityEngine.Component.GetComponent<object>(x22);
            if (x20 == 0) {
                x0 = t3;
                goto L_205E55C;
            }
            MEM64(x20 + 0x60) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t3);
            Pixelfactor.IP.Engine.Wormhole.OnTargetGateChanged(x20);
            goto L_205E4DC;
            L_205E4D8:
            if (x20 == 0) goto L_205E55C;
            L_205E4DC:
            MEM8(x20 + 0x30) = MEM8(modelUnitWormholeData + 0x18);
            MEM64(x20 + 0x58) = MEM64(modelUnitWormholeData + 0x20);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64(x20 + 0x34) = f0;
            MEM64(x20 + 0x3C) = f1;
            MEM32(x20 + 0x3C) = f2;
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64(x20 + 0x40) = f0;
            MEM64(x20 + 0x48) = f1;
            MEM32(x20 + 0x48) = f2;
            if (MEM64(modelUnitWormholeData + 0x40) == 0) {
                x0 = this.engine;
                goto L_205E554;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelUnitWormholeData + 0x40) + 0x10);
                goto L_205E55C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelUnitWormholeData + 0x40) + 0x10);
            L_205E530:
            t4 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            Pixelfactor.IP.Engine.Wormhole.set_ManualTargetSector(x20, t4); // tail call
            return;
            L_205E554:
            if (x0 != 0) {
                x1 = -1;
                goto L_205E530;
            }
            x1 = -1;
            L_205E55C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2047080 Offset: 0x2047080
        private void ImportHangars()
        {
            if ((*(0x3B0B648) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20470E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B648) = 1;
            L_20470E8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.savedGame == 0) goto L_204720C;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_204720C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_204713C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20471D4;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_20471F8;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t2;
                goto L_204713C;
            }
            if (MEM64(MEM64(x24 + 0x80) + 0xA0) == 0) {
                x0 = t2;
                goto L_204713C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20471FC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x24 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_204718C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_204718C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20471C8;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2047204;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t4;
                goto L_2047200;
            }
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t4;
                goto L_2047208;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportHangar(this, MEM64(MEM64(x20 + 0x88) + 0x110), MEM64(MEM64(x24 + 0x80) + 0xA0));
            goto L_204713C;
            L_20471C8:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingUnitMessage(x0, MEM32(x24 + 0x10));
            goto L_204713C;
            L_20471D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20471E0:
            return;
            L_20471F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20471FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2047208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_204720C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2047238;
            L_2047238:
            if (x1 != 1) {
                x19 = x0;
                goto L_204726C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20471E0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_204726C:
            x20 = 0;
            goto L_2047278;
            L_2047278:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2047290;
            _Unwind_Resume(x19);
            L_2047290:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205E560 Offset: 0x205E560
        private void ImportHangar(UnitHangar hangar, ModelComponentUnitDockData modelComponentUnitDockData)
        {
            if ((*(0x3B0B649) & 1) != 0) {
                x0 = this;
                x1 = hangar;
                x19 = hangar;
                x2 = modelComponentUnitDockData;
                x20 = this;
                x21 = modelComponentUnitDockData;
                goto L_205E5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B649) = 1;
            L_205E5D4:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            local_2c = 0;
            if (modelComponentUnitDockData == 0) goto L_205E878;
            if (MEM64(modelComponentUnitDockData + 0x10) == 0) {
                x0 = MEM64(modelComponentUnitDockData + 0x10);
                goto L_205E878;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelComponentUnitDockData + 0x10));
            local_30 = local_10;
            local_40 = local_20;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0;
            L_205E62C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205E6F8;
            }
            if (x27 == 0) {
                x0 = t2;
                goto L_205E720;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = this.engine;
                x26 = (MEM64(x27 + 0x10) == 0 ? x26 : MEM64(x27 + 0x10));
                goto L_205E668;
            }
            if ((MEM64(x27 + 0x10) == 0 ? x26 : MEM64(x27 + 0x10)) == 0) {
                x0 = this.engine;
                goto L_205E768;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32((MEM64(x27 + 0x10) == 0 ? x26 : MEM64(x27 + 0x10)) + 0x10);
                x26 = (MEM64(x27 + 0x10) == 0 ? x26 : MEM64(x27 + 0x10));
                goto L_205E670;
            }
            x0 = this.engine;
            x1 = MEM32((MEM64(x27 + 0x10) == 0 ? x26 : MEM64(x27 + 0x10)) + 0x10);
            goto L_205E724;
            L_205E668:
            if (x0 == 0) {
                x1 = -1;
                goto L_205E724;
            }
            x1 = -1;
            L_205E670:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            if (hangar == 0) {
                x0 = t3;
                goto L_205E728;
            }
            t4 = Pixelfactor.IP.Engine.UnitHangar.GetBayById(hangar, MEM32(x27 + 0x18));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                x22 = t4;
                goto L_205E6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            x22 = t4;
            L_205E6A4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_205E75C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_205E6C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_205E6C8:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_205E734;
            if (x21 == 0) {
                x0 = t6;
                goto L_205E72C;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_205E730;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_DockedInHangarBay(MEM64(x21 + 0x88), x22);
            goto L_205E62C;
            L_205E6F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_205E704:
            return;
            L_205E720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E72C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E734:
            local_10 = MEM32(x27 + 0x18);
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            if (MEM64(hangar + 0x18) != 0) {
                x8 = MEM64(hangar + 0x18);
                goto L_205E7BC;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E75C:
            if (MEM64(x27 + 0x10) != 0) {
                x8 = MEM64(x27 + 0x10);
                goto L_205E76C;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E76C:
            local_2c = MEM32(x8 + 0x10);
            t7 = System.Int32.ToString((sp + 0x2c));
            il2cpp_helper_0xB0E95C("EngineIO: Unknown docked unit. iD: " /* string literal */);
            t8 = System.String.Concat(x0, t7);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x19 = x0;
                x20 = t8;
                goto L_205E828;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E7BC:
            if (MEM64(x8 + 0x188) != 0) {
                x8 = MEM64(x8 + 0x188);
                goto L_205E7C8;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205E7C8:
            local_c = MEM32(x8 + 0xD8);
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("EngineIO: Unknown bay iD: {0} of unit {1}" /* string literal */);
            t9 = System.String.Format(x0, x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x19 = x0;
                x20 = t9;
                goto L_205E850;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            x20 = t9;
            L_205E828:
            System.Exception.ctor(x19, x20);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportHangar()));
            il2cpp_helper_0xB0EA70(x19);
            L_205E850:
            System.Exception.ctor(x19, x20);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportHangar()));
            il2cpp_helper_0xB0EA70(x19);
            L_205E878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205E8D4;
            L_205E8D4:
            if (x1 != 1) {
                x19 = x0;
                goto L_205E908;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t10) == 0) goto L_205E704;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_205E908:
            x20 = 0;
            goto L_205E914;
            L_205E914:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_205E92C;
            _Unwind_Resume(x19);
            L_205E92C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205222C Offset: 0x205222C
        private void ImportUnitComponents(UnitComponentHolder unitComponents, ModelComponentUnitData modelComponentUnitData)
        {
            if ((*(0x3B0B64A) & 1) != 0) {
                x0 = this;
                x1 = unitComponents;
                x19 = unitComponents;
                x2 = modelComponentUnitData;
                x20 = this;
                x21 = modelComponentUnitData;
                goto L_2052354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Factory items for unit \"{0}\" in scene {1} id: {2} have been changed from prefab. This is not supported" /* string literal */);
            *(0x3B0B64A) = 1;
            L_2052354:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            if (modelComponentUnitData == 0) goto L_205255C;
            if (((MEM32(modelComponentUnitData + 0xB8) >> 31) & 1) != 0) {
                x2 = MEM32(modelComponentUnitData + 0xB8);
                goto L_205238C;
            }
            if (this.engine == 0) {
                x2 = MEM32(modelComponentUnitData + 0xB8);
                goto L_205255C;
            }
            if (unitComponents == 0) {
                x2 = MEM32(modelComponentUnitData + 0xB8);
                goto L_205255C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AssignAndReserveShipName(unitComponents, MEM64(this.engine + 0x5F0), MEM32(modelComponentUnitData + 0xB8));
            goto L_20523A0;
            L_205238C:
            if (unitComponents == 0) goto L_205255C;
            Pixelfactor.IP.Engine.UnitComponentHolder.set_ShipName(unitComponents, MEM64(modelComponentUnitData + 0x20));
            L_20523A0:
            local_38 = MEM64(modelComponentUnitData + 0x28);
            if ((MEM64(modelComponentUnitData + 0x28) & 0xff) == 0) {
                x22 = &slot(methodof(System.Nullable<float>.get_Value()));
                goto L_20523CC;
            }
            local_38 = MEM64(modelComponentUnitData + 0x28);
            t1 = System.Nullable<float>.get_Value((sp + 0x38));
            MEM32(unitComponents + 0xD0) = t1;
            x22 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_20523CC:
            local_30 = MEM64(modelComponentUnitData + 0x40);
            if ((MEM64(modelComponentUnitData + 0x40) & 0xff) == 0) goto L_20523FC;
            local_30 = MEM64(modelComponentUnitData + 0x40);
            t2 = System.Nullable<int>.get_Value((sp + 0x30));
            MEM32(unitComponents + 0x150) = (float)(t2);
            x0 = t2;
            L_20523FC:
            local_38 = MEM64(modelComponentUnitData + 0x30);
            if ((MEM64(modelComponentUnitData + 0x30) & 0xff) == 0) goto L_2052420;
            local_38 = MEM64(modelComponentUnitData + 0x30);
            t3 = System.Nullable<float>.get_Value((sp + 0x38));
            MEM32(unitComponents + 0x1C) = t3;
            L_2052420:
            local_38 = MEM64(modelComponentUnitData + 0x38);
            if ((MEM64(modelComponentUnitData + 0x38) & 0xff) == 0) goto L_2052444;
            local_38 = MEM64(modelComponentUnitData + 0x38);
            t4 = System.Nullable<float>.get_Value((sp + 0x38));
            MEM32(unitComponents + 0x18) = t4;
            L_2052444:
            if (MEM64(modelComponentUnitData + 0x48) == 0) goto L_2052608;
            t5 = UnityEngine.Component.GetComponent<object>(unitComponents);
            if (MEM64(modelComponentUnitData + 0x48) == 0) {
                x0 = t5;
                goto L_205255C;
            }
            if (MEM64(MEM64(modelComponentUnitData + 0x48) + 0x10) == 0) {
                x0 = t5;
                goto L_205255C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t5;
                x23 = MEM32(MEM64(MEM64(modelComponentUnitData + 0x48) + 0x10) + 0x18);
                goto L_2052490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t5;
            x23 = MEM32(MEM64(MEM64(modelComponentUnitData + 0x48) + 0x10) + 0x18);
            L_2052490:
            t6 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t6 & 1) != 0) goto L_2052560;
            if (x22 == 0) {
                x0 = t6;
                goto L_205255C;
            }
            if (MEM64(x22 + 0x48) == 0) {
                x0 = t6;
                goto L_205255C;
            }
            if (x23 != MEM32(MEM64(x22 + 0x48) + 0x18)) goto L_2052560;
            if (MEM64(modelComponentUnitData + 0x48) == 0) {
                x0 = t6;
                goto L_205255C;
            }
            x23 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.get_Item()));
            x26 = &slot(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Item()));
            x8 = MEM64(modelComponentUnitData + 0x48);
            L_20524D8:
            if (MEM64(x8 + 0x10) == 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_205255C;
            }
            if (x23 >= MEM32(MEM64(x8 + 0x10) + 0x18)) goto L_20525F8;
            t7 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x10), x23);
            if (t7 == 0) {
                x0 = t7;
                goto L_205255C;
            }
            if (MEM64(x22 + 0x48) == 0) {
                x0 = t7;
                goto L_205255C;
            }
            if (x23 >= MEM32(MEM64(x22 + 0x48) + 0x18)) {
                x0 = t7;
                goto L_2052550;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(MEM64(x22 + 0x48), x23);
            if (t8 == 0) {
                x0 = t8;
                goto L_205255C;
            }
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.set_State(t8, MEM32(t7 + 0x10));
            if (MEM64(x22 + 0x48) == 0) {
                x0 = MEM64(x22 + 0x48);
                goto L_205255C;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(x22 + 0x48), x23);
            if (t9 == 0) {
                x0 = t9;
                goto L_205255C;
            }
            MEM32(t9 + 0x18) = MEM32(t7 + 0x14);
            x0 = t9;
            L_2052550:
            if (MEM64(modelComponentUnitData + 0x48) != 0) {
                x23 = (x23 + 1);
                x8 = MEM64(modelComponentUnitData + 0x48);
                goto L_20524D8;
            }
            L_205255C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2052560:
            if (MEM64(unitComponents + 0x188) == 0) {
                x0 = MEM64(unitComponents + 0x188);
                goto L_205255C;
            }
            t10 = UnityEngine.Object.get_name(MEM64(unitComponents + 0x188));
            if (MEM64(unitComponents + 0x188) == 0) {
                x0 = t10;
                goto L_205255C;
            }
            if (MEM64(MEM64(unitComponents + 0x188) + 0x20) == 0) {
                x0 = t10;
                goto L_205255C;
            }
            local_c = MEM32(MEM64(unitComponents + 0x188) + 0xD8);
            il2cpp_helper_0xB0EA88(typeof(int));
            t11 = System.String.Format("Factory items for unit \"{0}\" in scene {1} id: {2} have been changed from prefab. This is not supported" /* string literal */, t10, MEM64(MEM64(MEM64(unitComponents + 0x188) + 0x20) + 0xB0), x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = t11;
                goto L_20525E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = t11;
            L_20525E8:
            UnityEngine.Debug.LogError(x22);
            goto L_2052608;
            L_20525F8:
            Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.Init(x22);
            if (unitComponents == 0) goto L_205255C;
            L_2052608:
            MEM32(unitComponents + 0xA8) = MEM32(modelComponentUnitData + 0x50);
            if (MEM32(modelComponentUnitData + 0x50) == 0) goto L_205261C;
            goto L_2052620;
            L_205261C:
            L_2052620:
            Pixelfactor.IP.Engine.UnitComponentHolder.set_ConstructionProgress(unitComponents, 0);
            MEM64(unitComponents + 0x60) = MEM64(modelComponentUnitData + 0x18);
            local_28 = MEM64(modelComponentUnitData + 0xBC);
            if ((MEM64(modelComponentUnitData + 0xBC) & 0xff) == 0) goto L_2052678;
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(unitComponents);
            local_28 = MEM64(modelComponentUnitData + 0xBC);
            t12 = System.Nullable<Int32Enum>.get_Value((sp + 0x28));
            if (MEM64(unitComponents + 0x1A0) == 0) {
                x0 = t12;
                goto L_205255C;
            }
            MEM32(MEM64(unitComponents + 0x1A0) + 0x10) = t12;
            L_2052678:
            if (MEM64(modelComponentUnitData + 0xC8) == 0) goto L_20526D4;
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelComponentUnitData + 0xC8));
            x0 = t13;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.MoveNext()));
            L_20526A4:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x10));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20526C8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportComponentBayUpgrade(this, unitComponents, 0);
            goto L_20526A4;
            L_20526C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x10));
            L_20526D4:
            return;
        }

        // RVA: 0x205E938 Offset: 0x205E938
        private void ImportComponentBayUpgrade(UnitComponentHolder unitComponents, ModelComponentBayUpgrade modelComponentBayUpgrade)
        {
            if ((*(0x3B0B64B) & 1) != 0) {
                x0 = this;
                x1 = unitComponents;
                x19 = modelComponentBayUpgrade;
                x2 = modelComponentBayUpgrade;
                x20 = unitComponents;
                goto L_205E97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B64B) = 1;
            L_205E97C:
            if (modelComponentBayUpgrade == 0) goto L_205EAF4;
            if (unitComponents == 0) goto L_205EAF4;
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.GetBayById(unitComponents, MEM32(modelComponentBayUpgrade + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_205E9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_205E9B4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205EA90;
            }
            if (MEM32(modelComponentBayUpgrade + 0x14) == 1) {
                x0 = t2;
                goto L_205EAB4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_205E9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_205E9EC:
            if (*(0x3B067FB) != 0) goto L_205EA0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_205EA0C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_205EA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_205EA20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_205EAF4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetComponentClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(modelComponentBayUpgrade + 0x14));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t3;
                goto L_205EA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t3;
            L_205EA50:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_205EAB8;
            }
            if (MEM64(unitComponents + 0x188) == 0) {
                x0 = t4;
                goto L_205EAF4;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_205EAF4;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingComponentClassError(t4, MEM32(MEM64(unitComponents + 0x188) + 0xD8), MEM32(x21 + 0x2C), MEM32(modelComponentBayUpgrade + 0x14)); // tail call
            return;
            L_205EA90:
            if (MEM64(unitComponents + 0x188) == 0) goto L_205EAF4;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingBayError(x0, MEM32(MEM64(unitComponents + 0x188) + 0xD8), MEM32(modelComponentBayUpgrade + 0x10)); // tail call
            return;
            L_205EAB4:
            x22 = 0;
            L_205EAB8:
            if (x21 == 0) goto L_205EAF4;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.StartUpgrade(x21, x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_205EAF4;
            }
            MEM32(t5 + 0x20) = MEM32(modelComponentBayUpgrade + 0x18);
            MEM64(t5 + 0x34) = MEM64(modelComponentBayUpgrade + 0x1C);
            return;
            L_205EAF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205DFB8 Offset: 0x205DFB8
        private void ImportAsteroidComponent(Asteroid asteroid, ModelUnitAsteroidData modelUnitAsteroidData)
        {
            if (modelUnitAsteroidData == 0) {
                x0 = this;
                x1 = asteroid;
                x2 = modelUnitAsteroidData;
                goto L_205DFD4;
            }
            if (asteroid == 0) goto L_205DFD4;
            MEM32(asteroid + 0x18) = MEM32(modelUnitAsteroidData + 0x10);
            return;
            L_205DFD4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x205DF58 Offset: 0x205DF58
        private void ImportDebrisComponent(UnitDebris debris, ModelUnitDebrisData modelUnitDebrisData)
        {
            if (modelUnitDebrisData == 0) {
                x0 = this;
                x1 = debris;
                x2 = modelUnitDebrisData;
                goto L_205DFB4;
            }
            if (debris == 0) goto L_205DFB4;
            MEM32(debris + 0x38) = MEM32(modelUnitDebrisData + 0x10);
            MEM8(debris + 0x20) = MEM8(modelUnitDebrisData + 0x14);
            MEM64(debris + 0x28) = MEM64(modelUnitDebrisData + 0x18);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205DFB4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(this.engine, MEM32(modelUnitDebrisData + 0x20));
            MEM64(debris + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((debris + 0x30), t1);
            Pixelfactor.IP.Engine.UnitDebris.UpdateName(debris); // tail call
            return;
            L_205DFB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205DEEC Offset: 0x205DEEC
        private void ImportCargoComponent(Cargo cargo, ModelUnitCargoData modelUnitCargoData)
        {
            if (modelUnitCargoData == 0) {
                x0 = this;
                x1 = cargo;
                x2 = modelUnitCargoData;
                goto L_205DF54;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_205DF54;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(this.engine, MEM32(modelUnitCargoData + 0x10));
            if (cargo == 0) {
                x0 = t1;
                goto L_205DF54;
            }
            MEM64(cargo + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((cargo + 0x18), t1);
            MEM32(cargo + 0x38) = MEM32(modelUnitCargoData + 0x14);
            MEM8(cargo + 0x28) = MEM8(modelUnitCargoData + 0x18);
            MEM64(cargo + 0x30) = MEM64(modelUnitCargoData + 0x20);
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(cargo); // tail call
            return;
            L_205DF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2051DAC Offset: 0x2051DAC
        private void ImportUnitCargo(UnitComponentHolder ship, ModelComponentUnitCargoData modelComponentUnitCargoData)
        {
            if ((*(0x3B0B64C) & 1) != 0) {
                x0 = this;
                x1 = ship;
                x19 = ship;
                x2 = modelComponentUnitCargoData;
                x20 = this;
                x21 = modelComponentUnitCargoData;
                goto L_2051E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B64C) = 1;
            L_2051E1C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (modelComponentUnitCargoData == 0) goto L_2051F1C;
            if (MEM64(modelComponentUnitCargoData + 0x10) == 0) {
                x0 = MEM64(modelComponentUnitCargoData + 0x10);
                goto L_2051F1C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelComponentUnitCargoData + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_2051E6C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2051EE8;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_2051F0C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2051F10;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(this.engine, *(0x3B0B010));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                x22 = *(0x3B0B014);
                goto L_2051EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            x22 = *(0x3B0B014);
            L_2051EB0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2051E6C;
            }
            if (ship == 0) {
                x0 = t4;
                goto L_2051F14;
            }
            if (MEM64(ship + 0xC8) == 0) {
                x0 = MEM64(ship + 0xC8);
                goto L_2051F18;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(MEM64(ship + 0xC8), x21, x22, 1);
            x0 = t5;
            goto L_2051E6C;
            L_2051EE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2051EF4:
            return;
            L_2051F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051F10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2051F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2051F40;
            L_2051F40:
            if (x1 != 1) {
                x19 = x0;
                goto L_2051F74;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2051EF4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2051F74:
            x20 = 0;
            goto L_2051F80;
            L_2051F80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2051F98;
            _Unwind_Resume(x19);
            L_2051F98:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x205EAF8 Offset: 0x205EAF8
        private void MissingComponentClassError(int unitId, int bayId, int componentClassId)
        {
            if ((*(0x3B0B64D) & 1) != 0) {
                x2 = bayId;
                x20 = bayId;
                x21 = unitId;
                x22 = componentClassId;
                x23 = &slot(typeof(int));
                x24 = &slot(typeof(object[]));
                x3 = componentClassId;
                goto L_205EB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to find component class with id {0} for unit \"{1}\" on bay id {2}. Cannot install component" /* string literal */);
            *(0x3B0B64D) = 1;
            x23 = &slot(typeof(int));
            x24 = &slot(typeof(object[]));
            L_205EB6C:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            local_1c = componentClassId;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            if (x0 == 0) goto L_205ECAC;
            if (x0 == 0) {
                x19 = x0;
                x22 = x0;
                goto L_205EBAC;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_205ECA0;
            x19 = x0;
            x22 = x0;
            L_205EBAC:
            if (MEM32(x19 + 0x18) == 0) goto L_205EC9C;
            MEM64(x19 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x22);
            local_18 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            if (x0 == 0) {
                x21 = x0;
                goto L_205EBF0;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_205ECA0;
            x21 = x0;
            L_205EBF0:
            if (MEM32(x19 + 0x18) <= 1) goto L_205EC9C;
            MEM64(x19 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x21);
            local_c = bayId;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            if (x0 == 0) {
                x20 = x0;
                goto L_205EC38;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_205ECA0;
            x20 = x0;
            L_205EC38:
            if (MEM32(x19 + 0x18) <= 2) goto L_205EC9C;
            MEM64(x19 + 0x30) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x20);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Failed to find component class with id {0} for unit \"{1}\" on bay id {2}. Cannot install component" /* string literal */);
                goto L_205EC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Failed to find component class with id {0} for unit \"{1}\" on bay id {2}. Cannot install component" /* string literal */);
            L_205EC74:
            UnityEngine.Debug.LogErrorFormat(MEM64(x21), x19);
            return;
            L_205EC9C:
            il2cpp_helper_0xB0EBC8(x0);
            L_205ECA0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_205ECAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205ECB0 Offset: 0x205ECB0
        private void GetAttitudesToPlayer(EngineASX engine, out FactionAttitude[] attitudes, out Faction[] factions)
        {
            if ((*(0x3B0B64E) & 1) != 0) {
                x1 = engine;
                x19 = factions;
                x2 = attitudes;
                x20 = attitudes;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionAttitude>));
                x22 = 0x3b0b000;
                x23 = engine;
                x3 = factions;
                goto L_205ED90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAttitude>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B64E) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionAttitude>));
            x22 = 0x3b0b000;
            L_205ED90:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_205F010;
            System.Collections.Generic.List<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Faction>));
            if (x0 == 0) {
                x21 = x0;
                x22 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_205F010;
            }
            System.Collections.Generic.List<object>.ctor(x0);
            if (engine == 0) {
                x21 = x0;
                x22 = x0;
                goto L_205F010;
            }
            if (MEM64(engine + 0x458) == 0) {
                x0 = MEM64(engine + 0x458);
                x21 = x0;
                x22 = x0;
                goto L_205F010;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = x0;
            x22 = x0;
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<FactionAttitude>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_205EE30:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205EF7C;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_205EFF8;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = t3;
                goto L_205EE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = t3;
            L_205EE68:
            t4 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_205EE30;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_205EFFC;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (x24 == 0) {
                x0 = t5;
                x1 = t5;
                goto L_205F000;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(x24, t5);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_205EE30;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_205F004;
            }
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(x24, t7);
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t8;
                x1 = t8;
                goto L_205F00C;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x1 = t8;
                x9 = MEM64(x27);
                goto L_205EF08;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), t8);
            goto L_205EF1C;
            L_205EF08:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            L_205EF1C:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_205F008;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_205EF60;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_205EE30;
            L_205EF60:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            goto L_205EE30;
            L_205EF7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_205EF90:
            t9 = System.Collections.Generic.List<object>.ToArray(x21);
            MEM64(attitudes) = t9;
            IL2CPP_WRITE_BARRIER(attitudes, t9);
            t10 = System.Collections.Generic.List<object>.ToArray(x22);
            MEM64(factions) = t10;
            IL2CPP_WRITE_BARRIER(factions, t10);
            return;
            L_205EFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205EFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F00C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205F048;
            L_205F048:
            if (x1 != 1) {
                x23 = x0;
                goto L_205F084;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_205EF90;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x23 = x0;
            L_205F084:
            x24 = 0;
            goto L_205F090;
            L_205F090:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_205F0B0;
            _Unwind_Resume(x23);
            L_205F0B0:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x204FEA8 Offset: 0x204FEA8
        private SectorTarget ImportSectorTarget(ModelSectorTarget modelSectorTarget)
        {
            if ((*(0x3B0B64F) & 1) != 0) {
                x1 = modelSectorTarget;
                x19 = modelSectorTarget;
                x21 = this;
                goto L_204FED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0B64F) = 1;
            L_204FED8:
            if (modelSectorTarget == 0) goto L_204FF2C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_204FFD8;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            Pixelfactor.IP.Engine.SaveGame.Extensions.ToVector3(0);
            MEM64(x0 + 0x14) = f0;
            MEM64(x0 + 0x1C) = f1;
            MEM32(x0 + 0x1C) = f2;
            if (MEM64(modelSectorTarget + 0x20) == 0) {
                x0 = this.engine;
                x20 = x0;
                goto L_204FF34;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelSectorTarget + 0x20) + 0x10);
                x20 = x0;
                goto L_204FF3C;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelSectorTarget + 0x20) + 0x10);
            goto L_204FFD8;
            L_204FF2C:
            x20 = 0;
            goto L_204FFC0;
            L_204FF34:
            if (x0 == 0) {
                x1 = -1;
                goto L_204FFD8;
            }
            x1 = -1;
            L_204FF3C:
            t1 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(x0, x1);
            MEM64(x20 + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t1);
            if (MEM64(modelSectorTarget + 0x28) == 0) {
                x0 = this.engine;
                goto L_204FF6C;
            }
            if (this.engine != 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelSectorTarget + 0x28) + 0x10);
                goto L_204FF74;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelSectorTarget + 0x28) + 0x10);
            goto L_204FFD8;
            L_204FF6C:
            if (x0 == 0) {
                x1 = -1;
                goto L_204FFD8;
            }
            x1 = -1;
            L_204FF74:
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(x0, x1);
            MEM64(x20 + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t2);
            if (MEM64(modelSectorTarget + 0x30) == 0) {
                x0 = this.engine;
                goto L_204FFD0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(MEM64(modelSectorTarget + 0x30) + 0x10);
                goto L_204FFD8;
            }
            x0 = this.engine;
            x1 = MEM32(MEM64(modelSectorTarget + 0x30) + 0x10);
            L_204FFA0:
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFleetByid(x0, x1);
            MEM64(x20 + 0x38) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), t3);
            MEM8(x20 + 0x10) = MEM8(modelSectorTarget + 0x38);
            L_204FFC0:
            return x20;
            L_204FFD0:
            if (x0 != 0) {
                x1 = -1;
                goto L_204FFA0;
            }
            x1 = -1;
            L_204FFD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204F444 Offset: 0x204F444
        private Unit GetUnit(ModelUnit modelUnit)
        {
            if (modelUnit == 0) {
                x0 = this.engine;
                goto L_204F464;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(modelUnit + 0x10);
                goto L_204F46C;
            }
            L_204F458:
            return Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(modelUnit + 0x10)); // tail call
            L_204F464:
            if (x0 != 0) goto L_204F458;
            x1 = -1;
            L_204F46C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20512A4 Offset: 0x20512A4
        private Mission GetMission(ModelMission modelMission)
        {
            if (modelMission == 0) {
                x0 = this.engine;
                goto L_20512C4;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(modelMission + 0x14);
                goto L_20512CC;
            }
            L_20512B8:
            return Pixelfactor.IP.Engine.EngineASX.GetMissionById(this.engine, MEM32(modelMission + 0x14)); // tail call
            L_20512C4:
            if (x0 != 0) goto L_20512B8;
            x1 = -1;
            L_20512CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20512D0 Offset: 0x20512D0
        private MissionObjective GetMissionObjective(ModelMissionObjective modelMissionObjective)
        {
            if (modelMissionObjective == 0) {
                x0 = this.engine;
                goto L_20512F0;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(modelMissionObjective + 0x10);
                goto L_20512F8;
            }
            L_20512E4:
            return Pixelfactor.IP.Engine.EngineASX.GetMissionObjectiveByid(this.engine, MEM32(modelMissionObjective + 0x10)); // tail call
            L_20512F0:
            if (x0 != 0) goto L_20512E4;
            x1 = -1;
            L_20512F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20512FC Offset: 0x20512FC
        private TriggerGroup GetTriggerGroup(ModelTriggerGroup modelTriggerGroup)
        {
            if (modelTriggerGroup == 0) {
                x0 = this.engine;
                goto L_205131C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM32(modelTriggerGroup + 0x10);
                goto L_2051324;
            }
            L_2051310:
            return Pixelfactor.IP.Engine.EngineASX.GetTriggerGroupById(this.engine, MEM32(modelTriggerGroup + 0x10)); // tail call
            L_205131C:
            if (x0 != 0) goto L_2051310;
            x1 = -1;
            L_2051324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205F0BC Offset: 0x205F0BC
        public void .ctor()
        {
            if ((*(0x3B0B650) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FleetOrder>));
                goto L_205F114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModdedComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModdedComponent>));
            *(0x3B0B650) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FleetOrder>));
            L_205F114:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_205F198;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            this.fleetOrderCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModdedComponent>));
            if (x0 == 0) goto L_205F198;
            System.Collections.Generic.List<ModdedComponent>.ctor(x0, 0x64);
            this.moddedComponentCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_205F198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205F19C Offset: 0x205F19C
        private static void .cctor()
        {
            if ((*(0x3B0B651) & 1) != 0) {
                x20 = &slot(typeof(System.Version));
                goto L_205F1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B651) = 1;
            x20 = &slot(typeof(System.Version));
            L_205F1D8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_205F228;
            System.Version.ctor(x0, 2, 0, 0x32);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170) + 0xB8), x0); // tail call
            return;
            L_205F228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x205F22C Offset: 0x205F22C
        private void <InstallModdedUnitComponents>b__43_0(Unit unit)
        {
            if ((*(0x3B0B652) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_205F2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<ModdedComponent>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<ModdedComponent>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B652) = 1;
            L_205F2B4:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_205F44C;
            if (MEM64(unit + 0x88) == 0) goto L_205F44C;
            if (MEM64(MEM64(unit + 0x88) + 0xB8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xB8);
                goto L_205F44C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xB8));
            local_30 = local_8;
            local_40 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x25 = &slot(methodof(System.Nullable<ModdedComponent>.get_Value()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_205F318:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_205F418;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.GetModdedComponentClassId(this, unit, 0x3b0b000);
            local_20 = t3;
            local_28 = x1;
            if ((t3 & 0xff) == 0) {
                x21 = 0x3b0b000;
                goto L_205F3BC;
            }
            t4 = System.Nullable<ModdedComponent>.get_Value((sp + 0x20));
            if (x1 < 1) {
                x0 = t4;
                goto L_205F318;
            }
            t5 = System.Nullable<ModdedComponent>.get_Value((sp + 0x20));
            if (this.engine == 0) {
                x0 = t5;
                goto L_205F444;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetComponentClassById(this.engine, x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                x22 = t6;
                goto L_205F390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = 0x3b0b000;
            x22 = t6;
            L_205F390:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_205F3D8;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_205F448;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(x21, x22);
            x0 = t8;
            goto L_205F318;
            L_205F3BC:
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_205F440;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallBayDefaultComponent(MEM64(unit + 0x88), x21, 0);
            goto L_205F318;
            L_205F3D8:
            t9 = System.Nullable<ModdedComponent>.get_Value((sp + 0x20));
            t10 = System.Nullable<ModdedComponent>.get_Value((sp + 0x20));
            t11 = System.Nullable<ModdedComponent>.get_Value((sp + 0x20));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.MissingComponentClassError(t11, t9, (t10 >> 32), x1);
            goto L_205F318;
            L_205F418:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_205F424:
            return;
            L_205F440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_205F44C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_205F48C;
            L_205F48C:
            if (x1 != 1) {
                x19 = x0;
                goto L_205F4C0;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t12) == 0) goto L_205F424;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_205F4C0:
            x20 = 0;
            goto L_205F4CC;
            L_205F4CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_205F4E4;
            _Unwind_Resume(x19);
            L_205F4E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.ctor(x0); // tail call
            return;
        }
    }
}
