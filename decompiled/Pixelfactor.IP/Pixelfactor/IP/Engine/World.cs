// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1363
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class World : WorldBase
    {
        // ---- Fields ----
        public bool DiscoverNormalJumpGatesInInitialScene; // 0x178
        public bool DiscoverStaticUnitsInInitialScene; // 0x179
        public bool DiscoverStationsInInitialScene; // 0x17A
        public UnitComponentHolder NewGameSpawnLocation; // 0x180
        public List<UnitComponentHolder> NewGameSpawnLocations; // 0x188
        public bool RespawnOnNewGame; // 0x190
        public Unit RespawnShipPrefab; // 0x198
        public List<UnitComponentHolder> RespawnTargets; // 0x1A0
        public bool RevealJumpGates; // 0x1A8
        public bool RevealWorldMap; // 0x1A9

        // ---- Methods ----

        // RVA: 0x1FC1AC4 Offset: 0x1FC1AC4
        public void RespawnAtUnit(UnitComponentHolder respawnDock)
        {
            if ((*(0x3B0B242) & 1) != 0) {
                x19 = respawnDock;
                x20 = this;
                x21 = &slot("World is spawning player at: " /* string literal */);
                goto L_1FC1B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot respawn player at unit. No player set" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("World is spawning player at: " /* string literal */);
            *(0x3B0B242) = 1;
            x21 = &slot("World is spawning player at: " /* string literal */);
            L_1FC1B3C:
            if (respawnDock == 0) {
                x21 = MEM64(x21);
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC1B64;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(respawnDock) + 0x168))(respawnDock, MEM64(MEM64(respawnDock) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t1;
            x21 = MEM64(x21);
            x22 = &slot(typeof(UnityEngine.Debug));
            goto L_1FC1B68;
            L_1FC1B64:
            x1 = 0;
            L_1FC1B68:
            t2 = System.String.Concat(x21, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FC1B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FC1B94:
            UnityEngine.Debug.Log(x21, this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FC1BB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FC1BB4:
            t3 = UnityEngine.Object.op_Inequality(respawnDock, 0);
            if ((t3 & 1) == 0) goto L_1FC1D5C;
            Pixelfactor.IP.Engine.World.RespawnPlayerIfNull(this);
            if (MEM64(this + 0xE0) == 0) goto L_1FC1DA0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC1BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this + 0xE0) + 0x4B0);
            L_1FC1BEC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FC1D6C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.RespawnShipPrefab;
                goto L_1FC1C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.RespawnShipPrefab;
            L_1FC1C14:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC1D28;
            }
            if (respawnDock == 0) {
                x0 = t5;
                goto L_1FC1DA0;
            }
            if (MEM64(respawnDock + 0x188) == 0) {
                x0 = t5;
                goto L_1FC1DA0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x21 = this.RespawnShipPrefab;
                x22 = MEM64(MEM64(respawnDock + 0x188) + 0x20);
                goto L_1FC1C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x21 = this.RespawnShipPrefab;
            x22 = MEM64(MEM64(respawnDock + 0x188) + 0x20);
            L_1FC1C54:
            t6 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x21, x22, 1, 0);
            if (MEM64(this + 0xE0) == 0) {
                x0 = t6;
                goto L_1FC1DA0;
            }
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC1DA0;
            }
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t6 == 0) {
                x0 = t7;
                goto L_1FC1DA0;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t6, t7);
            if (MEM64(t6 + 0x88) == 0) {
                x0 = MEM64(t6 + 0x88);
                goto L_1FC1DA0;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(t6 + 0x88), MEM64(respawnDock + 0x188));
            if ((t8 & 1) != 0) {
                x21 = t6;
                goto L_1FC1D1C;
            }
            if (MEM64(respawnDock + 0x188) == 0) {
                x0 = t8;
                goto L_1FC1DA0;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t6, MEM64(MEM64(respawnDock + 0x188) + 0x20));
            t9 = UnityEngine.Component.get_transform(t6);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t6;
                x22 = t9;
                x23 = MEM64(respawnDock + 0x188);
                goto L_1FC1CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t6;
            x22 = t9;
            x23 = MEM64(respawnDock + 0x188);
            L_1FC1CF8:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetSafeUndockSectorPosition(x23, x21, 0);
            if (x22 == 0) {
                x0 = t10;
                goto L_1FC1DA0;
            }
            UnityEngine.Transform.set_localPosition(x22, 0);
            L_1FC1D1C:
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(x21);
            L_1FC1D28:
            if (MEM64(this + 0xE0) == 0) goto L_1FC1DA0;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) goto L_1FC1DA0;
            if (respawnDock == 0) goto L_1FC1DA0;
            if (MEM64(MEM64(MEM64(this + 0xE0) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0xE0) + 0x4B0) + 0x48);
                goto L_1FC1DA0;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(MEM64(this + 0xE0) + 0x4B0) + 0x48), MEM64(respawnDock + 0x188)); // tail call
            return;
            L_1FC1D5C:
            return;
            L_1FC1D6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = &slot("Cannot respawn player at unit. No player set" /* string literal */);
                goto L_1FC1D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = &slot("Cannot respawn player at unit. No player set" /* string literal */);
            L_1FC1D84:
            UnityEngine.Debug.LogError(MEM64(x19), this); // tail call
            return;
            L_1FC1DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC1DA4 Offset: 0x1FC1DA4
        public void RespawnPlayerIfNull()
        {
            if ((*(0x3B0B243) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC1DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B243) = 1;
            L_1FC1DD0:
            if (MEM64(this + 0xE0) == 0) goto L_1FC1E3C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC1DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0xE0) + 0x4B0);
            L_1FC1DF4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FC1E30;
            t2 = Pixelfactor.IP.Engine.WorldBase.SpawnNewPlayer(this);
            if (MEM64(this + 0xE0) == 0) {
                x0 = t2;
                goto L_1FC1E3C;
            }
            Pixelfactor.IP.Engine.EngineASX.set_LocalPlayer(MEM64(this + 0xE0), t2); // tail call
            return;
            L_1FC1E30:
            return;
            L_1FC1E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC204C Offset: 0x1FC204C
        protected override void OnInit()
        {
        }

        // RVA: 0x1FC20F4 Offset: 0x1FC20F4
        protected override void OnNewGame()
        {
            if ((*(0x3B0B244) & 1) != 0) {
                x19 = this;
                goto L_1FC2188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.World.<>c.<OnNewGame>b__13_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.World.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.World.<OnNewGame>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT("Spawned player but pilot does not have a scene" /* string literal */);
            *(0x3B0B244) = 1;
            L_1FC2188:
            if (this.RespawnOnNewGame == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC2250;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2E8))(this, MEM64(MEM64(this) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0xE0) == 0) {
                x0 = t1;
                goto L_1FC2568;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC21C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0xE0) + 0x4B0);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC21C8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FC2250;
            if (MEM64(this + 0xE0) == 0) {
                x0 = t2;
                goto L_1FC2568;
            }
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1FC220C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1FC220C:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FC2250;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Spawned player but pilot does not have a scene" /* string literal */);
                goto L_1FC2240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Spawned player but pilot does not have a scene" /* string literal */);
            L_1FC2240:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            L_1FC2250:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x70);
                goto L_1FC2264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x70);
            L_1FC2264:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FC24AC;
            }
            if (MEM64(this + 0x70) == 0) {
                x0 = t5;
                goto L_1FC2568;
            }
            if (MEM64(MEM64(this + 0x70) + 0x18) == 0) {
                x0 = t5;
                goto L_1FC2568;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x70) + 0x18) + 0x60);
                goto L_1FC229C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(this + 0x70) + 0x18) + 0x60);
            L_1FC229C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FC24AC;
            }
            if (MEM64(this + 0x70) == 0) {
                x0 = t6;
                goto L_1FC2568;
            }
            if (MEM64(MEM64(this + 0x70) + 0x18) == 0) {
                x0 = t6;
                goto L_1FC2568;
            }
            if (MEM64(MEM64(MEM64(this + 0x70) + 0x18) + 0x60) == 0) {
                x0 = t6;
                goto L_1FC2568;
            }
            if (MEM8(MEM64(MEM64(MEM64(this + 0x70) + 0x18) + 0x60) + 0x19) == 0) {
                x0 = t6;
                x8 = MEM64(MEM64(MEM64(this + 0x70) + 0x18) + 0x60);
                goto L_1FC2474;
            }
            if (MEM64(this + 0xE0) == 0) {
                x0 = t6;
                goto L_1FC2568;
            }
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t7 == 0) {
                x0 = t7;
                goto L_1FC2568;
            }
            if (MEM64(t7 + 0xA0) == 0) {
                x0 = MEM64(t7 + 0xA0);
                goto L_1FC2568;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllSectors(MEM64(t7 + 0xA0));
            if (MEM64(this + 0xE0) == 0) goto L_1FC2568;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t8 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t8 == 0) {
                x0 = t8;
                goto L_1FC2568;
            }
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = MEM64(t8 + 0xA0);
                goto L_1FC2568;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterAllWormholes(MEM64(t8 + 0xA0), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FC2344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FC2344:
            if (*(0x3B067FB) != 0) goto L_1FC2364;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FC2364:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1FC2380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1FC2380:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC2568;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.World.<OnNewGame>b__13_0()));
            if (MEM32(typeof(Pixelfactor.IP.Engine.World.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.World.<>c);
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x21 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.World.<>c));
                goto L_1FC23CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.World.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.World.<>c);
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x21 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.World.<>c));
            L_1FC23CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FC2434;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1FC23F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<Unit, bool>));
            L_1FC23F0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FC2568;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.World.<>c.<OnNewGame>b__13_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1FC2434:
            if (x20 == 0) goto L_1FC2568;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x20, x21, x22);
            if (MEM64(this + 0xE0) == 0) goto L_1FC2568;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t9 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t9 == 0) {
                x0 = t9;
                goto L_1FC2568;
            }
            Pixelfactor.IP.Engine.Factions.Faction.InvalidateTraderTargets(t9);
            goto L_1FC24AC;
            L_1FC2474:
            if (MEM8(x8 + 0x18) == 0) goto L_1FC24AC;
            if (MEM64(this + 0xE0) == 0) goto L_1FC2568;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t10 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t10 == 0) {
                x0 = t10;
                goto L_1FC2568;
            }
            if (MEM64(t10 + 0xA0) == 0) {
                x0 = MEM64(t10 + 0xA0);
                goto L_1FC2568;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterAllWormholes(MEM64(t10 + 0xA0), 0);
            L_1FC24AC:
            if (this.DiscoverStaticUnitsInInitialScene == 0) goto L_1FC24BC;
            Pixelfactor.IP.Engine.WorldBase.DiscoverStaticUnitsInCurrentScene(this);
            L_1FC24BC:
            if (this.DiscoverStationsInInitialScene == 0) goto L_1FC24CC;
            Pixelfactor.IP.Engine.WorldBase.DiscoverStationUnitsInScene(this);
            L_1FC24CC:
            if (this.DiscoverNormalJumpGatesInInitialScene == 0) goto L_1FC24DC;
            Pixelfactor.IP.Engine.WorldBase.DiscoverNormalJumpGatesInScene(this);
            L_1FC24DC:
            if (this.RevealWorldMap == 0) goto L_1FC2510;
            if (MEM64(this + 0xE0) == 0) goto L_1FC2568;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t11 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t11 == 0) {
                x0 = t11;
                goto L_1FC2568;
            }
            if (MEM64(t11 + 0xA0) == 0) {
                x0 = MEM64(t11 + 0xA0);
                goto L_1FC2568;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllSectors(MEM64(t11 + 0xA0));
            L_1FC2510:
            if (this.RevealJumpGates == 0) goto L_1FC2554;
            if (MEM64(this + 0xE0) == 0) goto L_1FC2568;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2568;
            }
            t12 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t12 == 0) {
                x0 = t12;
                goto L_1FC2568;
            }
            if (MEM64(t12 + 0xA0) == 0) {
                x0 = MEM64(t12 + 0xA0);
                goto L_1FC2568;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllWormholes(MEM64(t12 + 0xA0)); // tail call
            return;
            L_1FC2554:
            return;
            L_1FC2568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC2928 Offset: 0x1FC2928
        protected virtual void OnRespawnOnNewGame()
        {
            if ((*(0x3B0B245) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC2968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B245) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC2968:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.NewGameSpawnLocation;
                goto L_1FC297C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.NewGameSpawnLocation;
            L_1FC297C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FC29A8;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.NewGameSpawnLocations);
            x20 = t2;
            L_1FC29A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC29B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC29B8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FC29E0;
            Pixelfactor.IP.Engine.World.RespawnAtUnit(this, x20); // tail call
            return;
            L_1FC29E0:
        }

        // RVA: 0x1FC2AD8 Offset: 0x1FC2AD8
        private UnitComponentHolder GetRespawnUnit(Sector searchSector, Vector3 searchSectorPosition)
        {
            if ((*(0x3B0B246) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = searchSector;
                x19 = searchSector;
                x2 = searchSectorPosition;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_1FC2B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B246) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = 0x3b0b000;
            L_1FC2B4C:
            if (this.RespawnTargets == 0) {
                x0 = this.RespawnTargets;
                goto L_1FC2D14;
            }
            f14 = *(0x2B42E24);
            x0 = this.RespawnTargets;
            x21 = 0;
            x22 = 0;
            x23 = &slot(typeof(System.Math));
            x26 = &slot(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x3b06000;
            L_1FC2B84:
            if (x22 >= MEM32(x0 + 0x18)) goto L_1FC2D18;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x22);
            if (MEM64(this + 0xE0) == 0) {
                x0 = t1;
                goto L_1FC2D14;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t1;
                x25 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t1;
            x25 = MEM64(MEM64(this + 0xE0) + 0x4B0);
            L_1FC2BBC:
            t2 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FC2BD8;
            }
            if (x24 != 0) {
                x0 = t2;
                goto L_1FC2C18;
            }
            x0 = t2;
            goto L_1FC2D14;
            L_1FC2BD8:
            if (MEM64(this + 0xE0) == 0) goto L_1FC2D14;
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC2D14;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC2D14;
            }
            if (x24 == 0) {
                x0 = t3;
                goto L_1FC2D14;
            }
            if (MEM64(x24 + 0x188) == 0) {
                x0 = t3;
                goto L_1FC2D14;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_1FC2D14;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(t3 + 0xA0), MEM64(MEM64(x24 + 0x188) + 0x20));
            if ((t4 & 1) == 0) goto L_1FC2D08;
            x0 = t4;
            L_1FC2C18:
            if (MEM64(x24 + 0x188) == 0) goto L_1FC2D14;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(MEM64(x24 + 0x188) + 0x20);
                goto L_1FC2C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(MEM64(x24 + 0x188) + 0x20);
            L_1FC2C34:
            t5 = UnityEngine.Object.op_Equality(x25, searchSector);
            if (MEM64(x24 + 0x188) == 0) {
                x0 = t5;
                goto L_1FC2D14;
            }
            if ((t5 & 1) == 0) {
                x8 = MEM64(x24 + 0x188);
                goto L_1FC2CB8;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(x24 + 0x188)) + 0x1B8))(MEM64(x24 + 0x188), MEM64(MEM64(MEM64(x24 + 0x188)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x28 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1FC2C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x28 + 0x710) = x29;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1FC2C80:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f11 = (f13 - f8);
                f12 = (f12 - f9);
                f15 = (f11 - f10);
                goto L_1FC2C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f11 = (f13 - f8);
            f12 = (f12 - f9);
            f15 = (f11 - f10);
            L_1FC2C9C:
            f11 = sqrt(((f11 * f11) + ((f15 * f15) + (f12 * f12))));
            goto L_1FC2CD4;
            L_1FC2CB8:
            if (MEM64(x8 + 0x20) == 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_1FC2D14;
            }
            t7 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(x8 + 0x20), searchSector);
            f11 = ((float)(t7) * f14);
            L_1FC2CD4:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FC2CE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FC2CE4:
            t8 = UnityEngine.Object.op_Equality(x21, 0);
            x21 = ((((f11 < 0 ? 1 : 0) | t8) & 1) != 0 ? x24 : x21);
            L_1FC2D08:
            if (this.RespawnTargets != 0) {
                x0 = this.RespawnTargets;
                x22 = (x22 + 1);
                goto L_1FC2B84;
            }
            x0 = this.RespawnTargets;
            L_1FC2D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC2D18:
            return x21;
        }

        // RVA: 0x1FC29F0 Offset: 0x1FC29F0
        private void Respawn()
        {
            if ((*(0x3B0B247) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FC2A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B247) = 1;
            L_1FC2A20:
            if (MEM64(this + 0xE0) == 0) goto L_1FC2AD4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0xE0) + 0x2C8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FC2A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(this + 0xE0) + 0x2C8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FC2A44:
            if (*(0x3B07B16) != 0) goto L_1FC2A64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FC2A64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FC2A78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FC2A78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FC2AD4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1FC2AD4;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC2AD4;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (x20 == 0) {
                x0 = t2;
                goto L_1FC2AD4;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(x20, 0);
            t3 = Pixelfactor.IP.Engine.World.GetRespawnUnit(this, x20, x2);
            Pixelfactor.IP.Engine.World.RespawnAtUnit(this, t3); // tail call
            return;
            L_1FC2AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC2D48 Offset: 0x1FC2D48
        public void .ctor()
        {
            if ((*(0x3B0B248) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitComponentHolder>));
                goto L_1FC2D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B248) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            L_1FC2D98:
            this.DiscoverNormalJumpGatesInInitialScene = 0x101;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC2E2C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.NewGameSpawnLocations = x0;
            IL2CPP_WRITE_BARRIER((this + 0x188), x0);
            this.RespawnOnNewGame = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC2E2C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.RespawnTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldBase) + 0xE0) != 0) goto L_1FC2E18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1FC2E18:
            Pixelfactor.IP.Engine.WorldBase.ctor(this); // tail call
            return;
            L_1FC2E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC3034 Offset: 0x1FC3034
        private void <OnNewGame>b__13_0(Unit unit)
        {
            if (MEM64(this + 0xE0) == 0) {
                x0 = this;
                x1 = unit;
                goto L_1FC3074;
            }
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x4B0);
                goto L_1FC3074;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0xE0) + 0x4B0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC3074;
            }
            if (MEM64(t1 + 0xA0) == 0) {
                x0 = MEM64(t1 + 0xA0);
                goto L_1FC3074;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t1 + 0xA0), unit, 1); // tail call
            L_1FC3074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
