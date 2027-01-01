// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers
// TypeDefIndex: 7754
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers
{
    public class SaveGameWriter : ISaveGameWriter
    {
        // ---- Fields ----
        private readonly HeaderWriter headerWriter; // 0x10

        // ---- Methods ----

        // RVA: 0x1D80B28 Offset: 0x1D80B28
        public void .ctor(HeaderWriter headerWriter)
        {
            System.Object.ctor(this);
            this.headerWriter = headerWriter;
            IL2CPP_WRITE_BARRIER((this + 0x10), headerWriter); // tail call
            return;
        }

        // RVA: 0x1D80B58 Offset: 0x1D80B58
        public static void WriteToPath(SavedGame savedGame, string path)
        {
            if ((*(0x3B09DAE) & 1) != 0) {
                x19 = path;
                x20 = savedGame;
                x21 = &slot(typeof(System.IO.BinaryWriter));
                goto L_1D80BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryWriter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.HeaderWriter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter));
            *(0x3B09DAE) = 1;
            x21 = &slot(typeof(System.IO.BinaryWriter));
            L_1D80BB8:
            t1 = System.IO.File.OpenWrite(path);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D80CCC;
            System.IO.BinaryWriter.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.HeaderWriter));
            if (x0 == 0) {
                x19 = x0;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1D80CD0;
            }
            System.Object.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter));
            if (x0 == 0) {
                x19 = x0;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1D80CD4;
            }
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.Write(x0, x0, savedGame, 0);
            x19 = x0;
            x20 = 0;
            x23 = &slot(typeof(System.IDisposable));
            L_1D80C60:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D80C90;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D80C78:
            if (MEM64(x10 - 0x8) == x1) goto L_1D80CA0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D80C78;
            }
            L_1D80C90:
            il2cpp_helper_0xB00148(x19);
            goto L_1D80CAC;
            L_1D80CA0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D80CAC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1D80CD8;
            return;
            L_1D80CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D80CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D80CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D80CD8:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D80CE8;
            L_1D80CE8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D80D08;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            x0 = t4;
            x20 = MEM64(t3);
            goto L_1D80C60;
            L_1D80D08:
            x20 = 0;
            L_1D80D0C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D80D3C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D80D24:
            if (MEM64(x10 - 0x8) == x1) goto L_1D80D4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D80D24;
            }
            L_1D80D3C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D80D58;
            L_1D80D4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D80D58:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1D80D70;
            _Unwind_Resume(x21);
            L_1D80D70:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_1D80D0C;
        }

        // RVA: 0x1D80D84 Offset: 0x1D80D84
        public void Write(BinaryWriter writer, ISavedGame savedGame, Action<string> logger)
        {
            if ((*(0x3B09DAF) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = savedGame;
                x20 = logger;
                x21 = savedGame;
                x22 = this;
                x3 = logger;
                goto L_1D81438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit mass" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved dialog" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Sectors]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[HUD]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved dialog owners" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit capacitor charges" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitInvulnerable]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Wormholes]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved fleet order available credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved person custom titles" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved active units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved ditched units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[PlayerUnitFleetSettings]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[PlayerFleetSettings]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Fleets]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved powered down units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved player fleet settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction leaders" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[SectorAppearance]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitRadius]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit damage received" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitsPoweredDown]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[SeedOptions]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved all faction transactions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionLeaders]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionDamage]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[EngineThrottle]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved trigger groups" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[CustomUnitClassNames]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved missions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionRelations]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved engine throttle data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved world" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved patrol paths" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved units no destruction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[ComponentAutoFire]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Jobs]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction AIs / bounty boards" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Factions]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Passengers]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved passenger groups" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitsConstructing]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved damaged components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[PlayerDefaultFleetSettings]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[People]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[ComponentHealth]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FleetsNamed]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved NPC fleet spawners" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitsNamed]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit radii" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved jobs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved all unit components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved auto-fire component data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[EngineData]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionTransactions]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[DitchedUnits]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitScanRange]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[CapacitorCharge]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitCargoCapacity]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitTurnRates]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[HappyModding_Pixelfactor2022]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Scenario]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved engine data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit tractorer info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitComponnentMod]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitCapture]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FleetOrders]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved sectors" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit scan range" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionOpinions]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionIntel]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Dialog]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitComponents]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[NpcPilots]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved auto-turret module data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved NPC pilots" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved wormholes" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitNoDestruction]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved fleet orders" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Hangars]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved seed options" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction recent damage" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FactionAIExcludes]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved header" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[CloakState]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitDamageCounter]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Cargo]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[ShieldHealth]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction opinions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit capture cooldown times" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Missions]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved player default fleet settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved custom unit class names" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitHealth]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit cargo capacity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction intel" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Mercenaries]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved player unit fleet settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[AutoTurrets]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Claims]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Bounty]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Avatars]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved destructable units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[TriggerGroups]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved player data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[PersonCustomTitles]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FleetOrderAvailableCredits]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Moons]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Player]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved modded components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction relations" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved factions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[ActiveUnits]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit turn rates" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved custom sector appearance" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[FleetSpawners]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved fleets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved mercenary data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitTractorerInfo]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved named units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved damaged shields" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction excluded unit data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved faction avatar profiles" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[PatrolPaths]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved claims" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved units under construction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved moons" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved hangers" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved invulnerable units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[UnitMass]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Units]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved people" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved unit cloak states" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saved hud data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[DialogOwners]" /* string literal */);
            *(0x3B09DAF) = 1;
            L_1D81438:
            if (savedGame == 0) goto L_1D82798;
            if (MEM8(MEM64(savedGame) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                goto L_1D8279C;
            }
            if (MEM64((MEM64(MEM64(savedGame) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                goto L_1D8279C;
            }
            if (this.headerWriter == 0) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame);
                goto L_1D82798;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.HeaderWriter.Write(x0, writer, MEM64(savedGame + 0x10));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved header" /* string literal */, writer, logger);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(savedGame + 0x18));
            if (writer == 0) goto L_1D82798;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Sectors]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteSectors(this, writer, MEM64(savedGame + 0x28));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved sectors" /* string literal */, writer, logger);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Factions]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactions(this, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved factions" /* string literal */, writer, logger);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Avatars]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionAvatarProfiles(t3, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, local_b0, writer, logger);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[PatrolPaths]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePatrolPaths(this, writer, MEM64(savedGame + 0x38));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved patrol paths" /* string literal */, writer, logger);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FactionRelations]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllFactionRelations(this, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction relations" /* string literal */, writer, logger);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FactionDamage]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionRecentDamageReceived(t6, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction recent damage" /* string literal */, writer, logger);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FactionOpinions]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllFactionOpinions(t7, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction opinions" /* string literal */, writer, logger);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Units]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnits(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved units" /* string literal */, writer, logger);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitRadius]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitRadii(t9, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit radii" /* string literal */, writer, logger);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitsNamed]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteNamedUnits(t10, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved named units" /* string literal */, writer, logger);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitComponents]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllComponentUnits(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved all unit components" /* string literal */, writer, logger);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitsConstructing]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitsUnderConstruction(t12, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved units under construction" /* string literal */, writer, logger);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitDamageCounter]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitTotalDamageReceived(t13, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit damage received" /* string literal */, writer, logger);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitComponnentMod]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteModdedComponents(t14, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved modded components" /* string literal */, writer, logger);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[CapacitorCharge]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitCapacitorCharges(t15, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit capacitor charges" /* string literal */, writer, logger);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[CloakState]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteCloakedUnits(t16, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit cloak states" /* string literal */, writer, logger);
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitsPoweredDown]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePoweredDownComponents(t17, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved powered down units" /* string literal */, writer, logger);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[EngineThrottle]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitEngineThrottles(t18, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved engine throttle data" /* string literal */, writer, logger);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Cargo]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteComponentUnitCargo(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved cargo" /* string literal */, writer, logger);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[ShieldHealth]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllShieldHealthData(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved damaged shields" /* string literal */, writer, logger);
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[ComponentHealth]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllUnitComponentHealthData(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved damaged components" /* string literal */, writer, logger);
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[ActiveUnits]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteActiveUnits(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved active units" /* string literal */, writer, logger);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitHealth]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllUnitHealthDatas(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved destructable units" /* string literal */, writer, logger);
            t24 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FactionIntel]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllFactionIntel(this, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction intel" /* string literal */, writer, logger);
            t25 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Passengers]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePassengerGroups(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved passenger groups" /* string literal */, writer, logger);
            t26 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Wormholes]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteWormholes(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved wormholes" /* string literal */, writer, logger);
            t27 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Hangars]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteHangars(this, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved hangers" /* string literal */, writer, logger);
            t28 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Fleets]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleets(this, writer, MEM64(savedGame + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved fleets" /* string literal */, writer, logger);
            t29 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FleetsNamed]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteNamedFleets(t29, writer, MEM64(savedGame + 0x48));
            t30 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Dialog]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteDialog(t30, writer, MEM64(savedGame + 0xC0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteDialogOptionStageLinks(this, writer, MEM64(savedGame + 0xC0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved dialog" /* string literal */, writer, logger);
            t31 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[People]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            if (MEM64(savedGame + 0x58) == 0) {
                x0 = t31;
                x2 = MEM64(savedGame + 0x20);
                goto L_1D81D10;
            }
            x0 = t31;
            x2 = MEM64(savedGame + 0x20);
            x3 = MEM64(MEM64(savedGame + 0x58) + 0x38);
            goto L_1D81D14;
            L_1D81D10:
            x3 = 0;
            L_1D81D14:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePeople(x0, writer, x2, x3);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved people" /* string literal */, writer, logger);
            t32 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[DialogOwners]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteDialogOwners(t32, writer, MEM64(savedGame + 0xC0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved dialog owners" /* string literal */, writer, logger);
            t33 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FleetOrders]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleetOrders(t33, writer, MEM64(savedGame + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved fleet orders" /* string literal */, writer, logger);
            t34 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[NpcPilots]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteNpcPilots(this, writer, MEM64(savedGame + 0x20));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved NPC pilots" /* string literal */, writer, logger);
            t35 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FactionLeaders]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionLeaders(t35, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction leaders" /* string literal */, writer, logger);
            t36 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Jobs]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteJobs(t36, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved jobs" /* string literal */, writer, logger);
            t37 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Bounty]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllFactionAIsAndBountyBoards(t37, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction AIs / bounty boards" /* string literal */, writer, logger);
            t38 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FactionAIExcludes]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionAIExcludedUnits(t38, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved faction excluded unit data" /* string literal */, writer, logger);
            t39 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Mercenaries]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionMercenaryData(t39, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved mercenary data" /* string literal */, writer, logger);
            t40 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FleetSpawners]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleetSpawners(t40, writer, MEM64(savedGame + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved NPC fleet spawners" /* string literal */, writer, logger);
            t41 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Missions]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteMissions(t41, writer, MEM64(savedGame + 0x60));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved missions" /* string literal */, writer, logger);
            t42 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Player]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            t43 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(savedGame + 0x58) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(savedGame + 0x58) == 0) goto L_1D82048;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteGamePlayer(this, writer, MEM64(savedGame + 0x58));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved player data" /* string literal */, writer, logger);
            L_1D82048:
            t44 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[HUD]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            if (MEM64(savedGame + 0x68) == 0) {
                x23 = &slot("Saved hud data" /* string literal */);
                x24 = &slot("Saved all faction transactions" /* string literal */);
                x25 = &slot("[FactionTransactions]" /* string literal */);
                x26 = &slot("Saved moons" /* string literal */);
                x27 = &slot("[Moons]" /* string literal */);
                x28 = &slot("Saved world" /* string literal */);
                goto L_1D820B0;
            }
            x1 = MEM32(MEM64(savedGame + 0x68) + 0x10);
            x23 = &slot("Saved hud data" /* string literal */);
            x24 = &slot("Saved all faction transactions" /* string literal */);
            x25 = &slot("[FactionTransactions]" /* string literal */);
            x26 = &slot("Saved moons" /* string literal */);
            x27 = &slot("[Moons]" /* string literal */);
            x28 = &slot("Saved world" /* string literal */);
            goto L_1D820B4;
            L_1D820B0:
            x1 = -1;
            L_1D820B4:
            t45 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(t45, MEM64(x23), writer, logger);
            t46 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, MEM64(x25), MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAllFactionTransactions(t46, writer, MEM64(savedGame + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, MEM64(x24), writer, logger);
            t47 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, local_b0, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteScenarioData(t47, writer, MEM64(savedGame + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, MEM64(x28), writer, logger);
            t48 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, MEM64(x27), MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteMoons(t48, writer, MEM64(savedGame + 0x78));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, MEM64(x26), writer, logger);
            t49 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[SeedOptions]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteSeedOptions(t49, writer, MEM64(savedGame + 0x80));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved seed options" /* string literal */, writer, logger);
            t50 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[AutoTurrets]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAutoTurretModuleData(t50, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved auto-turret module data" /* string literal */, writer, logger);
            t51 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[ComponentAutoFire]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAutoFireComponents(t51, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved auto-fire component data" /* string literal */, writer, logger);
            t52 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitCapture]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitCaptureCooldownTimes(t52, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit capture cooldown times" /* string literal */, writer, logger);
            t53 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[PlayerFleetSettings]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerFleetSettings(this, writer, MEM64(savedGame + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved player fleet settings" /* string literal */, writer, logger);
            t54 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[SectorAppearance]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteCustomSectorAppearances(this, writer, MEM64(savedGame + 0x28));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved custom sector appearance" /* string literal */, writer, logger);
            t55 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitMass]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitMass(t55, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit mass" /* string literal */, writer, logger);
            t56 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitTurnRates]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitTurnRates(t56, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit turn rates" /* string literal */, writer, logger);
            t57 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitCargoCapacity]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitCargoCapacity(t57, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit cargo capacity" /* string literal */, writer, logger);
            t58 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitScanRange]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitScanRange(t58, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit scan range" /* string literal */, writer, logger);
            t59 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitInvulnerable]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteInvulnerableUnits(t59, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved invulnerable units" /* string literal */, writer, logger);
            t60 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitNoDestruction]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteNoDestructionUnits(t60, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved units no destruction" /* string literal */, writer, logger);
            t61 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[FleetOrderAvailableCredits]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleetOrderAvailableCredits(t61, writer, MEM64(savedGame + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved fleet order available credits" /* string literal */, writer, logger);
            t62 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[PersonCustomTitles]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePersonCustomTitles(t62, writer, MEM64(savedGame + 0x20));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved person custom titles" /* string literal */, writer, logger);
            t63 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[TriggerGroups]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteTriggerGroups(this, writer, MEM64(savedGame + 0x88));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved trigger groups" /* string literal */, writer, logger);
            t64 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[DitchedUnits]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteDitchedUnits(t64, writer, MEM64(savedGame + 0x98));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved ditched units" /* string literal */, writer, logger);
            t65 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[EngineData]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteEngineData(t65, writer, MEM64(savedGame + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved engine data" /* string literal */, writer, logger);
            t66 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[PlayerUnitFleetSettings]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerUnitFleetSettings(this, writer, MEM64(savedGame + 0xA0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved player unit fleet settings" /* string literal */, writer, logger);
            t67 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[PlayerDefaultFleetSettings]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerDefaultFleetSettings(this, writer, MEM64(savedGame + 0xA8));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved player default fleet settings" /* string literal */, writer, logger);
            t68 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[UnitTractorerInfo]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitTractorerInfo(t68, writer, MEM64(savedGame + 0xB0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved unit tractorer info" /* string literal */, writer, logger);
            t69 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[CustomUnitClassNames]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteReadCustomUnitClasses(t69, writer, MEM64(savedGame + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved custom unit class names" /* string literal */, writer, logger);
            t70 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2C8))(writer, "[Claims]" /* string literal */, MEM64(MEM64(writer) + 0x2D0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteClaims(t70, writer, MEM64(savedGame + 0xB8));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.PrintStatus(x0, "Saved claims" /* string literal */, writer, logger);
            goto MEM64(MEM64(writer) + 0x2C8); // indirect jump / switch
            L_1D82798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8279C:
            il2cpp_helper_0xB0EE7C(savedGame);
        }

        // RVA: 0x1D8957C Offset: 0x1D8957C
        private void WriteDialogOwners(BinaryWriter writer, List<ModelDialog> dialog)
        {
            if ((*(0x3B09DB0) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = dialog;
                x20 = dialog;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D89628;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelDialog>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelDialog>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelDialog, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteDialogOwners>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DB0) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D89628:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D89644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D89644:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1D896AC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelDialog, bool>));
                goto L_1D89668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelDialog, bool>));
            L_1D89668:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D897AC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteDialogOwners>b__4_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1D896AC:
            t1 = System.Linq.Enumerable.Where<object>(dialog, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D897AC;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D897AC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialog>.MoveNext()));
            L_1D89720:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D89788;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D89740;
            }
            x1 = MEM32(t2 + 0x20);
            x20 = t2;
            goto L_1D89744;
            L_1D89740:
            x1 = -1;
            L_1D89744:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D897A8;
            }
            if (MEM64(x20 + 0x30) == 0) goto L_1D8976C;
            x1 = MEM32(MEM64(x20 + 0x30) + 0x20);
            goto L_1D89770;
            L_1D8976C:
            x1 = -1;
            L_1D89770:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D89720;
            L_1D89788:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D89794:
            return;
            L_1D897A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D897AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D897BC;
            L_1D897BC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D897F0;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D89794;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D897F0:
            x20 = 0;
            goto L_1D897FC;
            L_1D897FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D89814;
            _Unwind_Resume(x19);
            L_1D89814:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D88EC4 Offset: 0x1D88EC4
        private void WriteDialogOptionStageLinks(BinaryWriter writer, List<ModelDialog> dialogs)
        {
            if ((*(0x3B09DB1) & 1) != 0) {
                x0 = this;
                x19 = dialogs;
                x2 = dialogs;
                x20 = writer;
                x21 = &slot(methodof(System.Linq.Enumerable.Count<ValueTuple<int, int>>()));
                x22 = 0x3b09000;
                goto L_1D88F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ValueTuple<int, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ValueTuple<int, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ValueTuple<int, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DB1) = 1;
            x21 = &slot(methodof(System.Linq.Enumerable.Count<ValueTuple<int, int>>()));
            x22 = 0x3b09000;
            L_1D88F34:
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.GetDialogOptionStageTargets(x0, dialogs);
            t2 = System.Linq.Enumerable.Count<ValueTuple<int, int>>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                goto L_1D8914C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                goto L_1D8914C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ValueTuple<int, int>>);
                x19 = t1;
                goto L_1D88FA0;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ValueTuple<int, int>>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D88F88:
            if (MEM64(x10 - 0x8) == x1) goto L_1D88FB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D88F88;
            }
            L_1D88FA0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D88FBC;
            L_1D88FB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D88FBC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D89150;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ValueTuple<int, int>>));
            L_1D88FE8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D89018;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D89000:
            if (MEM64(x10 - 0x8) == x1) goto L_1D89028;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D89000;
            }
            L_1D89018:
            il2cpp_helper_0xB00148(x19);
            goto L_1D89034;
            L_1D89028:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D89034:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D890D4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D89074;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8905C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D89084;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8905C;
            }
            L_1D89074:
            il2cpp_helper_0xB00148(x19);
            goto L_1D89090;
            L_1D89084:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D89090:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t6, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, (t6 >> 32), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D88FE8;
            L_1D890D4:
            x20 = 0;
            L_1D890D8:
            if (x19 == 0) goto L_1D89134;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8910C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D890F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8911C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D890F4;
            }
            L_1D8910C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D89128;
            L_1D8911C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D89128:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D89134:
            if (x20 != 0) goto L_1D89154;
            return;
            L_1D8914C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D89150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D89154:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8916C;
            L_1D8916C:
            if (x1 != 1) goto L_1D89184;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x20 = MEM64(t10);
            goto L_1D890D8;
            L_1D89184:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D891E8;
            }
            x20 = 0;
            L_1D89190:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D891C0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D891A8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D891D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D891A8;
            }
            L_1D891C0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D891DC;
            L_1D891D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D891DC:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D891E8:
            if (x20 != 0) goto L_1D891F4;
            _Unwind_Resume(x0);
            L_1D891F4:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D89190;
            goto L_1D891E8;
        }

        // RVA: 0x1D88634 Offset: 0x1D88634
        private void WriteDialog(BinaryWriter writer, List<ModelDialog> dialogs)
        {
            if ((*(0x3B09DB2) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = dialogs;
                x20 = dialogs;
                goto L_1D8875C;
            }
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
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogMessage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.get_Count()));
            *(0x3B09DB2) = 1;
            L_1D8875C:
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
            if (dialogs == 0) goto L_1D88DE8;
            if (writer == 0) goto L_1D88DE8;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(dialogs + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.GetEnumerator(dialogs);
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogMessage>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List<ModelDialog>.GetEnumerator()));
            x23 = &slot(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelDialogMessage>.GetEnumerator()));
            L_1D887FC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D88D34;
            }
            if (dialogs == 0) {
                x0 = t3;
                goto L_1D88DC8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(dialogs + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(dialogs + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(dialogs + 0x28) == 0) {
                x0 = t5;
                goto L_1D88DCC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(dialogs + 0x28) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(dialogs + 0x28) == 0) {
                x0 = MEM64(dialogs + 0x28);
                goto L_1D88DD0;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(dialogs + 0x28));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t7;
            L_1D88894:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1D88AE8;
            }
            if (x26 == 0) {
                x0 = t8;
                goto L_1D88C9C;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x26 + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x26 + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(x26 + 0x30), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(x26 + 0x10) == 0) {
                x0 = t11;
                goto L_1D88CA4;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(x26 + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x26 + 0x10) == 0) {
                x0 = MEM64(x26 + 0x10);
                goto L_1D88C94;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x26 + 0x10));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t13;
            L_1D88934:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1D889A0;
            }
            if (x22 == 0) {
                x0 = t14;
                goto L_1D88A80;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x22 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(x22 + 0x24), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(x22 + 0x18));
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x22 + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t17;
            goto L_1D88934;
            L_1D889A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (0 != 0) {
                x22 = 0;
                goto L_1D88C6C;
            }
            if (MEM64(x26 + 0x18) == 0) {
                x22 = 0;
                goto L_1D88C80;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(x26 + 0x18) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x26 + 0x18) == 0) {
                x0 = MEM64(x26 + 0x18);
                x22 = 0;
                goto L_1D88C78;
            }
            t19 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x26 + 0x18));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t19;
            L_1D889F8:
            t20 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1D88A68;
            }
            if (0 == 0) {
                x0 = t20;
                x22 = 0;
                goto L_1D88A88;
            }
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, *(0x2C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, *(0x20));
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, *(0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, *(0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t23;
            goto L_1D889F8;
            L_1D88A68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x22 = 0;
                goto L_1D88894;
            }
            x22 = 0;
            goto L_1D88C88;
            L_1D88A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88AE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (0 != 0) {
                x22 = 0;
                goto L_1D88DD8;
            }
            if (11 == 11) {
                x22 = 0;
                goto L_1D88B14;
            }
            if (11 != 0) goto L_1D88D34;
            x22 = 0;
            L_1D88B14:
            if (MEM64(dialogs + 0x28) == 0) {
                x0 = MEM64(dialogs + 0x28);
                goto L_1D88DD4;
            }
            t24 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(dialogs + 0x28));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t24;
            L_1D88B40:
            t25 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t25 & 1) == 0) {
                x0 = t25;
                goto L_1D88BAC;
            }
            if (x22 == 0) {
                x0 = t25;
                goto L_1D88CAC;
            }
            if (MEM64(x22 + 0x28) == 0) goto L_1D88B68;
            x1 = MEM32(MEM64(x22 + 0x28) + 0x20);
            goto L_1D88B6C;
            L_1D88B68:
            x1 = -1;
            L_1D88B6C:
            t26 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x22 + 0x38) == 0) goto L_1D88B90;
            x1 = MEM32(MEM64(x22 + 0x38) + 0x20);
            goto L_1D88B94;
            L_1D88B90:
            x1 = -1;
            L_1D88B94:
            t27 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t27;
            goto L_1D88B40;
            L_1D88BAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (0 != 0) {
                x22 = 0;
                goto L_1D88DE0;
            }
            if (0x12 == 0x12) {
                x22 = 0;
                goto L_1D88BD8;
            }
            if (0x12 != 0) goto L_1D88D34;
            x22 = 0;
            L_1D88BD8:
            if (MEM64(dialogs + 0x18) == 0) goto L_1D88BE8;
            x1 = MEM32(MEM64(dialogs + 0x18) + 0x20);
            goto L_1D88BEC;
            L_1D88BE8:
            x1 = -1;
            L_1D88BEC:
            t28 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t28;
            goto L_1D887FC;
            L_1D88C6C:
            il2cpp_helper_0xAF5570(x22);
            goto L_1D88DC8;
            L_1D88C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88C88:
            il2cpp_helper_0xAF5570(x22);
            goto L_1D88DC8;
            L_1D88C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D88DC8;
            L_1D88D34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1D88D48:
            return;
            L_1D88DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88DD8:
            il2cpp_helper_0xAF5570(x22);
            L_1D88DE0:
            il2cpp_helper_0xAF5570(x22);
            L_1D88DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0xAF5570(x22);
            goto L_1D88E50;
            L_1D88E50:
            if (x1 != 1) goto L_1D88E88;
            t29 = __cxa_begin_catch(x0);
            t30 = __cxa_end_catch(t29);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t29) == 0) goto L_1D88D48;
            il2cpp_helper_0xAF5570(MEM64(t29));
            L_1D88E88:
            x19 = 0;
            x20 = x0;
            goto L_1D88E98;
            L_1D88E98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x19 != 0) goto L_1D88EB8;
            _Unwind_Resume(x20);
            L_1D88EB8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9114C Offset: 0x1D9114C
        private IEnumerable<ValueTuple<int, int>> GetDialogOptionStageTargets(List<ModelDialog> dialogs)
        {
            if ((*(0x3B09DB3) & 1) != 0) {
                x1 = dialogs;
                x19 = dialogs;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7));
                goto L_1D91180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7));
            *(0x3B09DB3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<GetDialogOptionStageTargets>d__7));
            L_1D91180:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D911CC;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x1C) = t1;
            MEM64(x0 + 0x28) = dialogs;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), dialogs);
            return x0;
            L_1D911CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D90DE8 Offset: 0x1D90DE8
        private void WriteClaims(BinaryWriter writer, List<ModelClaim> claims)
        {
            if ((*(0x3B09DB4) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = claims;
                x20 = claims;
                x21 = 0x3b09000;
                goto L_1D90E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>.get_Count()));
            *(0x3B09DB4) = 1;
            x21 = 0x3b09000;
            L_1D90E94:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (claims == 0) goto L_1D910BC;
            if (writer == 0) goto L_1D910BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(claims + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.GetEnumerator(claims);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaim>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelClaimFaction>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelClaimFaction>.MoveNext()));
            L_1D90F14:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D91054;
            }
            if (claims == 0) {
                x0 = t3;
                goto L_1D910A8;
            }
            if (MEM64(claims + 0x18) == 0) goto L_1D90F3C;
            x1 = MEM32(MEM64(claims + 0x18) + 0x10);
            goto L_1D90F40;
            L_1D90F3C:
            x1 = -1;
            L_1D90F40:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(claims + 0x10) == 0) {
                x0 = t4;
                goto L_1D910AC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(claims + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(claims + 0x10) == 0) {
                x0 = MEM64(claims + 0x10);
                goto L_1D910B0;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(claims + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1D90F98:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1D9100C;
            }
            if (claims == 0) {
                x0 = t7;
                goto L_1D91024;
            }
            if (MEM64(claims + 0x18) == 0) goto L_1D90FC0;
            x1 = MEM32(MEM64(claims + 0x18) + 0x10);
            goto L_1D90FC4;
            L_1D90FC0:
            x1 = -1;
            L_1D90FC4:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t10;
            goto L_1D90F98;
            L_1D9100C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) goto L_1D90F14;
            x20 = 0;
            goto L_1D910B4;
            L_1D91024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D910A8;
            L_1D91054:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D91060:
            return;
            L_1D910A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D910AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D910B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D910B4:
            il2cpp_helper_0xAF5570(x20);
            L_1D910BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D910EC;
            L_1D910EC:
            if (x1 != 1) goto L_1D91118;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1D91060;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_1D91118:
            x19 = 0;
            x20 = x0;
            goto L_1D91128;
            L_1D91128:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D91140;
            _Unwind_Resume(x20);
            L_1D91140:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D909D0 Offset: 0x1D909D0
        private void WriteReadCustomUnitClasses(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DB5) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D90A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteReadCustomUnitClasses>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DB5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D90A70:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D90A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D90A84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D90AEC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D90AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D90AA8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D90D24;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteReadCustomUnitClasses>b__9_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1D90AEC:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D90D24;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D90D24;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D90B70;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D90B58:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90B80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90B58;
            }
            L_1D90B70:
            il2cpp_helper_0xB00148(x19);
            goto L_1D90B8C;
            L_1D90B80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90B8C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D90D28;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            L_1D90BB8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D90BE8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D90BD0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90BF8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90BD0;
            }
            L_1D90BE8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D90C04;
            L_1D90BF8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90C04:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D90CA8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D90C44;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D90C2C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90C54;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90C2C;
            }
            L_1D90C44:
            il2cpp_helper_0xB00148(x19);
            goto L_1D90C60;
            L_1D90C54:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90C60:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D90C7C;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D90C80;
            L_1D90C7C:
            x1 = -1;
            L_1D90C80:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D90D20;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(x21 + 0xC8));
            goto L_1D90BB8;
            L_1D90CA8:
            x20 = 0;
            L_1D90CAC:
            if (x19 == 0) goto L_1D90D08;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D90CE0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D90CC8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90CF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90CC8;
            }
            L_1D90CE0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D90CFC;
            L_1D90CF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90CFC:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D90D08:
            if (x20 != 0) goto L_1D90D2C;
            return;
            L_1D90D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90D2C:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D90D48;
            L_1D90D48:
            if (x1 != 1) goto L_1D90D60;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D90CAC;
            L_1D90D60:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D90DC4;
            }
            x20 = 0;
            L_1D90D6C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D90D9C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D90D84:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90DAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90D84;
            }
            L_1D90D9C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D90DB8;
            L_1D90DAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90DB8:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D90DC4:
            if (x20 != 0) goto L_1D90DD0;
            _Unwind_Resume(x0);
            L_1D90DD0:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D90D6C;
            goto L_1D90DC4;
        }

        // RVA: 0x1D90664 Offset: 0x1D90664
        private void WriteUnitTractorerInfo(BinaryWriter writer, IEnumerable<ModelTractorerDataItem> tractorerDataItems)
        {
            if ((*(0x3B09DB6) & 1) != 0) {
                x19 = tractorerDataItems;
                x2 = tractorerDataItems;
                x20 = writer;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelTractorerDataItem>()));
                goto L_1D906D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelTractorerDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelTractorerDataItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelTractorerDataItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DB6) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelTractorerDataItem>()));
            L_1D906D4:
            t1 = System.Linq.Enumerable.Count<object>(tractorerDataItems);
            if (writer == 0) {
                x0 = t1;
                goto L_1D9090C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (tractorerDataItems == 0) {
                x0 = t2;
                goto L_1D9090C;
            }
            if (MEM16(MEM64(tractorerDataItems) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelTractorerDataItem>);
                goto L_1D90738;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelTractorerDataItem>);
            x10 = (MEM64(MEM64(tractorerDataItems) + 0xB0) + 8);
            x8 = MEM64(tractorerDataItems);
            x9 = MEM16(MEM64(tractorerDataItems) + 0x12A);
            L_1D90720:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90748;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90720;
            }
            L_1D90738:
            il2cpp_helper_0xB00148(tractorerDataItems);
            goto L_1D90754;
            L_1D90748:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90754:
            t3 = INDIRECT_CALL(MEM64(x0))(tractorerDataItems, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D90910;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelTractorerDataItem>));
            L_1D90780:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D907B0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D90798:
            if (MEM64(x10 - 0x8) == x1) goto L_1D907C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D90798;
            }
            L_1D907B0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D907CC;
            L_1D907C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D907CC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D90890;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D9080C;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D907F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9081C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D907F4;
            }
            L_1D9080C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D90828;
            L_1D9081C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D90828:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D90908;
            }
            if (MEM64(t5 + 0x18) == 0) {
                x21 = t5;
                goto L_1D9084C;
            }
            x1 = MEM32(MEM64(t5 + 0x18) + 0x10);
            x21 = t5;
            goto L_1D90850;
            L_1D9084C:
            x1 = -1;
            L_1D90850:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0x10) == 0) goto L_1D90874;
            x1 = MEM32(MEM64(x21 + 0x10) + 0x10);
            goto L_1D90878;
            L_1D90874:
            x1 = -1;
            L_1D90878:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D90780;
            L_1D90890:
            x20 = 0;
            L_1D90894:
            if (x19 == 0) goto L_1D908F0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D908C8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D908B0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D908D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D908B0;
            }
            L_1D908C8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D908E4;
            L_1D908D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D908E4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D908F0:
            if (x20 != 0) goto L_1D90914;
            return;
            L_1D90908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9090C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90914:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D90930;
            L_1D90930:
            if (x1 != 1) goto L_1D90948;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D90894;
            L_1D90948:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D909AC;
            }
            x20 = 0;
            L_1D90954:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D90984;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D9096C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D90994;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9096C;
            }
            L_1D90984:
            il2cpp_helper_0xB00148(x19);
            goto L_1D909A0;
            L_1D90994:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D909A0:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D909AC:
            if (x20 != 0) goto L_1D909B8;
            _Unwind_Resume(x0);
            L_1D909B8:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D90954;
            goto L_1D909AC;
        }

        // RVA: 0x1D90608 Offset: 0x1D90608
        private void WritePlayerDefaultFleetSettings(BinaryWriter writer, ModelPlayerFleetSettingsCombined modelPlayerFleetSettingsCombined)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = modelPlayerFleetSettingsCombined;
                goto L_1D90660;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (modelPlayerFleetSettingsCombined != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (modelPlayerFleetSettingsCombined == 0) goto L_1D90654;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerFleetSettingsCombined(this, writer, modelPlayerFleetSettingsCombined); // tail call
            return;
            L_1D90654:
            return;
            L_1D90660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D90494 Offset: 0x1D90494
        private void WritePlayerUnitFleetSettings(BinaryWriter writer, List<ModelPlayerUnitFleetSettings> modelPlayerUnitFleetSettings)
        {
            if ((*(0x3B09DB7) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = modelPlayerUnitFleetSettings;
                x20 = this;
                x21 = modelPlayerUnitFleetSettings;
                x22 = 0x3b09000;
                goto L_1D90504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.get_Count()));
            *(0x3B09DB7) = 1;
            x22 = 0x3b09000;
            L_1D90504:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (modelPlayerUnitFleetSettings == 0) goto L_1D9059C;
            if (writer == 0) goto L_1D9059C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelPlayerUnitFleetSettings + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.GetEnumerator(modelPlayerUnitFleetSettings);
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerUnitFleetSettings>.MoveNext()));
            L_1D90554:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D90578;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerUnitFleetSettingsItem(this, writer, 0);
            goto L_1D90554;
            L_1D90578:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D90584:
            return;
            L_1D9059C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D905A4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D905D8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1D90584;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1D905D8:
            x19 = 0;
            goto L_1D905E4;
            L_1D905E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D905FC;
            _Unwind_Resume(x20);
            L_1D905FC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D912D8 Offset: 0x1D912D8
        private void WritePlayerUnitFleetSettingsItem(BinaryWriter writer, ModelPlayerUnitFleetSettings modelPlayerUnitFleetSettings)
        {
            if ((*(0x3B09DB8) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = modelPlayerUnitFleetSettings;
                x20 = this;
                x21 = modelPlayerUnitFleetSettings;
                goto L_1D91310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            *(0x3B09DB8) = 1;
            L_1D91310:
            if (modelPlayerUnitFleetSettings == 0) goto L_1D91398;
            if (MEM64(modelPlayerUnitFleetSettings + 0x10) == 0) goto L_1D91328;
            if (writer != 0) {
                x1 = MEM32(MEM64(modelPlayerUnitFleetSettings + 0x10) + 0x10);
                goto L_1D91330;
            }
            x1 = MEM32(MEM64(modelPlayerUnitFleetSettings + 0x10) + 0x10);
            goto L_1D91398;
            L_1D91328:
            if (writer == 0) {
                x1 = -1;
                goto L_1D91398;
            }
            x1 = -1;
            L_1D91330:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(modelPlayerUnitFleetSettings + 0x18) != 0) goto L_1D91380;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_1D91398;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            MEM64((modelPlayerUnitFleetSettings + 0x18)) = x0;
            IL2CPP_WRITE_BARRIER((modelPlayerUnitFleetSettings + 0x18), x0);
            L_1D91380:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerFleetSettingsCombined(this, writer, MEM64((modelPlayerUnitFleetSettings + 0x18))); // tail call
            return;
            L_1D91398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D91204 Offset: 0x1D91204
        private void WritePlayerFleetSettingsCombined(BinaryWriter writer, ModelPlayerFleetSettingsCombined modelPlayerFleetSettingsCombined)
        {
            if ((*(0x3B09DB9) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = modelPlayerFleetSettingsCombined;
                x20 = modelPlayerFleetSettingsCombined;
                goto L_1D91238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B09DB9) = 1;
            L_1D91238:
            if (modelPlayerFleetSettingsCombined == 0) goto L_1D912D4;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteSectorTarget(x0, writer, MEM64(modelPlayerFleetSettingsCombined + 0x10));
            if (writer == 0) goto L_1D912D4;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelPlayerFleetSettingsCombined + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleetSettings(t1, writer, MEM64(modelPlayerFleetSettingsCombined + 0x18));
            if (MEM64(modelPlayerFleetSettingsCombined + 0x18) == 0) goto L_1D912D4;
            if (MEM64(MEM64(modelPlayerFleetSettingsCombined + 0x18) + 0x38) != 0) {
                x8 = MEM64(modelPlayerFleetSettingsCombined + 0x18);
                goto L_1D912BC;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            if (x0 == 0) goto L_1D912D4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            MEM64((MEM64(modelPlayerFleetSettingsCombined + 0x18) + 0x38)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(modelPlayerFleetSettingsCombined + 0x18) + 0x38), x0);
            if (MEM64(modelPlayerFleetSettingsCombined + 0x18) == 0) goto L_1D912D4;
            x8 = MEM64(modelPlayerFleetSettingsCombined + 0x18);
            L_1D912BC:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerFleetSettings(x0, writer, MEM64(x8 + 0x38)); // tail call
            return;
            L_1D912D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D901A4 Offset: 0x1D901A4
        private void WriteDitchedUnits(BinaryWriter writer, List<ModelDitchedUnit> ditchedUnitsToBeCleanedUp)
        {
            if ((*(0x3B09DBA) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = ditchedUnitsToBeCleanedUp;
                x20 = ditchedUnitsToBeCleanedUp;
                x21 = 0x3b09000;
                goto L_1D9020C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.get_Count()));
            *(0x3B09DBA) = 1;
            x21 = 0x3b09000;
            L_1D9020C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (ditchedUnitsToBeCleanedUp == 0) goto L_1D902DC;
            if (writer == 0) goto L_1D902DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(ditchedUnitsToBeCleanedUp + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.GetEnumerator(ditchedUnitsToBeCleanedUp);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDitchedUnit>.MoveNext()));
            L_1D9025C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D902B8;
            }
            if (ditchedUnitsToBeCleanedUp == 0) {
                x0 = t3;
                goto L_1D902D8;
            }
            if (MEM64(ditchedUnitsToBeCleanedUp + 0x10) == 0) goto L_1D90284;
            x1 = MEM32(MEM64(ditchedUnitsToBeCleanedUp + 0x10) + 0x10);
            goto L_1D90288;
            L_1D90284:
            x1 = -1;
            L_1D90288:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(ditchedUnitsToBeCleanedUp + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t5;
            goto L_1D9025C;
            L_1D902B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D902C4:
            return;
            L_1D902D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D902DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D902EC;
            L_1D902EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D90320;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D902C4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1D90320:
            x20 = 0;
            goto L_1D9032C;
            L_1D9032C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D90344;
            _Unwind_Resume(x19);
            L_1D90344:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D90350 Offset: 0x1D90350
        private void WriteEngineData(BinaryWriter writer, ModelEngineData modelEngineData)
        {
            if (modelEngineData == 0) {
                x0 = this;
                x1 = writer;
                x2 = modelEngineData;
                goto L_1D90490;
            }
            if (writer == 0) goto L_1D90490;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x1C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x2C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x30), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x34), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(modelEngineData + 0x38), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D90490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8FC40 Offset: 0x1D8FC40
        private void WriteTriggerGroups(BinaryWriter writer, List<ModelTriggerGroup> triggerGroups)
        {
            if ((*(0x3B09DBB) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = triggerGroups;
                x20 = 0x3b09000;
                x21 = triggerGroups;
                goto L_1D8FD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.get_Count()));
            *(0x3B09DBB) = 1;
            x20 = 0x3b09000;
            L_1D8FD2C:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (triggerGroups == 0) goto L_1D90064;
            if (writer == 0) goto L_1D90064;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(triggerGroups + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.GetEnumerator(triggerGroups);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.GetEnumerator()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelAction>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTrigger>.MoveNext()));
            L_1D8FDCC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D8FDEC;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteTriggerGroup(t3, writer, local_18);
            goto L_1D8FDCC;
            L_1D8FDEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_1D8FDF8:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(triggerGroups + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.List<object>.GetEnumerator(triggerGroups);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t5;
            L_1D8FE30:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D8FFC4;
            }
            if (triggerGroups == 0) {
                x0 = t6;
                goto L_1D90048;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(triggerGroups + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(triggerGroups + 0x38) == 0) {
                x0 = t7;
                goto L_1D9004C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(triggerGroups + 0x38) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(triggerGroups + 0x38) == 0) {
                x0 = MEM64(triggerGroups + 0x38);
                goto L_1D90050;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(triggerGroups + 0x38));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t9;
            L_1D8FEA4:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D8FEC4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteTrigger(t10, writer, local_18);
            goto L_1D8FEA4;
            L_1D8FEC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (0 != 0) {
                x22 = 0;
                goto L_1D90040;
            }
            if (9 == 9) {
                x22 = 0;
                goto L_1D8FEE8;
            }
            if (9 != 0) goto L_1D8FFC4;
            x22 = 0;
            L_1D8FEE8:
            if (MEM64(triggerGroups + 0x40) == 0) goto L_1D90054;
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(triggerGroups + 0x40) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(triggerGroups + 0x40) == 0) {
                x0 = MEM64(triggerGroups + 0x40);
                goto L_1D90058;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(triggerGroups + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t12;
            L_1D8FF2C:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1D8FF4C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteAction(t13, writer, local_18);
            goto L_1D8FF2C;
            L_1D8FF4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 5;
                x22 = 0;
                goto L_1D9005C;
            }
            if (5 == 5) {
                x22 = 0;
                goto L_1D8FE30;
            }
            if (5 == 0) {
                x22 = 0;
                goto L_1D8FE30;
            }
            goto L_1D8FFC4;
            L_1D8FFC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_1D8FFD8:
            return;
            L_1D90040:
            il2cpp_helper_0xAF5570(x22);
            L_1D90048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9004C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D90058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9005C:
            il2cpp_helper_0xAF5570(x22);
            L_1D90064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D900B8;
            L_1D900B8:
            if (x1 != 1) {
                x23 = x0;
                goto L_1D900F4;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t14) == 0) goto L_1D8FFD8;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x23 = x0;
            L_1D900F4:
            x19 = 0;
            goto L_1D90100;
            L_1D90100:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 == 0) goto L_1D90190;
            il2cpp_helper_0xAF5570(x19);
            L_1D90124:
            if (x1 != 1) {
                x23 = x0;
                goto L_1D90168;
            }
            t16 = __cxa_begin_catch(x0);
            local_0 = MEM64(t16);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t16) == 0) goto L_1D8FDF8;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x23 = x0;
            L_1D90168:
            local_0 = 0;
            goto L_1D90174;
            L_1D90174:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (0 != 0) goto L_1D90198;
            L_1D90190:
            _Unwind_Resume(x23);
            L_1D90198:
            il2cpp_helper_0xAF5570(0);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9157C Offset: 0x1D9157C
        private void WriteTriggerGroup(BinaryWriter writer, ModelTriggerGroup triggerGroup)
        {
            if (triggerGroup == 0) {
                x0 = this;
                x1 = writer;
                x2 = triggerGroup;
                goto L_1D91650;
            }
            if (writer == 0) goto L_1D91650;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(triggerGroup + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(triggerGroup + 0x19), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(triggerGroup + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(triggerGroup + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(triggerGroup + 0x2C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1E8); // indirect jump / switch
            L_1D91650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D91654 Offset: 0x1D91654
        private void WriteTrigger(BinaryWriter writer, ModelTrigger trigger)
        {
            if ((*(0x3B09DBC) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = trigger;
                x20 = trigger;
                goto L_1D916D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Triggers.TriggerType));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown trigger type - data cannot be written - " /* string literal */);
            *(0x3B09DBC) = 1;
            L_1D916D4:
            if (trigger == 0) goto L_1D91940;
            t1 = INDIRECT_CALL(MEM64(MEM64(trigger) + 0x178))(trigger, MEM64(MEM64(trigger) + 0x180), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D91940;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(trigger + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(trigger) + 0x178))(trigger, MEM64(MEM64(trigger) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t4 <= 0x32c8) {
                x0 = t4;
                goto L_1D91790;
            }
            if (t4 == 0xcb20) goto L_1D91878;
            if (t4 != 0x3e80) goto L_1D917E8;
            if (MEM8(MEM64(trigger) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                goto L_1D91944;
            }
            if (MEM64((MEM64(MEM64(trigger) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                goto L_1D91944;
            }
            if (MEM64(trigger + 0x18) == 0) goto L_1D91918;
            goto L_1D9191C;
            L_1D91790:
            if (x0 == 0x64) goto L_1D918BC;
            if (x0 != 0x32c8) goto L_1D917E8;
            if (MEM8(MEM64(trigger) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1D91944;
            }
            if (MEM64((MEM64(MEM64(trigger) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1D91944;
            }
            goto L_1D91928;
            L_1D917E8:
            t5 = INDIRECT_CALL(MEM64(MEM64(trigger) + 0x178))(trigger, MEM64(MEM64(trigger) + 0x180), x2, x3, x4, x5, x6, x7);
            local_18 = t5;
            local_8 = typeof(Pixelfactor.IP.Common.Triggers.TriggerType);
            local_10 = -1;
            t6 = System.Enum.ToString((sp + 8));
            t7 = System.String.Concat("Unknown trigger type - data cannot be written - " /* string literal */, t6);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t7;
                goto L_1D91858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t7;
            L_1D91858:
            UnityEngine.Debug.LogError(x19);
            return;
            L_1D91878:
            if (MEM8(MEM64(trigger) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed);
                goto L_1D91944;
            }
            if (MEM64((MEM64(MEM64(trigger) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed);
                goto L_1D91944;
            }
            if (MEM64(trigger + 0x18) == 0) goto L_1D91918;
            goto L_1D9191C;
            L_1D918BC:
            if (MEM8(MEM64(trigger) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1D91944;
            }
            if (MEM64((MEM64(MEM64(trigger) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1D91944;
            }
            goto MEM64(MEM64(x19) + 0x2B8); // indirect jump / switch
            L_1D91918:
            L_1D9191C:
            L_1D91928:
            goto MEM64(MEM64(x19) + 0x278); // indirect jump / switch
            L_1D91940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D91944:
            il2cpp_helper_0xB0EE7C(trigger);
        }

        // RVA: 0x1D9194C Offset: 0x1D9194C
        private void WriteAction(BinaryWriter writer, ModelAction modelAction)
        {
            if ((*(0x3B09DBD) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = modelAction;
                x20 = modelAction;
                goto L_1D91A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            *(0x3B09DBD) = 1;
            L_1D91A14:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (modelAction == 0) goto L_1D91DB0;
            t1 = INDIRECT_CALL(MEM64(MEM64(modelAction) + 0x178))(modelAction, MEM64(MEM64(modelAction) + 0x180), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D91DB0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(modelAction) + 0x178))(modelAction, MEM64(MEM64(modelAction) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t3 <= 0x1) {
                x0 = t3;
                goto L_1D91ADC;
            }
            if (t3 <= 11) {
                x0 = t3;
                goto L_1D91B48;
            }
            if (t3 == 0x1) goto L_1D91CD8;
            if (t3 != 0x1) goto L_1D91E5C;
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate);
                goto L_1D91E70;
            }
            if (MEM64(modelAction + 0x10) == 0) goto L_1D91D78;
            x1 = MEM32(MEM64(modelAction + 0x10) + 0x10);
            goto L_1D91D7C;
            L_1D91ADC:
            if (x0 == 0x28a0) goto L_1D91C94;
            if (x0 == 0x28a1) goto L_1D91C24;
            if (x0 != 0x1) goto L_1D91E5C;
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate);
                goto L_1D91E70;
            }
            if (MEM64(modelAction + 0x10) == 0) goto L_1D91D78;
            x1 = MEM32(MEM64(modelAction + 0x10) + 0x14);
            goto L_1D91D7C;
            L_1D91B48:
            if (x0 == 0x1) goto L_1D91DEC;
            if (x0 != 0x1) goto L_1D91E5C;
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1D91E70;
            }
            if (MEM64(modelAction + 0x10) == 0) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1D91DB0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(modelAction + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(modelAction + 0x10) == 0) {
                x0 = MEM64(modelAction + 0x10);
                goto L_1D91DB0;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(modelAction + 0x10));
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.MoveNext()));
            L_1D91BE8:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D91D68;
            }
            if (0 == 0) goto L_1D91C08;
            x1 = *(0x10);
            goto L_1D91C0C;
            L_1D91C08:
            x1 = -1;
            L_1D91C0C:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D91BE8;
            L_1D91C24:
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1D91E70;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(modelAction + 0x18));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(modelAction + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(modelAction + 0x28));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(modelAction + 0x20));
            x1 = MEM8(modelAction + 0x10);
            x8 = MEM64(writer);
            goto L_1D91E50;
            L_1D91C94:
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage);
                goto L_1D91E70;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerMessage(writer, MEM64(modelAction + 0x10));
            goto L_1D91E5C;
            L_1D91CD8:
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1D91E70;
            }
            if (MEM64(modelAction + 0x10) == 0) goto L_1D91D8C;
            if (MEM64(MEM64(modelAction + 0x10) + 0x10) == 0) goto L_1D91D8C;
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(MEM64(modelAction + 0x10) + 0x10) + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(modelAction + 0x10) == 0) {
                x0 = t8;
                x1 = MEM64(modelAction + 0x10);
                goto L_1D91DB0;
            }
            if (MEM64(MEM64(modelAction + 0x10) + 0x10) == 0) {
                x0 = t8;
                x1 = MEM64(modelAction + 0x10);
                goto L_1D91DB0;
            }
            if (MEM64(MEM64(MEM64(modelAction + 0x10) + 0x10) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(modelAction + 0x10) + 0x10) + 0x60);
                x1 = MEM64(modelAction + 0x10);
                goto L_1D91DB0;
            }
            t9 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(MEM64(modelAction + 0x10) + 0x10) + 0x60), MEM64(modelAction + 0x10));
            x1 = t9;
            x8 = MEM64(writer);
            goto L_1D91D80;
            L_1D91D68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            goto L_1D91E5C;
            L_1D91D78:
            x1 = -1;
            L_1D91D7C:
            x8 = MEM64(writer);
            L_1D91D80:
            x2 = MEM64(x8 + 0x280);
            x9 = MEM64(x8 + 0x278);
            goto L_1D91E54;
            L_1D91D8C:
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, -1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x1 = -1;
            x8 = MEM64(writer);
            goto L_1D91D80;
            L_1D91DB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D91DB8:
            if (x1 != 1) {
                x22 = x0;
                goto L_1D91E78;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t11) != 0) {
                x21 = MEM64(t11);
                goto L_1D91E80;
            }
            x22 = x0;
            L_1D91DEC:
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1D91E70;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1D91E70;
            }
            if (MEM64(modelAction + 0x10) == 0) goto L_1D91E30;
            x1 = MEM32(MEM64(modelAction + 0x10) + 0x10);
            goto L_1D91E34;
            L_1D91E30:
            x1 = -1;
            L_1D91E34:
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x1 = MEM8(modelAction + 0x18);
            x8 = MEM64(writer);
            L_1D91E50:
            x2 = MEM64(x8 + 0x1E0);
            x9 = MEM64(x8 + 0x1D8);
            L_1D91E54:
            t14 = INDIRECT_CALL(x9)(writer, x1, x2, x3, x4, x5, x6, x7);
            L_1D91E5C:
            return;
            L_1D91E70:
            il2cpp_helper_0xB0EE7C(modelAction);
            L_1D91E78:
            x21 = 0;
            goto L_1D91E8C;
            L_1D91E80:
            il2cpp_helper_0xAF5570(x21);
            x22 = x0;
            L_1D91E8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1D91EAC;
            _Unwind_Resume(x22);
            L_1D91EAC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D8F834 Offset: 0x1D8F834
        private void WritePersonCustomTitles(BinaryWriter writer, List<ModelPerson> people)
        {
            if ((*(0x3B09DBE) & 1) != 0) {
                x1 = writer;
                x19 = people;
                x2 = people;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8F8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelPerson, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePersonCustomTitles>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DBE) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8F8D4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8F8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8F8E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1D8F950;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelPerson, bool>));
                goto L_1D8F90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelPerson, bool>));
            L_1D8F90C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8FB7C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePersonCustomTitles>b__21_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1D8F950:
            t1 = System.Linq.Enumerable.Where<object>(people, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelPerson>()));
                goto L_1D8FB7C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelPerson>()));
                goto L_1D8FB7C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                x19 = t1;
                goto L_1D8F9D4;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8F9BC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8F9E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8F9BC;
            }
            L_1D8F9D4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8F9F0;
            L_1D8F9E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8F9F0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8FB80;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            L_1D8FA1C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8FA4C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8FA34:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8FA5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8FA34;
            }
            L_1D8FA4C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8FA68;
            L_1D8FA5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8FA68:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8FB00;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8FAA8;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8FA90:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8FAB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8FA90;
            }
            L_1D8FAA8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8FAC4;
            L_1D8FAB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8FAC4:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D8FB78;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t6 + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(t6 + 0x40));
            goto L_1D8FA1C;
            L_1D8FB00:
            x20 = 0;
            L_1D8FB04:
            if (x19 == 0) goto L_1D8FB60;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8FB38;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8FB20:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8FB48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8FB20;
            }
            L_1D8FB38:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8FB54;
            L_1D8FB48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8FB54:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8FB60:
            if (x20 != 0) goto L_1D8FB84;
            return;
            L_1D8FB78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8FB7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8FB80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8FB84:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8FBA0;
            L_1D8FBA0:
            if (x1 != 1) goto L_1D8FBB8;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D8FB04;
            L_1D8FBB8:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8FC1C;
            }
            x20 = 0;
            L_1D8FBC4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8FBF4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8FBDC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8FC04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8FBDC;
            }
            L_1D8FBF4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8FC10;
            L_1D8FC04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8FC10:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8FC1C:
            if (x20 != 0) goto L_1D8FC28;
            _Unwind_Resume(x0);
            L_1D8FC28:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8FBC4;
            goto L_1D8FC1C;
        }

        // RVA: 0x1D8F3E0 Offset: 0x1D8F3E0
        private void WriteFleetOrderAvailableCredits(BinaryWriter writer, List<ModelFleet> fleets)
        {
            if ((*(0x3B09DBF) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = fleets;
                x20 = &slot(typeof(System.Collections.Generic.List<ValueTuple<int, int, int>>));
                x21 = fleets;
                goto L_1D8F4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int, int>>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int, int>>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int, int>>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<int, int, int>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<int, int, int>>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<int, int, int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<int, int, int>>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ValueTuple<int, int, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<int, int, int>..ctor()));
            *(0x3B09DBF) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ValueTuple<int, int, int>>));
            L_1D8F4D4:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_20 = f0;
            local_28 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D8F734;
            System.Collections.Generic.List<ValueTuple<int, int, int>>.ctor(x0, 8);
            if (fleets == 0) {
                x20 = x0;
                goto L_1D8F734;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(fleets);
            local_40 = local_0;
            local_50 = local_10;
            x0 = t1;
            x20 = x0;
            x22 = 12;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int, int>>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            x28 = &slot(methodof(System.ValueTuple<int, int, int>..ctor()));
            L_1D8F568:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D8F644;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1D8F730;
            }
            if (MEM64(x24 + 0x68) == 0) {
                x0 = t2;
                goto L_1D8F568;
            }
            x0 = t2;
            x21 = 0;
            x8 = MEM64(x24 + 0x68);
            L_1D8F58C:
            if (MEM64(x8 + 0x10) == 0) goto L_1D8F724;
            if (x21 >= MEM32(MEM64(x8 + 0x10) + 0x18)) goto L_1D8F568;
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x10), x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D8F728;
            }
            if (((MEM32(t3 + 0x10) >> 31) & 1) != 0) {
                x0 = t3;
                x3 = MEM32(t3 + 0x10);
                goto L_1D8F634;
            }
            local_8 = 0;
            local_0 = 0;
            System.ValueTuple<int, int, int>.ctor(sp, MEM32(x24 + 0x10), x21, MEM32(t3 + 0x10));
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_1D8F72C;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x9 = local_b0;
                goto L_1D8F620;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + (MEM64(x20 + 0x18) * x22)) + 0x20) = 0;
            MEM32((MEM64(x20 + 0x10) + (MEM64(x20 + 0x18) * x22)) + 0x28) = 0;
            x1 = 0;
            x2 = 0;
            goto L_1D8F634;
            L_1D8F620:
            System.Collections.Generic.List<ValueTuple<int, int, int>>.AddWithResize(x20, x1);
            L_1D8F634:
            if (MEM64(x24 + 0x68) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(x24 + 0x68);
                goto L_1D8F58C;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8F644:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D8F650:
            if (writer == 0) goto L_1D8F734;
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x20 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.List<ValueTuple<int, int, int>>.GetEnumerator(x20);
            local_20 = 0;
            local_28 = 0;
            x0 = t5;
            L_1D8F68C:
            t6 = System.Collections.Generic.List.Enumerator<ValueTuple<int, int, int>>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D8F6F0;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, (x21 + 1), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, ((x21 + 1) >> 32), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x20, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t9;
            goto L_1D8F68C;
            L_1D8F6F0:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int, int>>.Dispose((sp + 0x20));
            return;
            L_1D8F724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8F728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8F72C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8F730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8F734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8F7C8;
            L_1D8F7C8:
            if (x1 != 1) {
                x2 = x0;
                goto L_1D8F800;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_1D8F650;
            il2cpp_helper_0xAF5570(MEM64(t10));
            L_1D8F800:
            x19 = x2;
            x21 = 0;
            goto L_1D8F810;
            L_1D8F810:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_1D8F828;
            _Unwind_Resume(x19);
            L_1D8F828:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D8E324 Offset: 0x1D8E324
        private void WriteUnitCargoCapacity(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC0) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8E3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitCargoCapacity>b__23_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC0) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8E3D4:
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8E3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8E3EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_1D8E454;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8E410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8E410:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8E6C0;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitCargoCapacity>b__23_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_1D8E454:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8E6C0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8E6C0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D8E4D8;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8E4C0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E4E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E4C0;
            }
            L_1D8E4D8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E4F4;
            L_1D8E4E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E4F4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8E6C4;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            x25 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_1D8E528:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8E558;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E540:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E568;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E540;
            }
            L_1D8E558:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E574;
            L_1D8E568:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E574:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8E63C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8E5B4;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E59C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E5C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E59C;
            }
            L_1D8E5B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E5D0;
            L_1D8E5C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E5D0:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8E5EC;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8E5F0;
            L_1D8E5EC:
            x1 = -1;
            L_1D8E5F0:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8E6B8;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t7;
                goto L_1D8E6BC;
            }
            local_8 = MEM64(MEM64(x21 + 0x80) + 0x28);
            System.Nullable<float>.get_Value((sp + 8));
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D8E528;
            L_1D8E63C:
            x20 = 0;
            L_1D8E640:
            if (x19 == 0) goto L_1D8E69C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8E674;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E65C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E684;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E65C;
            }
            L_1D8E674:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E690;
            L_1D8E684:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E690:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8E69C:
            if (x20 != 0) goto L_1D8E6C8;
            return;
            L_1D8E6B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E6BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E6C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E6C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E6C8:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8E6E8;
            L_1D8E6E8:
            if (x1 != 1) goto L_1D8E700;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x20 = MEM64(t10);
            goto L_1D8E640;
            L_1D8E700:
            local_0 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8E764;
            }
            x20 = 0;
            L_1D8E70C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8E73C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E724:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E74C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E724;
            }
            L_1D8E73C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E758;
            L_1D8E74C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E758:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8E764:
            if (x20 != 0) goto L_1D8E770;
            _Unwind_Resume(x0);
            L_1D8E770:
            il2cpp_helper_0xAF5570(x20);
            local_0 = x0;
            if (x19 != 0) goto L_1D8E70C;
            goto L_1D8E764;
        }

        // RVA: 0x1D8E788 Offset: 0x1D8E788
        private void WriteUnitScanRange(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC1) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8E838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitScanRange>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8E838:
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8E850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8E850:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_1D8E8B8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8E874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8E874:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8EB28;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitScanRange>b__24_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_1D8E8B8:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8EB28;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8EB28;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D8E93C;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8E924:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E94C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E924;
            }
            L_1D8E93C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E958;
            L_1D8E94C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E958:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8EB2C;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            x25 = &slot(methodof(System.Nullable<int>.get_Value()));
            L_1D8E98C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8E9BC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E9A4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E9CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E9A4;
            }
            L_1D8E9BC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E9D8;
            L_1D8E9CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E9D8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8EAA4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8EA18;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8EA00:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EA28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EA00;
            }
            L_1D8EA18:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8EA34;
            L_1D8EA28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EA34:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8EA50;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8EA54;
            L_1D8EA50:
            x1 = -1;
            L_1D8EA54:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8EB20;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t7;
                goto L_1D8EB24;
            }
            local_8 = MEM64(MEM64(x21 + 0x80) + 0x40);
            t8 = System.Nullable<int>.get_Value((sp + 8));
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t8, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t9;
            goto L_1D8E98C;
            L_1D8EAA4:
            x20 = 0;
            L_1D8EAA8:
            if (x19 == 0) goto L_1D8EB04;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8EADC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8EAC4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EAEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EAC4;
            }
            L_1D8EADC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8EAF8;
            L_1D8EAEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EAF8:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8EB04:
            if (x20 != 0) goto L_1D8EB30;
            return;
            L_1D8EB20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8EB24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8EB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8EB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8EB30:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8EB50;
            L_1D8EB50:
            if (x1 != 1) goto L_1D8EB68;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1D8EAA8;
            L_1D8EB68:
            local_0 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8EBCC;
            }
            x20 = 0;
            L_1D8EB74:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8EBA4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8EB8C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EBB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EB8C;
            }
            L_1D8EBA4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8EBC0;
            L_1D8EBB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EBC0:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8EBCC:
            if (x20 != 0) goto L_1D8EBD8;
            _Unwind_Resume(x0);
            L_1D8EBD8:
            il2cpp_helper_0xAF5570(x20);
            local_0 = x0;
            if (x19 != 0) goto L_1D8EB74;
            goto L_1D8EBCC;
        }

        // RVA: 0x1D8EBF0 Offset: 0x1D8EBF0
        private void WriteInvulnerableUnits(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC2) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8EC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteInvulnerableUnits>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8EC90:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8ECA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8ECA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_1D8ED0C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8ECC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8ECC8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D8EF2C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteInvulnerableUnits>b__25_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_1D8ED0C:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x20 = t1;
                goto L_1D8EF2C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x20 = t1;
                goto L_1D8EF2C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x20 = t1;
                goto L_1D8ED90;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8ED78:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EDA0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8ED78;
            }
            L_1D8ED90:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8EDAC;
            L_1D8EDA0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EDAC:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x20 = t4;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1D8EF30;
            }
            x0 = t4;
            x20 = t4;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            L_1D8EDD8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8EE08;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8EDF0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EE18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EDF0;
            }
            L_1D8EE08:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8EE24;
            L_1D8EE18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EE24:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8EEB4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8EE64;
            }
            x0 = t5;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8EE4C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EE74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EE4C;
            }
            L_1D8EE64:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8EE80;
            L_1D8EE74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EE80:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) goto L_1D8EE98;
            x1 = MEM32(t6 + 0x10);
            goto L_1D8EE9C;
            L_1D8EE98:
            x1 = -1;
            L_1D8EE9C:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D8EDD8;
            L_1D8EEB4:
            x19 = 0;
            L_1D8EEB8:
            if (x20 == 0) goto L_1D8EF14;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8EEEC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8EED4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EEFC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EED4;
            }
            L_1D8EEEC:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8EF08;
            L_1D8EEFC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EF08:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8EF14:
            if (x19 != 0) goto L_1D8EF34;
            return;
            L_1D8EF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8EF30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8EF34:
            il2cpp_helper_0xAF5570(x19);
            goto L_1D8EF48;
            L_1D8EF48:
            if (x1 != 1) goto L_1D8EF60;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x19 = MEM64(t9);
            goto L_1D8EEB8;
            L_1D8EF60:
            local_8 = x0;
            if (x20 == 0) {
                x19 = 0;
                goto L_1D8EFC4;
            }
            x19 = 0;
            L_1D8EF6C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8EF9C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8EF84:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8EFAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8EF84;
            }
            L_1D8EF9C:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8EFB8;
            L_1D8EFAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8EFB8:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8EFC4:
            if (x19 != 0) goto L_1D8EFD0;
            _Unwind_Resume(x0);
            L_1D8EFD0:
            il2cpp_helper_0xAF5570(x19);
            local_8 = x0;
            if (x20 != 0) goto L_1D8EF6C;
            goto L_1D8EFC4;
        }

        // RVA: 0x1D8EFE8 Offset: 0x1D8EFE8
        private void WriteNoDestructionUnits(BinaryWriter writer, List<ModelUnit> units)
        {
            il2cpp_helper_0x1D9A198(this); // tail call
            return;
        }

        // RVA: 0x1D8D9F4 Offset: 0x1D8D9F4
        private void WriteUnitMass(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC4) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8DAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitMass>b__27_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC4) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8DAA4:
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8DABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8DABC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x40) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x40);
                goto L_1D8DB24;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8DAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8DAE0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8DD84;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitMass>b__27_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x40), x0);
            x21 = x0;
            L_1D8DB24:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x20 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8DD84;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x20 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8DD84;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x20 = t1;
                goto L_1D8DBA8;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8DB90:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8DBB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8DB90;
            }
            L_1D8DBA8:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8DBC4;
            L_1D8DBB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8DBC4:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x20 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8DD88;
            }
            x0 = t4;
            x20 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            x25 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_1D8DBF8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8DC28;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8DC10:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8DC38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8DC10;
            }
            L_1D8DC28:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8DC44;
            L_1D8DC38:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8DC44:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8DD04;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8DC84;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8DC6C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8DC94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8DC6C;
            }
            L_1D8DC84:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8DCA0;
            L_1D8DC94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8DCA0:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8DCBC;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8DCC0;
            L_1D8DCBC:
            x1 = -1;
            L_1D8DCC0:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8DD80;
            }
            local_8 = MEM64(x21 + 0xC0);
            System.Nullable<float>.get_Value((sp + 8));
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D8DBF8;
            L_1D8DD04:
            x19 = 0;
            L_1D8DD08:
            if (x20 == 0) goto L_1D8DD64;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8DD3C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8DD24:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8DD4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8DD24;
            }
            L_1D8DD3C:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8DD58;
            L_1D8DD4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8DD58:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8DD64:
            if (x19 != 0) goto L_1D8DD8C;
            return;
            L_1D8DD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8DD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8DD88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8DD8C:
            il2cpp_helper_0xAF5570(x19);
            goto L_1D8DDA8;
            L_1D8DDA8:
            if (x1 != 1) goto L_1D8DDC0;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x19 = MEM64(t10);
            goto L_1D8DD08;
            L_1D8DDC0:
            local_0 = x0;
            if (x20 == 0) {
                x19 = 0;
                goto L_1D8DE24;
            }
            x19 = 0;
            L_1D8DDCC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8DDFC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D8DDE4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8DE0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8DDE4;
            }
            L_1D8DDFC:
            il2cpp_helper_0xB00148(x20);
            goto L_1D8DE18;
            L_1D8DE0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8DE18:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8DE24:
            if (x19 != 0) goto L_1D8DE30;
            _Unwind_Resume(x0);
            L_1D8DE30:
            il2cpp_helper_0xAF5570(x19);
            local_0 = x0;
            if (x20 != 0) goto L_1D8DDCC;
            goto L_1D8DE24;
        }

        // RVA: 0x1D8DE48 Offset: 0x1D8DE48
        private void WriteUnitTurnRates(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC5) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8DF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitTurnRates>b__28_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8DF08:
            local_18 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8DF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8DF20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x48) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x48);
                goto L_1D8DF88;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8DF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8DF44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8E250;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitTurnRates>b__28_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x48), x0);
            x21 = x0;
            L_1D8DF88:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8E250;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8E250;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D8E00C;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8DFF4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E01C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8DFF4;
            }
            L_1D8E00C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E028;
            L_1D8E01C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E028:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8E254;
            }
            f8 = ?;
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            x25 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_1D8E060:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8E090;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E078:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E0A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E078;
            }
            L_1D8E090:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E0AC;
            L_1D8E0A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E0AC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8E1C4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8E0EC;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E0D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E0FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E0D4;
            }
            L_1D8E0EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E108;
            L_1D8E0FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E108:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8E124;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8E128;
            L_1D8E124:
            x1 = -1;
            L_1D8E128:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8E244;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t7;
                goto L_1D8E248;
            }
            local_18 = MEM64(MEM64(x21 + 0x80) + 0x30);
            if ((MEM64(MEM64(x21 + 0x80) + 0x30) & 0xff) == 0) goto L_1D8E16C;
            local_18 = MEM64(MEM64(x21 + 0x80) + 0x30);
            System.Nullable<float>.get_Value((sp + 0x18));
            L_1D8E16C:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t8;
                goto L_1D8E24C;
            }
            local_18 = MEM64(MEM64(x21 + 0x80) + 0x38);
            if ((MEM64(MEM64(x21 + 0x80) + 0x38) & 0xff) == 0) goto L_1D8E1AC;
            local_18 = MEM64(MEM64(x21 + 0x80) + 0x38);
            System.Nullable<float>.get_Value((sp + 0x18));
            L_1D8E1AC:
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            goto L_1D8E060;
            L_1D8E1C4:
            x20 = 0;
            L_1D8E1C8:
            if (x19 == 0) goto L_1D8E224;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8E1FC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E1E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E20C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E1E4;
            }
            L_1D8E1FC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E218;
            L_1D8E20C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E218:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8E224:
            if (x20 != 0) goto L_1D8E258;
            return;
            L_1D8E244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8E258:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8E284;
            L_1D8E284:
            if (x1 != 1) goto L_1D8E29C;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1D8E1C8;
            L_1D8E29C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8E300;
            }
            x20 = 0;
            L_1D8E2A8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8E2D8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8E2C0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8E2E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8E2C0;
            }
            L_1D8E2D8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8E2F4;
            L_1D8E2E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8E2F4:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8E300:
            if (x20 != 0) goto L_1D8E30C;
            _Unwind_Resume(x0);
            L_1D8E30C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8E2A8;
            goto L_1D8E300;
        }

        // RVA: 0x1D84E74 Offset: 0x1D84E74
        private void WriteUnitsUnderConstruction(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC6) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D84F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitsUnderConstruction>b__29_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC6) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D84F14:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D84F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D84F28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x50) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x50);
                goto L_1D84F90;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D84F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D84F4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D85200;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitsUnderConstruction>b__29_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x50), x0);
            x21 = x0;
            L_1D84F90:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D85200;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D85200;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D85014;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D84FFC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D85024;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D84FFC;
            }
            L_1D85014:
            il2cpp_helper_0xB00148(x19);
            goto L_1D85030;
            L_1D85024:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D85030:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D85204;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            L_1D8505C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8508C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D85074:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8509C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D85074;
            }
            L_1D8508C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D850A8;
            L_1D8509C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D850A8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8517C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D850E8;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D850D0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D850F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D850D0;
            }
            L_1D850E8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D85104;
            L_1D850F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D85104:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D85120;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D85124;
            L_1D85120:
            x1 = -1;
            L_1D85124:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D851F4;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t7;
                goto L_1D851F8;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1E8))(writer, MEM32(MEM64(x21 + 0x80) + 0x50), MEM64(MEM64(writer) + 0x1F0), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t8;
                goto L_1D851FC;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            goto L_1D8505C;
            L_1D8517C:
            x20 = 0;
            L_1D85180:
            if (x19 == 0) goto L_1D851DC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D851B4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8519C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D851C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8519C;
            }
            L_1D851B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D851D0;
            L_1D851C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D851D0:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D851DC:
            if (x20 != 0) goto L_1D85208;
            return;
            L_1D851F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D851F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D851FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85208:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D85230;
            L_1D85230:
            if (x1 != 1) goto L_1D85248;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1D85180;
            L_1D85248:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D852AC;
            }
            x20 = 0;
            L_1D85254:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D85284;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8526C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D85294;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8526C;
            }
            L_1D85284:
            il2cpp_helper_0xB00148(x19);
            goto L_1D852A0;
            L_1D85294:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D852A0:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D852AC:
            if (x20 != 0) goto L_1D852B8;
            _Unwind_Resume(x0);
            L_1D852B8:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D85254;
            goto L_1D852AC;
        }

        // RVA: 0x1D852D0 Offset: 0x1D852D0
        private void WriteUnitTotalDamageReceived(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DC7) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D85370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitTotalDamageReceived>b__30_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC7) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D85370:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D85384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D85384:
            if (MEM64(MEM64(x0 + 0xB8) + 0x58) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x58);
                goto L_1D853EC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D853A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D853A8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D85630;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitTotalDamageReceived>b__30_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x58), x0);
            x21 = x0;
            L_1D853EC:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D85630;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D85630;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D85470;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D85458:
            if (MEM64(x10 - 0x8) == x1) goto L_1D85480;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D85458;
            }
            L_1D85470:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8548C;
            L_1D85480:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8548C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D85634;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            L_1D854B8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D854E8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D854D0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D854F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D854D0;
            }
            L_1D854E8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D85504;
            L_1D854F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D85504:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D855B4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D85544;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8552C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D85554;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8552C;
            }
            L_1D85544:
            il2cpp_helper_0xB00148(x19);
            goto L_1D85560;
            L_1D85554:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D85560:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8557C;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D85580;
            L_1D8557C:
            x1 = -1;
            L_1D85580:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8562C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D854B8;
            L_1D855B4:
            x20 = 0;
            L_1D855B8:
            if (x19 == 0) goto L_1D85614;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D855EC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D855D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D855FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D855D4;
            }
            L_1D855EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D85608;
            L_1D855FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D85608:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D85614:
            if (x20 != 0) goto L_1D85638;
            return;
            L_1D8562C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85638:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D85654;
            L_1D85654:
            if (x1 != 1) goto L_1D8566C;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x20 = MEM64(t10);
            goto L_1D855B8;
            L_1D8566C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D856D0;
            }
            x20 = 0;
            L_1D85678:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D856A8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D85690:
            if (MEM64(x10 - 0x8) == x1) goto L_1D856B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D85690;
            }
            L_1D856A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D856C4;
            L_1D856B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D856C4:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D856D0:
            if (x20 != 0) goto L_1D856DC;
            _Unwind_Resume(x0);
            L_1D856DC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D85678;
            goto L_1D856D0;
        }

        // RVA: 0x1D8D5DC Offset: 0x1D8D5DC
        private void WriteCustomSectorAppearances(BinaryWriter writer, List<ModelSector> sectors)
        {
            if ((*(0x3B09DC8) & 1) != 0) {
                x1 = writer;
                x19 = sectors;
                x2 = sectors;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8D67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelSector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteCustomSectorAppearances>b__31_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC8) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8D67C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8D690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8D690:
            if (MEM64(MEM64(x0 + 0xB8) + 0x60) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x60);
                goto L_1D8D6F8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelSector, bool>));
                goto L_1D8D6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelSector, bool>));
            L_1D8D6B4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8D930;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteCustomSectorAppearances>b__31_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x60), x0);
            x21 = x0;
            L_1D8D6F8:
            t1 = System.Linq.Enumerable.Where<object>(sectors, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelSector>()));
                goto L_1D8D930;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelSector>()));
                goto L_1D8D930;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelSector>);
                x19 = t1;
                goto L_1D8D77C;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelSector>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8D764:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D78C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D764;
            }
            L_1D8D77C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D798;
            L_1D8D78C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D798:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8D934;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelSector>));
            L_1D8D7C4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8D7F4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D7DC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D804;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D7DC;
            }
            L_1D8D7F4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D810;
            L_1D8D804:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D810:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8D8B4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8D850;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D838:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D860;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D838;
            }
            L_1D8D850:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D86C;
            L_1D8D860:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D86C:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8D888;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8D88C;
            L_1D8D888:
            x1 = -1;
            L_1D8D88C:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8D92C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteCustomSectorAppearance(t7, writer, MEM64(x21 + 0x88));
            goto L_1D8D7C4;
            L_1D8D8B4:
            x20 = 0;
            L_1D8D8B8:
            if (x19 == 0) goto L_1D8D914;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8D8EC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D8D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D8FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D8D4;
            }
            L_1D8D8EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D908;
            L_1D8D8FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D908:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8D914:
            if (x20 != 0) goto L_1D8D938;
            return;
            L_1D8D92C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D938:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8D954;
            L_1D8D954:
            if (x1 != 1) goto L_1D8D96C;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D8D8B8;
            L_1D8D96C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8D9D0;
            }
            x20 = 0;
            L_1D8D978:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8D9A8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D990:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D9B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D990;
            }
            L_1D8D9A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D9C4;
            L_1D8D9B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D9C4:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8D9D0:
            if (x20 != 0) goto L_1D8D9DC;
            _Unwind_Resume(x0);
            L_1D8D9DC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8D978;
            goto L_1D8D9D0;
        }

        // RVA: 0x1D9208C Offset: 0x1D9208C
        private void WriteCustomSectorAppearance(BinaryWriter writer, ModelSectorAppearance customAppearance)
        {
            if (customAppearance == 0) {
                x0 = this;
                x1 = writer;
                x2 = customAppearance;
                goto L_1D9216C;
            }
            if (writer == 0) goto L_1D9216C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customAppearance + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customAppearance + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customAppearance + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customAppearance + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customAppearance + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customAppearance + 0x2C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D9216C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8D1B4 Offset: 0x1D8D1B4
        private void WritePlayerFleetSettings(BinaryWriter writer, IEnumerable<ModelFleet> fleets)
        {
            if ((*(0x3B09DC9) & 1) != 0) {
                x1 = writer;
                x19 = fleets;
                x2 = fleets;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8D254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePlayerFleetSettings>b__33_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DC9) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8D254:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8D268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8D268:
            if (MEM64(MEM64(x0 + 0xB8) + 0x68) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x68);
                goto L_1D8D2D0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFleet, bool>));
                goto L_1D8D28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFleet, bool>));
            L_1D8D28C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8D514;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePlayerFleetSettings>b__33_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x68) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x68), x0);
            x21 = x0;
            L_1D8D2D0:
            t1 = System.Linq.Enumerable.Where<object>(fleets, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFleet>()));
                goto L_1D8D514;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFleet>()));
                goto L_1D8D514;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
                x19 = t1;
                goto L_1D8D354;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8D33C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D364;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D33C;
            }
            L_1D8D354:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D370;
            L_1D8D364:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D370:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8D518;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            L_1D8D39C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8D3CC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D3B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D3DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D3B4;
            }
            L_1D8D3CC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D3E8;
            L_1D8D3DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D3E8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8D494;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8D428;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D410:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D438;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D410;
            }
            L_1D8D428:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D444;
            L_1D8D438:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D444:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8D460;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8D464;
            L_1D8D460:
            x1 = -1;
            L_1D8D464:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8D50C;
            }
            if (MEM64(x21 + 0x60) == 0) {
                x0 = t7;
                goto L_1D8D510;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerFleetSettings(t7, writer, MEM64(MEM64(x21 + 0x60) + 0x38));
            goto L_1D8D39C;
            L_1D8D494:
            x20 = 0;
            L_1D8D498:
            if (x19 == 0) goto L_1D8D4F4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8D4CC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D4B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D4DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D4B4;
            }
            L_1D8D4CC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D4E8;
            L_1D8D4DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D4E8:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8D4F4:
            if (x20 != 0) goto L_1D8D51C;
            return;
            L_1D8D50C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D51C:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8D53C;
            L_1D8D53C:
            if (x1 != 1) goto L_1D8D554;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D8D498;
            L_1D8D554:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8D5B8;
            }
            x20 = 0;
            L_1D8D560:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8D590;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D578:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D5A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D578;
            }
            L_1D8D590:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D5AC;
            L_1D8D5A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D5AC:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8D5B8:
            if (x20 != 0) goto L_1D8D5C4;
            _Unwind_Resume(x0);
            L_1D8D5C4:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8D560;
            goto L_1D8D5B8;
        }

        // RVA: 0x1D91508 Offset: 0x1D91508
        private void WritePlayerFleetSettings(BinaryWriter writer, ModelPlayerFleetSettings modelPlayerFleetSettings)
        {
            if (modelPlayerFleetSettings == 0) {
                x0 = this;
                x1 = writer;
                x2 = modelPlayerFleetSettings;
                goto L_1D91578;
            }
            if (writer == 0) goto L_1D91578;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(modelPlayerFleetSettings + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(modelPlayerFleetSettings + 0x11), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(modelPlayerFleetSettings + 0x12), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1D91578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8CD50 Offset: 0x1D8CD50
        private void WriteUnitCaptureCooldownTimes(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DCA) & 1) != 0) {
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8CE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitCaptureCooldownTimes>b__35_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DCA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8CE00:
            local_10 = 0;
            local_18 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8CE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8CE18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x70) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x70);
                goto L_1D8CE80;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8CE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8CE3C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8D0EC;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitCaptureCooldownTimes>b__35_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x70), x0);
            x21 = x0;
            L_1D8CE80:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8D0EC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelUnit>()));
                goto L_1D8D0EC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                x19 = t1;
                goto L_1D8CF04;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D8CEEC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8CF14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8CEEC;
            }
            L_1D8CF04:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8CF20;
            L_1D8CF14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8CF20:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8D0F0;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            x25 = &slot(methodof(System.Nullable<double>.get_Value()));
            L_1D8CF54:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8CF84;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8CF6C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8CF94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8CF6C;
            }
            L_1D8CF84:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8CFA0;
            L_1D8CF94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8CFA0:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8D068;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8CFE0;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8CFC8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8CFF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8CFC8;
            }
            L_1D8CFE0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8CFFC;
            L_1D8CFF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8CFFC:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D8D018;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D8D01C;
            L_1D8D018:
            x1 = -1;
            L_1D8D01C:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D8D0E4;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t7;
                goto L_1D8D0E8;
            }
            local_10 = MEM64(MEM64(x21 + 0x80) + 0x10);
            System.Nullable<double>.get_Value((sp + 0x10));
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D8CF54;
            L_1D8D068:
            x20 = 0;
            L_1D8D06C:
            if (x19 == 0) goto L_1D8D0C8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8D0A0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D088:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D0B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D088;
            }
            L_1D8D0A0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D0BC;
            L_1D8D0B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D0BC:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8D0C8:
            if (x20 != 0) goto L_1D8D0F4;
            return;
            L_1D8D0E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8D0F4:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8D114;
            L_1D8D114:
            if (x1 != 1) goto L_1D8D12C;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x20 = MEM64(t10);
            goto L_1D8D06C;
            L_1D8D12C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8D190;
            }
            x20 = 0;
            L_1D8D138:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8D168;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8D150:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8D178;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8D150;
            }
            L_1D8D168:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8D184;
            L_1D8D178:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8D184:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8D190:
            if (x20 != 0) goto L_1D8D19C;
            _Unwind_Resume(x0);
            L_1D8D19C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8D138;
            goto L_1D8D190;
        }

        // RVA: 0x1D8C64C Offset: 0x1D8C64C
        private void WriteAutoTurretModuleData(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DCB) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8C708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAutoTurretModuleData>b__36_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DCB) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8C708:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8C728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8C728:
            if (MEM64(MEM64(x0 + 0xB8) + 0x78) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x78);
                goto L_1D8C790;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8C74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8C74C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D8C8AC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAutoTurretModuleData>b__36_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x78) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x78), x0);
            x21 = x0;
            L_1D8C790:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D8C8AC;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D8C8AC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(methodof(System.Nullable<AutoTurretFireMode>.get_Value()));
            L_1D8C80C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8C880;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D8C82C;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D8C830;
            L_1D8C82C:
            x1 = -1;
            L_1D8C830:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D8C8A4;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D8C8A8;
            }
            local_28 = MEM64(MEM64(x20 + 0x80) + 0xBC);
            t7 = System.Nullable<Int32Enum>.get_Value((sp + 0x28));
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t7, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D8C80C;
            L_1D8C880:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D8C88C:
            return;
            L_1D8C8A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8C8A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8C8AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8C8C0;
            L_1D8C8C0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D8C8F4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t9) == 0) goto L_1D8C88C;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_1D8C8F4:
            x20 = 0;
            goto L_1D8C900;
            L_1D8C900:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D8C918;
            _Unwind_Resume(x19);
            L_1D8C918:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D84684 Offset: 0x1D84684
        private void WriteUnitRadii(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DCC) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D84740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitRadii>b__37_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DCC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D84740:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D84760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D84760:
            if (MEM64(MEM64(x0 + 0xB8) + 0x80) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x80);
                goto L_1D847C8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D84784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D84784:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D848D4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitRadii>b__37_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x80) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x80), x0);
            x21 = x0;
            L_1D847C8:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D848D4;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D848D4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_1D84844:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D848AC;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D84864;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D84868;
            L_1D84864:
            x1 = -1;
            L_1D84868:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D848D0;
            }
            local_28 = MEM64(x20 + 0xB8);
            System.Nullable<float>.get_Value((sp + 0x28));
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D84844;
            L_1D848AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D848B8:
            return;
            L_1D848D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D848D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D848E4;
            L_1D848E4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D84918;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D848B8;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D84918:
            x20 = 0;
            goto L_1D84924;
            L_1D84924:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D8493C;
            _Unwind_Resume(x19);
            L_1D8493C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D8C438 Offset: 0x1D8C438
        private void WriteSeedOptions(BinaryWriter writer, ModelSeedOptions seedOptions)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = seedOptions;
                goto L_1D8C648;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (seedOptions != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (seedOptions == 0) goto L_1D8C63C;
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x11), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x12), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x13), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x14), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x15), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x16), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x17), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x19), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x1A), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x1B), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x1D), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x1C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x1E), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x1F), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x21), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x22), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x23), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x25), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(seedOptions + 0x24), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1D8C63C:
            return;
            L_1D8C648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D827A4 Offset: 0x1D827A4
        private void PrintStatus(string message, BinaryWriter writer, Action<string> logger)
        {
            if ((*(0x3B09DCD) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = logger;
                x2 = writer;
                x20 = message;
                x21 = writer;
                x3 = logger;
                goto L_1D827E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(long));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1} bytes wrote" /* string literal */);
            *(0x3B09DCD) = 1;
            L_1D827E8:
            if (logger == 0) goto L_1D82868;
            if (writer == 0) goto L_1D82878;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1A8))(writer, MEM64(MEM64(writer) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D82878;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            local_8 = (t2 - 1);
            il2cpp_helper_0xB0EA88(typeof(long));
            t3 = System.String.Format("{0} - {1} bytes wrote" /* string literal */, message, x0);
            t4 = INDIRECT_CALL(MEM64(logger + 0x18))(MEM64(logger + 0x40), t3, MEM64(logger + 0x28), x3, x4, x5, x6, x7);
            L_1D82868:
            return;
            L_1D82878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8C06C Offset: 0x1D8C06C
        private void WriteMoons(BinaryWriter writer, IList<ModelMoon> moons)
        {
            if ((*(0x3B09DCE) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = moons;
                x2 = moons;
                x20 = writer;
                goto L_1D8C0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelMoon>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelMoon>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelMoon>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DCE) = 1;
            L_1D8C0D4:
            if (moons == 0) goto L_1D8C370;
            if (MEM16(MEM64(moons) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelMoon>);
                goto L_1D8C110;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelMoon>);
            x10 = (MEM64(MEM64(moons) + 0xB0) + 8);
            x8 = MEM64(moons);
            x9 = MEM16(MEM64(moons) + 0x12A);
            L_1D8C0F8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8C120;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8C0F8;
            }
            L_1D8C110:
            il2cpp_helper_0xB00148(moons);
            goto L_1D8C12C;
            L_1D8C120:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8C12C:
            t1 = INDIRECT_CALL(MEM64(x0))(moons, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D8C370;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(moons) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelMoon>);
                goto L_1D8C18C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelMoon>);
            x10 = (MEM64(MEM64(moons) + 0xB0) + 8);
            x8 = MEM64(moons);
            x9 = MEM16(MEM64(moons) + 0x12A);
            L_1D8C174:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8C19C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8C174;
            }
            L_1D8C18C:
            il2cpp_helper_0xB00148(moons);
            goto L_1D8C1A8;
            L_1D8C19C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8C1A8:
            t3 = INDIRECT_CALL(MEM64(x0))(moons, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8C374;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelMoon>));
            L_1D8C1D4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8C204;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8C1EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8C214;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8C1EC;
            }
            L_1D8C204:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8C220;
            L_1D8C214:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8C220:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D8C2F4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8C260;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8C248:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8C270;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8C248;
            }
            L_1D8C260:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8C27C;
            L_1D8C270:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8C27C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D8C36C;
            }
            if (MEM64(t5 + 0x10) == 0) {
                x21 = t5;
                goto L_1D8C2A0;
            }
            x1 = MEM32(MEM64(t5 + 0x10) + 0x10);
            x21 = t5;
            goto L_1D8C2A4;
            L_1D8C2A0:
            x1 = -1;
            L_1D8C2A4:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0x18) == 0) goto L_1D8C2C8;
            x1 = MEM32(MEM64(x21 + 0x18) + 0x10);
            goto L_1D8C2CC;
            L_1D8C2C8:
            x1 = -1;
            L_1D8C2CC:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            goto L_1D8C1D4;
            L_1D8C2F4:
            x20 = 0;
            L_1D8C2F8:
            if (x19 == 0) goto L_1D8C354;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8C32C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8C314:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8C33C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8C314;
            }
            L_1D8C32C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8C348;
            L_1D8C33C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8C348:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8C354:
            if (x20 != 0) goto L_1D8C378;
            return;
            L_1D8C36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8C370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8C374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8C378:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8C398;
            L_1D8C398:
            if (x1 != 1) goto L_1D8C3B0;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D8C2F8;
            L_1D8C3B0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8C414;
            }
            x20 = 0;
            L_1D8C3BC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8C3EC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8C3D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8C3FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8C3D4;
            }
            L_1D8C3EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8C408;
            L_1D8C3FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8C408:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8C414:
            if (x20 != 0) goto L_1D8C420;
            _Unwind_Resume(x0);
            L_1D8C420:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8C3BC;
            goto L_1D8C414;
        }

        // RVA: 0x1D8BD38 Offset: 0x1D8BD38
        private void WriteScenarioData(BinaryWriter writer, ModelScenarioData scenarioData)
        {
            if ((*(0x3B09DCF) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = scenarioData;
                x2 = scenarioData;
                x20 = writer;
                goto L_1D8BD78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.get_Item()));
            *(0x3B09DCF) = 1;
            L_1D8BD78:
            if (scenarioData == 0) goto L_1D8C068;
            if (writer == 0) goto L_1D8C068;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM8(scenarioData + 0x18) == 0) goto L_1D8BDB4;
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            L_1D8BDB4:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(scenarioData + 0x20) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) == 0) goto L_1D8BF1C;
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) == 0) {
                x0 = t4;
                goto L_1D8C068;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) == 0) {
                x0 = t5;
                goto L_1D8C068;
            }
            if (MEM64(MEM64(scenarioData + 0x20) + 0x20) == 0) goto L_1D8BF04;
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(MEM64(scenarioData + 0x20) + 0x20) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) == 0) {
                x0 = t6;
                goto L_1D8C068;
            }
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.get_Item()));
            x8 = MEM64(scenarioData + 0x20);
            L_1D8BE4C:
            if (MEM64(x8 + 0x20) == 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_1D8C068;
            }
            if (x21 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_1D8BF1C;
            t7 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x20), x21);
            if (t7 == 0) {
                x0 = t7;
                goto L_1D8C068;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t7 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) == 0) {
                x0 = t8;
                goto L_1D8C068;
            }
            if (MEM64(MEM64(scenarioData + 0x20) + 0x20) == 0) {
                x0 = MEM64(MEM64(scenarioData + 0x20) + 0x20);
                goto L_1D8C068;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(scenarioData + 0x20) + 0x20), x21);
            if (t9 == 0) {
                x0 = t9;
                goto L_1D8C068;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t9 + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) == 0) {
                x0 = t10;
                goto L_1D8C068;
            }
            if (MEM64(MEM64(scenarioData + 0x20) + 0x20) == 0) {
                x0 = MEM64(MEM64(scenarioData + 0x20) + 0x20);
                goto L_1D8C068;
            }
            t11 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(scenarioData + 0x20) + 0x20), x21);
            if (t11 == 0) {
                x0 = t11;
                goto L_1D8C068;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(t11 + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x20) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(scenarioData + 0x20);
                goto L_1D8BE4C;
            }
            x0 = t12;
            goto L_1D8C068;
            L_1D8BF04:
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, 0, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            L_1D8BF1C:
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(scenarioData + 0x28) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x28) == 0) goto L_1D8BF88;
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(scenarioData + 0x28) + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(scenarioData + 0x28) == 0) {
                x0 = t15;
                goto L_1D8C068;
            }
            if (MEM64(MEM64(scenarioData + 0x28) + 0x18) == 0) goto L_1D8BF70;
            x1 = MEM32(MEM64(MEM64(scenarioData + 0x28) + 0x18) + 0x10);
            goto L_1D8BF74;
            L_1D8BF70:
            x1 = -1;
            L_1D8BF74:
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            L_1D8BF88:
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(scenarioData + 0x30), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x35), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x34), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x36), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x40), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t24 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x41), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t25 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(scenarioData + 0x42), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1D8C068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8B93C Offset: 0x1D8B93C
        private void WriteAllFactionTransactions(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09DD0) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8BA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionTransactions>b__42_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DD0) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8BA2C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8BA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8BA50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x88) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x88);
                goto L_1D8BAB8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D8BA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D8BA74:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8BCA4;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionTransactions>b__42_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x88) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x88), x0);
            x21 = x0;
            L_1D8BAB8:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
                goto L_1D8BCA4;
            }
            if (writer == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
                goto L_1D8BCA4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionTransaction>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionTransaction>.MoveNext()));
            L_1D8BB54:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8BC44;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D8BB74;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D8BB78;
            L_1D8BB74:
            x1 = -1;
            L_1D8BB78:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D8BC90;
            }
            if (MEM64(x20 + 0xF0) == 0) {
                x0 = t6;
                goto L_1D8BC94;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(x20 + 0xF0) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0xF0) == 0) {
                x0 = MEM64(x20 + 0xF0);
                goto L_1D8BC98;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0xF0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_1D8BBD4:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D8BBF4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionTransaction(writer, local_18);
            goto L_1D8BBD4;
            L_1D8BBF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1D8BC9C;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_1D8BB54;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_1D8BB54;
            }
            goto L_1D8BC44;
            L_1D8BC44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D8BC50:
            return;
            L_1D8BC90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8BC94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8BC98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8BC9C:
            il2cpp_helper_0xAF5570(x21);
            L_1D8BCA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8BCD4;
            L_1D8BCD4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D8BD08;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_1D8BC50;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_1D8BD08:
            x19 = 0;
            goto L_1D8BD14;
            L_1D8BD14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D8BD2C;
            _Unwind_Resume(x20);
            L_1D8BD2C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D92170 Offset: 0x1D92170
        private static void WriteFactionTransaction(BinaryWriter writer, ModelFactionTransaction transaction)
        {
            if ((*(0x3B09DD1) & 1) != 0) {
                x0 = writer;
                x1 = transaction;
                x19 = writer;
                x20 = transaction;
                goto L_1D921B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B09DD1) = 1;
            L_1D921B0:
            local_8 = 0;
            if (transaction == 0) goto L_1D9230C;
            if (writer == 0) goto L_1D9230C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(transaction + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(transaction + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(transaction + 0x1C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(transaction + 0x20) == 0) goto L_1D92214;
            x1 = MEM32(MEM64(transaction + 0x20) + 0x10);
            goto L_1D92218;
            L_1D92214:
            x1 = -1;
            L_1D92218:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(transaction + 0x28) == 0) goto L_1D9223C;
            x1 = MEM32(MEM64(transaction + 0x28) + 0x10);
            goto L_1D92240;
            L_1D9223C:
            x1 = -1;
            L_1D92240:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(transaction + 0x30), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(transaction + 0x34), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(transaction + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            local_8 = MEM64(transaction + 0x40);
            if ((MEM64(transaction + 0x40) & 0xff) == 0) goto L_1D922E4;
            local_8 = MEM64(transaction + 0x40);
            t10 = System.Nullable<int>.get_Value((sp + 8));
            x1 = t10;
            goto L_1D922E8;
            L_1D922E4:
            x1 = -1;
            L_1D922E8:
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            return;
            L_1D9230C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8B4A8 Offset: 0x1D8B4A8
        private void WriteGamePlayer(BinaryWriter writer, ModelPlayer player)
        {
            if ((*(0x3B09DD2) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = player;
                x2 = player;
                x20 = writer;
                goto L_1D8B594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.get_Count()));
            *(0x3B09DD2) = 1;
            L_1D8B594:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (player == 0) goto L_1D8B814;
            if (MEM64(player + 0x10) == 0) goto L_1D8B814;
            if (writer == 0) goto L_1D8B814;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(player + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(player + 0x10) == 0) {
                x0 = MEM64(player + 0x10);
                goto L_1D8B814;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(player + 0x10));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerDelayedMessage>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPlayerMessage>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelPlayerMessage>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            L_1D8B640:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D8B67C;
            }
            if (local_18 == 0) goto L_1D8B660;
            x1 = MEM32(local_18 + 0x10);
            goto L_1D8B664;
            L_1D8B660:
            x1 = -1;
            L_1D8B664:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t4;
            goto L_1D8B640;
            L_1D8B67C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_1D8B688:
            if (MEM64(player + 0x18) == 0) goto L_1D8B814;
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(player + 0x18) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(player + 0x18) == 0) {
                x0 = MEM64(player + 0x18);
                goto L_1D8B814;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(player + 0x18));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t6;
            L_1D8B6CC:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1D8B6EC;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerMessage(writer, local_18);
            goto L_1D8B6CC;
            L_1D8B6EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D8B6F8:
            if (MEM64(player + 0x20) == 0) goto L_1D8B814;
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(player + 0x20) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(player + 0x20) == 0) {
                x0 = MEM64(player + 0x20);
                goto L_1D8B814;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(player + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            L_1D8B73C:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D8B7A4;
            }
            if (x21 == 0) {
                x0 = t10;
                goto L_1D8B810;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(x21 + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(x21 + 0x21), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerMessage(writer, MEM64(x21 + 0x10));
            goto L_1D8B73C;
            L_1D8B7A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1D8B7B0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerWaypointIfSet(writer, MEM64(player + 0x30));
            if (MEM64(player + 0x28) == 0) goto L_1D8B7CC;
            x1 = MEM32(MEM64(player + 0x28) + 0x14);
            goto L_1D8B7D0;
            L_1D8B7CC:
            x1 = -1;
            L_1D8B7D0:
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerStats(t14, writer, MEM64(player + 0x40));
            return;
            L_1D8B810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8B814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8B834;
            L_1D8B834:
            if (x1 != 1) goto L_1D8B85C;
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t15) == 0) goto L_1D8B7B0;
            x21 = MEM64(t15);
            goto L_1D8B904;
            L_1D8B85C:
            local_88 = x0;
            x21 = 0;
            goto L_1D8B86C;
            L_1D8B86C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 == 0) goto L_1D8B928;
            il2cpp_helper_0xAF5570(x21);
            local_88 = x0;
            if (x1 != 1) goto L_1D8B8B4;
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t17) == 0) goto L_1D8B6F8;
            x21 = MEM64(t17);
            goto L_1D8B904;
            L_1D8B8B4:
            x21 = 0;
            goto L_1D8B8C0;
            L_1D8B8C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 == 0) goto L_1D8B928;
            il2cpp_helper_0xAF5570(x21);
            local_88 = x0;
            if (x1 != 1) goto L_1D8B90C;
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t19) == 0) goto L_1D8B688;
            x21 = MEM64(t19);
            L_1D8B904:
            il2cpp_helper_0xAF5570(x21);
            L_1D8B90C:
            x21 = 0;
            goto L_1D8B918;
            L_1D8B918:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x21 != 0) goto L_1D8B930;
            L_1D8B928:
            _Unwind_Resume(x0);
            L_1D8B930:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D92360 Offset: 0x1D92360
        private void WritePlayerStats(BinaryWriter writer, ModelPlayerStats stats)
        {
            if ((*(0x3B09DD3) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = stats;
                x20 = stats;
                goto L_1D923C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.get_Count()));
            *(0x3B09DD3) = 1;
            L_1D923C8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (stats == 0) goto L_1D924AC;
            if (MEM64(stats + 0x10) == 0) goto L_1D924AC;
            if (writer == 0) goto L_1D924AC;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(stats + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(stats + 0x10) == 0) {
                x0 = MEM64(stats + 0x10);
                goto L_1D924AC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(stats + 0x10));
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            L_1D92424:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D92458;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_1D924A8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, *(0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t4;
            goto L_1D92424;
            L_1D92458:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D92464:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x298))(writer, MEM64(stats + 0x18), MEM64(MEM64(writer) + 0x2A0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(stats + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            return;
            L_1D924A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D924AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D924B8;
            L_1D924B8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D924F4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D92464;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x21 = x0;
            L_1D924F4:
            x22 = 0;
            goto L_1D92500;
            L_1D92500:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x22 != 0) goto L_1D92520;
            _Unwind_Resume(x21);
            L_1D92520:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D92310 Offset: 0x1D92310
        private static void WritePlayerWaypointIfSet(BinaryWriter writer, ModelPlayerWaypoint playerWaypoint)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = playerWaypoint;
                goto L_1D9235C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (playerWaypoint != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (playerWaypoint == 0) goto L_1D92350;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePlayerWaypoint(writer, playerWaypoint); // tail call
            return;
            L_1D92350:
            return;
            L_1D9235C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9252C Offset: 0x1D9252C
        public static void WritePlayerWaypoint(BinaryWriter writer, ModelPlayerWaypoint waypoint)
        {
            if (waypoint == 0) {
                x0 = writer;
                x1 = waypoint;
                goto L_1D92588;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, waypoint);
            if (MEM64(waypoint + 0x20) == 0) {
                x19 = writer;
                x20 = waypoint;
                goto L_1D92580;
            }
            if (writer == 0) {
                x1 = MEM32(MEM64(waypoint + 0x20) + 0x10);
                goto L_1D92588;
            }
            x1 = MEM32(MEM64(waypoint + 0x20) + 0x10);
            L_1D9255C:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(waypoint + 0x28) == 0) goto L_1D9258C;
            x1 = MEM32(MEM64(waypoint + 0x28) + 0x10);
            goto L_1D92590;
            L_1D92580:
            if (writer != 0) {
                x1 = -1;
                goto L_1D9255C;
            }
            x1 = -1;
            L_1D92588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9258C:
            x1 = -1;
            L_1D92590:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
        }

        // RVA: 0x1D91EB8 Offset: 0x1D91EB8
        public static void WritePlayerMessage(BinaryWriter writer, ModelPlayerMessage message)
        {
            if (message == 0) {
                x0 = writer;
                x1 = message;
                goto L_1D92088;
            }
            if (writer == 0) goto L_1D92088;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(message + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(message + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(message + 0x21), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(message + 0x28) == 0) {
                x19 = writer;
                x20 = message;
                goto L_1D91F38;
            }
            x1 = MEM32(MEM64(message + 0x28) + 0x10);
            goto L_1D91F3C;
            L_1D91F38:
            x1 = -1;
            L_1D91F3C:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(message + 0x60) == 0) goto L_1D91F60;
            x1 = MEM32(MEM64(message + 0x60) + 0x10);
            goto L_1D91F64;
            L_1D91F60:
            x1 = -1;
            L_1D91F64:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            if (MEM64(message + 0x90) == 0) goto L_1D91F98;
            x1 = MEM32(MEM64(message + 0x90) + 0x20);
            goto L_1D91F9C;
            L_1D91F98:
            x1 = -1;
            L_1D91F9C:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(message + 0x30) == 0) goto L_1D91FC0;
            x1 = MEM32(MEM64(message + 0x30) + 0x10);
            goto L_1D91FC4;
            L_1D91FC0:
            x1 = -1;
            L_1D91FC4:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(message + 0x78) == 0) goto L_1D91FE8;
            x1 = MEM32(MEM64(message + 0x78) + 0x10);
            goto L_1D91FEC;
            L_1D91FE8:
            x1 = -1;
            L_1D91FEC:
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, ((-MEM32(message + 0x38)) >> 31), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (((MEM32(message + 0x38) >> 31) & 1) != 0) goto L_1D92050;
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D92050:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(message + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(message + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(message + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(message + 0x58)); // tail call
            return;
            L_1D92088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8B148 Offset: 0x1D8B148
        private void WriteMissions(BinaryWriter writer, IList<ModelMission> missions)
        {
            if ((*(0x3B09DD4) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = missions;
                x2 = missions;
                x20 = writer;
                x21 = 0x3b09000;
                goto L_1D8B1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelMission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelMission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelMission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DD4) = 1;
            x21 = 0x3b09000;
            L_1D8B1B0:
            if (missions == 0) goto L_1D8B3EC;
            if (MEM16(MEM64(missions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelMission>);
                goto L_1D8B1EC;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelMission>);
            x10 = (MEM64(MEM64(missions) + 0xB0) + 8);
            x8 = MEM64(missions);
            x9 = MEM16(MEM64(missions) + 0x12A);
            L_1D8B1D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B1FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B1D4;
            }
            L_1D8B1EC:
            il2cpp_helper_0xB00148(missions);
            goto L_1D8B208;
            L_1D8B1FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B208:
            t1 = INDIRECT_CALL(MEM64(x0))(missions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D8B3EC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(missions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelMission>);
                goto L_1D8B268;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelMission>);
            x10 = (MEM64(MEM64(missions) + 0xB0) + 8);
            x8 = MEM64(missions);
            x9 = MEM16(MEM64(missions) + 0x12A);
            L_1D8B250:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B278;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B250;
            }
            L_1D8B268:
            il2cpp_helper_0xB00148(missions);
            goto L_1D8B284;
            L_1D8B278:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B284:
            t3 = INDIRECT_CALL(MEM64(x0))(missions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1D8B3F0;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelMission>));
            L_1D8B2B0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8B2E0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8B2C8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B2F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B2C8;
            }
            L_1D8B2E0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8B2FC;
            L_1D8B2F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B2FC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D8B374;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8B33C;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8B324:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B34C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B324;
            }
            L_1D8B33C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8B358;
            L_1D8B34C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B358:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.MissionWriter.Write(writer, t5);
            goto L_1D8B2B0;
            L_1D8B374:
            x20 = 0;
            L_1D8B378:
            if (x19 == 0) goto L_1D8B3D4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8B3AC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8B394:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B3BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B394;
            }
            L_1D8B3AC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8B3C8;
            L_1D8B3BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B3C8:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8B3D4:
            if (x20 != 0) goto L_1D8B3F4;
            return;
            L_1D8B3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8B3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8B3F4:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8B408;
            L_1D8B408:
            if (x1 != 1) goto L_1D8B420;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D8B378;
            L_1D8B420:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8B484;
            }
            x20 = 0;
            L_1D8B42C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8B45C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8B444:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B46C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B444;
            }
            L_1D8B45C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8B478;
            L_1D8B46C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B478:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8B484:
            if (x20 != 0) goto L_1D8B490;
            _Unwind_Resume(x0);
            L_1D8B490:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8B42C;
            goto L_1D8B484;
        }

        // RVA: 0x1D8ADE8 Offset: 0x1D8ADE8
        private void WriteFleetSpawners(BinaryWriter writer, IList<ModelFleetSpawner> fleetSpawners)
        {
            if ((*(0x3B09DD5) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = fleetSpawners;
                x2 = fleetSpawners;
                x20 = writer;
                x21 = 0x3b09000;
                goto L_1D8AE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelFleetSpawner>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFleetSpawner>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFleetSpawner>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DD5) = 1;
            x21 = 0x3b09000;
            L_1D8AE50:
            if (fleetSpawners == 0) goto L_1D8B08C;
            if (MEM16(MEM64(fleetSpawners) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelFleetSpawner>);
                goto L_1D8AE8C;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelFleetSpawner>);
            x10 = (MEM64(MEM64(fleetSpawners) + 0xB0) + 8);
            x8 = MEM64(fleetSpawners);
            x9 = MEM16(MEM64(fleetSpawners) + 0x12A);
            L_1D8AE74:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8AE9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8AE74;
            }
            L_1D8AE8C:
            il2cpp_helper_0xB00148(fleetSpawners);
            goto L_1D8AEA8;
            L_1D8AE9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8AEA8:
            t1 = INDIRECT_CALL(MEM64(x0))(fleetSpawners, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D8B08C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(fleetSpawners) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleetSpawner>);
                goto L_1D8AF08;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleetSpawner>);
            x10 = (MEM64(MEM64(fleetSpawners) + 0xB0) + 8);
            x8 = MEM64(fleetSpawners);
            x9 = MEM16(MEM64(fleetSpawners) + 0x12A);
            L_1D8AEF0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8AF18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8AEF0;
            }
            L_1D8AF08:
            il2cpp_helper_0xB00148(fleetSpawners);
            goto L_1D8AF24;
            L_1D8AF18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8AF24:
            t3 = INDIRECT_CALL(MEM64(x0))(fleetSpawners, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1D8B090;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFleetSpawner>));
            L_1D8AF50:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8AF80;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8AF68:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8AF90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8AF68;
            }
            L_1D8AF80:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8AF9C;
            L_1D8AF90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8AF9C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D8B014;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8AFDC;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8AFC4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8AFEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8AFC4;
            }
            L_1D8AFDC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8AFF8;
            L_1D8AFEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8AFF8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FleetSpawnerWriter.Write(writer, t5);
            goto L_1D8AF50;
            L_1D8B014:
            x20 = 0;
            L_1D8B018:
            if (x19 == 0) goto L_1D8B074;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8B04C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8B034:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B05C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B034;
            }
            L_1D8B04C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8B068;
            L_1D8B05C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B068:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8B074:
            if (x20 != 0) goto L_1D8B094;
            return;
            L_1D8B08C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8B090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8B094:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8B0A8;
            L_1D8B0A8:
            if (x1 != 1) goto L_1D8B0C0;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D8B018;
            L_1D8B0C0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D8B124;
            }
            x20 = 0;
            L_1D8B0CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8B0FC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8B0E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8B10C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8B0E4;
            }
            L_1D8B0FC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8B118;
            L_1D8B10C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8B118:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8B124:
            if (x20 != 0) goto L_1D8B130;
            _Unwind_Resume(x0);
            L_1D8B130:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D8B0CC;
            goto L_1D8B124;
        }

        // RVA: 0x1D8AAD8 Offset: 0x1D8AAD8
        private void WriteFactionMercenaryData(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09DD6) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8AB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionMercenaryData>b__51_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DD6) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8AB84:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8ABA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8ABA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x90) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x90);
                goto L_1D8AC08;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D8ABC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D8ABC4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D8AD60;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionMercenaryData>b__51_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x90) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x90), x0);
            x21 = x0;
            L_1D8AC08:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D8AD60;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D8AD60;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            L_1D8AC8C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8AD2C;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D8ACAC;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D8ACB0;
            L_1D8ACAC:
            x1 = -1;
            L_1D8ACB0:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D8AD50;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t6;
                goto L_1D8AD54;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0x50) == 0) {
                x0 = t6;
                goto L_1D8AD58;
            }
            if (MEM64(MEM64(MEM64(x20 + 0xE0) + 0x50) + 0x10) == 0) goto L_1D8ACE8;
            x1 = MEM32(MEM64(MEM64(MEM64(x20 + 0xE0) + 0x50) + 0x10) + 0x10);
            goto L_1D8ACEC;
            L_1D8ACE8:
            x1 = -1;
            L_1D8ACEC:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t7;
                goto L_1D8AD5C;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0x50) == 0) {
                x0 = t7;
                goto L_1D8AD4C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D8AC8C;
            L_1D8AD2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1D8AD38:
            return;
            L_1D8AD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AD58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AD5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8AD84;
            L_1D8AD84:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D8ADB8;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1D8AD38;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_1D8ADB8:
            x20 = 0;
            goto L_1D8ADC4;
            L_1D8ADC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1D8ADDC;
            _Unwind_Resume(x19);
            L_1D8ADDC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D8A6A0 Offset: 0x1D8A6A0
        private void WriteFactionAIExcludedUnits(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09DD7) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8A790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionAIExcludedUnits>b__52_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DD7) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8A790:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8A7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8A7B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x98) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x98);
                goto L_1D8A81C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D8A7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D8A7D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8AA3C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionAIExcludedUnits>b__52_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x98) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x98), x0);
            x21 = x0;
            L_1D8A81C:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
                goto L_1D8AA3C;
            }
            if (writer == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
                goto L_1D8AA3C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D8A8B8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8A9D4;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D8A8D8;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D8A8DC;
            L_1D8A8D8:
            x1 = -1;
            L_1D8A8DC:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D8AA20;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t6;
                goto L_1D8AA24;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0x48) == 0) {
                x0 = t6;
                goto L_1D8AA28;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(MEM64(x20 + 0xE0) + 0x48) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t7;
                goto L_1D8AA2C;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x20 + 0xE0) + 0x48);
                goto L_1D8AA30;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x20 + 0xE0) + 0x48));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_1D8A948:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D8A984;
            }
            if (local_18 == 0) goto L_1D8A968;
            x1 = MEM32(local_18 + 0x10);
            goto L_1D8A96C;
            L_1D8A968:
            x1 = -1;
            L_1D8A96C:
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t10;
            goto L_1D8A948;
            L_1D8A984:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1D8AA34;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_1D8A8B8;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_1D8A8B8;
            }
            goto L_1D8A9D4;
            L_1D8A9D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D8A9E0:
            return;
            L_1D8AA20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AA24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AA28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AA2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AA30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8AA34:
            il2cpp_helper_0xAF5570(x21);
            L_1D8AA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8AA74;
            L_1D8AA74:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D8AAA8;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1D8A9E0;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x20 = x0;
            L_1D8AAA8:
            x19 = 0;
            goto L_1D8AAB4;
            L_1D8AAB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D8AACC;
            _Unwind_Resume(x20);
            L_1D8AACC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D8A260 Offset: 0x1D8A260
        private void WriteAllFactionAIsAndBountyBoards(BinaryWriter writer, IList<ModelFaction> factions)
        {
            if ((*(0x3B09DD8) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = factions;
                x2 = factions;
                x20 = writer;
                goto L_1D8A2C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DD8) = 1;
            L_1D8A2C8:
            if (factions == 0) goto L_1D8A5C4;
            if (MEM16(MEM64(factions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelFaction>);
                goto L_1D8A304;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelFaction>);
            x10 = (MEM64(MEM64(factions) + 0xB0) + 8);
            x8 = MEM64(factions);
            x9 = MEM16(MEM64(factions) + 0x12A);
            L_1D8A2EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8A314;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8A2EC;
            }
            L_1D8A304:
            il2cpp_helper_0xB00148(factions);
            goto L_1D8A320;
            L_1D8A314:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8A320:
            t1 = INDIRECT_CALL(MEM64(x0))(factions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D8A5C4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(factions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
                goto L_1D8A380;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
            x10 = (MEM64(MEM64(factions) + 0xB0) + 8);
            x8 = MEM64(factions);
            x9 = MEM16(MEM64(factions) + 0x12A);
            L_1D8A368:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8A390;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8A368;
            }
            L_1D8A380:
            il2cpp_helper_0xB00148(factions);
            goto L_1D8A39C;
            L_1D8A390:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8A39C:
            t3 = INDIRECT_CALL(MEM64(x0))(factions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D8A5C8;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            L_1D8A3C8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8A3F8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8A3E0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8A408;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8A3E0;
            }
            L_1D8A3F8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8A414;
            L_1D8A408:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8A414:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D8A544;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8A454;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8A43C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8A464;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8A43C;
            }
            L_1D8A454:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8A470;
            L_1D8A464:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8A470:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x21 = t5;
                goto L_1D8A48C;
            }
            x1 = MEM32(t5 + 0x10);
            x21 = t5;
            goto L_1D8A490;
            L_1D8A48C:
            x1 = -1;
            L_1D8A490:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t6;
                goto L_1D8A5BC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(x21 + 0xE0) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0xE0) == 0) goto L_1D8A514;
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0xE0)) + 0x178))(MEM64(x21 + 0xE0), MEM64(MEM64(MEM64(x21 + 0xE0)) + 0x180), x2, x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t8, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = MEM64(x21 + 0xE0);
                goto L_1D8A5C0;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0xE0)) + 0x178))(MEM64(x21 + 0xE0), MEM64(MEM64(MEM64(x21 + 0xE0)) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FactionAIWriter.Write(writer, t10, MEM64(x21 + 0xE0));
            L_1D8A514:
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(x21 + 0xE8) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0xE8) == 0) {
                x0 = t11;
                goto L_1D8A3C8;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionBountyBoard(writer, MEM64(x21 + 0xE8));
            goto L_1D8A3C8;
            L_1D8A544:
            x20 = 0;
            L_1D8A548:
            if (x19 == 0) goto L_1D8A5A4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8A57C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8A564:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8A58C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8A564;
            }
            L_1D8A57C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8A598;
            L_1D8A58C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8A598:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8A5A4:
            if (x20 != 0) goto L_1D8A5CC;
            return;
            L_1D8A5BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8A5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8A5C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8A5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8A5CC:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D8A600;
            L_1D8A600:
            if (x1 != 1) goto L_1D8A618;
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x20 = MEM64(t13);
            goto L_1D8A548;
            L_1D8A618:
            if (x19 == 0) {
                x20 = 0;
                x21 = x0;
                goto L_1D8A67C;
            }
            x20 = 0;
            x21 = x0;
            L_1D8A624:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8A654;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8A63C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8A664;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8A63C;
            }
            L_1D8A654:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8A670;
            L_1D8A664:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8A670:
            t15 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D8A67C:
            if (x20 != 0) goto L_1D8A688;
            _Unwind_Resume(x21);
            L_1D8A688:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1D8A624;
            }
            x21 = x0;
            goto L_1D8A67C;
        }

        // RVA: 0x1D93780 Offset: 0x1D93780
        private static void WriteFactionBountyBoard(BinaryWriter writer, ModelFactionBountyBoard bountyBoard)
        {
            if ((*(0x3B09DD9) & 1) != 0) {
                x0 = writer;
                x1 = bountyBoard;
                x19 = writer;
                x20 = bountyBoard;
                x21 = 0x3b09000;
                goto L_1D937E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.get_Count()));
            *(0x3B09DD9) = 1;
            x21 = 0x3b09000;
            L_1D937E4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (bountyBoard == 0) goto L_1D9387C;
            if (MEM64(bountyBoard + 0x10) == 0) goto L_1D9387C;
            if (writer == 0) goto L_1D9387C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(bountyBoard + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(bountyBoard + 0x10) == 0) {
                x0 = MEM64(bountyBoard + 0x10);
                goto L_1D9387C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(bountyBoard + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionBountyBoardItem>.Dispose()));
            L_1D93840:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D93860;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionBountyBoardItem(writer, 0);
            goto L_1D93840;
            L_1D93860:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D9386C:
            return;
            L_1D9387C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D93884:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D938B8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1D9386C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1D938B8:
            x19 = 0;
            goto L_1D938C4;
            L_1D938C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D938DC;
            _Unwind_Resume(x20);
            L_1D938DC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D938E8 Offset: 0x1D938E8
        private static void WriteFactionBountyBoardItem(BinaryWriter writer, ModelFactionBountyBoardItem item)
        {
            if ((*(0x3B09DDA) & 1) != 0) {
                x0 = writer;
                x1 = item;
                x19 = writer;
                x20 = item;
                goto L_1D93928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_Value()));
            *(0x3B09DDA) = 1;
            L_1D93928:
            local_0 = 0;
            local_8 = 0;
            if (item == 0) goto L_1D93984;
            if (MEM64(item + 0x10) == 0) goto L_1D9397C;
            if (writer == 0) {
                x1 = MEM32(MEM64(item + 0x10) + 0x20);
                goto L_1D93984;
            }
            x1 = MEM32(MEM64(item + 0x10) + 0x20);
            L_1D93940:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(item + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(item + 0x20) == 0) goto L_1D93988;
            x1 = MEM32(MEM64(item + 0x20) + 0x10);
            goto L_1D9398C;
            L_1D9397C:
            if (writer != 0) {
                x1 = -1;
                goto L_1D93940;
            }
            x1 = -1;
            L_1D93984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D93988:
            x1 = -1;
            L_1D9398C:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(item + 0x28) == 0) goto L_1D939B0;
            x1 = MEM32(MEM64(item + 0x28) + 0x10);
            goto L_1D939B4;
            L_1D939B0:
            x1 = -1;
            L_1D939B4:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteNullableVec3(writer, MEM64(item + 0x30));
            local_0 = MEM64(item + 0x40);
            local_8 = MEM64(item + 0x48);
            if ((MEM64(item + 0x40) & 0xff) == 0) goto L_1D93A00;
            local_0 = MEM64(item + 0x40);
            local_8 = MEM64(item + 0x48);
            System.Nullable<double>.get_Value(sp);
            goto L_1D93A04;
            L_1D93A00:
            L_1D93A04:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(item + 0x50) == 0) goto L_1D93A28;
            x1 = MEM32(MEM64(item + 0x50) + 0x10);
            goto L_1D93A2C;
            L_1D93A28:
            x1 = -1;
            L_1D93A2C:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            return;
        }

        // RVA: 0x1D89FD4 Offset: 0x1D89FD4
        private void WriteJobs(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DDB) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8A080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.SelectMany<ModelUnit, ModelJob>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelJob>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, IEnumerable<ModelJob>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteJobs>b__56_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DDB) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8A080:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8A09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8A09C:
            if (MEM64(MEM64(x0 + 0xB8) + 0xA0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xA0);
                goto L_1D8A104;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, IEnumerable<ModelJob>>));
                goto L_1D8A0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, IEnumerable<ModelJob>>));
            L_1D8A0C0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D8A1EC;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteJobs>b__56_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xA0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xA0), x0);
            x21 = x0;
            L_1D8A104:
            t1 = System.Linq.Enumerable.SelectMany<object, object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D8A1EC;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D8A1EC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelJob>.MoveNext()));
            L_1D8A178:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8A1C8;
            }
            if (t2 == 0) {
                x0 = t5;
                goto L_1D8A1E8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t6, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.JobWriter.Write(writer, t2);
            goto L_1D8A178;
            L_1D8A1C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D8A1D4:
            return;
            L_1D8A1E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8A1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8A1FC;
            L_1D8A1FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D8A230;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D8A1D4;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D8A230:
            x20 = 0;
            goto L_1D8A23C;
            L_1D8A23C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D8A254;
            _Unwind_Resume(x19);
            L_1D8A254:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D89D30 Offset: 0x1D89D30
        private void WriteFactionLeaders(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09DDC) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D89DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionLeaders>b__57_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DDC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D89DDC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D89DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D89DF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0xA8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xA8);
                goto L_1D89E60;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D89E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D89E1C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D89F60;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionLeaders>b__57_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xA8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xA8), x0);
            x21 = x0;
            L_1D89E60:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D89F60;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D89F60;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            L_1D89ED4:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D89F3C;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D89EF4;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D89EF8;
            L_1D89EF4:
            x1 = -1;
            L_1D89EF8:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D89F5C;
            }
            if (MEM64(x20 + 0xD8) == 0) goto L_1D89F20;
            x1 = MEM32(MEM64(x20 + 0xD8) + 0x20);
            goto L_1D89F24;
            L_1D89F20:
            x1 = -1;
            L_1D89F24:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D89ED4;
            L_1D89F3C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D89F48:
            return;
            L_1D89F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D89F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D89F70;
            L_1D89F70:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D89FA4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D89F48;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D89FA4:
            x20 = 0;
            goto L_1D89FB0;
            L_1D89FB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D89FC8;
            _Unwind_Resume(x19);
            L_1D89FC8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D89AA8 Offset: 0x1D89AA8
        private void WriteNpcPilots(BinaryWriter writer, List<ModelPerson> people)
        {
            if ((*(0x3B09DDD) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = people;
                x20 = people;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D89B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelPerson, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteNpcPilots>b__58_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DDD) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D89B54:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D89B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D89B70:
            if (MEM64(MEM64(x0 + 0xB8) + 0xB0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xB0);
                goto L_1D89BD8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelPerson, bool>));
                goto L_1D89B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelPerson, bool>));
            L_1D89B94:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D89CBC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteNpcPilots>b__58_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xB0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xB0), x0);
            x21 = x0;
            L_1D89BD8:
            t1 = System.Linq.Enumerable.Where<object>(people, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D89CBC;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D89CBC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPerson>.MoveNext()));
            L_1D89C4C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D89C98;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D89C6C;
            }
            x1 = MEM32(t2 + 0x20);
            x20 = t2;
            goto L_1D89C70;
            L_1D89C6C:
            x1 = -1;
            L_1D89C70:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D89CB8;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteNpcPilot(t6, writer, MEM64(x20 + 0x78));
            goto L_1D89C4C;
            L_1D89C98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D89CA4:
            return;
            L_1D89CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D89CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D89CCC;
            L_1D89CCC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D89D00;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D89CA4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D89D00:
            x20 = 0;
            goto L_1D89D0C;
            L_1D89D0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D89D24;
            _Unwind_Resume(x19);
            L_1D89D24:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D93D90 Offset: 0x1D93D90
        private void WriteNpcPilot(BinaryWriter writer, ModelNpcPilot npcPilot)
        {
            if (npcPilot == 0) {
                x0 = this;
                x1 = writer;
                x2 = npcPilot;
                goto L_1D93E00;
            }
            if (writer == 0) goto L_1D93E00;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(npcPilot + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(npcPilot + 0x19), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(npcPilot + 0x10) == 0) {
                x19 = writer;
                goto L_1D93DE0;
            }
            goto L_1D93DE4;
            L_1D93DE0:
            L_1D93DE4:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D93E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8920C Offset: 0x1D8920C
        private void WritePeople(BinaryWriter writer, IList<ModelPerson> people, ModelPerson playerPerson)
        {
            if ((*(0x3B09DDE) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = people;
                x2 = people;
                x20 = playerPerson;
                x21 = writer;
                x22 = 0x3b09000;
                x3 = playerPerson;
                goto L_1D89278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DDE) = 1;
            x22 = 0x3b09000;
            L_1D89278:
            if (people == 0) goto L_1D894BC;
            if (MEM16(MEM64(people) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelPerson>);
                goto L_1D892B4;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelPerson>);
            x10 = (MEM64(MEM64(people) + 0xB0) + 8);
            x8 = MEM64(people);
            x9 = MEM16(MEM64(people) + 0x12A);
            L_1D8929C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D892C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8929C;
            }
            L_1D892B4:
            il2cpp_helper_0xB00148(people);
            goto L_1D892D0;
            L_1D892C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D892D0:
            t1 = INDIRECT_CALL(MEM64(x0))(people, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D894BC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(people) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                goto L_1D89330;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(people) + 0xB0) + 8);
            x8 = MEM64(people);
            x9 = MEM16(MEM64(people) + 0x12A);
            L_1D89318:
            if (MEM64(x10 - 0x8) == x1) goto L_1D89340;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D89318;
            }
            L_1D89330:
            il2cpp_helper_0xB00148(people);
            goto L_1D8934C;
            L_1D89340:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8934C:
            t3 = INDIRECT_CALL(MEM64(x0))(people, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D894C0;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            L_1D89378:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D893A8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D89390:
            if (MEM64(x10 - 0x8) == x1) goto L_1D893B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D89390;
            }
            L_1D893A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D893C4;
            L_1D893B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D893C4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D89444;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D89404;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D893EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D89414;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D893EC;
            }
            L_1D89404:
            il2cpp_helper_0xB00148(x19);
            goto L_1D89420;
            L_1D89414:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D89420:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePerson(writer, t5, (t5 == playerPerson ? 1 : 0));
            goto L_1D89378;
            L_1D89444:
            x20 = 0;
            L_1D89448:
            if (x19 == 0) goto L_1D894A4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8947C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D89464:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8948C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D89464;
            }
            L_1D8947C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D89498;
            L_1D8948C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D89498:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D894A4:
            if (x20 != 0) goto L_1D894C4;
            return;
            L_1D894BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D894C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D894C4:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D894D8;
            L_1D894D8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D894F8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D89448;
            L_1D894F8:
            if (x19 == 0) {
                x20 = 0;
                goto L_1D89558;
            }
            x20 = 0;
            L_1D89500:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D89530;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D89518:
            if (MEM64(x10 - 0x8) == x1) goto L_1D89540;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D89518;
            }
            L_1D89530:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8954C;
            L_1D89540:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8954C:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D89558:
            if (x20 != 0) goto L_1D89564;
            _Unwind_Resume(x21);
            L_1D89564:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1D89500;
            }
            x21 = x0;
            goto L_1D89558;
        }

        // RVA: 0x1D93E04 Offset: 0x1D93E04
        private static void WritePerson(BinaryWriter writer, ModelPerson person, bool isPlayerPerson)
        {
            if (person == 0) {
                x0 = writer;
                x19 = writer;
                x2 = isPlayerPerson;
                x20 = person;
                x21 = isPlayerPerson;
                goto L_1D93E2C;
            }
            if (writer != 0) {
                x1 = MEM32(person + 0x20);
                goto L_1D93E34;
            }
            x1 = MEM32(person + 0x20);
            goto L_1D940B4;
            L_1D93E2C:
            if (writer == 0) {
                x1 = -1;
                goto L_1D940B4;
            }
            x1 = -1;
            L_1D93E34:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (person == 0) {
                x0 = t1;
                goto L_1D940B4;
            }
            t2 = System.String.IsNullOrWhiteSpace(MEM64(person + 0x30));
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (t2 & 1), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1D93EA8;
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(person + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(person + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto L_1D93EC0;
            L_1D93EA8:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(person + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(person + 0x38));
            L_1D93EC0:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(person + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(person + 0x48) == 0) goto L_1D93EE8;
            x1 = MEM32(MEM64(person + 0x48) + 0x20);
            goto L_1D93EEC;
            L_1D93EE8:
            x1 = -1;
            L_1D93EEC:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(person + 0x14), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(person + 0x15), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(person + 0x50) == 0) goto L_1D93F38;
            x1 = MEM32(MEM64(person + 0x50) + 0x10);
            goto L_1D93F3C;
            L_1D93F38:
            x1 = -1;
            L_1D93F3C:
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(person + 0x58), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(person + 0x68) == 0) goto L_1D93F74;
            x1 = MEM32(MEM64(person + 0x68) + 0x10);
            goto L_1D93F78;
            L_1D93F74:
            x1 = -1;
            L_1D93F78:
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(person + 0x70), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(person + 0x5C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(person + 0x60), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(person + 0x8C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1F8))(writer, MEM32(person + 0x90), MEM64(MEM64(writer) + 0x200), x3, x4, x5, x6, x7);
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1F8))(writer, MEM8(person + 0x94), MEM64(MEM64(writer) + 0x200), x3, x4, x5, x6, x7);
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (isPlayerPerson & 1), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(person + 0x18) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(person + 0x18) == 0) goto L_1D940A4;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteNpcPilotSettings(writer, MEM64(person + 0x18)); // tail call
            return;
            L_1D940A4:
            return;
            L_1D940B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D940B8 Offset: 0x1D940B8
        private static void WriteNpcPilotSettings(BinaryWriter writer, ModelNpcPilotSettings settings)
        {
            if (settings == 0) {
                x0 = writer;
                x1 = settings;
                goto L_1D94130;
            }
            if (writer == 0) goto L_1D94130;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1D94130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D87EC8 Offset: 0x1D87EC8
        private void WriteFleets(BinaryWriter writer, IList<ModelFleet> fleets)
        {
            if ((*(0x3B09DDF) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = fleets;
                x2 = fleets;
                x20 = writer;
                x21 = 0x3b09000;
                goto L_1D87F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DDF) = 1;
            x21 = 0x3b09000;
            L_1D87F30:
            if (fleets == 0) goto L_1D8816C;
            if (MEM16(MEM64(fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelFleet>);
                goto L_1D87F6C;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelFleet>);
            x10 = (MEM64(MEM64(fleets) + 0xB0) + 8);
            x8 = MEM64(fleets);
            x9 = MEM16(MEM64(fleets) + 0x12A);
            L_1D87F54:
            if (MEM64(x10 - 0x8) == x1) goto L_1D87F7C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D87F54;
            }
            L_1D87F6C:
            il2cpp_helper_0xB00148(fleets);
            goto L_1D87F88;
            L_1D87F7C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D87F88:
            t1 = INDIRECT_CALL(MEM64(x0))(fleets, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D8816C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
                goto L_1D87FE8;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
            x10 = (MEM64(MEM64(fleets) + 0xB0) + 8);
            x8 = MEM64(fleets);
            x9 = MEM16(MEM64(fleets) + 0x12A);
            L_1D87FD0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D87FF8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D87FD0;
            }
            L_1D87FE8:
            il2cpp_helper_0xB00148(fleets);
            goto L_1D88004;
            L_1D87FF8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D88004:
            t3 = INDIRECT_CALL(MEM64(x0))(fleets, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1D88170;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            L_1D88030:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D88060;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D88048:
            if (MEM64(x10 - 0x8) == x1) goto L_1D88070;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D88048;
            }
            L_1D88060:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8807C;
            L_1D88070:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8807C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D880F4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D880BC;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D880A4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D880CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D880A4;
            }
            L_1D880BC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D880D8;
            L_1D880CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D880D8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleet(t5, writer, t5);
            goto L_1D88030;
            L_1D880F4:
            x20 = 0;
            L_1D880F8:
            if (x19 == 0) goto L_1D88154;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8812C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D88114:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8813C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D88114;
            }
            L_1D8812C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D88148;
            L_1D8813C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D88148:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D88154:
            if (x20 != 0) goto L_1D88174;
            return;
            L_1D8816C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88174:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D88188;
            L_1D88188:
            if (x1 != 1) goto L_1D881A0;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D880F8;
            L_1D881A0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D88204;
            }
            x20 = 0;
            L_1D881AC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D881DC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D881C4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D881EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D881C4;
            }
            L_1D881DC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D881F8;
            L_1D881EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D881F8:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D88204:
            if (x20 != 0) goto L_1D88210;
            _Unwind_Resume(x0);
            L_1D88210:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D881AC;
            goto L_1D88204;
        }

        // RVA: 0x1D88228 Offset: 0x1D88228
        private void WriteNamedFleets(BinaryWriter writer, IList<ModelFleet> fleets)
        {
            if ((*(0x3B09DE0) & 1) != 0) {
                x1 = writer;
                x19 = fleets;
                x2 = fleets;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D882C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteNamedFleets>b__64_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE0) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D882C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D882DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D882DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0xB8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xB8);
                goto L_1D88344;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFleet, bool>));
                goto L_1D88300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFleet, bool>));
            L_1D88300:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D88570;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteNamedFleets>b__64_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xB8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xB8), x0);
            x21 = x0;
            L_1D88344:
            t1 = System.Linq.Enumerable.Where<object>(fleets, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFleet>()));
                goto L_1D88570;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFleet>()));
                goto L_1D88570;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
                x19 = t1;
                goto L_1D883C8;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D883B0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D883D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D883B0;
            }
            L_1D883C8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D883E4;
            L_1D883D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D883E4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D88574;
            }
            x0 = t4;
            x19 = t4;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFleet>));
            L_1D88410:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D88440;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D88428:
            if (MEM64(x10 - 0x8) == x1) goto L_1D88450;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D88428;
            }
            L_1D88440:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8845C;
            L_1D88450:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8845C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D884F4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D8849C;
            }
            x0 = t5;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D88484:
            if (MEM64(x10 - 0x8) == x1) goto L_1D884AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D88484;
            }
            L_1D8849C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D884B8;
            L_1D884AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D884B8:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D8856C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t6 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(t6 + 0x18));
            goto L_1D88410;
            L_1D884F4:
            x20 = 0;
            L_1D884F8:
            if (x19 == 0) goto L_1D88554;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D8852C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D88514:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8853C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D88514;
            }
            L_1D8852C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D88548;
            L_1D8853C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D88548:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D88554:
            if (x20 != 0) goto L_1D88578;
            return;
            L_1D8856C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D88578:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D88594;
            L_1D88594:
            if (x1 != 1) goto L_1D885AC;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D884F8;
            L_1D885AC:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D88610;
            }
            x20 = 0;
            L_1D885B8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D885E8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D885D0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D885F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D885D0;
            }
            L_1D885E8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D88604;
            L_1D885F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D88604:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D88610:
            if (x20 != 0) goto L_1D8861C;
            _Unwind_Resume(x0);
            L_1D8861C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D885B8;
            goto L_1D88610;
        }

        // RVA: 0x1D89820 Offset: 0x1D89820
        private void WriteFleetOrders(BinaryWriter writer, IList<ModelFleet> fleets)
        {
            if ((*(0x3B09DE1) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = fleets;
                x20 = fleets;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D898CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFleetOrders>b__65_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D898CC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D898E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D898E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0xC0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xC0);
                goto L_1D89950;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFleet, bool>));
                goto L_1D8990C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFleet, bool>));
            L_1D8990C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D89A34;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFleetOrders>b__65_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xC0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xC0), x0);
            x21 = x0;
            L_1D89950:
            t1 = System.Linq.Enumerable.Where<object>(fleets, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D89A34;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D89A34;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            L_1D899C4:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D89A10;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D899E4;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D899E8;
            L_1D899E4:
            x1 = -1;
            L_1D899E8:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D89A30;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FleetOrdersWriter.Write(writer, MEM64(x20 + 0x68));
            goto L_1D899C4;
            L_1D89A10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D89A1C:
            return;
            L_1D89A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D89A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D89A44;
            L_1D89A44:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D89A78;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D89A1C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D89A78:
            x20 = 0;
            goto L_1D89A84;
            L_1D89A84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D89A9C;
            _Unwind_Resume(x19);
            L_1D89A9C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9139C Offset: 0x1D9139C
        private void WriteSectorTarget(BinaryWriter writer, ModelSectorTarget modelSectorTarget)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = modelSectorTarget;
                goto L_1D913EC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (modelSectorTarget != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (modelSectorTarget == 0) goto L_1D913E0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.SectorTargetWriter.Write(writer, modelSectorTarget); // tail call
            return;
            L_1D913E0:
            return;
            L_1D913EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D94134 Offset: 0x1D94134
        private void WriteFleet(BinaryWriter writer, ModelFleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = writer;
                x2 = fleet;
                goto L_1D942B0;
            }
            if (writer == 0) goto L_1D942B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(fleet + 0x70), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleet + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleet + 0x80), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec4(writer, x1);
            if (MEM64(fleet + 0x40) == 0) {
                x19 = writer;
                x20 = fleet;
                goto L_1D941C0;
            }
            x1 = MEM32(MEM64(fleet + 0x40) + 0x10);
            goto L_1D941C4;
            L_1D941C0:
            x1 = -1;
            L_1D941C4:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0x48) == 0) goto L_1D941E8;
            x1 = MEM32(MEM64(fleet + 0x48) + 0x10);
            goto L_1D941EC;
            L_1D941E8:
            x1 = -1;
            L_1D941EC:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleet + 0x88), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(fleet + 0x50) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0x50) == 0) goto L_1D94244;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.SectorTargetWriter.Write(writer, MEM64(fleet + 0x50));
            L_1D94244:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(fleet + 0x58), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleet + 0x84), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(fleet + 0x60) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0x60) == 0) goto L_1D942A4;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFleetSettings(t10, writer, MEM64(fleet + 0x60)); // tail call
            return;
            L_1D942A4:
            return;
            L_1D942B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D913F0 Offset: 0x1D913F0
        private void WriteFleetSettings(BinaryWriter writer, ModelFleetSettings settings)
        {
            if (settings == 0) {
                x0 = this;
                x1 = writer;
                x2 = settings;
                goto L_1D91504;
            }
            if (writer == 0) goto L_1D91504;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1E8))(writer, MEM32(settings + 0x24), MEM64(MEM64(writer) + 0x1F0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x11), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x2C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D91504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D87C58 Offset: 0x1D87C58
        private void WriteHangars(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DE2) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D87D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteHangars>b__69_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D87D04:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D87D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D87D20:
            if (MEM64(MEM64(x0 + 0xB8) + 0xC8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xC8);
                goto L_1D87D88;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D87D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D87D44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D87E54;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteHangars>b__69_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xC8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xC8), x0);
            x21 = x0;
            L_1D87D88:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D87E54;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D87E54;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D87DFC:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D87E2C;
            }
            if (0 == 0) {
                x0 = t5;
                x2 = 0;
                goto L_1D87E4C;
            }
            if (*(0x80) == 0) {
                x0 = t5;
                x2 = 0;
                goto L_1D87E50;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteHangerItems(t5, writer, 0, MEM64(*(0x80) + 0xA0));
            goto L_1D87DFC;
            L_1D87E2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D87E38:
            return;
            L_1D87E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D87E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D87E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D87E64;
            L_1D87E64:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D87E98;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D87E38;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1D87E98:
            x20 = 0;
            goto L_1D87EA4;
            L_1D87EA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D87EBC;
            _Unwind_Resume(x19);
            L_1D87EBC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D945A4 Offset: 0x1D945A4
        private void WriteHangerItems(BinaryWriter writer, ModelUnit unit, ModelComponentUnitDockData dockData)
        {
            if ((*(0x3B09DE3) & 1) != 0) {
                x0 = this;
                x19 = writer;
                x2 = unit;
                x20 = dockData;
                x21 = unit;
                x3 = dockData;
                goto L_1D94610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.get_Count()));
            *(0x3B09DE3) = 1;
            L_1D94610:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1D94628;
            if (writer != 0) {
                x1 = MEM32(unit + 0x10);
                goto L_1D94630;
            }
            x1 = MEM32(unit + 0x10);
            goto L_1D94714;
            L_1D94628:
            if (writer == 0) {
                x1 = -1;
                goto L_1D94714;
            }
            x1 = -1;
            L_1D94630:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (dockData == 0) {
                x0 = t1;
                goto L_1D94714;
            }
            if (MEM64(dockData + 0x10) == 0) {
                x0 = t1;
                goto L_1D94714;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(dockData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(dockData + 0x10) == 0) {
                x0 = MEM64(dockData + 0x10);
                goto L_1D94714;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(dockData + 0x10));
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitDockDataItem>.Dispose()));
            L_1D94694:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D946F0;
            }
            if (0x3b09000 == 0) {
                x0 = t4;
                goto L_1D94710;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, *(0x3B09018), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (*(0x3B09010) == 0) goto L_1D946D4;
            x1 = MEM32(*(0x3B09010) + 0x10);
            goto L_1D946D8;
            L_1D946D4:
            x1 = -1;
            L_1D946D8:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t6;
            goto L_1D94694;
            L_1D946F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D946FC:
            return;
            L_1D94710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D94714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D94724;
            L_1D94724:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D94758;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D946FC;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D94758:
            x20 = 0;
            goto L_1D94764;
            L_1D94764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D9477C;
            _Unwind_Resume(x19);
            L_1D9477C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D879D0 Offset: 0x1D879D0
        private void WriteWormholes(BinaryWriter writer, IEnumerable<ModelUnit> allUnits)
        {
            if ((*(0x3B09DE4) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = allUnits;
                x20 = allUnits;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D87A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteWormholes>b__71_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE4) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D87A7C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D87A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D87A98:
            if (MEM64(MEM64(x0 + 0xB8) + 0xD0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xD0);
                goto L_1D87B00;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D87ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D87ABC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D87BE4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteWormholes>b__71_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xD0), x0);
            x21 = x0;
            L_1D87B00:
            t1 = System.Linq.Enumerable.Where<object>(allUnits, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D87BE4;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D87BE4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D87B74:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D87BC0;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D87B94;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D87B98;
            L_1D87B94:
            x1 = -1;
            L_1D87B98:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D87BE0;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteWormholeData(t6, writer, MEM64(x20 + 0xA0));
            goto L_1D87B74;
            L_1D87BC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D87BCC:
            return;
            L_1D87BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D87BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D87BF4;
            L_1D87BF4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D87C28;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D87BCC;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D87C28:
            x20 = 0;
            goto L_1D87C34;
            L_1D87C34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D87C4C;
            _Unwind_Resume(x19);
            L_1D87C4C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D94788 Offset: 0x1D94788
        private void WriteWormholeData(BinaryWriter writer, ModelUnitWormholeData wormholeData)
        {
            if (wormholeData == 0) {
                x0 = this;
                x1 = writer;
                x2 = wormholeData;
                goto L_1D94824;
            }
            if (MEM64(wormholeData + 0x10) == 0) {
                x19 = writer;
                x20 = wormholeData;
                goto L_1D9481C;
            }
            if (writer == 0) {
                x1 = MEM32(MEM64(wormholeData + 0x10) + 0x10);
                goto L_1D94824;
            }
            x1 = MEM32(MEM64(wormholeData + 0x10) + 0x10);
            L_1D947AC:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(wormholeData + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            if (MEM64(wormholeData + 0x40) == 0) goto L_1D94828;
            goto L_1D9482C;
            L_1D9481C:
            if (writer != 0) {
                x1 = -1;
                goto L_1D947AC;
            }
            x1 = -1;
            L_1D94824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D94828:
            L_1D9482C:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
        }

        // RVA: 0x1D87780 Offset: 0x1D87780
        private void WritePassengerGroups(BinaryWriter writer, IList<ModelUnit> units)
        {
            if ((*(0x3B09DE5) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8782C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.SelectMany<ModelUnit, ModelPassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelPassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, IEnumerable<ModelPassengerGroup>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePassengerGroups>b__73_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8782C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D87848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D87848:
            if (MEM64(MEM64(x0 + 0xB8) + 0xD8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xD8);
                goto L_1D878B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, IEnumerable<ModelPassengerGroup>>));
                goto L_1D8786C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, IEnumerable<ModelPassengerGroup>>));
            L_1D8786C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D87964;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePassengerGroups>b__73_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xD8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xD8), x0);
            x21 = x0;
            L_1D878B0:
            t1 = System.Linq.Enumerable.SelectMany<object, object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D87964;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D87964;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelPassengerGroup>.MoveNext()));
            L_1D87924:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D87944;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePassengerGroup(t5, writer, 0);
            goto L_1D87924;
            L_1D87944:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D87950:
            return;
            L_1D87964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8796C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D879A0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D87950;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1D879A0:
            x19 = 0;
            goto L_1D879AC;
            L_1D879AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D879C4;
            _Unwind_Resume(x20);
            L_1D879C4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D94848 Offset: 0x1D94848
        private void WritePassengerGroup(BinaryWriter writer, ModelPassengerGroup passengerGroup)
        {
            if (passengerGroup == 0) {
                x0 = this;
                x1 = writer;
                x2 = passengerGroup;
                goto L_1D94940;
            }
            if (writer == 0) goto L_1D94940;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(passengerGroup + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(passengerGroup + 0x18) == 0) {
                x19 = writer;
                x20 = passengerGroup;
                goto L_1D94888;
            }
            x1 = MEM32(MEM64(passengerGroup + 0x18) + 0x10);
            goto L_1D9488C;
            L_1D94888:
            x1 = -1;
            L_1D9488C:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(passengerGroup + 0x20) == 0) goto L_1D948B0;
            x1 = MEM32(MEM64(passengerGroup + 0x20) + 0x10);
            goto L_1D948B4;
            L_1D948B0:
            x1 = -1;
            L_1D948B4:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(passengerGroup + 0x28) == 0) goto L_1D948D8;
            x1 = MEM32(MEM64(passengerGroup + 0x28) + 0x10);
            goto L_1D948DC;
            L_1D948D8:
            x1 = -1;
            L_1D948DC:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(passengerGroup + 0x30), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D94940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D874F8 Offset: 0x1D874F8
        private void WriteAllFactionIntel(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09DE6) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D875A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionIntel>b__75_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE6) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D875A4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D875C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D875C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xE0);
                goto L_1D87628;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D875E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D875E4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D8770C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionIntel>b__75_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xE0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xE0), x0);
            x21 = x0;
            L_1D87628:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D8770C;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D8770C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            L_1D8769C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D876E8;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D876BC;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D876C0;
            L_1D876BC:
            x1 = -1;
            L_1D876C0:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D87708;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionIntel(t6, writer, MEM64(x20 + 0xB8));
            goto L_1D8769C;
            L_1D876E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D876F4:
            return;
            L_1D87708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8770C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8771C;
            L_1D8771C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D87750;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D876F4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D87750:
            x20 = 0;
            goto L_1D8775C;
            L_1D8775C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D87774;
            _Unwind_Resume(x19);
            L_1D87774:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D94944 Offset: 0x1D94944
        private void WriteFactionIntel(BinaryWriter writer, ModelFactionIntel factionIntel)
        {
            if ((*(0x3B09DE7) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = factionIntel;
                x20 = factionIntel;
                goto L_1D94A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.get_Count()));
            *(0x3B09DE7) = 1;
            L_1D94A34:
            local_98 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            if (factionIntel == 0) goto L_1D94D6C;
            if (MEM64(factionIntel + 0x10) == 0) goto L_1D94D6C;
            if (writer == 0) goto L_1D94D6C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factionIntel + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionIntel + 0x10) == 0) {
                x0 = MEM64(factionIntel + 0x10);
                goto L_1D94D6C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionIntel + 0x10));
            local_90 = local_10;
            local_a0 = local_20;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            L_1D94AE4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D94B20;
            }
            if (local_20 == 0) goto L_1D94B04;
            x1 = MEM32(local_20 + 0x10);
            goto L_1D94B08;
            L_1D94B04:
            x1 = -1;
            L_1D94B08:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t4;
            goto L_1D94AE4;
            L_1D94B20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            L_1D94B2C:
            if (MEM64(factionIntel + 0x18) == 0) goto L_1D94D6C;
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factionIntel + 0x18) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionIntel + 0x18) == 0) {
                x0 = MEM64(factionIntel + 0x18);
                goto L_1D94D6C;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionIntel + 0x18));
            local_70 = local_10;
            local_80 = local_20;
            x0 = t6;
            L_1D94B70:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1D94BAC;
            }
            if (local_20 == 0) goto L_1D94B90;
            x1 = MEM32(local_20 + 0x10);
            goto L_1D94B94;
            L_1D94B90:
            x1 = -1;
            L_1D94B94:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t8;
            goto L_1D94B70;
            L_1D94BAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            L_1D94BB8:
            if (MEM64(factionIntel + 0x20) == 0) goto L_1D94D6C;
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factionIntel + 0x20) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionIntel + 0x20) == 0) {
                x0 = MEM64(factionIntel + 0x20);
                goto L_1D94D6C;
            }
            t10 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionIntel + 0x20));
            local_70 = local_10;
            local_80 = local_20;
            x0 = t10;
            L_1D94BFC:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1D94C38;
            }
            if (local_20 == 0) goto L_1D94C1C;
            x1 = MEM32(local_20 + 0x10);
            goto L_1D94C20;
            L_1D94C1C:
            x1 = -1;
            L_1D94C20:
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t12;
            goto L_1D94BFC;
            L_1D94C38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            L_1D94C44:
            if (MEM64(factionIntel + 0x28) == 0) goto L_1D94D6C;
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factionIntel + 0x28) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionIntel + 0x28) == 0) {
                x0 = MEM64(factionIntel + 0x28);
                goto L_1D94D6C;
            }
            t14 = System.Collections.Generic.List<ModelFactionShipIntel>.GetEnumerator(MEM64(factionIntel + 0x28));
            local_40 = local_10;
            local_48 = local_18;
            local_60 = local_30;
            x0 = t14;
            L_1D94C88:
            t15 = System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.MoveNext((sp + 0x40));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1D94D3C;
            }
            if (f0 == 0) {
                x21 = f0;
                goto L_1D94CB4;
            }
            x1 = MEM32(f0 + 0x10);
            x21 = f0;
            goto L_1D94CB8;
            L_1D94CB4:
            x1 = -1;
            L_1D94CB8:
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) goto L_1D94CD8;
            x1 = MEM32(x21 + 0x10);
            goto L_1D94CDC;
            L_1D94CD8:
            x1 = -1;
            L_1D94CDC:
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, factionIntel, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t20;
            goto L_1D94C88;
            L_1D94D3C:
            System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose((sp + 0x40));
            L_1D94D48:
            return;
            L_1D94D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D94D90;
            L_1D94D90:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D94DC4;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose((sp + 0x40));
            if (MEM64(t21) == 0) goto L_1D94D48;
            il2cpp_helper_0xAF5570(MEM64(t21));
            x21 = x0;
            L_1D94DC4:
            x19 = 0;
            goto L_1D94DD0;
            L_1D94DD0:
            System.Collections.Generic.List.Enumerator<ModelFactionShipIntel>.Dispose((sp + 0x40));
            if (x19 == 0) goto L_1D94EF0;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_1D94E18;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (MEM64(t23) == 0) {
                x22 = MEM64(t23);
                goto L_1D94C44;
            }
            x21 = x0;
            x22 = MEM64(t23);
            goto L_1D94EC4;
            L_1D94E18:
            x22 = 0;
            goto L_1D94E24;
            L_1D94E24:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x22 == 0) goto L_1D94EF0;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_1D94E6C;
            }
            t25 = __cxa_begin_catch(x0);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (MEM64(t25) == 0) {
                x22 = MEM64(t25);
                goto L_1D94BB8;
            }
            x21 = x0;
            x22 = MEM64(t25);
            goto L_1D94EC4;
            L_1D94E6C:
            x22 = 0;
            goto L_1D94E78;
            L_1D94E78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            if (x22 == 0) goto L_1D94EF0;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_1D94ECC;
            }
            t27 = __cxa_begin_catch(x0);
            t28 = __cxa_end_catch(t27);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (MEM64(t27) == 0) {
                x22 = MEM64(t27);
                goto L_1D94B2C;
            }
            x21 = x0;
            x22 = MEM64(t27);
            L_1D94EC4:
            il2cpp_helper_0xAF5570(x22);
            L_1D94ECC:
            x22 = 0;
            goto L_1D94ED8;
            L_1D94ED8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            if (x22 != 0) goto L_1D94EF8;
            L_1D94EF0:
            _Unwind_Resume(x21);
            L_1D94EF8:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D87270 Offset: 0x1D87270
        private void WriteAllUnitHealthDatas(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DE8) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8731C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllUnitHealthDatas>b__77_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DE8) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8731C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D87338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D87338:
            if (MEM64(MEM64(x0 + 0xB8) + 0xE8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xE8);
                goto L_1D873A0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8735C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8735C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D87484;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllUnitHealthDatas>b__77_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xE8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xE8), x0);
            x21 = x0;
            L_1D873A0:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D87484;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D87484;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D87414:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D87460;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D87434;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D87438;
            L_1D87434:
            x1 = -1;
            L_1D87438:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D87480;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitHealthData(t6, writer, MEM64(x20 + 0x88));
            goto L_1D87414;
            L_1D87460:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D8746C:
            return;
            L_1D87480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D87484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D87494;
            L_1D87494:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D874C8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D8746C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D874C8:
            x20 = 0;
            goto L_1D874D4;
            L_1D874D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D874EC;
            _Unwind_Resume(x19);
            L_1D874EC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D94F04 Offset: 0x1D94F04
        private void WriteUnitHealthData(BinaryWriter writer, ModelUnitHealthData healthData)
        {
            if ((*(0x3B09DE9) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = healthData;
                x20 = healthData;
                goto L_1D94F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B09DE9) = 1;
            L_1D94F40:
            if (healthData == 0) goto L_1D94FA4;
            if (writer == 0) goto L_1D94FA4;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(healthData + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D94FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D86FE8 Offset: 0x1D86FE8
        private void WriteActiveUnits(BinaryWriter writer, List<ModelUnit> units)
        {
            il2cpp_helper_0x1D9A1A0(this); // tail call
            return;
        }

        // RVA: 0x1D94FA8 Offset: 0x1D94FA8
        private void WriteActiveUnitData(BinaryWriter writer, ModelUnitActiveData activeData)
        {
            if (activeData == 0) {
                x0 = this;
                x1 = writer;
                x2 = activeData;
                goto L_1D94FF0;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, writer);
            if (writer == 0) goto L_1D94FF0;
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D94FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D86D50 Offset: 0x1D86D50
        private void WriteAllUnitComponentHealthData(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DEB) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D86DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllUnitComponentHealthData>b__81_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DEB) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D86DFC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D86E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D86E18:
            if (MEM64(MEM64(x0 + 0xB8) + 0xF8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xF8);
                goto L_1D86E80;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D86E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D86E3C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D86F70;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllUnitComponentHealthData>b__81_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xF8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xF8), x0);
            x21 = x0;
            L_1D86E80:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D86F70;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D86F70;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D86EF4:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D86F48;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D86F14;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D86F18;
            L_1D86F14:
            x1 = -1;
            L_1D86F18:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D86F68;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D86F6C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitComponentHealthData(t6, writer, MEM64(MEM64(x20 + 0x80) + 0x98));
            goto L_1D86EF4;
            L_1D86F48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D86F54:
            return;
            L_1D86F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D86F84;
            L_1D86F84:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D86FB8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D86F54;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D86FB8:
            x20 = 0;
            goto L_1D86FC4;
            L_1D86FC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D86FDC;
            _Unwind_Resume(x19);
            L_1D86FDC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D94FF4 Offset: 0x1D94FF4
        private void WriteUnitComponentHealthData(BinaryWriter writer, ModelComponentUnitComponentHealthData componentHealthData)
        {
            if ((*(0x3B09DEC) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = componentHealthData;
                x20 = componentHealthData;
                goto L_1D9505C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.get_Count()));
            *(0x3B09DEC) = 1;
            L_1D9505C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (componentHealthData == 0) goto L_1D95128;
            if (MEM64(componentHealthData + 0x10) == 0) goto L_1D95128;
            if (writer == 0) goto L_1D95128;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(componentHealthData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(componentHealthData + 0x10) == 0) {
                x0 = MEM64(componentHealthData + 0x10);
                goto L_1D95128;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(componentHealthData + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitComponentHealthDataItem>.MoveNext()));
            L_1D950B8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D95104;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1D95124;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x22 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            goto L_1D950B8;
            L_1D95104:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D95110:
            return;
            L_1D95124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D95128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D95138;
            L_1D95138:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D95174;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D95110;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1D95174:
            x20 = 0;
            goto L_1D95180;
            L_1D95180:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D951A0;
            _Unwind_Resume(x19);
            L_1D951A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D86AB4 Offset: 0x1D86AB4
        private void WriteAllShieldHealthData(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DED) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D86B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllShieldHealthData>b__83_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DED) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D86B60:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D86B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D86B7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x100) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x100);
                goto L_1D86BE8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D86BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D86BA0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D86CD8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllShieldHealthData>b__83_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x100) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x100), x0);
            x21 = x0;
            L_1D86BE8:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D86CD8;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D86CD8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D86C5C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D86CB0;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D86C7C;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D86C80;
            L_1D86C7C:
            x1 = -1;
            L_1D86C80:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D86CD0;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D86CD4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteShieldHealthData(t6, writer, MEM64(MEM64(x20 + 0x80) + 0x90));
            goto L_1D86C5C;
            L_1D86CB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D86CBC:
            return;
            L_1D86CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D86CEC;
            L_1D86CEC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D86D20;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D86CBC;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D86D20:
            x20 = 0;
            goto L_1D86D2C;
            L_1D86D2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D86D44;
            _Unwind_Resume(x19);
            L_1D86D44:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D951AC Offset: 0x1D951AC
        private void WriteShieldHealthData(BinaryWriter writer, ModelComponentUnitShieldHealthData shieldHealthData)
        {
            if ((*(0x3B09DEE) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = shieldHealthData;
                x20 = shieldHealthData;
                goto L_1D95214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.get_Count()));
            *(0x3B09DEE) = 1;
            L_1D95214:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (shieldHealthData == 0) goto L_1D952D8;
            if (MEM64(shieldHealthData + 0x10) == 0) goto L_1D952D8;
            if (writer == 0) goto L_1D952D8;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1E8))(writer, MEM32(MEM64(shieldHealthData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x1F0), x3, x4, x5, x6, x7);
            if (MEM64(shieldHealthData + 0x10) == 0) {
                x0 = MEM64(shieldHealthData + 0x10);
                goto L_1D952D8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(shieldHealthData + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitShieldHealthDataItem>.MoveNext()));
            L_1D9526C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D952B4;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1D952D4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1E8))(writer, MEM32(x22 + 0x10), MEM64(MEM64(writer) + 0x1F0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            goto L_1D9526C;
            L_1D952B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D952C0:
            return;
            L_1D952D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D952D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D952E8;
            L_1D952E8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D95324;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D952C0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1D95324:
            x20 = 0;
            goto L_1D95330;
            L_1D95330:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D95350;
            _Unwind_Resume(x19);
            L_1D95350:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D86818 Offset: 0x1D86818
        private void WriteComponentUnitCargo(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DEF) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D868C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteComponentUnitCargo>b__85_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DEF) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D868C4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D868E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D868E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x108) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x108);
                goto L_1D8694C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D86904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D86904:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D86A3C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteComponentUnitCargo>b__85_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x108) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x108), x0);
            x21 = x0;
            L_1D8694C:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D86A3C;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D86A3C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D869C0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D86A14;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D869E0;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D869E4;
            L_1D869E0:
            x1 = -1;
            L_1D869E4:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D86A34;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D86A38;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteComponentUnitCargoData(t6, writer, MEM64(MEM64(x20 + 0x80) + 0x88));
            goto L_1D869C0;
            L_1D86A14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D86A20:
            return;
            L_1D86A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86A3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D86A50;
            L_1D86A50:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D86A84;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D86A20;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D86A84:
            x20 = 0;
            goto L_1D86A90;
            L_1D86A90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D86AA8;
            _Unwind_Resume(x19);
            L_1D86AA8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9535C Offset: 0x1D9535C
        private void WriteComponentUnitCargoData(BinaryWriter writer, ModelComponentUnitCargoData cargoData)
        {
            if ((*(0x3B09DF0) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = cargoData;
                x20 = cargoData;
                x21 = 0x3b09000;
                goto L_1D953C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.get_Count()));
            *(0x3B09DF0) = 1;
            x21 = 0x3b09000;
            L_1D953C0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (cargoData == 0) goto L_1D95458;
            if (MEM64(cargoData + 0x10) == 0) goto L_1D95458;
            if (writer == 0) goto L_1D95458;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(cargoData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(cargoData + 0x10) == 0) {
                x0 = MEM64(cargoData + 0x10);
                goto L_1D95458;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(cargoData + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitCargoDataItem>.Dispose()));
            L_1D9541C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D9543C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.ComponentUnitCargoDataItemWriter.Write(writer, 0);
            goto L_1D9541C;
            L_1D9543C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D95448:
            return;
            L_1D95458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D95460:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D95494;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1D95448;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1D95494:
            x19 = 0;
            goto L_1D954A0;
            L_1D954A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D954B8;
            _Unwind_Resume(x20);
            L_1D954B8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D86540 Offset: 0x1D86540
        private void WriteUnitEngineThrottles(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DF1) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D865FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitEngineThrottles>b__87_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D865FC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8661C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8661C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x110) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x110);
                goto L_1D86688;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D86640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D86640:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D867A0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitEngineThrottles>b__87_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x110) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x110), x0);
            x21 = x0;
            L_1D86688:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D867A0;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D867A0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_1D86704:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D86774;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D86724;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D86728;
            L_1D86724:
            x1 = -1;
            L_1D86728:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D86798;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D8679C;
            }
            local_28 = MEM64(MEM64(x20 + 0x80) + 0x80);
            System.Nullable<float>.get_Value((sp + 0x28));
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D86704;
            L_1D86774:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D86780:
            return;
            L_1D86798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8679C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D867A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D867B4;
            L_1D867B4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D867E8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D86780;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D867E8:
            x20 = 0;
            goto L_1D867F4;
            L_1D867F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D8680C;
            _Unwind_Resume(x19);
            L_1D8680C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D86114 Offset: 0x1D86114
        private void WritePoweredDownComponents(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DF2) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D86204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePoweredDownComponents>b__88_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D86204:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D86228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D86228:
            if (MEM64(MEM64(x0 + 0xB8) + 0x118) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x118);
                goto L_1D86294;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8624C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8624C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D864A4;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WritePoweredDownComponents>b__88_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x118) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x118), x0);
            x21 = x0;
            L_1D86294:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
                goto L_1D864A4;
            }
            if (writer == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
                goto L_1D864A4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            L_1D86330:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8643C;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D86350;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D86354;
            L_1D86350:
            x1 = -1;
            L_1D86354:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D86488;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D8648C;
            }
            if (MEM64(MEM64(x20 + 0x80) + 0x70) == 0) {
                x0 = t6;
                goto L_1D86490;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(MEM64(x20 + 0x80) + 0x70) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t7;
                goto L_1D86494;
            }
            if (MEM64(MEM64(x20 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x20 + 0x80) + 0x70);
                goto L_1D86498;
            }
            t8 = System.Collections.Generic.List<int>.GetEnumerator(MEM64(MEM64(x20 + 0x80) + 0x70));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_1D863C0:
            t9 = System.Collections.Generic.List.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D863EC;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, local_18, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t10;
            goto L_1D863C0;
            L_1D863EC:
            System.Collections.Generic.List.Enumerator<int>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1D8649C;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_1D86330;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_1D86330;
            }
            goto L_1D8643C;
            L_1D8643C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D86448:
            return;
            L_1D86488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8648C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D86498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8649C:
            il2cpp_helper_0xAF5570(x21);
            L_1D864A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D864DC;
            L_1D864DC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D86510;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1D86448;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x20 = x0;
            L_1D86510:
            x19 = 0;
            goto L_1D8651C;
            L_1D8651C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D86534;
            _Unwind_Resume(x20);
            L_1D86534:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D8C924 Offset: 0x1D8C924
        private void WriteAutoFireComponents(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DF3) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D8CA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAutoFireComponents>b__89_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF3) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D8CA14:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D8CA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D8CA38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x120) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x120);
                goto L_1D8CAA4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D8CA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D8CA5C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8CCB4;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAutoFireComponents>b__89_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x120), x0);
            x21 = x0;
            L_1D8CAA4:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
                goto L_1D8CCB4;
            }
            if (writer == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
                goto L_1D8CCB4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<int>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<int>.MoveNext()));
            L_1D8CB40:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D8CC4C;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D8CB60;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D8CB64;
            L_1D8CB60:
            x1 = -1;
            L_1D8CB64:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D8CC98;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D8CC9C;
            }
            if (MEM64(MEM64(x20 + 0x80) + 0x78) == 0) {
                x0 = t6;
                goto L_1D8CCA0;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(MEM64(x20 + 0x80) + 0x78) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t7;
                goto L_1D8CCA4;
            }
            if (MEM64(MEM64(x20 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x20 + 0x80) + 0x78);
                goto L_1D8CCA8;
            }
            t8 = System.Collections.Generic.List<int>.GetEnumerator(MEM64(MEM64(x20 + 0x80) + 0x78));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_1D8CBD0:
            t9 = System.Collections.Generic.List.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D8CBFC;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, local_18, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t10;
            goto L_1D8CBD0;
            L_1D8CBFC:
            System.Collections.Generic.List.Enumerator<int>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1D8CCAC;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_1D8CB40;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_1D8CB40;
            }
            goto L_1D8CC4C;
            L_1D8CC4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D8CC58:
            return;
            L_1D8CC98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8CC9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8CCA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8CCA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8CCA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8CCAC:
            il2cpp_helper_0xAF5570(x21);
            L_1D8CCB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8CCEC;
            L_1D8CCEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D8CD20;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1D8CC58;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x20 = x0;
            L_1D8CD20:
            x19 = 0;
            goto L_1D8CD2C;
            L_1D8CD2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D8CD44;
            _Unwind_Resume(x20);
            L_1D8CD44:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D85EA4 Offset: 0x1D85EA4
        private void WriteCloakedUnits(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DF4) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D85F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteCloakedUnits>b__90_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF4) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D85F50:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D85F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D85F6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x128) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x128);
                goto L_1D85FD8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D85F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D85F90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D860A8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteCloakedUnits>b__90_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x128) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x128), x0);
            x21 = x0;
            L_1D85FD8:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D860A8;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D860A8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D8604C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D86088;
            }
            if (0 == 0) goto L_1D8606C;
            x1 = *(0x10);
            goto L_1D86070;
            L_1D8606C:
            x1 = -1;
            L_1D86070:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t6;
            goto L_1D8604C;
            L_1D86088:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D86094:
            return;
            L_1D860A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D860B0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D860E4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D86094;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1D860E4:
            x19 = 0;
            goto L_1D860F0;
            L_1D860F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D86108;
            _Unwind_Resume(x20);
            L_1D86108:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D85BCC Offset: 0x1D85BCC
        private void WriteUnitCapacitorCharges(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DF5) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D85C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitCapacitorCharges>b__91_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D85C88:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D85CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D85CA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x130) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x130);
                goto L_1D85D14;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D85CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D85CCC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D85E2C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteUnitCapacitorCharges>b__91_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x130) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x130), x0);
            x21 = x0;
            L_1D85D14:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D85E2C;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D85E2C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x23 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_1D85D90:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D85E00;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D85DB0;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D85DB4;
            L_1D85DB0:
            x1 = -1;
            L_1D85DB4:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D85E24;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t6;
                goto L_1D85E28;
            }
            local_28 = MEM64(MEM64(x20 + 0x80) + 0x60);
            System.Nullable<float>.get_Value((sp + 0x28));
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D85D90;
            L_1D85E00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D85E0C:
            return;
            L_1D85E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D85E40;
            L_1D85E40:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D85E74;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D85E0C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D85E74:
            x20 = 0;
            goto L_1D85E80;
            L_1D85E80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D85E98;
            _Unwind_Resume(x19);
            L_1D85E98:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D856F4 Offset: 0x1D856F4
        private void WriteModdedComponents(BinaryWriter writer, List<ModelUnit> units)
        {
            if ((*(0x3B09DF6) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D857FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelComponentUnitModDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.SelectMany<ModelUnit, ModelComponentUnitModDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, IEnumerable<ModelComponentUnitModDataItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteModdedComponents>b__92_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteModdedComponents>b__92_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF6) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D857FC:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D85820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D85820:
            if (MEM64(MEM64(x0 + 0xB8) + 0x138) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x138);
                goto L_1D8588C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D85844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D85844:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D85B38;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteModdedComponents>b__92_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x138) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x138), x0);
            x21 = x0;
            L_1D8588C:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_1D858D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_1D858D0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x140) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x140);
                goto L_1D85940;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, IEnumerable<ModelComponentUnitModDataItem>>));
                goto L_1D858F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ModelUnit, IEnumerable<ModelComponentUnitModDataItem>>));
            x8 = MEM64(x23);
            L_1D858F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D85B38;
            }
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteModdedComponents>b__92_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x140) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x140), x0);
            x21 = x0;
            L_1D85940:
            t3 = System.Linq.Enumerable.SelectMany<object, object>(x20, x21);
            t4 = System.Linq.Enumerable.Count<object>(t3);
            if (writer == 0) {
                x0 = t4;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelComponentUnitModDataItem>()));
                goto L_1D85B38;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t4, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t5;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelComponentUnitModDataItem>()));
                goto L_1D85B38;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitModDataItem>.MoveNext()));
            L_1D859D8:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1D85AD8;
            }
            if (x20 == 0) {
                x0 = t7;
                goto L_1D85B20;
            }
            if (MEM64(x20 + 0x80) == 0) {
                x0 = t7;
                goto L_1D85B24;
            }
            if (MEM64(MEM64(x20 + 0x80) + 0x58) == 0) {
                x0 = t7;
                goto L_1D85B28;
            }
            if (MEM64(MEM64(MEM64(x20 + 0x80) + 0x58) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x80) + 0x58) + 0x10);
                goto L_1D85B2C;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x20 + 0x80) + 0x58) + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_1D85A24:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D85A88;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x20 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t10;
                goto L_1D85AA0;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x21 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x21 + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t12;
            goto L_1D85A24;
            L_1D85A88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1D859D8;
            }
            x21 = 0;
            goto L_1D85B30;
            L_1D85AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D85B20;
            L_1D85AD8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D85AE4:
            return;
            L_1D85B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D85B30:
            il2cpp_helper_0xAF5570(x21);
            L_1D85B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D85B64;
            L_1D85B64:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D85B9C;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t13) == 0) goto L_1D85AE4;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_1D85B9C:
            x19 = 0;
            goto L_1D85BA8;
            L_1D85BA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D85BC0;
            _Unwind_Resume(x20);
            L_1D85BC0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D84BE4 Offset: 0x1D84BE4
        private void WriteAllComponentUnits(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DF7) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = this;
                x21 = units;
                x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D84C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllComponentUnits>b__93_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DF7) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D84C98:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1D84CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1D84CB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x148) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x148);
                goto L_1D84D20;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D84CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D84CD8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D84E00;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllComponentUnits>b__93_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x148) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x148), x0);
            x22 = x0;
            L_1D84D20:
            t1 = System.Linq.Enumerable.Where<object>(units, x22);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D84E00;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D84E00;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D84D94:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D84DD8;
            }
            if (t2 == 0) {
                x0 = t5;
                goto L_1D84DFC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteComponentUnitData(this, writer, MEM64(t2 + 0x80));
            goto L_1D84D94;
            L_1D84DD8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D84DE4:
            return;
            L_1D84DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D84E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D84E10;
            L_1D84E10:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D84E44;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D84DE4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D84E44:
            x20 = 0;
            goto L_1D84E50;
            L_1D84E50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D84E68;
            _Unwind_Resume(x19);
            L_1D84E68:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D95518 Offset: 0x1D95518
        private void WriteComponentUnitData(BinaryWriter writer, ModelComponentUnitData componentUnitData)
        {
            if ((*(0x3B09DF8) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = componentUnitData;
                x20 = componentUnitData;
                x21 = 0x3b09000;
                goto L_1D9557C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.get_Count()));
            *(0x3B09DF8) = 1;
            x21 = 0x3b09000;
            L_1D9557C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (componentUnitData == 0) goto L_1D95678;
            if (writer == 0) goto L_1D95678;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(componentUnitData + 0xB8), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM32(componentUnitData + 0xB8) != 1) goto L_1D955BC;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(componentUnitData + 0x20));
            L_1D955BC:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(componentUnitData + 0x48) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(componentUnitData + 0x48) == 0) goto L_1D955E8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteComponentUnitFactoryData(t2, writer, MEM64(componentUnitData + 0x48));
            L_1D955E8:
            if (MEM64(componentUnitData + 0xC8) == 0) goto L_1D955F8;
            x1 = MEM32(MEM64(componentUnitData + 0xC8) + 0x18);
            goto L_1D955FC;
            L_1D955F8:
            x1 = 0;
            L_1D955FC:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(componentUnitData + 0xC8) == 0) goto L_1D95668;
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(componentUnitData + 0xC8));
            x0 = t4;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentBayUpgrade>.Dispose()));
            L_1D9563C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D9565C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteComponentBayUpgrade(t5, writer, 0);
            goto L_1D9563C;
            L_1D9565C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D95668:
            return;
            L_1D95678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D95680:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D956B4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D95668;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1D956B4:
            x19 = 0;
            goto L_1D956C0;
            L_1D956C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D956D8;
            _Unwind_Resume(x20);
            L_1D956D8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9589C Offset: 0x1D9589C
        private void WriteComponentBayUpgrade(BinaryWriter writer, ModelComponentBayUpgrade componentBayUpgrade)
        {
            if (componentBayUpgrade == 0) {
                x0 = this;
                x1 = writer;
                x2 = componentBayUpgrade;
                goto L_1D95934;
            }
            if (writer == 0) goto L_1D95934;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(componentBayUpgrade + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(componentBayUpgrade + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(componentBayUpgrade + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D95934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D956E4 Offset: 0x1D956E4
        private void WriteComponentUnitFactoryData(BinaryWriter writer, ModelComponentUnitFactoryData factoryData)
        {
            if ((*(0x3B09DF9) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = factoryData;
                x20 = factoryData;
                goto L_1D9574C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitFactoryItemData>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitFactoryItemData>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitFactoryItemData>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.get_Count()));
            *(0x3B09DF9) = 1;
            L_1D9574C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (factoryData == 0) goto L_1D95818;
            if (MEM64(factoryData + 0x10) == 0) goto L_1D95818;
            if (writer == 0) goto L_1D95818;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factoryData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factoryData + 0x10) == 0) {
                x0 = MEM64(factoryData + 0x10);
                goto L_1D95818;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factoryData + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitFactoryItemData>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelComponentUnitFactoryItemData>.MoveNext()));
            L_1D957A8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D957F4;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1D95814;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x22 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            goto L_1D957A8;
            L_1D957F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D95800:
            return;
            L_1D95814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D95818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D95828;
            L_1D95828:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D95864;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D95800;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1D95864:
            x20 = 0;
            goto L_1D95870;
            L_1D95870:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D95890;
            _Unwind_Resume(x19);
            L_1D95890:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D84948 Offset: 0x1D84948
        private void WriteNamedUnits(BinaryWriter writer, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09DFA) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = units;
                x20 = units;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D849F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteNamedUnits>b__97_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DFA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D849F4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D84A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D84A10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x150) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x150);
                goto L_1D84A7C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_1D84A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelUnit, bool>));
            L_1D84A34:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D84B6C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteNamedUnits>b__97_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x150) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x150), x0);
            x21 = x0;
            L_1D84A7C:
            t1 = System.Linq.Enumerable.Where<object>(units, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D84B6C;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D84B6C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1D84AF0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D84B48;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D84B10;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D84B14;
            L_1D84B10:
            x1 = -1;
            L_1D84B14:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D84B68;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(x20 + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(x20 + 0x78));
            goto L_1D84AF0;
            L_1D84B48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D84B54:
            return;
            L_1D84B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D84B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D84B80;
            L_1D84B80:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D84BB4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D84B54;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D84BB4:
            x20 = 0;
            goto L_1D84BC0;
            L_1D84BC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D84BD8;
            _Unwind_Resume(x19);
            L_1D84BD8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D84318 Offset: 0x1D84318
        private void WriteUnits(BinaryWriter writer, IList<ModelUnit> units)
        {
            if ((*(0x3B09DFB) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = units;
                x2 = units;
                x20 = writer;
                x21 = this;
                x22 = 0x3b09000;
                goto L_1D84384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DFB) = 1;
            x22 = 0x3b09000;
            L_1D84384:
            if (units == 0) goto L_1D845C4;
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelUnit>);
                goto L_1D843C0;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelUnit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1D843A8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D843D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D843A8;
            }
            L_1D843C0:
            il2cpp_helper_0xB00148(units);
            goto L_1D843DC;
            L_1D843D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D843DC:
            t1 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D845C4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
                goto L_1D8443C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelUnit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1D84424:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8444C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D84424;
            }
            L_1D8443C:
            il2cpp_helper_0xB00148(units);
            goto L_1D84458;
            L_1D8444C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D84458:
            t3 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D845C8;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelUnit>));
            L_1D84484:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D844B4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8449C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D844C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8449C;
            }
            L_1D844B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D844D0;
            L_1D844C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D844D0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D8454C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D84510;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D844F8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D84520;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D844F8;
            }
            L_1D84510:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8452C;
            L_1D84520:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8452C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnit(this, writer, t5);
            goto L_1D84484;
            L_1D8454C:
            x20 = 0;
            L_1D84550:
            if (x19 == 0) goto L_1D845AC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D84584;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D8456C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D84594;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D8456C;
            }
            L_1D84584:
            il2cpp_helper_0xB00148(x19);
            goto L_1D845A0;
            L_1D84594:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D845A0:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D845AC:
            if (x20 != 0) goto L_1D845CC;
            return;
            L_1D845C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D845C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D845CC:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D845E0;
            L_1D845E0:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D84600;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D84550;
            L_1D84600:
            if (x19 == 0) {
                x20 = 0;
                goto L_1D84660;
            }
            x20 = 0;
            L_1D84608:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D84638;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D84620:
            if (MEM64(x10 - 0x8) == x1) goto L_1D84648;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D84620;
            }
            L_1D84638:
            il2cpp_helper_0xB00148(x19);
            goto L_1D84654;
            L_1D84648:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D84654:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D84660:
            if (x20 != 0) goto L_1D8466C;
            _Unwind_Resume(x21);
            L_1D8466C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1D84608;
            }
            x21 = x0;
            goto L_1D84660;
        }

        // RVA: 0x1D95938 Offset: 0x1D95938
        private void WriteUnit(BinaryWriter writer, ModelUnit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = writer;
                x2 = unit;
                goto L_1D95B08;
            }
            if (writer == 0) goto L_1D95B08;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(unit + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(unit + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(unit + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(unit + 0x20) == 0) {
                x19 = writer;
                x20 = unit;
                goto L_1D959A8;
            }
            x1 = MEM32(MEM64(unit + 0x20) + 0x10);
            goto L_1D959AC;
            L_1D959A8:
            x1 = -1;
            L_1D959AC:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            if (MEM64(unit + 0x40) == 0) goto L_1D959F0;
            x1 = MEM32(MEM64(unit + 0x40) + 0x10);
            goto L_1D959F4;
            L_1D959F0:
            x1 = -1;
            L_1D959F4:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(unit + 0x48) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(unit + 0x48) == 0) goto L_1D95A34;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitCargoData(t6, writer, MEM64(unit + 0x48));
            L_1D95A34:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(unit + 0x50) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(unit + 0x50) == 0) goto L_1D95A60;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitDebrisData(t7, writer, MEM64(unit + 0x50));
            L_1D95A60:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(unit + 0x68) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(unit + 0x68) == 0) goto L_1D95A8C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriterUnitAsteroidData(t8, writer, MEM64(unit + 0x68));
            L_1D95A8C:
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(unit + 0x58) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(unit + 0x58) == 0) {
                x2 = MEM64(unit + 0x58);
                goto L_1D95AB8;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteShipTrader(t9, writer, MEM64(unit + 0x58));
            L_1D95AB8:
            t10 = Pixelfactor.IP.SavedGames.V2.Model.Helpers.UnitHelper.IsProjectile(MEM32(unit + 0x18));
            if ((t10 & 1) == 0) goto L_1D95AFC;
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(unit + 0x60) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(unit + 0x60) == 0) goto L_1D95AFC;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteUnitProjectileData(t11, writer, MEM64(unit + 0x60)); // tail call
            return;
            L_1D95AFC:
            return;
            L_1D95B08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D95DF0 Offset: 0x1D95DF0
        private void WriteUnitProjectileData(BinaryWriter writer, ModelUnitProjectileData projectileData)
        {
            if (projectileData == 0) {
                x0 = this;
                x1 = writer;
                x2 = projectileData;
                goto L_1D95E40;
            }
            if (MEM64(projectileData + 0x10) == 0) {
                x19 = writer;
                x20 = projectileData;
                goto L_1D95E38;
            }
            if (writer == 0) {
                x1 = MEM32(MEM64(projectileData + 0x10) + 0x10);
                goto L_1D95E40;
            }
            x1 = MEM32(MEM64(projectileData + 0x10) + 0x10);
            L_1D95E14:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(projectileData + 0x18) == 0) goto L_1D95E44;
            x1 = MEM32(MEM64(projectileData + 0x18) + 0x10);
            goto L_1D95E48;
            L_1D95E38:
            if (writer != 0) {
                x1 = -1;
                goto L_1D95E14;
            }
            x1 = -1;
            L_1D95E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D95E44:
            x1 = -1;
            L_1D95E48:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteDamageType(writer, MEM64(projectileData + 0x30)); // tail call
            return;
        }

        // RVA: 0x1D95C38 Offset: 0x1D95C38
        private void WriteShipTrader(BinaryWriter writer, ModelUnitShipTraderData shipTraderData)
        {
            if ((*(0x3B09DFC) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = shipTraderData;
                x20 = shipTraderData;
                goto L_1D95CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.get_Count()));
            *(0x3B09DFC) = 1;
            L_1D95CA0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (shipTraderData == 0) goto L_1D95D6C;
            if (MEM64(shipTraderData + 0x10) == 0) goto L_1D95D6C;
            if (writer == 0) goto L_1D95D6C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(shipTraderData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(shipTraderData + 0x10) == 0) {
                x0 = MEM64(shipTraderData + 0x10);
                goto L_1D95D6C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(shipTraderData + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitShipTraderItem>.MoveNext()));
            L_1D95CFC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D95D48;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1D95D68;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x22 + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t5;
            goto L_1D95CFC;
            L_1D95D48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D95D54:
            return;
            L_1D95D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D95D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D95D7C;
            L_1D95D7C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D95DB8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1D95D54;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1D95DB8:
            x20 = 0;
            goto L_1D95DC4;
            L_1D95DC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D95DE4;
            _Unwind_Resume(x19);
            L_1D95DE4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D95B8C Offset: 0x1D95B8C
        private void WriteUnitDebrisData(BinaryWriter writer, ModelUnitDebrisData debrisData)
        {
            if (debrisData == 0) {
                x0 = this;
                x1 = writer;
                x2 = debrisData;
                goto L_1D95C08;
            }
            if (writer == 0) goto L_1D95C08;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(debrisData + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(debrisData + 0x14), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D95C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D95C0C Offset: 0x1D95C0C
        private void WriterUnitAsteroidData(BinaryWriter writer, ModelUnitAsteroidData asteroidData)
        {
            if (asteroidData == 0) {
                x0 = this;
                x1 = writer;
                x2 = asteroidData;
                goto L_1D95C34;
            }
            if (writer == 0) {
                x0 = writer;
                goto L_1D95C34;
            }
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D95C34:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D95B0C Offset: 0x1D95B0C
        private void WriteUnitCargoData(BinaryWriter writer, ModelUnitCargoData unitCargoData)
        {
            if (unitCargoData == 0) {
                x0 = this;
                x1 = writer;
                x2 = unitCargoData;
                goto L_1D95B88;
            }
            if (writer == 0) goto L_1D95B88;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(unitCargoData + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(unitCargoData + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(unitCargoData + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x248); // indirect jump / switch
            L_1D95B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D829E0 Offset: 0x1D829E0
        private void WriteFactions(BinaryWriter writer, IList<ModelFaction> factions)
        {
            if ((*(0x3B09DFD) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = factions;
                x2 = factions;
                x20 = writer;
                x21 = this;
                x22 = 0x3b09000;
                goto L_1D82A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09DFD) = 1;
            x22 = 0x3b09000;
            L_1D82A4C:
            if (factions == 0) goto L_1D82C8C;
            if (MEM16(MEM64(factions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelFaction>);
                goto L_1D82A88;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelFaction>);
            x10 = (MEM64(MEM64(factions) + 0xB0) + 8);
            x8 = MEM64(factions);
            x9 = MEM16(MEM64(factions) + 0x12A);
            L_1D82A70:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82A98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82A70;
            }
            L_1D82A88:
            il2cpp_helper_0xB00148(factions);
            goto L_1D82AA4;
            L_1D82A98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82AA4:
            t1 = INDIRECT_CALL(MEM64(x0))(factions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D82C8C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(factions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
                goto L_1D82B04;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
            x10 = (MEM64(MEM64(factions) + 0xB0) + 8);
            x8 = MEM64(factions);
            x9 = MEM16(MEM64(factions) + 0x12A);
            L_1D82AEC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82B14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82AEC;
            }
            L_1D82B04:
            il2cpp_helper_0xB00148(factions);
            goto L_1D82B20;
            L_1D82B14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82B20:
            t3 = INDIRECT_CALL(MEM64(x0))(factions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D82C90;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            L_1D82B4C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D82B7C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D82B64:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82B8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82B64;
            }
            L_1D82B7C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D82B98;
            L_1D82B8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82B98:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D82C14;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D82BD8;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D82BC0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82BE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82BC0;
            }
            L_1D82BD8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D82BF4;
            L_1D82BE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82BF4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFaction(this, writer, t5);
            goto L_1D82B4C;
            L_1D82C14:
            x20 = 0;
            L_1D82C18:
            if (x19 == 0) goto L_1D82C74;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D82C4C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D82C34:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82C5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82C34;
            }
            L_1D82C4C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D82C68;
            L_1D82C5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82C68:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D82C74:
            if (x20 != 0) goto L_1D82C94;
            return;
            L_1D82C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D82C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D82C94:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D82CA8;
            L_1D82CA8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D82CC8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D82C18;
            L_1D82CC8:
            if (x19 == 0) {
                x20 = 0;
                goto L_1D82D28;
            }
            x20 = 0;
            L_1D82CD0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D82D00;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D82CE8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82D10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82CE8;
            }
            L_1D82D00:
            il2cpp_helper_0xB00148(x19);
            goto L_1D82D1C;
            L_1D82D10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82D1C:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D82D28:
            if (x20 != 0) goto L_1D82D34;
            _Unwind_Resume(x21);
            L_1D82D34:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1D82CD0;
            }
            x21 = x0;
            goto L_1D82D28;
        }

        // RVA: 0x1D82D4C Offset: 0x1D82D4C
        private void WriteFactionAvatarProfiles(BinaryWriter writer, IList<ModelFaction> factions)
        {
            if ((*(0x3B09DFE) & 1) != 0) {
                x1 = writer;
                x19 = factions;
                x2 = factions;
                x20 = writer;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D82E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<byte>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<byte>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<byte>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionAvatarProfiles>b__106_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09DFE) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D82E34:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D82E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D82E50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x158) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x158);
                goto L_1D82EBC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D82E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D82E74:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D831EC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionAvatarProfiles>b__106_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x158) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x158), x0);
            x21 = x0;
            L_1D82EBC:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (writer == 0) {
                x0 = t2;
                x19 = t1;
                goto L_1D831EC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t2, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t3;
                x19 = t1;
                goto L_1D831EC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
                x19 = t1;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFaction>()));
                goto L_1D82F40;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFaction>()));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1D82F28:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82F50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82F28;
            }
            L_1D82F40:
            il2cpp_helper_0xB00148(x19);
            goto L_1D82F5C;
            L_1D82F50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82F5C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1D831F0;
            }
            x0 = t4;
            x19 = t4;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<byte>.Dispose()));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            x27 = &slot(methodof(System.Collections.Generic.List<byte>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<byte>.MoveNext()));
            L_1D82FA0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1D82FD0;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D82FB8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D82FE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D82FB8;
            }
            L_1D82FD0:
            il2cpp_helper_0xB00148(x19);
            goto L_1D82FEC;
            L_1D82FE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D82FEC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D83134;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D8302C;
            }
            x0 = t5;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D83014:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8303C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D83014;
            }
            L_1D8302C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D83048;
            L_1D8303C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D83048:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x21 = t6;
                goto L_1D83064;
            }
            x1 = MEM32(t6 + 0x10);
            x21 = t6;
            goto L_1D83068;
            L_1D83064:
            x1 = -1;
            L_1D83068:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_1D831D8;
            }
            if (MEM64(x21 + 0x100) == 0) {
                x0 = t7;
                goto L_1D831DC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1E8))(writer, MEM32(MEM64(x21 + 0x100) + 0x18), MEM64(MEM64(writer) + 0x1F0), x3, x4, x5, x6, x7);
            if (MEM64(x21 + 0x100) == 0) {
                x0 = MEM64(x21 + 0x100);
                goto L_1D831E0;
            }
            t9 = System.Collections.Generic.List<byte>.GetEnumerator(MEM64(x21 + 0x100));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            L_1D830C0:
            t10 = System.Collections.Generic.List.Enumerator<byte>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D830E8;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1E8))(writer, local_18, MEM64(MEM64(writer) + 0x1F0), x3, x4, x5, x6, x7);
            x0 = t11;
            goto L_1D830C0;
            L_1D830E8:
            System.Collections.Generic.List.Enumerator<byte>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 3;
                x22 = 0;
                goto L_1D831E4;
            }
            if (3 == 0) {
                x22 = 0;
                goto L_1D82FA0;
            }
            if (3 == 3) {
                x22 = 0;
                goto L_1D82FA0;
            }
            goto L_1D83134;
            L_1D83134:
            x21 = 0;
            L_1D83138:
            if (x19 == 0) goto L_1D83194;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8316C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D83154:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8317C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D83154;
            }
            L_1D8316C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D83188;
            L_1D8317C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D83188:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D83194:
            if (x21 != 0) goto L_1D831F4;
            return;
            L_1D831D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D831DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D831E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D831E4:
            il2cpp_helper_0xAF5570(x22);
            L_1D831EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D831F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D831F4:
            il2cpp_helper_0xAF5570(x21);
            goto L_1D83230;
            L_1D83230:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D83254;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x21 = MEM64(t13);
            goto L_1D83138;
            L_1D83254:
            if (x19 == 0) {
                x21 = 0;
                goto L_1D832B4;
            }
            x21 = 0;
            L_1D8325C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D8328C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D83274:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8329C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D83274;
            }
            L_1D8328C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D832A8;
            L_1D8329C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D832A8:
            t15 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D832B4:
            if (x21 != 0) goto L_1D832C0;
            _Unwind_Resume(x20);
            L_1D832C0:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1D8325C;
            }
            x20 = x0;
            goto L_1D832B4;
        }

        // RVA: 0x1D8287C Offset: 0x1D8287C
        private void WriteSectors(BinaryWriter writer, List<ModelSector> sectors)
        {
            if ((*(0x3B09DFF) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = sectors;
                x20 = sectors;
                x21 = 0x3b09000;
                goto L_1D828E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.get_Count()));
            *(0x3B09DFF) = 1;
            x21 = 0x3b09000;
            L_1D828E4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sectors == 0) goto L_1D82974;
            if (writer == 0) goto L_1D82974;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(sectors + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.GetEnumerator(sectors);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            L_1D82934:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D82954;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteSector(t3, writer, 0);
            goto L_1D82934;
            L_1D82954:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D82960:
            return;
            L_1D82974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D8297C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D829B0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1D82960;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1D829B0:
            x19 = 0;
            goto L_1D829BC;
            L_1D829BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D829D4;
            _Unwind_Resume(x20);
            L_1D829D4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D832D8 Offset: 0x1D832D8
        private void WritePatrolPaths(BinaryWriter writer, IList<ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B09E00) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = patrolPaths;
                x2 = patrolPaths;
                x20 = writer;
                x21 = 0x3b09000;
                goto L_1D83340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B09E00) = 1;
            x21 = 0x3b09000;
            L_1D83340:
            if (patrolPaths == 0) goto L_1D8357C;
            if (MEM16(MEM64(patrolPaths) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<ModelSectorPatrolPath>);
                goto L_1D8337C;
            }
            x1 = typeof(System.Collections.Generic.ICollection<ModelSectorPatrolPath>);
            x10 = (MEM64(MEM64(patrolPaths) + 0xB0) + 8);
            x8 = MEM64(patrolPaths);
            x9 = MEM16(MEM64(patrolPaths) + 0x12A);
            L_1D83364:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8338C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D83364;
            }
            L_1D8337C:
            il2cpp_helper_0xB00148(patrolPaths);
            goto L_1D83398;
            L_1D8338C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D83398:
            t1 = INDIRECT_CALL(MEM64(x0))(patrolPaths, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D8357C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM16(MEM64(patrolPaths) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelSectorPatrolPath>);
                goto L_1D833F8;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelSectorPatrolPath>);
            x10 = (MEM64(MEM64(patrolPaths) + 0xB0) + 8);
            x8 = MEM64(patrolPaths);
            x9 = MEM16(MEM64(patrolPaths) + 0x12A);
            L_1D833E0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D83408;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D833E0;
            }
            L_1D833F8:
            il2cpp_helper_0xB00148(patrolPaths);
            goto L_1D83414;
            L_1D83408:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D83414:
            t3 = INDIRECT_CALL(MEM64(x0))(patrolPaths, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1D83580;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelSectorPatrolPath>));
            L_1D83440:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D83470;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D83458:
            if (MEM64(x10 - 0x8) == x1) goto L_1D83480;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D83458;
            }
            L_1D83470:
            il2cpp_helper_0xB00148(x19);
            goto L_1D8348C;
            L_1D83480:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D8348C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D83504;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D834CC;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D834B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D834DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D834B4;
            }
            L_1D834CC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D834E8;
            L_1D834DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D834E8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WritePatrolPath(t5, writer, t5);
            goto L_1D83440;
            L_1D83504:
            x20 = 0;
            L_1D83508:
            if (x19 == 0) goto L_1D83564;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D8353C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D83524:
            if (MEM64(x10 - 0x8) == x1) goto L_1D8354C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D83524;
            }
            L_1D8353C:
            il2cpp_helper_0xB00148(x19);
            goto L_1D83558;
            L_1D8354C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D83558:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D83564:
            if (x20 != 0) goto L_1D83584;
            return;
            L_1D8357C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D83580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D83584:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D83598;
            L_1D83598:
            if (x1 != 1) goto L_1D835B0;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1D83508;
            L_1D835B0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D83614;
            }
            x20 = 0;
            L_1D835BC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D835EC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D835D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D835FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D835D4;
            }
            L_1D835EC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D83608;
            L_1D835FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D83608:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D83614:
            if (x20 != 0) goto L_1D83620;
            _Unwind_Resume(x0);
            L_1D83620:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D835BC;
            goto L_1D83614;
        }

        // RVA: 0x1D83638 Offset: 0x1D83638
        private void WriteAllFactionRelations(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09E01) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = this;
                x21 = factions;
                x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D836EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionRelations>b__109_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09E01) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D836EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1D83708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1D83708:
            if (MEM64(MEM64(x0 + 0xB8) + 0x160) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x160);
                goto L_1D83774;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D8372C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D8372C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D83860;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionRelations>b__109_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x160) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x160), x0);
            x22 = x0;
            L_1D83774:
            t1 = System.Linq.Enumerable.Where<object>(factions, x22);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D83860;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_1D83860;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            L_1D837E8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D83838;
            }
            if (t2 == 0) {
                x21 = t2;
                goto L_1D83808;
            }
            x1 = MEM32(t2 + 0x10);
            x21 = t2;
            goto L_1D8380C;
            L_1D83808:
            x1 = -1;
            L_1D8380C:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t6;
                goto L_1D8385C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionRelationData(this, writer, MEM64(x21 + 0xC0));
            goto L_1D837E8;
            L_1D83838:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D83844:
            return;
            L_1D8385C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D83860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D83870;
            L_1D83870:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D838A4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) == 0) goto L_1D83844;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1D838A4:
            x20 = 0;
            goto L_1D838B0;
            L_1D838B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D838C8;
            _Unwind_Resume(x19);
            L_1D838C8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D838D4 Offset: 0x1D838D4
        private void WriteFactionRecentDamageReceived(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09E02) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D839C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionRecentDamageReceived>b__110_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09E02) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D839C4:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D839E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D839E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x168) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x168);
                goto L_1D83A54;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D83A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D83A0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D83C8C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionRecentDamageReceived>b__110_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x168) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x168), x0);
            x21 = x0;
            L_1D83A54:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
                goto L_1D83C8C;
            }
            if (writer == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFaction>()));
                goto L_1D83C8C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRecentDamageItem>.MoveNext()));
            L_1D83AF0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D83C2C;
            }
            if (t2 == 0) {
                x20 = t2;
                goto L_1D83B10;
            }
            x1 = MEM32(t2 + 0x10);
            x20 = t2;
            goto L_1D83B14;
            L_1D83B10:
            x1 = -1;
            L_1D83B14:
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D83C78;
            }
            if (MEM64(x20 + 0xC8) == 0) {
                x0 = t6;
                goto L_1D83C7C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(x20 + 0xC8) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0xC8) == 0) {
                x0 = MEM64(x20 + 0xC8);
                goto L_1D83C80;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0xC8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            L_1D83B70:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D83BCC;
            }
            if (x20 == 0) {
                x0 = t9;
                goto L_1D83BF4;
            }
            if (MEM64(x20 + 0x10) == 0) goto L_1D83B98;
            x1 = MEM32(MEM64(x20 + 0x10) + 0x10);
            goto L_1D83B9C;
            L_1D83B98:
            x1 = -1;
            L_1D83B9C:
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            x0 = t11;
            goto L_1D83B70;
            L_1D83BCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1D83C84;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_1D83AF0;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_1D83AF0;
            }
            goto L_1D83C2C;
            L_1D83BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D83C78;
            L_1D83C2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D83C38:
            return;
            L_1D83C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D83C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D83C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D83C84:
            il2cpp_helper_0xAF5570(x21);
            L_1D83C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D83CBC;
            L_1D83CBC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D83CF0;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1D83C38;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_1D83CF0:
            x19 = 0;
            goto L_1D83CFC;
            L_1D83CFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D83D14;
            _Unwind_Resume(x20);
            L_1D83D14:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9662C Offset: 0x1D9662C
        private void WriteFactionRelationData(BinaryWriter writer, ModelFactionRelationData relationData)
        {
            if ((*(0x3B09E03) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = relationData;
                x20 = relationData;
                x21 = 0x3b09000;
                goto L_1D96690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.get_Count()));
            *(0x3B09E03) = 1;
            x21 = 0x3b09000;
            L_1D96690:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (relationData == 0) goto L_1D96728;
            if (MEM64(relationData + 0x10) == 0) goto L_1D96728;
            if (writer == 0) goto L_1D96728;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(relationData + 0x10) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(relationData + 0x10) == 0) {
                x0 = MEM64(relationData + 0x10);
                goto L_1D96728;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(relationData + 0x10));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionRelationDataItem>.Dispose()));
            L_1D966EC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D9670C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionRelationDataItem(t3, writer, 0);
            goto L_1D966EC;
            L_1D9670C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D96718:
            return;
            L_1D96728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D96730:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D96764;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1D96718;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1D96764:
            x19 = 0;
            goto L_1D96770;
            L_1D96770:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D96788;
            _Unwind_Resume(x20);
            L_1D96788:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D96794 Offset: 0x1D96794
        private void WriteFactionRelationDataItem(BinaryWriter writer, ModelFactionRelationDataItem relation)
        {
            if (relation == 0) {
                x0 = this;
                x1 = writer;
                x2 = relation;
                goto L_1D96834;
            }
            if (MEM64(relation + 0x10) == 0) {
                x19 = writer;
                x20 = relation;
                goto L_1D9682C;
            }
            if (writer == 0) {
                x1 = MEM32(MEM64(relation + 0x10) + 0x10);
                goto L_1D96834;
            }
            x1 = MEM32(MEM64(relation + 0x10) + 0x10);
            L_1D967B8:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(relation + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(relation + 0x19), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(relation + 0x1C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x248); // indirect jump / switch
            L_1D9682C:
            if (writer != 0) {
                x1 = -1;
                goto L_1D967B8;
            }
            x1 = -1;
            L_1D96834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D83D20 Offset: 0x1D83D20
        private void WriteAllFactionOpinions(BinaryWriter writer, IEnumerable<ModelFaction> factions)
        {
            if ((*(0x3B09E04) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = factions;
                x20 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D83E64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ModelFactionOpinionDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.SelectMany<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>, ModelFactionOpinionDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ModelFaction, <>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>, IEnumerable<ModelFactionOpinionDataItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, <>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionOpinions>b__113_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionOpinions>b__113_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionOpinions>b__113_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>.get_Faction()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>.get_Items()));
            *(0x3B09E04) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D83E64:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D83E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D83E88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x170) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x170);
                goto L_1D83EF4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1D83EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1D83EAC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D8428C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionOpinions>b__113_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x170) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x170), x0);
            x21 = x0;
            L_1D83EF4:
            t1 = System.Linq.Enumerable.Where<object>(factions, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1D83F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1D83F28:
            if (MEM64(MEM64(x8 + 0xB8) + 0x178) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x178);
                goto L_1D83F98;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ModelFaction, <>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>));
                goto L_1D83F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ModelFaction, <>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>));
            x8 = MEM64(x23);
            L_1D83F50:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D8428C;
            }
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionOpinions>b__113_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x178) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x178), x0);
            x21 = x0;
            L_1D83F98:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_1D83FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_1D83FDC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x180) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x180);
                goto L_1D8404C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>, IEnumerable<ModelFactionOpinionDataItem>>));
                goto L_1D84004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>, IEnumerable<ModelFactionOpinionDataItem>>));
            x8 = MEM64(x23);
            L_1D84004:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D8428C;
            }
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteAllFactionOpinions>b__113_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x180) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x180), x0);
            x21 = x0;
            L_1D8404C:
            t4 = System.Linq.Enumerable.SelectMany<object, object>(x20, x21);
            t5 = System.Linq.Enumerable.Count<object>(t4);
            if (writer == 0) {
                x0 = t5;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFactionOpinionDataItem>()));
                goto L_1D8428C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t5, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t6;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ModelFactionOpinionDataItem>()));
                goto L_1D8428C;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t7;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFactionOpinionDataItem>.MoveNext()));
            L_1D840E4:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1D84234;
            }
            if (x20 == 0) {
                x0 = t8;
                goto L_1D8427C;
            }
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1D84280;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            L_1D84120:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D841CC;
            }
            if (MEM64(x20 + 0x10) == 0) goto L_1D84144;
            x1 = MEM32(MEM64(x20 + 0x10) + 0x10);
            goto L_1D84148;
            L_1D84144:
            x1 = -1;
            L_1D84148:
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t11;
                goto L_1D841F4;
            }
            if (MEM64(x21 + 0x10) == 0) goto L_1D84170;
            x1 = MEM32(MEM64(x21 + 0x10) + 0x10);
            goto L_1D84174;
            L_1D84170:
            x1 = -1;
            L_1D84174:
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x288))(writer, (MEM64(x21 + 0x20) < 0 ? ((int)(MEM64(x21 + 0x20))) : ((int)(MEM64(x21 + 0x20)))), MEM64(MEM64(writer) + 0x290), x3, x4, x5, x6, x7);
            x0 = t14;
            goto L_1D84120;
            L_1D841CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1D84284;
            }
            if (5 == 5) {
                x21 = 0;
                goto L_1D840E4;
            }
            if (5 == 0) {
                x21 = 0;
                goto L_1D840E4;
            }
            goto L_1D84234;
            L_1D841F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D8427C;
            L_1D84234:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1D84240:
            return;
            L_1D8427C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D84280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D84284:
            il2cpp_helper_0xAF5570(x21);
            L_1D8428C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D842B0;
            L_1D842B0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D842E8;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t15) == 0) goto L_1D84240;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x20 = x0;
            L_1D842E8:
            x19 = 0;
            goto L_1D842F4;
            L_1D842F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1D8430C;
            _Unwind_Resume(x20);
            L_1D8430C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9630C Offset: 0x1D9630C
        private void WriteSector(BinaryWriter writer, ModelSector sector)
        {
            if (sector == 0) {
                x0 = this;
                x1 = writer;
                x2 = sector;
                goto L_1D96424;
            }
            if (writer == 0) goto L_1D96424;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(sector + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(sector + 0x18));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(sector + 0x30));
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(sector + 0x3C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D96424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D95EA0 Offset: 0x1D95EA0
        private void WriteFaction(BinaryWriter writer, ModelFaction faction)
        {
            if ((*(0x3B09E05) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = faction;
                x20 = faction;
                x21 = this;
                goto L_1D95F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.get_Count()));
            *(0x3B09E05) = 1;
            L_1D95F0C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (faction == 0) goto L_1D962A0;
            if (writer == 0) goto L_1D962A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0x30), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0x34), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(faction + 0x38));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(faction + 0x40));
            if (MEM64(faction + 0x18) == 0) goto L_1D95F8C;
            x1 = MEM32(MEM64(faction + 0x18) + 0x10);
            goto L_1D95F90;
            L_1D95F8C:
            x1 = -1;
            L_1D95F90:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteNullableVec3(writer, MEM64(faction + 0x20));
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0x48), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(faction + 0x50));
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(faction + 0x58), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0x5C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(faction + 0x74), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(faction + 0x75), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(faction + 0x76), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(faction + 0x7C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0x88), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(faction + 0x8C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x298))(writer, MEM64(faction + 0x98), MEM64(MEM64(writer) + 0x2A0), x3, x4, x5, x6, x7);
            t24 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0xF8), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t25 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(faction + 0xFC), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t26 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(faction + 0xA0) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(faction + 0xA0) == 0) goto L_1D961C8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionCustomSettings(t26, writer, MEM64(faction + 0xA0));
            L_1D961C8:
            t27 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (MEM64(faction + 0xA8) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(faction + 0xA8) == 0) {
                x0 = t27;
                x2 = MEM64(faction + 0xA8);
                goto L_1D961F8;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionStats(this, writer, MEM64(faction + 0xA8));
            L_1D961F8:
            if (MEM64(faction + 0xB0) == 0) goto L_1D962A0;
            t28 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(faction + 0xB0) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(faction + 0xB0) == 0) {
                x0 = MEM64(faction + 0xB0);
                goto L_1D962A0;
            }
            t29 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0xB0));
            x0 = t29;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            L_1D96244:
            t30 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_1D96280;
            }
            if (0 == 0) goto L_1D96264;
            x1 = *(0x10);
            goto L_1D96268;
            L_1D96264:
            x1 = -1;
            L_1D96268:
            t31 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t31;
            goto L_1D96244;
            L_1D96280:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D9628C:
            return;
            L_1D962A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D962A8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D962DC;
            }
            t32 = __cxa_begin_catch(x0);
            t33 = __cxa_end_catch(t32);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t32) == 0) goto L_1D9628C;
            il2cpp_helper_0xAF5570(MEM64(t32));
            x20 = x0;
            L_1D962DC:
            x19 = 0;
            goto L_1D962E8;
            L_1D962E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D96300;
            _Unwind_Resume(x20);
            L_1D96300:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D96838 Offset: 0x1D96838
        private void WriteFactionCustomSettings(BinaryWriter writer, ModelFactionCustomSettings settings)
        {
            if (settings == 0) {
                x0 = this;
                x1 = writer;
                x2 = settings;
                goto L_1D96A78;
            }
            if (writer == 0) goto L_1D96A78;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x11), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x10), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x12), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x13), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x14), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x2C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x30), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x34), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x3C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t19 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(settings + 0x48), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t20 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x50), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x54), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x4C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t23 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(settings + 0x58), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D96A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D96A7C Offset: 0x1D96A7C
        private void WriteFactionStats(BinaryWriter writer, ModelFactionStats factionStats)
        {
            if ((*(0x3B09E06) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = factionStats;
                x20 = factionStats;
                x21 = this;
                goto L_1D96AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<KeyValuePair<ModelUnitClass, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<ModelUnitClass, int>, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionStats>b__117_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionStats>b__117_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            *(0x3B09E06) = 1;
            L_1D96AEC:
            if (factionStats == 0) goto L_1D96C9C;
            if (writer == 0) goto L_1D96C9C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(factionStats + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c);
                x22 = MEM64(factionStats + 0x18);
                x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
                goto L_1D96B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            x0 = typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c);
            x22 = MEM64(factionStats + 0x18);
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            L_1D96B2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x188) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x188);
                x26 = &slot(typeof(System.Func<KeyValuePair<ModelUnitClass, int>, bool>));
                goto L_1D96B98;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x26 = &slot(typeof(System.Func<KeyValuePair<ModelUnitClass, int>, bool>));
                goto L_1D96B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x26 = &slot(typeof(System.Func<KeyValuePair<ModelUnitClass, int>, bool>));
            L_1D96B50:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1D96C9C;
            System.Func<KeyValuePair<Int32Enum, int>, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionStats>b__117_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x188) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x188), x0);
            x23 = x0;
            L_1D96B98:
            t2 = System.Linq.Enumerable.Where<KeyValuePair<Int32Enum, int>>(x22, x23);
            if (this == 0) {
                x0 = t2;
                goto L_1D96C9C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionStatsUnitCounts(t2, writer, t2);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x21 = MEM64(factionStats + 0x20);
                x24 = &slot(methodof(System.Linq.Enumerable.Where<KeyValuePair<ModelUnitClass, int>>()));
                goto L_1D96BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x21 = MEM64(factionStats + 0x20);
            x24 = &slot(methodof(System.Linq.Enumerable.Where<KeyValuePair<ModelUnitClass, int>>()));
            L_1D96BD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x190) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x190);
                goto L_1D96C3C;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1D96BF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_1D96BF4:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1D96C9C;
            System.Func<KeyValuePair<Int32Enum, int>, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c.<WriteFactionStats>b__117_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x190) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x190), x0);
            x22 = x0;
            L_1D96C3C:
            t3 = System.Linq.Enumerable.Where<KeyValuePair<Int32Enum, int>>(x21, x22);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.WriteFactionStatsUnitCounts(t3, writer, t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(factionStats + 0x28), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D96C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D96CA0 Offset: 0x1D96CA0
        private void WriteFactionStatsUnitCounts(BinaryWriter writer, IEnumerable<KeyValuePair<ModelUnitClass, int>> unitCountsByClass)
        {
            if ((*(0x3B09E07) & 1) != 0) {
                x19 = unitCountsByClass;
                x2 = unitCountsByClass;
                x20 = writer;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<KeyValuePair<ModelUnitClass, int>>()));
                goto L_1D96D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<KeyValuePair<ModelUnitClass, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<ModelUnitClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<ModelUnitClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<ModelUnitClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<ModelUnitClass, int>.get_Value()));
            *(0x3B09E07) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.Count<KeyValuePair<ModelUnitClass, int>>()));
            L_1D96D28:
            t1 = System.Linq.Enumerable.Count<KeyValuePair<Int32Enum, int>>(unitCountsByClass);
            if (writer == 0) {
                x0 = t1;
                goto L_1D96F38;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (unitCountsByClass == 0) {
                x0 = t2;
                goto L_1D96F38;
            }
            if (MEM16(MEM64(unitCountsByClass) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<ModelUnitClass, int>>);
                goto L_1D96D8C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<ModelUnitClass, int>>);
            x10 = (MEM64(MEM64(unitCountsByClass) + 0xB0) + 8);
            x8 = MEM64(unitCountsByClass);
            x9 = MEM16(MEM64(unitCountsByClass) + 0x12A);
            L_1D96D74:
            if (MEM64(x10 - 0x8) == x1) goto L_1D96D9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D96D74;
            }
            L_1D96D8C:
            il2cpp_helper_0xB00148(unitCountsByClass);
            goto L_1D96DA8;
            L_1D96D9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D96DA8:
            t3 = INDIRECT_CALL(MEM64(x0))(unitCountsByClass, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D96F3C;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<ModelUnitClass, int>>));
            L_1D96DD4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D96E04;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D96DEC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D96E14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D96DEC;
            }
            L_1D96E04:
            il2cpp_helper_0xB00148(x19);
            goto L_1D96E20;
            L_1D96E14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D96E20:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D96EC0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1D96E60;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D96E48:
            if (MEM64(x10 - 0x8) == x1) goto L_1D96E70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D96E48;
            }
            L_1D96E60:
            il2cpp_helper_0xB00148(x19);
            goto L_1D96E7C;
            L_1D96E70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D96E7C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t5, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, (t5 >> 32), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D96DD4;
            L_1D96EC0:
            x20 = 0;
            L_1D96EC4:
            if (x19 == 0) goto L_1D96F20;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D96EF8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D96EE0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D96F08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D96EE0;
            }
            L_1D96EF8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D96F14;
            L_1D96F08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D96F14:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D96F20:
            if (x20 != 0) goto L_1D96F40;
            return;
            L_1D96F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D96F3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D96F40:
            il2cpp_helper_0xAF5570(x20);
            goto L_1D96F58;
            L_1D96F58:
            if (x1 != 1) goto L_1D96F70;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1D96EC4;
            L_1D96F70:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1D96FD4;
            }
            x20 = 0;
            L_1D96F7C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D96FAC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D96F94:
            if (MEM64(x10 - 0x8) == x1) goto L_1D96FBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D96F94;
            }
            L_1D96FAC:
            il2cpp_helper_0xB00148(x19);
            goto L_1D96FC8;
            L_1D96FBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D96FC8:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D96FD4:
            if (x20 != 0) goto L_1D96FE0;
            _Unwind_Resume(x0);
            L_1D96FE0:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1D96F7C;
            goto L_1D96FD4;
        }

        // RVA: 0x1D96428 Offset: 0x1D96428
        private void WritePatrolPath(BinaryWriter writer, ModelSectorPatrolPath path)
        {
            if ((*(0x3B09E08) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = path;
                x20 = path;
                goto L_1D96490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.get_Count()));
            *(0x3B09E08) = 1;
            L_1D96490:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (path == 0) goto L_1D965A8;
            if (writer == 0) goto L_1D965A8;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(path + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(path + 0x18) == 0) goto L_1D964C8;
            x1 = MEM32(MEM64(path + 0x18) + 0x10);
            goto L_1D964CC;
            L_1D964C8:
            x1 = -1;
            L_1D964CC:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(path + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(path + 0x28) == 0) {
                x0 = t3;
                goto L_1D965A8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(path + 0x28) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(path + 0x28) == 0) {
                x0 = MEM64(path + 0x28);
                goto L_1D965A8;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(path + 0x28));
            x0 = t5;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPathNode>.MoveNext()));
            L_1D96540:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D96584;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_1D965A4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(x22 + 0x1C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_1D96540;
            L_1D96584:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D96590:
            return;
            L_1D965A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D965A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D965B8;
            L_1D965B8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D965F4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_1D96590;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1D965F4:
            x20 = 0;
            goto L_1D96600;
            L_1D96600:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D96620;
            _Unwind_Resume(x19);
            L_1D96620:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
