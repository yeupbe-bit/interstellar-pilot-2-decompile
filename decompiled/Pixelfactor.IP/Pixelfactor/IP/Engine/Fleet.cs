// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1291
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Fleet : SectorObject
    {
        // ---- Fields ----
        public const float MaxAgeOfLostTarget = 240;
        private float lastTimeActiveOrderChanged; // 0x28
        internal float rearmCooldown; // 0x2C
        private FleetFormation fleetFormation; // 0x30
        private FleetTargetScanner targetScanner; // 0x38
        public FactionStrategy FleetStrategy; // 0x40
        private bool isArmed; // 0x44
        private float lastStateChangeTime; // 0x48
        private float lastCachedHealthStatsTime; // 0x4C
        private float lastCachedHealth; // 0x50
        private float lastCachedMaxHealth; // 0x54
        private float lastCachedShieldHealth; // 0x58
        private float lastCachedMaxShieldHealth; // 0x5C
        private float cachedTotalCargoCapacity; // 0x60
        private float lastTimeCachedTotalCargoCapacity; // 0x64
        private float cachedTradableCargoValue; // 0x68
        private float cachedTradableCargoLoad; // 0x6C
        private float cachedFreeCargoCapacity; // 0x70
        private float cachedIncompatibleEquipmentValue; // 0x74
        private float cachedIncompatibleEquipmentLoad; // 0x78
        private float cachedCompatibleEquipmentLoad; // 0x7C
        private float lastTimeCachedCargoUsageStats; // 0x80
        public string Name; // 0x88
        public int Seed; // 0x90
        private string designation; // 0x98
        private string shortDesignation; // 0xA0
        internal float lastAiIssuedOrderTime; // 0xA8
        private List<ShipHullType> npcShipHullTypes; // 0xB0
        public bool ExcludeFromFactionAI; // 0xB8
        private const float regroupCheckFrequency = 4;
        private float nextRegroupCheck; // 0xBC
        private static List<CargoClass> cargoBayClassesCache; // 0x0
        private float offsetFromJumpgate; // 0xC0
        private bool canAllUnitsCloak; // 0xC4
        public FleetSettings Settings; // 0xC8
        public const int MaxFleetPilots = 8;
        public Nullable<float> LastTimeoutTime; // 0xD0
        private const float minSpdMultiplier = 1.2;
        private const float combatInterceptionTimeoutTime = 90;
        private const float regroupTimeout = 60;
        private float lastGroupMinMoveSpeedCalculation; // 0xD8
        private float minMoveSpeed; // 0xDC
        private Vector3 wormholeExitSectorPosition; // 0xE0
        private Quaternion wormholeExitRotation; // 0xEC
        private float cumulativeMovementSinceLastIdle; // 0xFC
        private float cumulativeMovement; // 0x100
        private float lastTimeCheckMovementPerSecond; // 0x104
        private float movementPerSecond; // 0x108
        private ActiveFleetOrder activeOrder; // 0x110
        private float lastTimeInCombat; // 0x118
        private float combatInterceptionTimeout; // 0x11C
        private List<NpcPilot> pilots; // 0x120
        private List<UnitComponentHolder> npcShips; // 0x128
        private FleetState curState; // 0x130
        private EngineASX engine; // 0x138
        private Wormhole enteringGate; // 0x140
        private Faction faction; // 0x148
        private float movementSpeed; // 0x150
        private bool hasInit; // 0x154
        private SectorTarget homeBase; // 0x158
        public const float NpcCargoCollectScore_DontCare = 0;
        private bool inCombat; // 0x160
        private float lastUpdate; // 0x164
        private NpcPilot leader; // 0x168
        private const float jumpSpdRefValue = 50;
        private float nextOrderPathFind; // 0x170
        private float nextUpdateMoveSpeedTime; // 0x174
        private float cachedCombatRating; // 0x178
        public const float UpdateMoveSpeedIntervalInactive = 3;
        public const float UpdateMoveSpeedIntervalActive = 1;
        public List<FleetOrder> OrderQueue; // 0x180
        private float preferredSpeed; // 0x188
        private AIObjectiveTarget navTarget; // 0x190
        public int UniqueId; // 0x198
        private Fleet.AllPilotsRemovedHandler AllPilotsRemoved; // 0x1A0
        private Fleet.AllObjectivesRemovedHandler AllObjectivesRemoved; // 0x1A8

        // ---- Methods ----

        // RVA: 0x1F75954 Offset: 0x1F75954
        public bool get_IsMovingSignificantly()
        {
            return (this.movementPerSecond > ? ? 1 : 0);
        }

        // RVA: 0x1F75968 Offset: 0x1F75968
        public float get_ActualMovementPerSecond()
        {
            return this;
        }

        // RVA: 0x1F75970 Offset: 0x1F75970
        protected override void OnSectorChanged(Sector oldSector)
        {
            if ((*(0x3B0AF36) & 1) != 0) {
                x19 = oldSector;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F759AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF36) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F759AC:
            Pixelfactor.IP.Engine.SectorObject.OnSectorChanged(this, oldSector);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F759D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.activeOrder;
            L_1F759D0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F75A0C;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F75A1C;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x218); // indirect jump / switch
            L_1F75A0C:
            return;
            L_1F75A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75A20 Offset: 0x1F75A20
        public float VeryBasicFleetRadiusCalculation()
        {
            if ((*(0x3B0AF37) & 1) != 0) {
                x19 = this;
                goto L_1F75A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            *(0x3B0AF37) = 1;
            L_1F75A64:
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F75B24;
            }
            if (MEM32(this.npcShips + 0x18) != 1) {
                x19 = MEM32(this.npcShips + 0x18);
                goto L_1F75AA0;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.npcShips, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F75B24;
            }
            if (MEM64(t1 + 0x188) == 0) {
                x0 = t1;
                goto L_1F75B24;
            }
            x0 = t1;
            goto L_1F75B18;
            L_1F75AA0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F75AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F75AB8:
            if (*(0x3B067FB) != 0) goto L_1F75AD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F75AD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F75AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F75AEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F75B24;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F75B24;
            }
            if (MEM64(t2 + 0x138) == 0) {
                x0 = t2;
                goto L_1F75B24;
            }
            x0 = t2;
            L_1F75B18:
            return x0;
            L_1F75B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75B28 Offset: 0x1F75B28
        private bool IsCargoOwnershipCompatible(CargoOwnership cargoOwnership, Faction ownerFaction)
        {
            if ((*(0x3B0AF38) & 1) != 0) {
                x0 = this;
                x1 = cargoOwnership;
                x19 = cargoOwnership;
                x2 = ownerFaction;
                x20 = ownerFaction;
                x21 = this;
                goto L_1F75B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF38) = 1;
            L_1F75B60:
            if (this.faction == 0) goto L_1F75BF0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.faction + 0x1A0);
                goto L_1F75B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.faction + 0x1A0);
            L_1F75B84:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F75BD4;
            if ((cargoOwnership | 2) != 3) goto L_1F75BDC;
            if (this.faction == 0) {
                x0 = t1;
                goto L_1F75BF0;
            }
            if (MEM64(this.faction + 0x1A0) == 0) {
                x0 = MEM64(this.faction + 0x1A0);
                goto L_1F75BF0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.faction + 0x1A0)) + 0x188))(MEM64(this.faction + 0x1A0), ownerFaction, cargoOwnership, MEM64(MEM64(MEM64(this.faction + 0x1A0)) + 0x190), x4, x5, x6, x7);
            if ((t2 & 1) != 0) goto L_1F75BDC;
            L_1F75BCC:
            x0 = 0;
            goto L_1F75BE0;
            L_1F75BD4:
            if (cargoOwnership == 3) goto L_1F75BCC;
            L_1F75BDC:
            x0 = 1;
            L_1F75BE0:
            return x0;
            L_1F75BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75BF4 Offset: 0x1F75BF4
        public float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if ((*(0x3B0AF39) & 1) != 0) {
                x1 = aIUnitController;
                x19 = cargoClass;
                x2 = cargoUnit;
                x20 = cargoOwnership;
                x21 = this;
                x22 = availableQuantity;
                x23 = cargoUnit;
                x24 = aIUnitController;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = cargoClass;
                x4 = availableQuantity;
                x5 = cargoOwnership;
                goto L_1F75C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF39) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F75C4C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x25 = this.activeOrder;
                goto L_1F75C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x25 = this.activeOrder;
            L_1F75C60:
            t1 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t1 & 1) == 0) goto L_1F75CA8;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F75DEC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x208))(this.activeOrder, aIUnitController, cargoUnit, cargoClass, availableQuantity, cargoOwnership, MEM64(MEM64(this.activeOrder) + 0x210), x7);
            if (f0 != 0) {
                x0 = t2;
                goto L_1F75D4C;
            }
            L_1F75CA8:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F75DEC;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.WillTradeCargoType(this.faction, cargoClass);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F75D28;
            }
            if (cargoUnit == 0) {
                x0 = t3;
                goto L_1F75DEC;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.IsCargoOwnershipCompatible(this, cargoOwnership, MEM64(cargoUnit + 0xA8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F75D28;
            }
            if (this.Settings == 0) {
                x0 = t4;
                goto L_1F75DEC;
            }
            if (MEM32(this.Settings + 0x40) == 0) {
                x0 = t4;
                goto L_1F75D28;
            }
            if (this.FleetStrategy <= 8) {
                x0 = t4;
                x8 = this.FleetStrategy;
                goto L_1F75D88;
            }
            if (this.FleetStrategy == 0x10) {
                x0 = t4;
                goto L_1F75DC4;
            }
            if (this.FleetStrategy != 0x200) {
                x0 = t4;
                goto L_1F75D30;
            }
            if (cargoClass == 0) {
                x0 = t4;
                goto L_1F75DEC;
            }
            if (MEM8(cargoClass + 0x24) == 0) {
                x0 = t4;
                goto L_1F75D30;
            }
            f0 = 0;
            f1 = -0x800001;
            x0 = t4;
            goto L_1F75DE4;
            L_1F75D28:
            L_1F75D30:
            return x0;
            L_1F75D4C:
            if (f0 == 0x7f7fffff) goto L_1F75D30;
            if (cargoUnit == 0) goto L_1F75DEC;
            t5 = Pixelfactor.IP.Engine.Fleet.IsCargoOwnershipCompatible(this, cargoOwnership, MEM64(cargoUnit + 0xA8));
            x0 = t5;
            goto L_1F75D30;
            L_1F75D88:
            if (x8 == 4) goto L_1F75DD0;
            if (x8 != 8) goto L_1F75D30;
            return Pixelfactor.IP.Engine.Fleet.ScoreCargoCollectFromValue(this, cargoClass, availableQuantity); // tail call
            L_1F75DC4:
            if (cargoClass == 0) goto L_1F75DEC;
            x8 = MEM8(cargoClass + 0x24);
            goto L_1F75DD8;
            L_1F75DD0:
            if (cargoClass == 0) goto L_1F75DEC;
            x8 = MEM8(cargoClass + 0x4A);
            L_1F75DD8:
            f0 = ?;
            f1 = 0;
            L_1F75DE4:
            goto L_1F75D30;
            L_1F75DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75DF0 Offset: 0x1F75DF0
        private float ScoreCargoCollectFromValue(CargoClass cargoClass, int availableQuantity)
        {
            if (cargoClass == 0) {
                x0 = this;
                x1 = cargoClass;
                x2 = availableQuantity;
                goto L_1F75E44;
            }
            if (this.faction == 0) goto L_1F75E44;
            return this;
            L_1F75E44:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F75E48 Offset: 0x1F75E48
        internal void OnGroupObjectiveIimeout(ActiveFleetOrder aIActiveObjective)
        {
            if ((*(0x3B0AF3A) & 1) != 0) {
                x1 = aIActiveObjective;
                x19 = aIActiveObjective;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1F75E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF3A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1F75E9C:
            UnityEngine.Time.get_time();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x22));
            this.LastTimeoutTime = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F75ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_1F75ED0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F75EFC;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F75F10;
            }
            Pixelfactor.IP.Engine.Factions.Faction.OnGroupObjectiveTimeout(this.faction, this, aIActiveObjective);
            L_1F75EFC:
            return;
            L_1F75F10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75F14 Offset: 0x1F75F14
        public Unit get_HomeBaseUnit()
        {
            if ((*(0x3B0AF3B) & 1) != 0) {
                x19 = this;
                goto L_1F75F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF3B) = 1;
            L_1F75F40:
            if (this.homeBase == 0) goto L_1F75F98;
            if (MEM8(this.homeBase + 0x10) == 0) goto L_1F75F98;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.homeBase + 0x40);
                goto L_1F75F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.homeBase + 0x40);
            L_1F75F6C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F75F9C;
            }
            if (this.homeBase == 0) {
                x0 = 0;
                goto L_1F75FA8;
            }
            x0 = MEM64(this.homeBase + 0x40);
            goto L_1F75F9C;
            L_1F75F98:
            x0 = 0;
            L_1F75F9C:
            return x0;
            L_1F75FA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75FAC Offset: 0x1F75FAC
        internal void OnOrderCompleted(ActiveFleetOrder activeFleetOrder, bool silent)
        {
            if ((*(0x3B0AF3C) & 1) != 0) {
                x0 = this;
                x1 = activeFleetOrder;
                x19 = activeFleetOrder;
                x2 = silent;
                x20 = this;
                x21 = silent;
                goto L_1F75FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            *(0x3B0AF3C) = 1;
            L_1F75FE4:
            if ((silent & 1) != 0) goto L_1F76028;
            if (this.OrderQueue == 0) goto L_1F76038;
            if (MEM32(this.OrderQueue + 0x18) != 0) goto L_1F76028;
            if (activeFleetOrder == 0) goto L_1F76038;
            if (MEM64(activeFleetOrder + 0x40) == 0) goto L_1F76038;
            if (MEM32(MEM64(activeFleetOrder + 0x40) + 0x38) != 1) goto L_1F76028;
            Pixelfactor.IP.Engine.Fleet.SendPlayerCompletedMessage(this, activeFleetOrder); // tail call
            return;
            L_1F76028:
            return;
            L_1F76038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7603C Offset: 0x1F7603C
        private void SendPlayerCompletedMessage(ActiveFleetOrder activeFleetOrder)
        {
            if ((*(0x3B0AF3D) & 1) != 0) {
                x1 = activeFleetOrder;
                x19 = activeFleetOrder;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F76084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF3D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F76084:
            t1 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F760A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1F760A4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F76148;
            t3 = Pixelfactor.IP.Engine.Core.FleetExtensions.IsPlayerFaction(this);
            if ((t3 & 1) == 0) goto L_1F76148;
            if (this.Settings == 0) {
                x0 = t3;
                goto L_1F76158;
            }
            if (MEM8(this.Settings + 0x18) == 0) goto L_1F76148;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F760F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F760F0:
            if (*(0x3B067FB) != 0) goto L_1F76110;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F76110:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F76124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F76124:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F76158;
            }
            Pixelfactor.IP.Engine.EngineASX.OnPlayerFleetCompletedOrder(MEM64(MEM64(x0 + 0xB8) + 0x10), activeFleetOrder); // tail call
            return;
            L_1F76148:
            return;
            L_1F76158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F761DC Offset: 0x1F761DC
        public Sector get_HomeSector()
        {
            if (this.homeBase == 0) goto L_1F7620C;
            t1 = Pixelfactor.IP.Engine.SectorTarget.IsValid(this.homeBase);
            if ((t1 & 1) == 0) goto L_1F7620C;
            if (this.homeBase == 0) {
                x0 = this.homeBase;
                goto L_1F76218;
            }
            return Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this.homeBase); // tail call
            L_1F7620C:
            return 0;
            L_1F76218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7621C Offset: 0x1F7621C
        public Sector get_HomeSectorOrFactionHomeSector()
        {
            if ((*(0x3B0AF3E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F76250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF3E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F76250:
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F76270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F76270:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F76290;
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F762A0;
            }
            x20 = MEM64(this.faction + 0x70);
            L_1F76290:
            return x20;
            L_1F762A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F762A4 Offset: 0x1F762A4
        public Vector3 get_HomeSectorPosition()
        {
            if (this.homeBase == 0) {
                x0 = this.homeBase;
                goto L_1F762D4;
            }
            t1 = Pixelfactor.IP.Engine.SectorTarget.IsValid(this.homeBase);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F762D4;
            }
            if (this.homeBase == 0) {
                x0 = this.homeBase;
                goto L_1F76314;
            }
            t2 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(this.homeBase);
            x0 = t2;
            goto L_1F7630C;
            L_1F762D4:
            if (*(0x3B0666F) != 0) goto L_1F762F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F762F4:
            L_1F7630C:
            return x0;
            L_1F76314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F76318 Offset: 0x1F76318
        public float GetDistanceScorePerMetreTravelled()
        {
            Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(this);
            return Pixelfactor.IP.Engine.Fleet.GetDistanceScorePerMetreTravelled(this, x1); // tail call
        }

        // RVA: 0x1F76388 Offset: 0x1F76388
        public float GetDistanceScorePerMetreTravelled(float groupMinSpd)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = groupMinSpd;
                goto L_1F763E8;
            }
            if (MEM64(this.engine + 0x440) == 0) goto L_1F763E8;
            if (f0 >= 0) goto L_1F763E0;
            L_1F763E0:
            return this;
            L_1F763E8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F763EC Offset: 0x1F763EC
        public void add_AllPilotsRemoved(Fleet.AllPilotsRemovedHandler value)
        {
            if ((*(0x3B0AF3F) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F76420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            *(0x3B0AF3F) = 1;
            L_1F76420:
            x20 = (this + 0x1a0);
            x21 = this.AllPilotsRemoved;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            L_1F76430:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F76458;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F76484;
            }
            x8 = t1;
            L_1F76458:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F76430;
            }
            return;
            L_1F76484:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F7648C Offset: 0x1F7648C
        public void remove_AllPilotsRemoved(Fleet.AllPilotsRemovedHandler value)
        {
            if ((*(0x3B0AF40) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F764C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            *(0x3B0AF40) = 1;
            L_1F764C0:
            x20 = (this + 0x1a0);
            x21 = this.AllPilotsRemoved;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            L_1F764D0:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F764F8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F76524;
            }
            x8 = t1;
            L_1F764F8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F764D0;
            }
            return;
            L_1F76524:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F7652C Offset: 0x1F7652C
        public void add_AllObjectivesRemoved(Fleet.AllObjectivesRemovedHandler value)
        {
            if ((*(0x3B0AF41) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F76560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            *(0x3B0AF41) = 1;
            L_1F76560:
            x20 = (this + 0x1a8);
            x21 = this.AllObjectivesRemoved;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            L_1F76570:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F76598;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F765C4;
            }
            x8 = t1;
            L_1F76598:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F76570;
            }
            return;
            L_1F765C4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F765CC Offset: 0x1F765CC
        public void remove_AllObjectivesRemoved(Fleet.AllObjectivesRemovedHandler value)
        {
            if ((*(0x3B0AF42) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F76600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            *(0x3B0AF42) = 1;
            L_1F76600:
            x20 = (this + 0x1a8);
            x21 = this.AllObjectivesRemoved;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            L_1F76610:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F76638;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F76664;
            }
            x8 = t1;
            L_1F76638:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F76610;
            }
            return;
            L_1F76664:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F7666C Offset: 0x1F7666C
        private void Awake()
        {
            t1 = UnityEngine.Random.Range(0, x1);
            this.offsetFromJumpgate = t1;
            return;
        }

        // RVA: 0x1F76690 Offset: 0x1F76690
        public ActiveFleetOrder get_ActiveOrder()
        {
            return this.activeOrder;
        }

        // RVA: 0x1F76698 Offset: 0x1F76698
        public void set_ActiveOrder(ActiveFleetOrder value)
        {
            if ((*(0x3B0AF43) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F76710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changing order from {1} to {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet order has not been initialized" /* string literal */);
            *(0x3B0AF43) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F76710:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F76724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.activeOrder;
            L_1F76724:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_1F76940;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F76750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F76750:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F767A8;
            }
            t3 = System.String.Format("{0}: Changing order from {1} to {2}" /* string literal */, this, this.activeOrder, value);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F76794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t3;
            L_1F76794:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_1F767A8:
            if (this.navTarget == 0) goto L_1F76950;
            MEM8(this.navTarget + 0x28) = 0;
            if (this.curState != 1) {
                x20 = (this + 0x110);
                goto L_1F767D0;
            }
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0);
            x20 = (this + 0x110);
            L_1F767D0:
            Pixelfactor.IP.Engine.Fleet.ClearCombatInterception(this);
            this.activeOrder = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            t4 = UnityEngine.Time.get_time();
            this.lastTimeActiveOrderChanged = t4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.activeOrder;
                goto L_1F76808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.activeOrder;
            L_1F76808:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1F7682C;
            if (x22 == 0) {
                x0 = t5;
                goto L_1F76950;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.SafeDestroy(x22);
            L_1F7682C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F76840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F76840:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1F7690C;
            if (MEM64(x20) == 0) {
                x0 = t6;
                goto L_1F76950;
            }
            if (MEM64(MEM64(x20) + 0x40) == 0) {
                x0 = t6;
                goto L_1F76950;
            }
            if (((MEM32(MEM64(MEM64(x20) + 0x40) + 0x50) >> 31) & 1) == 0) goto L_1F7689C;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20) + 0x40);
                x22 = &slot("Fleet order has not been initialized" /* string literal */);
                goto L_1F7688C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = MEM64(MEM64(x20) + 0x40);
            x22 = &slot("Fleet order has not been initialized" /* string literal */);
            L_1F7688C:
            UnityEngine.Debug.LogWarning(MEM64(x22), x21);
            L_1F7689C:
            Pixelfactor.IP.Engine.Fleet.NpcPilotsControlShips(this);
            if (this.activeOrder == 0) goto L_1F76950;
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F76950;
            }
            System.Collections.Generic.List<object>.Remove(this.OrderQueue, MEM64(this.activeOrder + 0x40));
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F76950;
            }
            MEM64(this.activeOrder + 0x30) = this.engine;
            IL2CPP_WRITE_BARRIER((this.activeOrder + 0x30), this.engine);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F76950;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_Fleet(MEM64(x20), this);
            if (this.engine == 0) goto L_1F76950;
            if (this.activeOrder == 0) goto L_1F76950;
            MEM64(this.activeOrder + 0x18) = MEM64(this.engine + 0x600);
            goto L_1F76940;
            L_1F7690C:
            t7 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(this);
            if ((t7 & 1) != 0) goto L_1F76940;
            if (this.AllObjectivesRemoved == 0) goto L_1F76940;
            goto MEM64(this.AllObjectivesRemoved + 0x18); // indirect jump / switch
            L_1F76940:
            return;
            L_1F76950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F76F70 Offset: 0x1F76F70
        public float get_LastTimeActiveOrderChanged()
        {
            return this;
        }

        // RVA: 0x1F76B28 Offset: 0x1F76B28
        private void ClearCombatInterception()
        {
            if ((*(0x3B0AF44) & 1) != 0) {
                x19 = this;
                goto L_1F76B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF44) = 1;
            L_1F76B7C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.curState != 5) goto L_1F76BF8;
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0);
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F76C0C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F76BC8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F76BEC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F76C08;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyFleetOutOfCombatInteceptionState(0);
            goto L_1F76BC8;
            L_1F76BEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F76BF8:
            return;
            L_1F76C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F76C18;
            L_1F76C18:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F76C54;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F76BF8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1F76C54:
            x20 = 0;
            goto L_1F76C60;
            L_1F76C60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F76C80;
            _Unwind_Resume(x19);
            L_1F76C80:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F76F78 Offset: 0x1F76F78
        private void ClearStateAndTarget()
        {
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0);
            if (this.navTarget == 0) goto L_1F76F9C;
            MEM8(this.navTarget + 0x28) = 0;
            return;
            L_1F76F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F76FA0 Offset: 0x1F76FA0
        public float get_MoveSpeed()
        {
            return this;
        }

        // RVA: 0x1F76FA8 Offset: 0x1F76FA8
        public bool get_InCombat()
        {
            return this.inCombat;
        }

        // RVA: 0x1F76FB0 Offset: 0x1F76FB0
        private void set_InCombat(bool value)
        {
            if ((*(0x3B0AF45) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = (value & 1);
                goto L_1F76FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changed InCombat - {1}" /* string literal */);
            *(0x3B0AF45) = 1;
            x21 = (value & 1);
            L_1F76FFC:
            if (this.inCombat == x21) goto L_1F77098;
            this.inCombat = x21;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F77024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F77024:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1F77098;
            local_c = this.inCombat;
            il2cpp_helper_0xB0EA88(typeof(bool));
            t2 = System.String.Format("{0}: Changed InCombat - {1}" /* string literal */, this, x0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F77084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1F77084:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_1F77098:
            return;
        }

        // RVA: 0x1F770A8 Offset: 0x1F770A8
        public float get_PreferredSpeed()
        {
            return this;
        }

        // RVA: 0x1F7615C Offset: 0x1F7615C
        public Unit get_LeaderUnit()
        {
            if ((*(0x3B0AF46) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F76190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF46) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F76190:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F761A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.leader;
            L_1F761A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F761CC;
            }
            if (this.leader == 0) {
                x0 = 0;
                goto L_1F761D8;
            }
            x0 = MEM64(this.leader + 0x18);
            L_1F761CC:
            return x0;
            L_1F761D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F770B0 Offset: 0x1F770B0
        public NpcPilot get_Leader()
        {
            return this.leader;
        }

        // RVA: 0x1F770B8 Offset: 0x1F770B8
        public void set_Leader(NpcPilot value)
        {
            if ((*(0x3B0AF47) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F770FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF47) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F770FC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.leader;
                goto L_1F77110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.leader;
            L_1F77110:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F77218;
            MEM64((this + 0x168)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x168), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x168));
                x21 = (this + 0x168);
                goto L_1F7714C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x168));
            x21 = (this + 0x168);
            L_1F7714C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F77218;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F77230;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(MEM64(x21));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                x21 = t3;
                goto L_1F7718C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this + 0x20);
            x21 = t3;
            L_1F7718C:
            t4 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t4 & 1) != 0) goto L_1F771FC;
            t5 = INDIRECT_CALL(MEM64(this.cargoBayClassesCache + 0x1B8))(this, MEM64(this.cargoBayClassesCache + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.leader == 0) {
                x0 = this.leader;
                goto L_1F77230;
            }
            Pixelfactor.IP.Engine.NpcPilot.get_SectorPosition(this.leader);
            t6 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            if (t6 <= 0x44fa0000) goto L_1F77218;
            L_1F771FC:
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this); // tail call
            return;
            L_1F77218:
            return;
            L_1F77230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77410 Offset: 0x1F77410
        public bool get_HasHostileTargets()
        {
            if ((*(0x3B0AF48) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7743C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Count()));
            *(0x3B0AF48) = 1;
            L_1F7743C:
            if (this.targetScanner == 0) goto L_1F77464;
            if (MEM64(this.targetScanner + 0x18) == 0) goto L_1F77464;
            return (MEM32(MEM64(this.targetScanner + 0x18) + 0x18) > 0 ? 1 : 0);
            L_1F77464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77468 Offset: 0x1F77468
        public bool get_IsActive()
        {
            return 1;
        }

        // RVA: 0x1F77470 Offset: 0x1F77470
        public FleetState get_CurState()
        {
            return this.curState;
        }

        // RVA: 0x1F76970 Offset: 0x1F76970
        internal void set_CurState(FleetState value)
        {
            if ((*(0x3B0AF49) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_1F769C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF49) = 1;
            L_1F769C8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.curState == value) goto L_1F76A98;
            if (this.curState != 3) {
                x21 = this.curState;
                goto L_1F769F0;
            }
            Pixelfactor.IP.Engine.Fleet.set_WormholeBeingEntered(this, 0);
            x21 = this.curState;
            L_1F769F0:
            this.curState = value;
            if (value == 1) goto L_1F76A08;
            if (this.navTarget == 0) goto L_1F76AAC;
            MEM8(this.navTarget + 0x28) = 0;
            L_1F76A08:
            if (x21 == 5) goto L_1F76A28;
            if (x21 != 1) goto L_1F76A34;
            if (this.navTarget == 0) goto L_1F76AAC;
            MEM8(this.navTarget + 0x1D) = 0;
            goto L_1F76A34;
            L_1F76A28:
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this);
            x20 = this.curState;
            L_1F76A34:
            if (x20 != 2) goto L_1F76A98;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F76AAC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x21 = 1;
            L_1F76A6C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F76A8C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F76AA8;
            }
            *(0x130) = x21;
            x0 = t2;
            goto L_1F76A6C;
            L_1F76A8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F76A98:
            return;
            L_1F76AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76AB4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F76AF0;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F76A98;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1F76AF0:
            x19 = 0;
            goto L_1F76AFC;
            L_1F76AFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F76B1C;
            _Unwind_Resume(x20);
            L_1F76B1C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F77540 Offset: 0x1F77540
        private float get_RegroupCoolDownTime()
        {
            return this;
        }

        // RVA: 0x1F77554 Offset: 0x1F77554
        public float get_TimeSinceLastStateChange()
        {
            t1 = UnityEngine.Time.get_time();
            return x0;
        }

        // RVA: 0x1F77574 Offset: 0x1F77574
        public float GetInterceptScoreThresholdFromAggression()
        {
            if ((*(0x3B0AF4A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F775A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            *(0x3B0AF4A) = 1;
            L_1F775A4:
            if (this.Settings == 0) goto L_1F775DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Fleet) + 0xE0) != 0) {
                f8 = MEM32(this.Settings + 0x20);
                goto L_1F775C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Fleet));
            f8 = MEM32(this.Settings + 0x20);
            L_1F775C8:
            return Pixelfactor.IP.Engine.Fleet.GetInterceptScoreThresholdFromAggression(x0); // tail call
            L_1F775DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F775E0 Offset: 0x1F775E0
        public static float GetInterceptScoreThresholdFromAggression(float aggression)
        {
            if ((*(0x3B0AF4B) & 1) != 0) {
                f8 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F77618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AF4B) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F77618:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F77628;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F77628:
            if (*(0x3B067FB) != 0) goto L_1F77648;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F77648:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F7765C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F7765C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F7769C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F7769C;
            }
            if (MEM64(t1 + 0xF0) == 0) {
                x0 = t1;
                goto L_1F7769C;
            }
            return t1;
            L_1F7769C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F776A0 Offset: 0x1F776A0
        public float GetAttackTargetScoreThresholdFromAggression()
        {
            if ((*(0x3B0AF4C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F776D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            *(0x3B0AF4C) = 1;
            L_1F776D0:
            if (this.Settings == 0) goto L_1F77708;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Fleet) + 0xE0) != 0) {
                f8 = MEM32(this.Settings + 0x20);
                goto L_1F776F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Fleet));
            f8 = MEM32(this.Settings + 0x20);
            L_1F776F4:
            return Pixelfactor.IP.Engine.Fleet.GetAttackTargetScoreThresholdFromAggression(x0); // tail call
            L_1F77708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7770C Offset: 0x1F7770C
        public static float GetAttackTargetScoreThresholdFromAggression(float aggression)
        {
            if ((*(0x3B0AF4D) & 1) != 0) {
                f8 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F77744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AF4D) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F77744:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F77754;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F77754:
            if (*(0x3B067FB) != 0) goto L_1F77774;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F77774:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F77788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F77788:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F777C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F777C8;
            }
            if (MEM64(t1 + 0xF0) == 0) {
                x0 = t1;
                goto L_1F777C8;
            }
            return t1;
            L_1F777C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F777CC Offset: 0x1F777CC
        public List<NpcPilot> get_NpcPilots()
        {
            return this.pilots;
        }

        // RVA: 0x1F777D4 Offset: 0x1F777D4
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F777DC Offset: 0x1F777DC
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0AF4E) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F77818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF4E) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F77818:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F7782C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.engine;
            L_1F7782C:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_1F77900;
            MEM64((this + 0x138)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x138), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x138);
                x22 = MEM64((this + 0x138));
                goto L_1F77868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x138);
            x22 = MEM64((this + 0x138));
            L_1F77868:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F77890;
            if (x22 == 0) {
                x0 = t2;
                goto L_1F77910;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterFleet(x22, this);
            L_1F77890:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F778A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F778A4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x8 = this.UniqueId;
                goto L_1F778F4;
            }
            if (((this.UniqueId >> 31) & 1) == 0) goto L_1F778D4;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F77910;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueFleetId(MEM64(x20));
            this.UniqueId = t4;
            L_1F778D4:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F77910;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterFleet(MEM64(x20), this); // tail call
            return;
            L_1F778F4:
            if (((x8 >> 31) & 1) != 0) goto L_1F77900;
            this.UniqueId = -1;
            L_1F77900:
            return;
            L_1F77910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77914 Offset: 0x1F77914
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x1F7791C Offset: 0x1F7791C
        public void set_Faction(Faction value)
        {
            if ((*(0x3B0AF4F) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F77958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF4F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F77958:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.engine;
                goto L_1F7796C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.engine;
            L_1F7796C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F779A4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F77990;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F77990:
            t2 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t2 & 1) != 0) goto L_1F77A08;
            L_1F779A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F779B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F779B8:
            t3 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t3 & 1) == 0) goto L_1F779F8;
            this.faction = value;
            IL2CPP_WRITE_BARRIER((this + 0x148), value);
            Pixelfactor.IP.Engine.Fleet.OnFactionChanged(this, this.faction); // tail call
            return;
            L_1F779F8:
            return;
            L_1F77A08:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Cannot assign fleet to faction without first initializing" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Fleet.set_Faction()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F77BB0 Offset: 0x1F77BB0
        public List<WorldNavpoint> get_Path()
        {
            if (this.navTarget == 0) {
                x0 = this;
                goto L_1F77BC8;
            }
            return MEM64(this.navTarget + 0x70);
            L_1F77BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77BCC Offset: 0x1F77BCC
        public List<AIGroupHostileTarget> get_HostileTargets()
        {
            if (this.targetScanner == 0) {
                x0 = this;
                goto L_1F77BE4;
            }
            return MEM64(this.targetScanner + 0x18);
            L_1F77BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77BE8 Offset: 0x1F77BE8
        public bool get_IsIdle()
        {
            if (this.curState == 0) {
                x0 = this;
                goto L_1F77BFC;
            }
            x0 = 0;
            goto L_1F77C10;
            L_1F77BFC:
            if (MEM64(x0 + 0x190) == 0) goto L_1F77C18;
            x0 = (MEM8(MEM64(x0 + 0x190) + 0x28) == 0 ? 1 : 0);
            L_1F77C10:
            return x0;
            L_1F77C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77C1C Offset: 0x1F77C1C
        public AIObjectiveTarget get_NavTarget()
        {
            return this.navTarget;
        }

        // RVA: 0x1F77C24 Offset: 0x1F77C24
        public void Init()
        {
            if ((*(0x3B0AF50) & 1) != 0) {
                x19 = this;
                goto L_1F77C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.FleetTargetScanner));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<FleetSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF50) = 1;
            L_1F77C7C:
            if (this.hasInit != 0) goto L_1F77EF8;
            Pixelfactor.IP.Engine.Fleet.AssignFleetFormationIfNull(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Npcs.FleetTargetScanner));
            if (x0 == 0) goto L_1F77F0C;
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.ctor(x0, this);
            this.targetScanner = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (MEM64((this + 0x38)) == 0) {
                x0 = MEM64((this + 0x38));
                goto L_1F77F0C;
            }
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.SetNextTargetScanTime(MEM64((this + 0x38)));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F77CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F77CEC:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1F77D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1F77D0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F77D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F77D20:
            Pixelfactor.IP.Engine.Fleet.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (((this.Seed >> 31) & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F77D54;
            }
            t1 = UnityEngine.Random.Range(0, 0x7fffffff);
            this.Seed = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F77D54:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xC8);
                x21 = this.Settings;
                goto L_1F77D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xC8);
            x21 = this.Settings;
            L_1F77D6C:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F77DB0;
            }
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F77F0C;
            }
            t4 = UnityEngine.GameObject.AddComponent<object>(t3);
            MEM64(x20) = t4;
            IL2CPP_WRITE_BARRIER(x20, t4);
            L_1F77DB0:
            if (MEM64(x20) == 0) goto L_1F77F0C;
            if (MEM32(MEM64(x20) + 0x28) > 0) {
                x21 = MEM64(x20);
                goto L_1F77E30;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F77DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20);
            L_1F77DD4:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F77DF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F77DF0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F77E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F77E04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F77F0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) == 0) goto L_1F77F0C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) + 0xC8) == 0) goto L_1F77F0C;
            MEM32(x21 + 0x28) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) + 0xC8) + 0x28);
            if (MEM64(x20) == 0) goto L_1F77F0C;
            x21 = MEM64(x20);
            L_1F77E30:
            if (MEM32(x21 + 0x24) > 0) goto L_1F77EA0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F77E4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F77E4C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F77E68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F77E68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F77E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F77E7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F77F0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) == 0) goto L_1F77F0C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) + 0xC8) == 0) goto L_1F77F0C;
            MEM32(x21 + 0x24) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) + 0xC8) + 0x24);
            L_1F77EA0:
            t5 = UnityEngine.Time.get_time();
            this.lastUpdate = t5;
            this.hasInit = 1;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F77EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.faction;
            L_1F77EC8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F77EF8;
            Pixelfactor.IP.Engine.Fleet.OnFactionChanged(this, 0); // tail call
            return;
            L_1F77EF8:
            return;
            L_1F77F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77F10 Offset: 0x1F77F10
        private void AssignFleetFormationIfNull()
        {
            if ((*(0x3B0AF51) & 1) != 0) {
                x19 = this;
                goto L_1F77F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AF51) = 1;
            L_1F77F3C:
            if (this.fleetFormation == 0) {
                x19 = (this + 0x30);
                goto L_1F77F50;
            }
            return;
            L_1F77F50:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F77F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F77F68:
            if (*(0x3B067FB) != 0) goto L_1F77F88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F77F88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F77F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F77F9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F77FC0;
            MEM64(x19) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xE0);
            IL2CPP_WRITE_BARRIER(x19, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xE0)); // tail call
            return;
            L_1F77FC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F77FC4 Offset: 0x1F77FC4
        private void Update()
        {
            if (MEM8(this + 0x18) == 0) goto L_1F77FD0;
            Pixelfactor.IP.Engine.Fleet.Tick(this); // tail call
            return;
            L_1F77FD0:
            return;
        }

        // RVA: 0x1F77FD4 Offset: 0x1F77FD4
        public void Tick()
        {
            if ((*(0x3B0AF52) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F78030;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF52) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F78030:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F78044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F78044:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F782EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F78068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F78068:
            if (*(0x3B07B16) != 0) goto L_1F78088;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F78088:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F7809C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F7809C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F782FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F782FC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F782FC;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x33) == 0) goto L_1F782EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.engine;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F780DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.engine;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F780DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F782EC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F78104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1F78104:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F782EC;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F782FC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(this.engine);
            if ((t3 & 1) != 0) goto L_1F782EC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F78140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.leader;
            L_1F78140:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F78170;
            if (this.pilots == 0) {
                x0 = t4;
                goto L_1F782FC;
            }
            if (MEM32(this.pilots + 0x18) < 1) goto L_1F78170;
            Pixelfactor.IP.Engine.Fleet.DesignateLeader(this);
            L_1F78170:
            t5 = UnityEngine.Time.get_time();
            t6 = UnityEngine.Time.get_time();
            this.lastUpdate = t6;
            Pixelfactor.IP.Engine.Fleet.UpdateMoveSpeed(this);
            if (this.targetScanner == 0) {
                x0 = this.targetScanner;
                goto L_1F782FC;
            }
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.Update(this.targetScanner, 0);
            Pixelfactor.IP.Engine.Fleet.UpdateIsInCombat(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = (t5 - this.lastUpdate);
                x20 = this.activeOrder;
                goto L_1F781C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = (t5 - this.lastUpdate);
            x20 = this.activeOrder;
            L_1F781C8:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F781F0;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F782FC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.Tick(this.activeOrder, 0);
            L_1F781F0:
            Pixelfactor.IP.Engine.Fleet.SyncSectorWithLeader(this);
            if (this.curState > 5) goto L_1F78298;
            goto (0x1f7821c + MEM8(0x2b42c00[this.curState])); // indirect jump / switch
            L_1F78298:
            t8 = UnityEngine.Time.get_time();
            if (t8 <= (this.lastTimeCheckMovementPerSecond + ?)) goto L_1F782EC;
            if (this.cumulativeMovement <= 0) {
                f0 = 0;
                goto L_1F782D8;
            }
            t9 = UnityEngine.Time.get_time();
            f0 = (this.cumulativeMovement / (t9 - this.lastTimeCheckMovementPerSecond));
            L_1F782D8:
            this.movementPerSecond = f0;
            this.cumulativeMovement = 0;
            t10 = UnityEngine.Time.get_time();
            this.lastTimeCheckMovementPerSecond = t10;
            L_1F782EC:
            return;
            L_1F782FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79114 Offset: 0x1F79114
        private void UpdateRandomWormholeExitPosition(Wormhole enteringWormhole)
        {
            if ((*(0x3B0AF53) & 1) != 0) {
                x0 = this;
                x1 = enteringWormhole;
                x19 = this;
                x20 = enteringWormhole;
                goto L_1F7915C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF53) = 1;
            L_1F7915C:
            if (enteringWormhole == 0) goto L_1F79344;
            Pixelfactor.IP.Engine.Wormhole.GetSafeTargetSectorPositionWithExitDistanceMultiplier(enteringWormhole, x1);
            this.wormholeExitSectorPosition = f0;
            MEM64(this + 0xE8) = f1;
            MEM32(this + 0xE8) = f2;
            if (*(0x3B06670) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7919C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7919C:
            this.wormholeExitRotation = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(enteringWormhole + 0x60);
                goto L_1F791C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(enteringWormhole + 0x60);
            L_1F791C8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F79240;
            }
            if (MEM64(enteringWormhole + 0x60) == 0) {
                x0 = MEM64(enteringWormhole + 0x60);
                goto L_1F79344;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(enteringWormhole + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F79344;
            }
            UnityEngine.Transform.get_rotation(t2);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t3 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            this.wormholeExitRotation = f0;
            MEM64(this + 0xF4) = f1;
            MEM64(this + 0xF4) = f2;
            this.cumulativeMovementSinceLastIdle = f3;
            x0 = t3;
            L_1F79240:
            if (this.enteringGate == 0) goto L_1F79344;
            if (MEM64(this.enteringGate + 0x68) == 0) goto L_1F79344;
            if (MEM64(MEM64(this.enteringGate + 0x68) + 0xE0) == 0) goto L_1F79344;
            if (MEM64(MEM64(MEM64(this.enteringGate + 0x68) + 0xE0) + 0x40) == 0) goto L_1F79344;
            if (*(0x3B0670D) != 0) {
                f10 = MEM32(this + 0xF4);
                f11 = MEM32(this + 0xF8);
                f12 = this.wormholeExitSectorPosition;
                f13 = MEM32(this + 0xE8);
                f14 = (MEM32(MEM64(MEM64(MEM64(this.enteringGate + 0x68) + 0xE0) + 0x40) + 0x34) * ?);
                f8 = this.wormholeExitRotation;
                f9 = MEM32(this + 0xF0);
                goto L_1F7929C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0670D) = 1;
            f10 = MEM32(this + 0xF4);
            f11 = MEM32(this + 0xF8);
            f12 = this.wormholeExitSectorPosition;
            f13 = MEM32(this + 0xE8);
            f14 = (MEM32(MEM64(MEM64(MEM64(this.enteringGate + 0x68) + 0xE0) + 0x40) + 0x34) * ?);
            f8 = this.wormholeExitRotation;
            f9 = MEM32(this + 0xF0);
            L_1F7929C:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            local_10 = f0;
            local_0 = f1;
            t4 = UnityEngine.Random.get_value();
            this.wormholeExitSectorPosition = (f12 + (f1 * (((f14 + f14) * (t4 >= 0 ? min(t4, ?) : 0)) - f14)));
            MEM32(this + 0xE8) = (f13 + (f2 * (((f14 + f14) * (t4 >= 0 ? min(t4, ?) : 0)) - f14)));
            return;
            L_1F79344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79348 Offset: 0x1F79348
        public Vector3 GetLocalFormationPositionForPilot(NpcPilot pilot)
        {
            if ((*(0x3B0AF54) & 1) != 0) {
                x1 = pilot;
                x19 = pilot;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7938C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF54) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7938C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F793A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.activeOrder;
            L_1F793A0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F793E0;
            }
            if (this.curState > 1) {
                x0 = t1;
                goto L_1F793E0;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7941C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x378))(this.activeOrder, pilot, MEM64(MEM64(this.activeOrder) + 0x380), x3, x4, x5, x6, x7);
            x0 = t2;
            goto L_1F79404;
            L_1F793E0:
            if (pilot == 0) goto L_1F7941C;
            t3 = Pixelfactor.IP.Engine.Fleet.GetDefaultFormationScale(this);
            L_1F79404:
            return x0;
            L_1F7941C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79420 Offset: 0x1F79420
        public float GetDefaultFormationScale()
        {
            if ((*(0x3B0AF55) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F79458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AF55) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F79458:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F79468;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F79468:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F79488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F79488:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F7949C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F7949C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F79544;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F79544;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) == 0) goto L_1F79544;
            if (MEM8(x21 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) + 0x30);
                goto L_1F794D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) + 0x30);
            x0 = MEM64(x20);
            L_1F794D8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F794E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F794E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F79544;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F79544;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) == 0) goto L_1F79544;
            if (this.Settings == 0) goto L_1F79544;
            return x0;
            L_1F79544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79548 Offset: 0x1F79548
        public void HandleControllerReachedGroupNavpoint(NpcPilot controller)
        {
            if ((*(0x3B0AF56) & 1) != 0) {
                x0 = this;
                x1 = controller;
                x19 = this;
                x20 = controller;
                goto L_1F795F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Entering gate but no gate reference" /* string literal */);
            *(0x3B0AF56) = 1;
            L_1F795F0:
            if (this.curState == 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F79890;
            }
            if (this.curState == 2) goto L_1F7981C;
            if (this.curState != 3) goto L_1F79C4C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.enteringGate;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F79628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.enteringGate;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F79628:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F79998;
            if (controller == 0) {
                x0 = t1;
                goto L_1F79C70;
            }
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_IsFleetLeader(controller);
            if ((t2 & 1) == 0) goto L_1F79690;
            if (this.enteringGate == 0) {
                x0 = t2;
                goto L_1F79C70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this + 0x20);
                x22 = MEM64(this.enteringGate + 0x18);
                goto L_1F79670;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this + 0x20);
            x22 = MEM64(this.enteringGate + 0x18);
            L_1F79670:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t3 & 1) == 0) goto L_1F79690;
            Pixelfactor.IP.Engine.Fleet.SetPositionToWormholeExit(this, this.enteringGate);
            L_1F79690:
            t4 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(controller);
            if (this.enteringGate == 0) {
                x0 = t4;
                goto L_1F79C70;
            }
            t5 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this.enteringGate);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                x22 = t5;
                goto L_1F796C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            x22 = t5;
            L_1F796C8:
            t6 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t6 & 1) == 0) goto L_1F79C08;
            if (this.engine == 0) {
                x0 = t6;
                goto L_1F79C70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.engine + 0x2C8);
                goto L_1F796F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.engine + 0x2C8);
            L_1F796F8:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F79A58;
            if (this.engine == 0) {
                x0 = t7;
                goto L_1F79C70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.engine + 0x4B0);
                goto L_1F79728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.engine + 0x4B0);
            L_1F79728:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1F79A58;
            if (this.engine == 0) {
                x0 = t8;
                goto L_1F79C70;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = t8;
                goto L_1F79C70;
            }
            if (MEM64(MEM64(this.engine + 0x4B0) + 0x48) == 0) {
                x0 = t8;
                goto L_1F79C70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(this.engine + 0x4B0) + 0x48) + 0x68);
                goto L_1F79768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(this.engine + 0x4B0) + 0x48) + 0x68);
            L_1F79768:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1F79A58;
            if (this.engine == 0) {
                x0 = t9;
                goto L_1F79C70;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = t9;
                goto L_1F79C70;
            }
            if (MEM64(MEM64(this.engine + 0x4B0) + 0x48) == 0) {
                x0 = t9;
                goto L_1F79C70;
            }
            if (MEM64(MEM64(MEM64(this.engine + 0x4B0) + 0x48) + 0x68) == 0) {
                x0 = MEM64(MEM64(MEM64(this.engine + 0x4B0) + 0x48) + 0x68);
                goto L_1F79C70;
            }
            t10 = Pixelfactor.IP.Engine.Unit.GetRootUnit(MEM64(MEM64(MEM64(this.engine + 0x4B0) + 0x48) + 0x68));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(controller + 0x18);
                x22 = t10;
                goto L_1F797C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(controller + 0x18);
            x22 = t10;
            L_1F797C0:
            t11 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t11 & 1) == 0) goto L_1F79A58;
            if (this.enteringGate == 0) {
                x0 = t11;
                x2 = this.enteringGate;
                goto L_1F79C70;
            }
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = MEM64(controller + 0x18);
                x2 = this.enteringGate;
                x3 = MEM64(this.enteringGate + 0x18);
                goto L_1F79C70;
            }
            local_30 = 0;
            local_40 = 0;
            Pixelfactor.IP.Engine.EngineASX.TryStartSectorTransition(this.engine, MEM64(controller + 0x18), this.enteringGate, MEM64(this.enteringGate + 0x18), 0, 0);
            goto L_1F79C08;
            L_1F7981C:
            if (this.leader == 0) goto L_1F79C70;
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = MEM64(this.leader + 0x18);
                goto L_1F79C70;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(this.leader + 0x18));
            if (controller == 0) {
                x0 = t12;
                goto L_1F79C70;
            }
            if ((t12 & 1) == 0) goto L_1F79888;
            t13 = Pixelfactor.IP.Engine.NpcPilot.DockCooldownElapsed(controller);
            if ((t13 & 1) == 0) goto L_1F79C4C;
            if (this.leader == 0) {
                x0 = t13;
                goto L_1F79C70;
            }
            if (MEM64(this.leader + 0x20) == 0) {
                x0 = t13;
                goto L_1F79C70;
            }
            if (MEM64(MEM64(this.leader + 0x20) + 0xF0) == 0) {
                x0 = t13;
                goto L_1F79C70;
            }
            if (MEM64(controller + 0x20) == 0) {
                x0 = MEM64(controller + 0x20);
                goto L_1F79C70;
            }
            t14 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInHangar(MEM64(controller + 0x20), MEM64(MEM64(MEM64(this.leader + 0x20) + 0xF0) + 0x28));
            if ((t14 & 1) == 0) goto L_1F79C4C;
            Pixelfactor.IP.Engine.NpcPilot.SetDockCooldownTime(controller);
            L_1F79888:
            MEM8(controller + 0x130) = 0;
            goto L_1F79C4C;
            L_1F79890:
            if (this.navTarget == 0) goto L_1F79C70;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F79C70;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) != 1) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F79978;
            }
            t15 = System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            if (local_28 != 1) {
                x0 = t15;
                goto L_1F79978;
            }
            if (this.navTarget == 0) {
                x0 = t15;
                goto L_1F79C70;
            }
            if (MEM8(this.navTarget + 0x6C) == 0) goto L_1F79C4C;
            if (MEM64(this.navTarget + 0x60) == 0) goto L_1F79C4C;
            if (MEM8(MEM64(MEM64(this.navTarget + 0x60)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) goto L_1F79C4C;
            if (MEM64((MEM64(MEM64(MEM64(this.navTarget + 0x60)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Unit)) goto L_1F79C4C;
            if (controller == 0) {
                x0 = t15;
                goto L_1F79C70;
            }
            if (MEM64(controller + 0x20) == 0) {
                x0 = MEM64(controller + 0x20);
                goto L_1F79C70;
            }
            t16 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(controller + 0x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (MEM64((MEM64(MEM64(MEM64(this.navTarget + 0x60)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Unit) ? MEM64(this.navTarget + 0x60) : 0);
                x22 = t16;
                goto L_1F7994C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (MEM64((MEM64(MEM64(MEM64(this.navTarget + 0x60)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Unit) ? MEM64(this.navTarget + 0x60) : 0);
            x22 = t16;
            L_1F7994C:
            t17 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t17 & 1) != 0) goto L_1F7997C;
            t18 = Pixelfactor.IP.Engine.Fleet.TryToDockControllerAtNavpoint(this, controller, x21);
            if ((t18 & 1) != 0) goto L_1F7997C;
            goto L_1F79C4C;
            L_1F79978:
            if (controller == 0) goto L_1F79C70;
            L_1F7997C:
            t19 = Pixelfactor.IP.Engine.NpcPilot.get_IsFleetLeader(controller);
            if ((t19 & 1) == 0) goto L_1F79C4C;
            Pixelfactor.IP.Engine.Fleet.NotifyLeaderReachedNavpoint(this);
            goto L_1F79C4C;
            L_1F79998:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1F799B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1F799B0:
            t20 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t20 & 1) == 0) goto L_1F79C4C;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1F79C70;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_1F79C74;
            if (MEM32(x0 + 0x18) == 0) goto L_1F79C80;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot("{0}: Entering gate but no gate reference" /* string literal */);
                goto L_1F79A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = x0;
            x21 = &slot("{0}: Entering gate but no gate reference" /* string literal */);
            L_1F79A24:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x21), x20); // tail call
            return;
            L_1F79A58:
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1F79C70;
            }
            Pixelfactor.IP.Engine.Unit.EnterWormhole(MEM64(x20 + 0x18), this.enteringGate, 0);
            t21 = Pixelfactor.IP.Engine.NpcPilot.get_IsFleetLeader(x20);
            if ((t21 & 1) == 0) goto L_1F79ABC;
            if (this.enteringGate == 0) {
                x0 = t21;
                goto L_1F79C70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this + 0x20);
                x22 = MEM64(this.enteringGate + 0x18);
                goto L_1F79AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this + 0x20);
            x22 = MEM64(this.enteringGate + 0x18);
            L_1F79AA0:
            t22 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t22 & 1) == 0) goto L_1F79ABC;
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this);
            L_1F79ABC:
            if (*(0x3B080F3) != 0) {
                f10 = MEM32(this + 0xF4);
                f11 = MEM32(this + 0xF8);
                f12 = this.wormholeExitSectorPosition;
                f13 = MEM32(this + 0xE4);
                f14 = MEM32(this + 0xE8);
                f8 = this.wormholeExitRotation;
                f9 = MEM32(this + 0xF0);
                goto L_1F79AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = MEM32(this + 0xF4);
            f11 = MEM32(this + 0xF8);
            f12 = this.wormholeExitSectorPosition;
            f13 = MEM32(this + 0xE4);
            f14 = MEM32(this + 0xE8);
            f8 = this.wormholeExitRotation;
            f9 = MEM32(this + 0xF0);
            L_1F79AEC:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F79C70;
            }
            t23 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t23 == 0) {
                x0 = t23;
                goto L_1F79C70;
            }
            UnityEngine.Quaternion.op_Multiply(0, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = ((f12 + f16) + f0);
                f8 = ((f14 + (f2 * MEM32(t23 + 0x430))) + f2);
                f9 = ((f13 + f17) + f1);
                x21 = MEM64(x20 + 0x18);
                goto L_1F79B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = ((f12 + f16) + f0);
            f8 = ((f14 + (f2 * MEM32(t23 + 0x430))) + f2);
            f9 = ((f13 + f17) + f1);
            x21 = MEM64(x20 + 0x18);
            L_1F79B98:
            Pixelfactor.IP.Engine.EngineASX.MoveShipToSectorPosition(x21, 0);
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1F79C70;
            }
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(MEM64(x20 + 0x18));
            if (MEM64(x20 + 0x18) == 0) goto L_1F79C70;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x18) + 0x70);
                goto L_1F79BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20 + 0x18) + 0x70);
            L_1F79BDC:
            t24 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t24 & 1) == 0) goto L_1F79C08;
            if (MEM64(x20 + 0x18) == 0) {
                x0 = t24;
                goto L_1F79C70;
            }
            if (MEM64(MEM64(x20 + 0x18) + 0x70) == 0) {
                x0 = MEM64(MEM64(x20 + 0x18) + 0x70);
                goto L_1F79C70;
            }
            Pixelfactor.IP.Engine.ActiveUnit.PropelFromWormhole(MEM64(MEM64(x20 + 0x18) + 0x70));
            L_1F79C08:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F79C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.activeOrder;
            L_1F79C1C:
            t25 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t25 & 1) == 0) goto L_1F79C4C;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F79C70;
            }
            t26 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x2E8))(this.activeOrder, this.enteringGate, MEM64(MEM64(this.activeOrder) + 0x2F0), x3, x4, x5, x6, x7);
            L_1F79C4C:
            return;
            L_1F79C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F79C74:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F79C80:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F79C84 Offset: 0x1F79C84
        private void SetPositionToWormholeExit(Wormhole wormholeBeingEntered)
        {
            if (wormholeBeingEntered == 0) {
                x0 = this;
                x1 = wormholeBeingEntered;
                goto L_1F79CE0;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this, MEM64(wormholeBeingEntered + 0x18));
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F79CE0;
            }
            UnityEngine.Transform.set_localPosition(t1, 0);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F79CE0;
            }
            UnityEngine.Transform.set_localRotation(t2, 0); // tail call
            return;
            L_1F79CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79CE4 Offset: 0x1F79CE4
        private bool TryToDockControllerAtNavpoint(NpcPilot controller, Unit dock)
        {
            if ((*(0x3B0AF57) & 1) != 0) {
                x1 = controller;
                x19 = dock;
                x2 = dock;
                x20 = controller;
                x21 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F79D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF57) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F79D34:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F79D44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F79D44:
            t1 = UnityEngine.Object.op_Equality(dock, 0);
            if ((t1 & 1) != 0) goto L_1F79F68;
            if (dock == 0) {
                x0 = t1;
                goto L_1F79F80;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(dock);
            if ((t2 & 1) == 0) goto L_1F79F68;
            if (controller == 0) {
                x0 = t2;
                goto L_1F79F80;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.DockCooldownElapsed(controller);
            if ((t3 & 1) == 0) goto L_1F79F68;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(dock + 0xA8);
                x23 = this.faction;
                goto L_1F79D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(dock + 0xA8);
            x23 = this.faction;
            L_1F79D98:
            t4 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F79DC8;
            }
            if (MEM64(dock + 0xA8) == 0) {
                x0 = MEM64(dock + 0xA8);
                goto L_1F79F80;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(dock + 0xA8), dock, this.faction);
            if ((t5 & 1) == 0) goto L_1F79EDC;
            x0 = t5;
            L_1F79DC8:
            if (MEM64(dock + 0x88) == 0) goto L_1F79F80;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(dock + 0x88) + 0x110);
                goto L_1F79DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(dock + 0x88) + 0x110);
            L_1F79DE4:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_1F79F1C;
            if (MEM64(dock + 0x88) == 0) {
                x0 = t6;
                goto L_1F79F80;
            }
            if (MEM64(MEM64(dock + 0x88) + 0x110) == 0) {
                x0 = MEM64(MEM64(dock + 0x88) + 0x110);
                goto L_1F79F80;
            }
            t7 = Pixelfactor.IP.Engine.UnitHangar.get_IsFull(MEM64(MEM64(dock + 0x88) + 0x110));
            if ((t7 & 1) == 0) goto L_1F79EF0;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F79F80;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x2D8))(this.activeOrder, controller, dock, 2, MEM64(MEM64(this.activeOrder) + 0x2E0), x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F79E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.faction;
            L_1F79E4C:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1F79E74;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F79F80;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RemoveValidTraderTarget(this.faction, dock);
            L_1F79E74:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F79E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F79E8C:
            if (*(0x3B067FB) != 0) goto L_1F79EAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F79EAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F79EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F79EC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F79F80;
            }
            Pixelfactor.IP.Engine.EngineASX.ExcludeUnitFromNpcTraderTargets(MEM64(MEM64(x0 + 0xB8) + 0x10), dock);
            goto L_1F79F68;
            L_1F79EDC:
            if (MEM64(x21 + 0x110) == 0) {
                x0 = MEM64(x21 + 0x110);
                goto L_1F79F80;
            }
            x0 = MEM64(x21 + 0x110);
            x3 = 1;
            x8 = MEM64(MEM64(x21 + 0x110));
            goto L_1F79F54;
            L_1F79EF0:
            if (MEM64(x20 + 0x20) == 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_1F79F80;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(x20 + 0x20), dock);
            if ((t10 & 1) == 0) goto L_1F79F1C;
            Pixelfactor.IP.Engine.NpcPilot.SetDockCooldownTime(x20);
            x0 = 1;
            goto L_1F79F6C;
            L_1F79F1C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x110);
                goto L_1F79F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21 + 0x110);
            L_1F79F30:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) goto L_1F79F68;
            if (MEM64(x21 + 0x110) == 0) {
                x0 = MEM64(x21 + 0x110);
                goto L_1F79F80;
            }
            x0 = MEM64(x21 + 0x110);
            x3 = 3;
            x8 = MEM64(MEM64(x21 + 0x110));
            L_1F79F54:
            t12 = INDIRECT_CALL(MEM64(x8 + 0x2D8))(x0, x20, dock, x3, MEM64(x8 + 0x2E0), x5, x6, x7);
            L_1F79F68:
            x0 = 0;
            L_1F79F6C:
            return x0;
            L_1F79F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F78858 Offset: 0x1F78858
        private void UpdateIdleFleet()
        {
            if ((*(0x3B0AF58) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F788A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF58) = 1;
            L_1F788A0:
            if (this.pilots == 0) goto L_1F78AC0;
            if (MEM32(this.pilots + 0x18) < 1) goto L_1F78A9C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeOrder;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F788D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeOrder;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F788D0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F78998;
            }
            if (this.pilots == 0) {
                x0 = t1;
                goto L_1F78AC0;
            }
            if (MEM32(this.pilots + 0x18) < 1) {
                x0 = t1;
                goto L_1F78998;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_1F7890C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x20);
            L_1F7890C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F78998;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F78938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F78938:
            if (*(0x3B07B16) != 0) goto L_1F78958;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F78958:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F7896C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F7896C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F78AC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F78AC0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F78AC0;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1C) == 0) goto L_1F78998;
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(this);
            L_1F78998:
            if (this.navTarget == 0) goto L_1F78AC0;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F789B8;
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 1);
            goto L_1F789F0;
            L_1F789B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F789CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.activeOrder;
            L_1F789CC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F789F0;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F78AC0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this.activeOrder);
            L_1F789F0:
            if (this.curState != 0) goto L_1F78A9C;
            if (this.navTarget == 0) goto L_1F78AC0;
            if (MEM8(this.navTarget + 0x28) != 0) goto L_1F78A9C;
            t4 = UnityEngine.Time.get_time();
            if (t4 <= this.nextRegroupCheck) goto L_1F78A9C;
            t5 = UnityEngine.Time.get_time();
            this.nextRegroupCheck = (t5 + ?);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F78A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.leader;
            L_1F78A44:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F78A9C;
            if (this.leader == 0) {
                x0 = t6;
                goto L_1F78AC0;
            }
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = MEM64(this.leader + 0x18);
                goto L_1F78AC0;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(this.leader + 0x18));
            if ((t7 & 1) == 0) goto L_1F78A9C;
            if (this.leader == 0) {
                x0 = t7;
                goto L_1F78AC0;
            }
            if (MEM64(this.leader + 0x20) == 0) {
                x0 = MEM64(this.leader + 0x20);
                goto L_1F78AC0;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(this.leader + 0x20));
            t9 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(this, t8);
            if ((t9 & 1) == 0) goto L_1F78AAC;
            L_1F78A9C:
            return;
            L_1F78AAC:
            Pixelfactor.IP.Engine.Fleet.SetTargetToGroupLeader(this); // tail call
            return;
            L_1F78AC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F78734 Offset: 0x1F78734
        private void UpdateIsInCombat()
        {
            if (this.curState != 5) {
                x0 = this;
                x19 = this;
                goto L_1F78750;
            }
            x0 = 1;
            goto L_1F78770;
            L_1F78750:
            if (this.engine == 0) goto L_1F78798;
            if (MEM64(this.engine + 0x598) == 0) {
                x0 = MEM64(this.engine + 0x598);
                goto L_1F78798;
            }
            t1 = Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentlyAttacked(MEM64(this.engine + 0x598), this, 0);
            x0 = t1;
            L_1F78770:
            Pixelfactor.IP.Engine.Fleet.set_InCombat(this, (x0 & 1));
            if (this.inCombat == 0) goto L_1F78790;
            t2 = UnityEngine.Time.get_time();
            this.lastTimeInCombat = t2;
            L_1F78790:
            return;
            L_1F78798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A3AC Offset: 0x1F7A3AC
        public bool AllowAttack()
        {
            if ((*(0x3B0AF59) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F7A3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF59) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F7A3E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7A3F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F7A3F4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F7A428;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7A440;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x358); // indirect jump / switch
            L_1F7A428:
            if (this.Settings == 0) goto L_1F7A440;
            return MEM8(this.Settings + 0x1D);
            L_1F7A440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A444 Offset: 0x1F7A444
        public bool AllowCombatInterception()
        {
            if ((*(0x3B0AF5A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F7A478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF5A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F7A478:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7A48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F7A48C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F7A4C0;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7A4D8;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x368); // indirect jump / switch
            L_1F7A4C0:
            if (this.Settings == 0) goto L_1F7A4D8;
            return MEM8(this.Settings + 0x1C);
            L_1F7A4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F78AC4 Offset: 0x1F78AC4
        private void UpdateGroupCombatInterception()
        {
            if ((*(0x3B0AF5B) & 1) != 0) {
                x19 = this;
                goto L_1F78AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF5B) = 1;
            L_1F78AFC:
            t1 = Pixelfactor.IP.Engine.Fleet.AllowAttack(this);
            if ((t1 & 1) == 0) goto L_1F78B44;
            t2 = Pixelfactor.IP.Engine.Fleet.AllowCombatInterception(this);
            if ((t2 & 1) == 0) goto L_1F78B44;
            if (this.pilots == 0) {
                x0 = t2;
                goto L_1F78BA4;
            }
            if (MEM32(this.pilots + 0x18) == 0) goto L_1F78B44;
            t3 = UnityEngine.Time.get_time();
            if (t3 > this.combatInterceptionTimeout) goto L_1F78B44;
            t4 = Pixelfactor.IP.Engine.Fleet.HasPilotsIntercepting(this);
            if ((t4 & 1) != 0) goto L_1F78B98;
            L_1F78B44:
            Pixelfactor.IP.Engine.Fleet.ClearCombatInterception(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F78B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeOrder;
            L_1F78B68:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F78B98;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F78BA4;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x1D8); // indirect jump / switch
            L_1F78B98:
            return;
            L_1F78BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A69C Offset: 0x1F7A69C
        internal bool RequestUndock(NpcPilot npcPilot)
        {
            if ((*(0x3B0AF5C) & 1) != 0) {
                x1 = npcPilot;
                x19 = npcPilot;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7A6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF5C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7A6D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F7A6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.activeOrder;
            L_1F7A6EC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F7A714;
            return 1;
            L_1F7A714:
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7A73C;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x348); // indirect jump / switch
            L_1F7A73C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F78BA8 Offset: 0x1F78BA8
        private void UpdateGroupRegrouping()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 > (this.lastStateChangeTime + 0x42700000)) {
                x19 = this;
                goto L_1F78BE4;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetPilotsMovingToFormationCount(this);
            if (t2 == 0) goto L_1F78BE4;
            return;
            L_1F78BE4:
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0); // tail call
            return;
        }

        // RVA: 0x1F7A740 Offset: 0x1F7A740
        private int GetPilotsMovingToFormationCount()
        {
            if ((*(0x3B0AF5D) & 1) != 0) {
                x19 = this;
                goto L_1F7A794;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF5D) = 1;
            L_1F7A794:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7A814;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7A7CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7A7F0;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F7A810;
            }
            x0 = t2;
            x19 = (x19 + *(0x130));
            goto L_1F7A7CC;
            L_1F7A7F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F7A7FC:
            return x19;
            L_1F7A810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7A814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7A81C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F7A858;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F7A7FC;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x21 = x0;
            L_1F7A858:
            x20 = 0;
            goto L_1F7A864;
            L_1F7A864:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F7A884;
            _Unwind_Resume(x21);
            L_1F7A884:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F78BF4 Offset: 0x1F78BF4
        private void UpdateMoveToTargetState(float elapsedTime)
        {
            if ((*(0x3B0AF5E) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_1F78CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Ai group {0} failed to find path to target. Moving to idle state" /* string literal */);
            *(0x3B0AF5E) = 1;
            f8 = f0;
            L_1F78CA0:
            local_50 = 0;
            local_58 = 0;
            local_30 = f0;
            local_38 = f0;
            if (this.navTarget == 0) goto L_1F79030;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F78D88;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F78CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F78CD8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F78D88;
            if (this.navTarget == 0) {
                x0 = t1;
                goto L_1F79030;
            }
            local_58 = MEM64(this.navTarget + 0x10);
            if ((MEM64(this.navTarget + 0x10) & 0xff) == 0) {
                x0 = t1;
                goto L_1F78D54;
            }
            local_58 = MEM64(this.navTarget + 0x10);
            System.Nullable<float>.get_Value((sp + 0x58));
            t2 = Pixelfactor.IP.Engine.Fleet.RequiresRegroup(this, x1);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F78D54;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.RequestRegroup(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F78D54;
            }
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 2);
            local_58 = 0;
            if (this.navTarget == 0) goto L_1F79030;
            MEM64(this.navTarget + 0x10) = 0;
            goto L_1F78D94;
            L_1F78D54:
            if (this.pilots == 0) goto L_1F79030;
            if (MEM32(this.pilots + 0x18) < 1) goto L_1F78D94;
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F79030;
            }
            t4 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetIsValid(this.navTarget);
            if (t4 == 0) {
                x0 = t4;
                x8 = this.navTarget;
                goto L_1F78DB0;
            }
            if (this.navTarget == 0) {
                x0 = t4;
                goto L_1F79030;
            }
            MEM8(this.navTarget + 0x28) = 0;
            L_1F78D88:
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0);
            L_1F78D94:
            return;
            L_1F78DB0:
            if (x8 == 0) goto L_1F79030;
            if (MEM8(x8 + 0x1D) == 0) goto L_1F78DD4;
            t5 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.get_IsMovingTarget(x8);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F78F90;
            }
            if (this.navTarget == 0) {
                x0 = t5;
                goto L_1F79030;
            }
            x8 = this.navTarget;
            L_1F78DD4:
            t6 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.HasStalePath(x8);
            if ((t6 & 1) != 0) goto L_1F78E4C;
            t7 = UnityEngine.Time.get_time();
            if (t7 > this.nextOrderPathFind) goto L_1F78E4C;
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F79030;
            }
            t8 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(this.navTarget);
            if (this.leader == 0) {
                x0 = t8;
                goto L_1F79030;
            }
            t9 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this.leader);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                x21 = t9;
                goto L_1F78E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            x21 = t9;
            L_1F78E38:
            t10 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F78F90;
            }
            L_1F78E4C:
            t11 = Pixelfactor.IP.Engine.Fleet.RequiresPathFind(this);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1F78F80;
            }
            t12 = Pixelfactor.IP.Engine.Fleet.FindPathToTargetWrapper(this);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_1F78F90;
            }
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1F78E7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1F78E7C:
            t13 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1F78F18;
            }
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t14 = UnityEngine.Object.get_name(this);
            if (x0 == 0) {
                x0 = t14;
                goto L_1F79030;
            }
            if (t14 == 0) {
                x0 = t14;
                x20 = x0;
                x21 = t14;
                goto L_1F78ECC;
            }
            il2cpp_helper_0xB0EA84(t14);
            if (x0 == 0) goto L_1F79038;
            x20 = x0;
            x21 = t14;
            L_1F78ECC:
            if (MEM32(x20 + 0x18) == 0) goto L_1F79034;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x23 = &slot("Ai group {0} failed to find path to target. Moving to idle state" /* string literal */);
                goto L_1F78F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x23 = &slot("Ai group {0} failed to find path to target. Moving to idle state" /* string literal */);
            L_1F78F04:
            UnityEngine.Debug.LogFormat(this, MEM64(x23), x20);
            L_1F78F18:
            if (this.navTarget == 0) goto L_1F79030;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.navTarget + 0x58);
                goto L_1F78F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.navTarget + 0x58);
            L_1F78F34:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F78F64;
            }
            if (this.navTarget == 0) {
                x0 = t15;
                goto L_1F79030;
            }
            if (MEM64(this.navTarget + 0x58) == 0) {
                x0 = MEM64(this.navTarget + 0x58);
                goto L_1F79030;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.navTarget + 0x58)) + 0x1E8))(MEM64(this.navTarget + 0x58), MEM64(MEM64(MEM64(this.navTarget + 0x58)) + 0x1F0), x2, x3, x4, x5, x6, x7);
            x0 = t16;
            L_1F78F64:
            if (this.navTarget == 0) goto L_1F79030;
            MEM8(this.navTarget + 0x28) = 0;
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0);
            goto L_1F78F90;
            L_1F78F80:
            if (this.navTarget == 0) goto L_1F79030;
            MEM8(this.navTarget + 0x6C) = 1;
            L_1F78F90:
            if (this.navTarget == 0) goto L_1F79030;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F78D88;
            if (MEM8(this.navTarget + 0x1D) == 0) goto L_1F78D94;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F79030;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) {
                x8 = this.navTarget;
                goto L_1F79024;
            }
            t17 = System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            if (this.navTarget == 0) {
                x0 = t17;
                goto L_1F79030;
            }
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = t17;
                goto L_1F79030;
            }
            t18 = Pixelfactor.IP.Engine.Fleet.NavigateToWaypoint(this, (sp + 0x30), (MEM32(MEM64(this.navTarget + 0x70) + 0x18) == 1 ? 1 : 0), x3);
            if (this.navTarget == 0) {
                x0 = t18;
                goto L_1F79030;
            }
            x8 = this.navTarget;
            x9 = (t18 & 1);
            goto L_1F79028;
            L_1F79024:
            x9 = 1;
            L_1F79028:
            MEM8(x8 + 0x6C) = x9;
            goto L_1F78D94;
            L_1F79030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F79034:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F79038:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F7A930 Offset: 0x1F7A930
        private bool RequestRegroup()
        {
            if ((*(0x3B0AF5F) & 1) != 0) {
                x19 = this;
                goto L_1F7A95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF5F) = 1;
            L_1F7A95C:
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(this);
            if ((t1 & 1) != 0) goto L_1F7A984;
            t2 = UnityEngine.Time.get_time();
            if ((t2 - this.lastStateChangeTime) >= 0) goto L_1F7A994;
            L_1F7A984:
            x0 = 0;
            L_1F7A988:
            return x0;
            L_1F7A994:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7A9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeOrder;
            L_1F7A9B0:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F7A9CC;
            x0 = 1;
            goto L_1F7A988;
            L_1F7A9CC:
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7A9EC;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x338); // indirect jump / switch
            L_1F7A9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A9F0 Offset: 0x1F7A9F0
        private void StartRegroup()
        {
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 2); // tail call
            return;
        }

        // RVA: 0x1F7B0A8 Offset: 0x1F7B0A8
        private bool IsNavpointValid(WorldNavpoint np, out string message)
        {
            if ((*(0x3B0AF60) & 1) != 0) {
                x19 = message;
                x2 = message;
                x20 = np;
                x21 = this;
                goto L_1F7B130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldNavpointTargetType));
            IL2CPP_RUNTIME_CLASS_INIT("Target type is None but the target sector {0} is not the same as the current sector ${1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The target type is outside of the bounds of the {0} sector. Local position: {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The target type is {0} but the target sector {1} is not the same as the current sector {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The target type is {0} but the target is null" /* string literal */);
            *(0x3B0AF60) = 1;
            L_1F7B130:
            MEM64(message) = 0;
            IL2CPP_WRITE_BARRIER(message, 0);
            if (MEM32(np + 0x20) != 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                x8 = MEM32(np + 0x20);
                goto L_1F7B198;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(np);
                x23 = MEM64(this + 0x20);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F7B168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(np);
            x23 = MEM64(this + 0x20);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F7B168:
            t1 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t1 & 1) == 0) goto L_1F7B194;
            x0 = "Target type is None but the target sector {0} is not the same as the current sector ${1}" /* string literal */;
            x1 = MEM64(np);
            x2 = MEM64(this + 0x20);
            goto L_1F7B2E0;
            L_1F7B194:
            x8 = MEM32(np + 0x20);
            L_1F7B198:
            if ((x8 - 1) > 1) goto L_1F7B288;
            t2 = Pixelfactor.IP.Engine.WorldNavpoint.get_TargetRootSceneObject(np);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t2;
                goto L_1F7B1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t2;
            L_1F7B1C4:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldNavpointTargetType));
                x8 = MEM32(np + 0x20);
                goto L_1F7B214;
            }
            local_0 = MEM32(np + 0x20);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Engine.WorldNavpointTargetType));
            t4 = System.String.Format("The target type is {0} but the target is null" /* string literal */, x0);
            x0 = t4;
            goto L_1F7B2E8;
            L_1F7B214:
            if ((x8 - 1) > 1) goto L_1F7B288;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x20);
                x23 = MEM64(this + 0x20);
                goto L_1F7B238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x20);
            x23 = MEM64(this + 0x20);
            L_1F7B238:
            t5 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t5 & 1) == 0) goto L_1F7B288;
            local_0 = MEM32(x20 + 0x20);
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t6 = System.String.Format("The target type is {0} but the target sector {1} is not the same as the current sector {2}" /* string literal */, x0, MEM64(x20), MEM64(this + 0x20));
            x0 = t6;
            goto L_1F7B2E8;
            L_1F7B288:
            t7 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinBounds(0);
            if ((t7 & 1) == 0) goto L_1F7B2A4;
            x0 = 1;
            goto L_1F7B2FC;
            L_1F7B2A4:
            local_0 = MEM64(x20 + 0x8);
            local_8 = MEM32(x20 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(UnityEngine.Vector3));
            x0 = "The target type is outside of the bounds of the {0} sector. Local position: {1}" /* string literal */;
            x1 = MEM64(x20);
            x2 = x0;
            L_1F7B2E0:
            t8 = System.String.Format(x0, x1, x2);
            x0 = t8;
            L_1F7B2E8:
            MEM64(message) = x0;
            IL2CPP_WRITE_BARRIER(message, x0);
            x0 = 0;
            L_1F7B2FC:
            return x0;
        }

        // RVA: 0x1F7A890 Offset: 0x1F7A890
        private bool RequiresRegroup(float maxDistanceFromNavpoint)
        {
            if ((*(0x3B0AF61) & 1) != 0) {
                f8 = f0;
                x1 = maxDistanceFromNavpoint;
                x19 = this;
                goto L_1F7A8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            *(0x3B0AF61) = 1;
            f8 = f0;
            L_1F7A8C4:
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(this);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1F7A914;
            }
            if (this.pilots == 0) {
                x0 = t1;
                goto L_1F7A92C;
            }
            if (MEM32(this.pilots + 0x18) < 2) {
                x0 = t1;
                goto L_1F7A914;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F7A92C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F7A92C;
            }
            if (MEM32(t2 + 0x378) >= 0) {
                x0 = t2;
                goto L_1F7A914;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.ArePilotsAllAtSameDock(this);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_1F7A918;
            L_1F7A914:
            x8 = 0;
            L_1F7A918:
            return (x8 & 1);
            L_1F7A92C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7B5E8 Offset: 0x1F7B5E8
        public bool get_IsAboutToEnterGate()
        {
            if ((*(0x3B0AF62) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7B624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            *(0x3B0AF62) = 1;
            L_1F7B624:
            if (this.curState != 3) goto L_1F7B638;
            L_1F7B630:
            x0 = 1;
            goto L_1F7B684;
            L_1F7B638:
            if (this.navTarget == 0) goto L_1F7B694;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F7B680;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7B694;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) goto L_1F7B680;
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            if (local_28 == 2) goto L_1F7B630;
            L_1F7B680:
            x0 = 0;
            L_1F7B684:
            return x0;
            L_1F7B694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79044 Offset: 0x1F79044
        private void UpdateGroupEnteringGate()
        {
            if ((*(0x3B0AF63) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F79090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Leaving EnteringGate state because EnteringGate is null" /* string literal */);
            *(0x3B0AF63) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F79090:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.enteringGate;
                goto L_1F790A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.enteringGate;
            L_1F790A4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F790E8;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Leaving EnteringGate state because EnteringGate is null" /* string literal */);
                goto L_1F790D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Leaving EnteringGate state because EnteringGate is null" /* string literal */);
            L_1F790D8:
            UnityEngine.Debug.LogWarning(MEM64(x20));
            goto L_1F79100;
            L_1F790E8:
            t2 = Pixelfactor.IP.Engine.Fleet.GetPilotsNotInGateTargetSector(this);
            if (t2 == 0) goto L_1F79100;
            return;
            L_1F79100:
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 0); // tail call
            return;
        }

        // RVA: 0x1F7879C Offset: 0x1F7879C
        private void SyncSectorWithLeader()
        {
            if ((*(0x3B0AF64) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F787D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF64) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F787D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F787E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.leader;
            L_1F787E4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F78848;
            if (this.leader == 0) {
                x0 = this.leader;
                goto L_1F78854;
            }
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this.leader);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                x21 = t2;
                goto L_1F78824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x20);
            x21 = t2;
            L_1F78824:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1F78848;
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this); // tail call
            return;
            L_1F78848:
            return;
            L_1F78854:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F79F84 Offset: 0x1F79F84
        public void NotifyLeaderReachedNavpoint()
        {
            if (this.curState != 1) goto L_1F79FB4;
            if (this.navTarget == 0) {
                x0 = this;
                goto L_1F79FBC;
            }
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F79FB4;
            if (MEM8(this.navTarget + 0x6C) == 0) goto L_1F79FB4;
            Pixelfactor.IP.Engine.Fleet.OnLeaderReachedNavpoint(this); // tail call
            return;
            L_1F79FB4:
            return;
            L_1F79FBC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F7B844 Offset: 0x1F7B844
        private void OnLeaderReachedNavpoint()
        {
            if ((*(0x3B0AF65) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7B870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            *(0x3B0AF65) = 1;
            L_1F7B870:
            if (this.navTarget == 0) goto L_1F7B8E8;
            if (MEM64(this.navTarget + 0x70) == 0) goto L_1F7B8E8;
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) {
                x8 = this.navTarget;
                goto L_1F7B8B8;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.HandleWaypointReached(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F7B8B0;
            }
            Pixelfactor.IP.Engine.Fleet.RemoveNextWaypoint(this);
            if (this.navTarget == 0) goto L_1F7B8E8;
            MEM8(this.navTarget + 0x6C) = 0;
            x8 = this.navTarget;
            goto L_1F7B8B8;
            L_1F7B8B0:
            if (this.navTarget == 0) goto L_1F7B8E8;
            x8 = this.navTarget;
            L_1F7B8B8:
            if (MEM64(x8 + 0x70) == 0) goto L_1F7B8E8;
            if (MEM32(MEM64(x8 + 0x70) + 0x18) == 0) goto L_1F7B8D4;
            return;
            L_1F7B8D4:
            MEM8(x8 + 0x6C) = 0;
            Pixelfactor.IP.Engine.Fleet.OnAllWaypointsRemoved(this); // tail call
            return;
            L_1F7B8E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7B8EC Offset: 0x1F7B8EC
        private bool HandleWaypointReached()
        {
            if ((*(0x3B0AF66) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F7B934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0AF66) = 1;
            x20 = 0x3b0a000;
            L_1F7B934:
            if (this.navTarget == 0) goto L_1F7BA0C;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7BA0C;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F7B97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F7B97C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7B9F8;
            if (x21 == 2) goto L_1F7B9F0;
            if (x21 != 1) goto L_1F7B9F8;
            if (x20 == 0) goto L_1F7B9D8;
            if (MEM8(MEM64(x20) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_1F7BA10;
            }
            if (MEM64((MEM64(MEM64(x20) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Unit)) {
                x1 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_1F7BA10;
            }
            L_1F7B9D8:
            t2 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(this, x20);
            if ((t2 & 1) != 0) goto L_1F7B9F8;
            x0 = 0;
            goto L_1F7B9FC;
            L_1F7B9F0:
            Pixelfactor.IP.Engine.Fleet.InitGateEntry(this);
            L_1F7B9F8:
            x0 = 1;
            L_1F7B9FC:
            return x0;
            L_1F7BA0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7BA10:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1F7BA98 Offset: 0x1F7BA98
        private void OnAllWaypointsRemoved()
        {
            if ((*(0x3B0AF67) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7BAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF67) = 1;
            L_1F7BAC8:
            if (this.navTarget == 0) goto L_1F7BBA8;
            MEM8(this.navTarget + 0x28) = 0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.navTarget + 0x58);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F7BAF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.navTarget + 0x58);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F7BAF0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7BB98;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F7BB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.activeOrder;
            L_1F7BB18:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t2 & 1) == 0) goto L_1F7BB98;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7BBA8;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnGroupReachedTarget(this.activeOrder);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7BB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.activeOrder;
            L_1F7BB50:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F7BB98;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7BBA8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x1A8))(this.activeOrder, MEM64(MEM64(this.activeOrder) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_1F7BB98;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7BBA8;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this.activeOrder); // tail call
            return;
            L_1F7BB98:
            return;
            L_1F7BBA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7BE20 Offset: 0x1F7BE20
        public void RemoveNpc(NpcPilot pilot)
        {
            if ((*(0x3B0AF68) & 1) != 0) {
                x1 = pilot;
                x19 = this;
                x20 = pilot;
                goto L_1F7BE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF68) = 1;
            L_1F7BE84:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7C07C;
            }
            t1 = System.Collections.Generic.List<object>.Remove(this.pilots, pilot);
            if ((t1 & 1) == 0) goto L_1F7C06C;
            if (pilot == 0) {
                x0 = t1;
                goto L_1F7C07C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x98);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F7BEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(pilot + 0x98);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7BEC4:
            t2 = UnityEngine.Object.op_Equality(x21, this);
            if ((t2 & 1) == 0) goto L_1F7BEE8;
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(pilot, 0);
            L_1F7BEE8:
            t3 = Pixelfactor.IP.Engine.Fleet.CheckCanAllUnitCloak(this);
            this.canAllUnitsCloak = (t3 & 1);
            if (this.pilots == 0) {
                x0 = t3;
                goto L_1F7C07C;
            }
            if (MEM32(this.pilots + 0x18) == 0) {
                x0 = t3;
                goto L_1F7BFA0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.leader;
                goto L_1F7BF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.leader;
            L_1F7BF1C:
            t4 = UnityEngine.Object.op_Equality(x22, pilot);
            if ((t4 & 1) == 0) {
                x21 = (this + 0x168);
                goto L_1F7BF44;
            }
            MEM64((this + 0x168)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x168), 0);
            x21 = (this + 0x168);
            L_1F7BF44:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_1F7BF58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_1F7BF58:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) != 0) goto L_1F7BF78;
            t6 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(this);
            if ((t6 & 1) == 0) goto L_1F7BF80;
            L_1F7BF78:
            Pixelfactor.IP.Engine.Fleet.DesignateLeader(this);
            L_1F7BF80:
            Pixelfactor.IP.Engine.Fleet.CacheControlledUnits(this);
            Pixelfactor.IP.Engine.Fleet.CacheControllerHullTypes(this);
            t7 = Pixelfactor.IP.Engine.Fleet.CalculateSimpleCombatRating(this);
            this.cachedCombatRating = t7;
            goto L_1F7C038;
            L_1F7BFA0:
            this.isArmed = 0;
            if (this.npcShips == 0) goto L_1F7C07C;
            MEM32(this.npcShips + 0x18) = 0;
            MEM32(this.npcShips + 0x1C) = (MEM32(this.npcShips + 0x1C) + 1);
            if (MEM32(this.npcShips + 0x18) < 1) {
                x2 = MEM32(this.npcShips + 0x18);
                goto L_1F7BFD0;
            }
            System.Array.Clear(MEM64(this.npcShips + 0x10), 0, MEM32(this.npcShips + 0x18));
            L_1F7BFD0:
            if (this.npcShipHullTypes == 0) goto L_1F7C07C;
            MEM32(this.npcShipHullTypes + 0x18) = 0;
            MEM32(this.npcShipHullTypes + 0x1C) = (MEM32(this.npcShipHullTypes + 0x1C) + 1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7BFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.activeOrder;
            L_1F7BFF8:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1F7C020;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7C07C;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this.activeOrder, 0);
            L_1F7C020:
            Pixelfactor.IP.Engine.Fleet.set_Leader(this, 0);
            this.cachedCombatRating = 0;
            Pixelfactor.IP.Engine.Fleet.OnAllPilotsRemoved(this);
            L_1F7C038:
            this.lastTimeCachedCargoUsageStats = -0x800001;
            this.lastTimeCachedTotalCargoCapacity = -0x800001;
            if (this.pilots == 0) goto L_1F7C07C;
            if (MEM32(this.pilots + 0x18) < 1) goto L_1F7C06C;
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(this); // tail call
            return;
            L_1F7C06C:
            return;
            L_1F7C07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7C888 Offset: 0x1F7C888
        internal void RecacheControlledUnits()
        {
            Pixelfactor.IP.Engine.Fleet.CacheControlledUnits(this);
            Pixelfactor.IP.Engine.Fleet.CacheControllerHullTypes(this);
            t1 = Pixelfactor.IP.Engine.Fleet.CalculateSimpleCombatRating(this);
            this.cachedCombatRating = t1;
            this.lastTimeCachedCargoUsageStats = -0x800001;
            this.lastTimeCachedTotalCargoCapacity = -0x800001;
            return;
        }

        // RVA: 0x1F7C2F8 Offset: 0x1F7C2F8
        private void CacheControlledUnits()
        {
            if ((*(0x3B0AF69) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7C36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF69) = 1;
            L_1F7C36C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            this.isArmed = 0;
            if (this.npcShips == 0) goto L_1F7C48C;
            MEM32(this.npcShips + 0x18) = 0;
            MEM32(this.npcShips + 0x1C) = (MEM32(this.npcShips + 0x1C) + 1);
            if (MEM32(this.npcShips + 0x18) < 1) {
                x2 = MEM32(this.npcShips + 0x18);
                goto L_1F7C3A4;
            }
            System.Array.Clear(MEM64(this.npcShips + 0x10), 0, MEM32(this.npcShips + 0x18));
            L_1F7C3A4:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7C48C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7C3E8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7C460;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F7C484;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x20);
                goto L_1F7C414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x20);
            L_1F7C414:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7C3E8;
            }
            Pixelfactor.IP.Engine.Fleet.AddNpcShipInternal(this, MEM64(x24 + 0x20));
            if (this.isArmed == 0) goto L_1F7C444;
            x8 = 1;
            goto L_1F7C458;
            L_1F7C444:
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_1F7C488;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsArmed(MEM64(x24 + 0x18));
            x0 = t4;
            x8 = (t4 & 1);
            L_1F7C458:
            this.isArmed = x8;
            goto L_1F7C3E8;
            L_1F7C460:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7C46C:
            return;
            L_1F7C484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7C4A8;
            L_1F7C4A8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7C4DC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F7C46C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F7C4DC:
            x20 = 0;
            goto L_1F7C4E8;
            L_1F7C4E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7C500;
            _Unwind_Resume(x19);
            L_1F7C500:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7C8BC Offset: 0x1F7C8BC
        private void AddNpcShipInternal(UnitComponentHolder ship)
        {
            if ((*(0x3B0AF6A) & 1) != 0) {
                x1 = ship;
                x19 = ship;
                x20 = this;
                goto L_1F7C8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Add()));
            *(0x3B0AF6A) = 1;
            L_1F7C8EC:
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F7C964;
            }
            MEM32(this.npcShips + 0x1C) = (MEM32(this.npcShips + 0x1C) + 1);
            if (MEM64(this.npcShips + 0x10) == 0) {
                x0 = this.npcShips;
                goto L_1F7C964;
            }
            if (MEM64(this.npcShips + 0x18) >= MEM32(MEM64(this.npcShips + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<UnitComponentHolder>.Add());
                goto L_1F7C948;
            }
            MEM32(this.npcShips + 0x18) = (MEM64(this.npcShips + 0x18) + 1);
            MEM64((MEM64(this.npcShips + 0x10) + MEM64(this.npcShips + 0x18)) + 0x20) = ship;
            IL2CPP_WRITE_BARRIER(((MEM64(this.npcShips + 0x10) + MEM64(this.npcShips + 0x18)) + 0x20), ship); // tail call
            return;
            L_1F7C948:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.npcShips + 0x10) + MEM64(this.npcShips + 0x18)) + 0x20), ship); // tail call
            return;
            L_1F7C964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7C968 Offset: 0x1F7C968
        private void AddNpcPilotInternal(NpcPilot npcPilot)
        {
            if ((*(0x3B0AF6B) & 1) != 0) {
                x0 = this;
                x1 = npcPilot;
                x19 = npcPilot;
                x20 = this;
                goto L_1F7C9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF6B) = 1;
            L_1F7C9D8:
            if (npcPilot == 0) goto L_1F7CBB0;
            if (this.pilots == 0) goto L_1F7CBB0;
            if (MEM32(this.pilots + 0x18) == 0) {
                x8 = this.pilots;
                goto L_1F7CA24;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(npcPilot + 0x20);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F7CA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(npcPilot + 0x20);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F7CA08:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.pilots;
                goto L_1F7CAB4;
            }
            if (this.pilots == 0) {
                x0 = t1;
                goto L_1F7CBB0;
            }
            x0 = t1;
            x8 = this.pilots;
            L_1F7CA24:
            MEM32(x8 + 0x1C) = (MEM32(x8 + 0x1C) + 1);
            if (MEM64(x8 + 0x10) == 0) goto L_1F7CBB0;
            if (MEM64(x8 + 0x18) >= MEM32(MEM64(x8 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<NpcPilot>.Add());
                goto L_1F7CA84;
            }
            MEM32(x8 + 0x18) = (MEM64(x8 + 0x18) + 1);
            MEM64((MEM64(x8 + 0x10) + MEM64(x8 + 0x18)) + 0x20) = npcPilot;
            IL2CPP_WRITE_BARRIER(((MEM64(x8 + 0x10) + MEM64(x8 + 0x18)) + 0x20), npcPilot); // tail call
            return;
            L_1F7CA84:
            System.Collections.Generic.List<object>.AddWithResize(x8, npcPilot); // tail call
            return;
            L_1F7CAB4:
            if (x8 == 0) goto L_1F7CBB0;
            x22 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.Insert()));
            x26 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            L_1F7CACC:
            if (x22 >= MEM32(x8 + 0x18)) goto L_1F7CB84;
            t2 = System.Collections.Generic.List<object>.get_Item(x8, x22);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F7CBB0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(t2 + 0x20);
                goto L_1F7CB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(t2 + 0x20);
            L_1F7CB04:
            t3 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1F7CB6C;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1F7CBB0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F7CBB0;
            }
            if (this.pilots == 0) {
                x0 = t4;
                goto L_1F7CBB0;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(this.pilots, x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F7CBB0;
            }
            if (MEM64(t5 + 0x20) == 0) {
                x0 = MEM64(t5 + 0x20);
                goto L_1F7CBB0;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(MEM64(t5 + 0x20));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F7CBB0;
            }
            if (MEM32(t4 + 0x18) <= MEM32(t6 + 0x18)) {
                x0 = t6;
                goto L_1F7CB7C;
            }
            x0 = t6;
            L_1F7CB6C:
            if (this.pilots != 0) {
                x22 = (x22 + 1);
                x8 = this.pilots;
                goto L_1F7CACC;
            }
            goto L_1F7CBB0;
            L_1F7CB7C:
            if (this.pilots == 0) goto L_1F7CBB0;
            x8 = this.pilots;
            L_1F7CB84:
            System.Collections.Generic.List<object>.Insert(x8, x22, npcPilot); // tail call
            return;
            L_1F7CBB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7C50C Offset: 0x1F7C50C
        private void CacheControllerHullTypes()
        {
            if ((*(0x3B0AF6C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7C58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF6C) = 1;
            L_1F7C58C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShipHullTypes == 0) goto L_1F7C6FC;
            MEM32(this.npcShipHullTypes + 0x18) = 0;
            MEM32(this.npcShipHullTypes + 0x1C) = (MEM32(this.npcShipHullTypes + 0x1C) + 1);
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F7C6FC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            L_1F7C5F4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7C6C8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F7C618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0a000;
            L_1F7C618:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7C5F4;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F7C6EC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x188);
                goto L_1F7C644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x188);
            L_1F7C644:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7C5F4;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F7C6F0;
            }
            if (this.npcShipHullTypes == 0) {
                x0 = t5;
                goto L_1F7C6F4;
            }
            MEM32(this.npcShipHullTypes + 0x1C) = (MEM32(this.npcShipHullTypes + 0x1C) + 1);
            if (MEM64(this.npcShipHullTypes + 0x10) == 0) {
                x0 = t5;
                x1 = MEM32(t5 + 0x9C);
                goto L_1F7C6F8;
            }
            if (MEM64(this.npcShipHullTypes + 0x18) >= MEM32(MEM64(this.npcShipHullTypes + 0x10) + 0x18)) {
                x1 = MEM32(t5 + 0x9C);
                x21 = this.npcShipHullTypes;
                x9 = MEM64(x25);
                goto L_1F7C6B0;
            }
            MEM32(this.npcShipHullTypes + 0x18) = (MEM64(this.npcShipHullTypes + 0x18) + 1);
            MEM32((MEM64(this.npcShipHullTypes + 0x10) + MEM64(this.npcShipHullTypes + 0x18)) + 0x20) = MEM32(t5 + 0x9C);
            x0 = t5;
            goto L_1F7C5F4;
            L_1F7C6B0:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x21, x1);
            goto L_1F7C5F4;
            L_1F7C6C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7C6D4:
            return;
            L_1F7C6EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C6F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C6FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7C724;
            L_1F7C724:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7C758;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F7C6D4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F7C758:
            x20 = 0;
            goto L_1F7C764;
            L_1F7C764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7C77C;
            _Unwind_Resume(x19);
            L_1F7C77C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7C270 Offset: 0x1F7C270
        private void OnAllPilotsRemoved()
        {
            if (this.AllPilotsRemoved == 0) {
                x0 = this;
                x19 = this;
                goto L_1F7C294;
            }
            t1 = INDIRECT_CALL(MEM64(this.AllPilotsRemoved + 0x18))(MEM64(this.AllPilotsRemoved + 0x40), this, MEM64(this.AllPilotsRemoved + 0x28), x3, x4, x5, x6, x7);
            x0 = t1;
            L_1F7C294:
            if (this.Settings == 0) goto L_1F7C2B8;
            if (MEM8(this.Settings + 0x38) == 0) goto L_1F7C2B0;
            Pixelfactor.IP.Engine.Fleet.SafeDestroy(this); // tail call
            return;
            L_1F7C2B0:
            return;
            L_1F7C2B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7CBB4 Offset: 0x1F7CBB4
        public void SafeDestroy()
        {
            if ((*(0x3B0AF6D) & 1) != 0) {
                x19 = this;
                goto L_1F7CC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF6D) = 1;
            L_1F7CC0C:
            Pixelfactor.IP.Engine.Fleet.ClearOrders(this);
            Pixelfactor.IP.Engine.Fleet.set_Faction(this, 0);
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7CD58;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(this.pilots);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F7CD58;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x0 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F7CCB4;
            }
            x0 = t1;
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1F7CC58:
            if (x24 >= x8) goto L_1F7CD5C;
            if (MEM64((x20 + x24) + 0x20) == 0) goto L_1F7CD58;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64((x20 + x24) + 0x20);
                x22 = MEM64(MEM64((x20 + x24) + 0x20) + 0x98);
                goto L_1F7CC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64((x20 + x24) + 0x20);
            x22 = MEM64(MEM64((x20 + x24) + 0x20) + 0x98);
            L_1F7CC80:
            t2 = UnityEngine.Object.op_Equality(x22, this);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7CCA4;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x21, 0);
            L_1F7CCA4:
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F7CC58;
            }
            L_1F7CCB4:
            if (this.pilots == 0) goto L_1F7CD58;
            MEM32(this.pilots + 0x18) = 0;
            MEM32(this.pilots + 0x1C) = (MEM32(this.pilots + 0x1C) + 1);
            if (MEM32(this.pilots + 0x18) < 1) {
                x2 = MEM32(this.pilots + 0x18);
                goto L_1F7CCE0;
            }
            System.Array.Clear(MEM64(this.pilots + 0x10), 0, MEM32(this.pilots + 0x18));
            L_1F7CCE0:
            if (this.npcShips == 0) goto L_1F7CD58;
            MEM32(this.npcShips + 0x18) = 0;
            MEM32(this.npcShips + 0x1C) = (MEM32(this.npcShips + 0x1C) + 1);
            if (MEM32(this.npcShips + 0x18) < 1) {
                x2 = MEM32(this.npcShips + 0x18);
                goto L_1F7CD0C;
            }
            System.Array.Clear(MEM64(this.npcShips + 0x10), 0, MEM32(this.npcShips + 0x18));
            L_1F7CD0C:
            Pixelfactor.IP.Engine.Fleet.set_Engine(this, 0);
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F7CD3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t3;
            L_1F7CD3C:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1F7CD58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7CD5C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F7CEF4 Offset: 0x1F7CEF4
        public void AddNpc(NpcPilot npcPilot)
        {
            if ((*(0x3B0AF6E) & 1) != 0) {
                x1 = npcPilot;
                x19 = this;
                x20 = npcPilot;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F7CF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Trying to add null pilot" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot add pilot {1} to the fleet because it does not have a controlled unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot add pilot {1} to the fleet because it is not pilottable" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot add AIUnitController {0} as it is missing Person component" /* string literal */);
            *(0x3B0AF6E) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7CF94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F7CFA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F7CFA4:
            t1 = UnityEngine.Object.op_Equality(npcPilot, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F7CFE0;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Trying to add null pilot" /* string literal */);
                goto L_1F7CFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Trying to add null pilot" /* string literal */);
            L_1F7CFD8:
            goto L_1F7D208;
            L_1F7CFE0:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7D2DC;
            }
            t2 = System.Collections.Generic.List<object>.Contains(this.pilots, x20);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7D014;
            }
            L_1F7D000:
            return;
            L_1F7D014:
            if (x20 == 0) goto L_1F7D2DC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x58);
                goto L_1F7D02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0x58);
            L_1F7D02C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F7D074;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x18);
                goto L_1F7D054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0x18);
            L_1F7D054:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7D090;
            }
            x8 = &slot("{0}: Cannot add pilot {1} to the fleet because it does not have a controlled unit" /* string literal */);
            goto L_1F7D1D8;
            L_1F7D074:
            t5 = System.String.Format("Cannot add AIUnitController {0} as it is missing Person component" /* string literal */, x20);
            x0 = t5;
            goto L_1F7D1EC;
            L_1F7D090:
            if (MEM64(x20 + 0x18) == 0) goto L_1F7D2DC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x18) + 0x88);
                goto L_1F7D0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20 + 0x18) + 0x88);
            L_1F7D0AC:
            t6 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t6 & 1) != 0) goto L_1F7D1D0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x18);
                goto L_1F7D0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(x20 + 0x18);
            L_1F7D0DC:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(x21);
            if ((t7 & 1) == 0) goto L_1F7D1D0;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = MEM64(x20 + 0x58);
                goto L_1F7D2DC;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(x20 + 0x58), this.faction);
            if (MEM64(x20 + 0x18) == 0) goto L_1F7D2DC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x18) + 0xA8);
                x22 = this.faction;
                goto L_1F7D120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20 + 0x18) + 0xA8);
            x22 = this.faction;
            L_1F7D120:
            t8 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t8 & 1) == 0) goto L_1F7D148;
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1F7D2DC;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(MEM64(x20 + 0x18), this.faction);
            L_1F7D148:
            t9 = Pixelfactor.IP.Engine.Fleet.CheckCanAllUnitCloak(this);
            this.canAllUnitsCloak = (t9 & 1);
            Pixelfactor.IP.Engine.Fleet.AddNpcPilotInternal(this, x20);
            Pixelfactor.IP.Engine.Fleet.AddNpcShipInternal(this, MEM64(x20 + 0x20));
            if (MEM64(x20 + 0x18) == 0) goto L_1F7D2DC;
            if (MEM64(MEM64(x20 + 0x18) + 0xE0) == 0) goto L_1F7D2DC;
            if (this.npcShipHullTypes == 0) {
                x0 = this.npcShipHullTypes;
                goto L_1F7D2DC;
            }
            MEM32(this.npcShipHullTypes + 0x1C) = (MEM32(this.npcShipHullTypes + 0x1C) + 1);
            if (MEM64(this.npcShipHullTypes + 0x10) == 0) {
                x0 = this.npcShipHullTypes;
                x1 = MEM32(MEM64(MEM64(x20 + 0x18) + 0xE0) + 0x9C);
                goto L_1F7D2DC;
            }
            if (MEM64(this.npcShipHullTypes + 0x18) >= MEM32(MEM64(this.npcShipHullTypes + 0x10) + 0x18)) {
                x0 = this.npcShipHullTypes;
                x1 = MEM32(MEM64(MEM64(x20 + 0x18) + 0xE0) + 0x9C);
                x9 = methodof(System.Collections.Generic.List<ShipHullType>.Add());
                goto L_1F7D224;
            }
            MEM32(this.npcShipHullTypes + 0x18) = (MEM64(this.npcShipHullTypes + 0x18) + 1);
            MEM32((MEM64(this.npcShipHullTypes + 0x10) + MEM64(this.npcShipHullTypes + 0x18)) + 0x20) = MEM32(MEM64(MEM64(x20 + 0x18) + 0xE0) + 0x9C);
            x1 = MEM32(MEM64(MEM64(x20 + 0x18) + 0xE0) + 0x9C);
            goto L_1F7D234;
            L_1F7D1D0:
            x8 = &slot("{0}: Cannot add pilot {1} to the fleet because it is not pilottable" /* string literal */);
            L_1F7D1D8:
            t10 = System.String.Format(MEM64(x8), this, x20);
            x0 = t10;
            L_1F7D1EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F7D204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_1F7D204:
            L_1F7D208:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
            L_1F7D224:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, x1);
            L_1F7D234:
            if (this.isArmed == 0) goto L_1F7D244;
            x8 = 1;
            goto L_1F7D258;
            L_1F7D244:
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1F7D2DC;
            }
            t11 = Pixelfactor.IP.Engine.Unit.get_IsArmed(MEM64(x20 + 0x18));
            x8 = (t11 & 1);
            L_1F7D258:
            this.isArmed = x8;
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1F7D2DC;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CombatRating(MEM64(x20 + 0x18));
            this.cachedCombatRating = (this.cachedCombatRating + t12);
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x20, this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F7D29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.leader;
            L_1F7D29C:
            t13 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t13 & 1) != 0) goto L_1F7D2BC;
            t14 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(this);
            if ((t14 & 1) == 0) goto L_1F7D2C4;
            L_1F7D2BC:
            Pixelfactor.IP.Engine.Fleet.DesignateLeader(this);
            L_1F7D2C4:
            Pixelfactor.IP.Engine.Fleet.SetFormationPositions(this);
            this.lastTimeCachedCargoUsageStats = -0x800001;
            this.lastTimeCachedTotalCargoCapacity = -0x800001;
            goto L_1F7D000;
            L_1F7D2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7D2E0 Offset: 0x1F7D2E0
        private void LogIfMaxPilotsExceeded()
        {
            if ((*(0x3B0AF6F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7D344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Adding pilot will exceed maximum allowable pilots ({1})" /* string literal */);
            *(0x3B0AF6F) = 1;
            L_1F7D344:
            if (this.pilots == 0) goto L_1F7D450;
            if (MEM32(this.pilots + 0x18) != 8) goto L_1F7D43C;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t1 = UnityEngine.Object.get_name(this);
            if (x0 == 0) {
                x0 = t1;
                goto L_1F7D450;
            }
            if (t1 == 0) {
                x0 = t1;
                x20 = x0;
                x21 = t1;
                goto L_1F7D39C;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_1F7D458;
            x20 = x0;
            x21 = t1;
            L_1F7D39C:
            if (MEM32(x20 + 0x18) == 0) goto L_1F7D454;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            local_c = 8;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (x0 == 0) {
                x21 = x0;
                goto L_1F7D3EC;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1F7D458;
            x21 = x0;
            L_1F7D3EC:
            if (MEM32(x20 + 0x18) <= 1) goto L_1F7D454;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("{0}: Adding pilot will exceed maximum allowable pilots ({1})" /* string literal */);
                goto L_1F7D428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("{0}: Adding pilot will exceed maximum allowable pilots ({1})" /* string literal */);
            L_1F7D428:
            UnityEngine.Debug.LogWarningFormat(this, MEM64(x22), x20);
            L_1F7D43C:
            return;
            L_1F7D450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7D454:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F7D458:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F78300 Offset: 0x1F78300
        public void DesignateLeader()
        {
            if ((*(0x3B0AF70) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F7836C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF70) = 1;
            x20 = 0x3b0a000;
            L_1F7836C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F784B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F783C0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F78470;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F783E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F783E4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F783C0;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1F784A4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x18);
                goto L_1F78410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x18);
            L_1F78410:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F783C0;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_1F784A8;
            }
            if (MEM64(x22 + 0x90) == 0) {
                x0 = t4;
                goto L_1F784AC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f9 = MEM32(MEM64(x22 + 0x90) + 0x3C);
                goto L_1F78444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f9 = MEM32(MEM64(x22 + 0x90) + 0x3C);
            L_1F78444:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            f8 = ((((f9 > f8 ? 1 : 0) | t5) & 1) != 0 ? f9 : f8);
            x0 = t5;
            x20 = ((((f9 > f8 ? 1 : 0) | t5) & 1) != 0 ? x21 : x20);
            goto L_1F783C0;
            L_1F78470:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7847C:
            Pixelfactor.IP.Engine.Fleet.set_Leader(this, x20);
            return;
            L_1F784A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F784A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F784AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F784B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F784D8;
            L_1F784D8:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F7850C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F7847C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x21 = x0;
            L_1F7850C:
            x22 = 0;
            goto L_1F78518;
            L_1F78518:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1F78530;
            _Unwind_Resume(x21);
            L_1F78530:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7C7BC Offset: 0x1F7C7BC
        public void SetFormationPositions()
        {
            if ((*(0x3B0AF71) & 1) != 0) {
                x19 = this;
                goto L_1F7C7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            *(0x3B0AF71) = 1;
            L_1F7C7F4:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7C884;
            }
            if (MEM32(this.pilots + 0x18) < 1) goto L_1F7C868;
            if (MEM32(this.pilots + 0x18) != 1) goto L_1F7C874;
            t1 = System.Collections.Generic.List<object>.get_Item(this.pilots, 0);
            if (*(0x3B0666F) != 0) {
                x0 = t1;
                x19 = t1;
                goto L_1F7C844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t1;
            L_1F7C844:
            if (x19 == 0) goto L_1F7C884;
            MEM64(x19 + 0xFC) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32((x19 + 0xFC) + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1F7C868:
            return;
            L_1F7C874:
            Pixelfactor.IP.Engine.Fleet.AssignCachedFormationPositions(x19); // tail call
            return;
            L_1F7C884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7D6F8 Offset: 0x1F7D6F8
        public float CalculatePreferredMoveSpeed(float minMovementSpeed)
        {
            if ((*(0x3B0AF72) & 1) != 0) {
                f8 = f0;
                x1 = minMovementSpeed;
                x19 = this;
                goto L_1F7D738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0AF72) = 1;
            f8 = f0;
            L_1F7D738:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7D784;
            }
            if (MEM8(this.navTarget + 0x28) == 0) {
                f8 = (f8 * *(0x2B42328));
                x0 = this.navTarget;
                goto L_1F7D770;
            }
            if (MEM8(this.navTarget + 0x8C) == 0) {
                f8 = (f8 * *(0x2B42328));
                x0 = (this.navTarget + 0x8C);
                goto L_1F7D770;
            }
            t1 = System.Nullable<float>.get_Value((this.navTarget + 0x8C));
            f8 = ((f8 * *(0x2B42328)) * t1);
            L_1F7D770:
            return x0;
            L_1F7D784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7853C Offset: 0x1F7853C
        public void UpdateMoveSpeed()
        {
            if ((*(0x3B0AF73) & 1) != 0) {
                x19 = this;
                goto L_1F78594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0AF73) = 1;
            L_1F78594:
            local_28 = 0;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdateMoveSpeedTime) goto L_1F7871C;
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(this);
            t3 = Pixelfactor.IP.Engine.Fleet.CalculatePreferredMoveSpeed(this, x1);
            this.preferredSpeed = t3;
            t4 = Pixelfactor.IP.Engine.Fleet.CalculateMoveSpeed(this);
            this.movementSpeed = t4;
            if (this.curState != 1) {
                f9 = ?;
                goto L_1F786EC;
            }
            if (this.navTarget == 0) goto L_1F78730;
            if (MEM64(this.navTarget + 0x70) == 0) goto L_1F78730;
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) {
                f9 = ?;
                goto L_1F786EC;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(this);
            if ((t5 & 1) != 0) {
                f9 = ?;
                x0 = t5;
                goto L_1F786EC;
            }
            if (this.navTarget == 0) {
                x0 = t5;
                goto L_1F78730;
            }
            local_28 = MEM64(this.navTarget + 0x10);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F78730;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F78730;
            }
            if (MEM32(t6 + 0x4BC) >= 0) {
                f9 = ?;
                x0 = t6;
                goto L_1F786EC;
            }
            if ((MEM64(this.navTarget + 0x10) & 0xff) == 0) {
                f9 = ?;
                x0 = t6;
                goto L_1F786EC;
            }
            if (this.navTarget == 0) {
                x0 = t6;
                goto L_1F78730;
            }
            local_28 = MEM64(this.navTarget + 0x10);
            t7 = System.Nullable<float>.get_Value((sp + 0x28));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F78730;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F78730;
            }
            if (this.engine == 0) {
                x0 = t8;
                goto L_1F78730;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F78730;
            }
            if (this.engine == 0) {
                x0 = t9;
                goto L_1F78730;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F78730;
            }
            this.movementSpeed = (this.movementSpeed * max((? - ((t7 - MEM32(t8 + 0x4BC)) / (MEM32(t9 + 0x4C0) - MEM32(t10 + 0x4BC)))), 0));
            f9 = ?;
            x0 = t10;
            L_1F786EC:
            local_28 = 0;
            if (this.navTarget == 0) goto L_1F78730;
            MEM64(this.navTarget + 0x10) = 0;
            t11 = UnityEngine.Time.get_time();
            this.nextUpdateMoveSpeedTime = (t11 + (MEM8(this + 0x18) == 0 ? ? : f9));
            L_1F7871C:
            return;
            L_1F78730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7D7F4 Offset: 0x1F7D7F4
        public void NotifyNpcPilotDistanceFromNavpoint(NpcPilot npcPilot, float distance)
        {
            if ((*(0x3B0AF74) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = npcPilot;
                x19 = this;
                x2 = distance;
                goto L_1F7D844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0AF74) = 1;
            f8 = f0;
            L_1F7D844:
            local_8 = 0;
            if (this.navTarget == 0) goto L_1F7D8D0;
            local_8 = MEM64(this.navTarget + 0x10);
            if ((MEM64(this.navTarget + 0x10) & 0xff) == 0) {
                x19 = this.navTarget;
                x20 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1F7D89C;
            }
            local_8 = MEM64(this.navTarget + 0x10);
            t1 = System.Nullable<float>.get_Value((sp + 8));
            local_0 = 0;
            x0 = sp;
            x1 = methodof(System.Nullable<float>..ctor());
            x19 = this.navTarget;
            x20 = sp;
            goto L_1F7D8B0;
            L_1F7D89C:
            local_0 = 0;
            x0 = sp;
            x1 = MEM64(x20);
            x20 = sp;
            L_1F7D8B0:
            System.Nullable<float>.ctor(x0, x1);
            MEM64(x19 + 0x10) = MEM64(x20);
            return;
            L_1F7D8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7D8D4 Offset: 0x1F7D8D4
        public float CalculateMaxPilotDistFromNavpoint(WorldNavpoint target)
        {
            if ((*(0x3B0AF75) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                goto L_1F7D94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF75) = 1;
            L_1F7D94C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7DAEC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F7D99C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7DAAC;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1F7DAE0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = 0x3b0a000;
                x22 = *(0x3B0A018);
                goto L_1F7D9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = 0x3b0a000;
            x22 = *(0x3B0A018);
            L_1F7D9C8:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7D99C;
            }
            if (MEM32(target + 0x20) != 1) goto L_1F7DA2C;
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_1F7DAE4;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(MEM64(x21 + 0x18));
            t5 = Pixelfactor.IP.Engine.WorldNavpoint.get_TargetRootSceneObject(target);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                x23 = t5;
                goto L_1F7DA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            x23 = t5;
            L_1F7DA18:
            t6 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1F7D99C;
            }
            L_1F7DA2C:
            t7 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t7;
                x23 = MEM64(this + 0x20);
                goto L_1F7DA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t7;
            x23 = MEM64(this + 0x20);
            L_1F7DA50:
            t8 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F7D99C;
            }
            Pixelfactor.IP.Engine.Fleet.GetPilotFleetFormationSectorPosition(this, x21);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_1F7DAE8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0x18)) + 0x1B8))(MEM64(x21 + 0x18), MEM64(MEM64(MEM64(x21 + 0x18)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t10 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            f8 = (f8 > t10 ? f8 : t10);
            goto L_1F7D99C;
            L_1F7DAAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7DAB8:
            return x0;
            L_1F7DAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7DAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7DAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7DAEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7DB28;
            L_1F7DB28:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7DB5C;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_1F7DAB8;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_1F7DB5C:
            x20 = 0;
            goto L_1F7DB68;
            L_1F7DB68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7DB80;
            _Unwind_Resume(x19);
            L_1F7DB80:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7DC18 Offset: 0x1F7DC18
        public void ExtendCombatInterceptionTime(float time)
        {
            if (this.curState != 5) goto L_1F7DC50;
            t1 = UnityEngine.Time.get_time();
            this.combatInterceptionTimeout = (this.combatInterceptionTimeout > (t1 + f0) ? this.combatInterceptionTimeout : (t1 + f0));
            L_1F7DC50:
            return;
        }

        // RVA: 0x1F7DB8C Offset: 0x1F7DB8C
        public Vector3 GetPilotFleetFormationSectorPosition(NpcPilot pilot)
        {
            Pixelfactor.IP.Engine.Fleet.GetLocalFormationPositionForPilot(this, pilot);
            t1 = INDIRECT_CALL(MEM64(this.cargoBayClassesCache + 0x1B8))(this, MEM64(this.cargoBayClassesCache + 0x1C0), x2, x3, x4, x5, x6, x7);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F7DC14;
            }
            UnityEngine.Transform.get_localRotation(t2);
            t3 = UnityEngine.Quaternion.op_Multiply(0, x1);
            return t3;
            L_1F7DC14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7D7AC Offset: 0x1F7D7AC
        public float CalculateMoveSpeed()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(this);
            t2 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(this);
            if ((t2 & 1) == 0) {
                x19 = this;
                goto L_1F7D7D4;
            }
            x0 = t2;
            goto L_1F7D7E8;
            L_1F7D7D4:
            t3 = Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(this);
            L_1F7D7E8:
            return x0;
        }

        // RVA: 0x1F77234 Offset: 0x1F77234
        public void SetPositionToLeaderShipPosition()
        {
            if ((*(0x3B0AF76) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F77270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF76) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F77270:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F77284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.leader;
            L_1F77284:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F773F8;
            if (this.leader == 0) {
                x0 = t1;
                goto L_1F7740C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.leader + 0x18);
                goto L_1F772B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.leader + 0x18);
            L_1F772B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F773F8;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F7740C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                goto L_1F772E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x20);
            L_1F772E0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F773F8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this + 0x20);
                x22 = MEM64(x20 + 0x20);
                goto L_1F7730C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this + 0x20);
            x22 = MEM64(x20 + 0x20);
            L_1F7730C:
            t4 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t4 & 1) == 0) goto L_1F7733C;
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this, MEM64(x20 + 0x20));
            if (this.navTarget == 0) goto L_1F7740C;
            MEM8(this.navTarget + 0x28) = 0;
            L_1F7733C:
            t5 = UnityEngine.Component.get_transform(this);
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t6;
                goto L_1F7740C;
            }
            UnityEngine.Transform.set_localPosition(t5, 0);
            t7 = UnityEngine.Component.get_transform(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F7740C;
            }
            UnityEngine.Transform.get_localRotation(t7);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t8 = UnityEngine.Component.get_transform(this);
            t9 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t8 == 0) {
                x0 = t9;
                goto L_1F7740C;
            }
            UnityEngine.Transform.set_localRotation(t8, 0); // tail call
            return;
            L_1F773F8:
            return;
            L_1F7740C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7DC5C Offset: 0x1F7DC5C
        public DockedPreference GetPreferToDockWhenIdle()
        {
            if ((*(0x3B0AF77) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F7DC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF77) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F7DC90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7DCA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F7DCA4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F7DCD4;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7DCEC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x2F8))(this.activeOrder, MEM64(MEM64(this.activeOrder) + 0x300), x2, x3, x4, x5, x6, x7);
            if (t2 != 0) {
                x0 = t2;
                goto L_1F7DCE0;
            }
            x0 = t2;
            L_1F7DCD4:
            if (this.Settings == 0) goto L_1F7DCEC;
            x0 = MEM32(this.Settings + 0x30);
            L_1F7DCE0:
            return x0;
            L_1F7DCEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F76C8C Offset: 0x1F76C8C
        public void NpcPilotsControlShips()
        {
            if ((*(0x3B0AF78) & 1) != 0) {
                x19 = this;
                goto L_1F76D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AF78) = 1;
            L_1F76D04:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F76E48;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F76D58:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F76E10;
            }
            if (x26 == 0) {
                x0 = t2;
                goto L_1F76E38;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(x26 + 0x18);
                goto L_1F76D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(x26 + 0x18);
            L_1F76D84:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F76D58;
            }
            if (MEM64(x26 + 0x18) == 0) {
                x0 = t3;
                goto L_1F76E3C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x26 + 0x18) + 0xA8);
                x21 = this.faction;
                goto L_1F76DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(MEM64(x26 + 0x18) + 0xA8);
            x21 = this.faction;
            L_1F76DB8:
            t4 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F76D58;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(x26 + 0x18);
                goto L_1F76DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(x26 + 0x18);
            L_1F76DE0:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(x20);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F76D58;
            }
            if (MEM64(x26 + 0x18) == 0) {
                x0 = t5;
                goto L_1F76E40;
            }
            if (MEM64(MEM64(x26 + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(x26 + 0x18) + 0x88);
                goto L_1F76E44;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(MEM64(x26 + 0x18) + 0x88), MEM64(x26 + 0x58));
            goto L_1F76D58;
            L_1F76E10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F76E1C:
            return;
            L_1F76E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F76E48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F76E78;
            L_1F76E78:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F76EAC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F76E1C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F76EAC:
            x20 = 0;
            goto L_1F76EB8;
            L_1F76EB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F76ED0;
            _Unwind_Resume(x19);
            L_1F76ED0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7DCF0 Offset: 0x1F7DCF0
        public void AssignNextOrderIfNoCurrentOrder()
        {
            if ((*(0x3B0AF79) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F7DD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF79) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F7DD24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F7DD38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F7DD38:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7DD5C;
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(this); // tail call
            return;
            L_1F7DD5C:
            return;
        }

        // RVA: 0x1F79FC0 Offset: 0x1F79FC0
        public void AssignNextOrder()
        {
            if ((*(0x3B0AF7A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F79FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF7A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F79FF4:
            t1 = Pixelfactor.IP.Engine.Fleet.TakeNextOrder(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F7A014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F7A014:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F7A04C;
            Pixelfactor.IP.Engine.Fleet.set_ActiveOrder(this, x20);
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7A058;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.Init(this.activeOrder); // tail call
            return;
            L_1F7A04C:
            return;
            L_1F7A058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7DE68 Offset: 0x1F7DE68
        public bool ShouldRaiseDialogEvent()
        {
            if ((*(0x3B0AF7B) & 1) != 0) {
                x19 = this;
                goto L_1F7DE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF7B) = 1;
            L_1F7DE94:
            if (MEM8(this + 0x18) == 0) goto L_1F7DEDC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F7DEB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.leader;
            L_1F7DEB8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7DEDC;
            x0 = (this.inCombat == 0 ? 1 : 0);
            goto L_1F7DEE0;
            L_1F7DEDC:
            x0 = 0;
            L_1F7DEE0:
            return x0;
        }

        // RVA: 0x1F7DEEC Offset: 0x1F7DEEC
        private void RaiseDialogForNewOrder()
        {
            if ((*(0x3B0AF7C) & 1) != 0) {
                x19 = this;
                goto L_1F7DF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<DialogRequestArguments>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("TargetPilotTitle" /* string literal */);
            *(0x3B0AF7C) = 1;
            L_1F7DF50:
            if (MEM8(this + 0x18) == 0) goto L_1F7E120;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.leader;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F7DF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.leader;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F7DF74:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7E120;
            t2 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(this);
            if ((t2 & 1) != 0) goto L_1F7E120;
            if (this.leader == 0) {
                x0 = t2;
                goto L_1F7E134;
            }
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F7E134;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.leader + 0x58);
                x21 = MEM64(this.faction + 0x88);
                goto L_1F7DFBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.leader + 0x58);
            x21 = MEM64(this.faction + 0x88);
            L_1F7DFBC:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1F7E120;
            if (this.faction == 0) {
                x0 = t3;
                goto L_1F7E134;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x88);
                goto L_1F7DFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.faction + 0x88);
            L_1F7DFEC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F7E120;
            if (this.faction == 0) {
                x0 = t4;
                goto L_1F7E134;
            }
            if (MEM64(this.faction + 0x88) == 0) {
                x0 = MEM64(this.faction + 0x88);
                goto L_1F7E134;
            }
            t5 = Pixelfactor.IP.Engine.Person.get_Title(MEM64(this.faction + 0x88));
            t6 = Pixelfactor.IP.Engine.Dialog.DialogRequestArguments.Init("TargetPilotTitle" /* string literal */, t5);
            if (this.leader == 0) {
                x0 = t6;
                goto L_1F7E134;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.leader + 0x58);
                x21 = t6;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F7E05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.leader + 0x58);
            x21 = t6;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F7E05C:
            if (*(0x3B067FB) != 0) goto L_1F7E07C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F7E07C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F7E090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F7E090:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F7E134;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F7E134;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<DialogRequestArguments>.ctor(sp, x21);
            t7 = Pixelfactor.IP.Engine.Fleet.get_IsOwnedByPlayer(this);
            local_0 = 0;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            if (x20 == 0) goto L_1F7E134;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xE0), x21, this, 0);
            L_1F7E120:
            return;
            L_1F7E134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7E254 Offset: 0x1F7E254
        public void DiscoverOwnUnits()
        {
            if ((*(0x3B0AF7D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7E2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF7D) = 1;
            L_1F7E2B4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.faction == 0) goto L_1F7E384;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0xA0);
                goto L_1F7E2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.faction + 0xA0);
            L_1F7E2E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7E368;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7E384;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7E320:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7E35C;
            }
            if (this.faction == 0) {
                x0 = t3;
                goto L_1F7E378;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_1F7E37C;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_1F7E380;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(this.faction + 0xA0), *(0x18), 1);
            x0 = t4;
            goto L_1F7E320;
            L_1F7E35C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F7E368:
            return;
            L_1F7E378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7E37C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7E380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7E384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7E398;
            L_1F7E398:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7E3D4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1F7E368;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F7E3D4:
            x20 = 0;
            goto L_1F7E3E0;
            L_1F7E3E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F7E400;
            _Unwind_Resume(x19);
            L_1F7E400:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7E40C Offset: 0x1F7E40C
        public float GetAdditionalCombatTargetPriority(Unit combatTarget)
        {
            if ((*(0x3B0AF7E) & 1) != 0) {
                x1 = combatTarget;
                x19 = combatTarget;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7E448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF7E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7E448:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F7E45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.activeOrder;
            L_1F7E45C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F7E494;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7E4A8;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x1B8); // indirect jump / switch
            L_1F7E494:
            return x0;
            L_1F7E4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7E4AC Offset: 0x1F7E4AC
        public void AddSpecificTargets(List<AISpecificTarget> targets)
        {
            if ((*(0x3B0AF7F) & 1) != 0) {
                x1 = targets;
                x19 = targets;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7E4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF7F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7E4E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F7E4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.activeOrder;
            L_1F7E4FC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F7E534;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7E544;
            }
            goto MEM64(MEM64(this.activeOrder) + 0x1C8); // indirect jump / switch
            L_1F7E534:
            return;
            L_1F7E544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7E548 Offset: 0x1F7E548
        public bool RequestInterceptionInternal(NpcPilot requestor, Unit target, float requestorsDistToTarget, float targetScore, bool priorityTarget)
        {
            if ((requestorsDistToTarget & 1) != 0) goto L_1F7E568;
            t1 = Pixelfactor.IP.Engine.Fleet.IsUnitTargettedByOtherPilots(this, requestor, target);
            if ((t1 & 1) == 0) {
                f8 = f0;
                f9 = f1;
                x19 = this;
                goto L_1F7E578;
            }
            L_1F7E568:
            x0 = 1;
            L_1F7E56C:
            return x0;
            L_1F7E578:
            t2 = Pixelfactor.IP.Engine.Fleet.GetInterceptScoreThresholdFromAggression(this);
            if (t2 <= f9) goto L_1F7E590;
            L_1F7E588:
            x0 = 0;
            goto L_1F7E56C;
            L_1F7E590:
            if (this.Settings == 0) goto L_1F7E5C0;
            if (MEM32(this.Settings + 0x24) > f8) goto L_1F7E568;
            if (this.curState != 5) goto L_1F7E588;
            x0 = (MEM32(this.Settings + 0x28) > f8 ? 1 : 0);
            goto L_1F7E56C;
            L_1F7E5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7E5C4 Offset: 0x1F7E5C4
        public bool IsUnitTargettedByOtherPilots(NpcPilot exclusion, Unit target)
        {
            if ((*(0x3B0AF80) & 1) != 0) {
                x1 = exclusion;
                x19 = target;
                x2 = target;
                x20 = exclusion;
                x21 = this;
                x22 = 0x3b0a000;
                goto L_1F7E634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF80) = 1;
            x22 = 0x3b0a000;
            L_1F7E634:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7E738;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F7E680:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7E6FC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F7E6A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F7E6A4:
            t3 = UnityEngine.Object.op_Inequality(this, exclusion);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7E680;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F7E734;
            }
            if (this.ExcludeFromFactionAI != 1) {
                x0 = t3;
                goto L_1F7E680;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.offsetFromJumpgate;
                goto L_1F7E6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.offsetFromJumpgate;
            L_1F7E6DC:
            t4 = UnityEngine.Object.op_Equality(x21, target);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7E680;
            }
            x0 = t4;
            x19 = 1;
            x20 = 4;
            goto L_1F7E704;
            L_1F7E6FC:
            x19 = 0;
            x20 = 5;
            L_1F7E704:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7E710:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1F7E734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7E738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7E750;
            L_1F7E750:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7E784;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F7E78C;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_1F7E710;
            L_1F7E784:
            x20 = 0;
            goto L_1F7E798;
            L_1F7E78C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F7E798:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7E7B0;
            _Unwind_Resume(x19);
            L_1F7E7B0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7E7BC Offset: 0x1F7E7BC
        public bool IsUnderAttackBy(Unit unit)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = unit;
                goto L_1F7E7E0;
            }
            if (MEM64(this.engine + 0x598) == 0) {
                x0 = MEM64(this.engine + 0x598);
                x2 = this;
                goto L_1F7E7E0;
            }
            return Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentlyAttackedBy(MEM64(this.engine + 0x598), unit, this); // tail call
            L_1F7E7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7B07C Offset: 0x1F7B07C
        public bool get_IsUnderAttack()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F7B0A4;
            }
            if (MEM64(this.engine + 0x598) == 0) {
                x0 = MEM64(this.engine + 0x598);
                x1 = this;
                goto L_1F7B0A4;
            }
            return Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentlyAttacked(MEM64(this.engine + 0x598), this, 0); // tail call
            L_1F7B0A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7E7E4 Offset: 0x1F7E7E4
        public bool RequestInterception(NpcPilot requestor, Unit target, float requestorsDistToTarget, float targetScore, bool priorityTarget)
        {
            if ((*(0x3B0AF81) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = this;
                x1 = requestor;
                x19 = this;
                x2 = target;
                x20 = target;
                x21 = requestor;
                x22 = requestorsDistToTarget;
                x3 = requestorsDistToTarget;
                x4 = targetScore;
                x5 = priorityTarget;
                goto L_1F7E82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF81) = 1;
            f8 = f1;
            f9 = f0;
            L_1F7E82C:
            if (this.isArmed == 0) goto L_1F7E8B8;
            if (requestor == 0) goto L_1F7E91C;
            if (MEM64(requestor + 0x18) == 0) {
                x0 = MEM64(requestor + 0x18);
                goto L_1F7E91C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsArmed(MEM64(requestor + 0x18));
            if ((t1 & 1) == 0) goto L_1F7E8B8;
            t2 = Pixelfactor.IP.Engine.Fleet.CanMoveIntoCombatState(this);
            if ((t2 & 1) == 0) goto L_1F7E8B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = this.activeOrder;
                goto L_1F7E874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = this.activeOrder;
            L_1F7E874:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1F7E8D0;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7E91C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x228))(this.activeOrder, requestor, target, (requestorsDistToTarget & 1), MEM64(MEM64(this.activeOrder) + 0x230), x5, x6, x7);
            if ((t4 & 1) != 0) goto L_1F7E8F0;
            L_1F7E8B8:
            x0 = 0;
            L_1F7E8BC:
            return x0;
            L_1F7E8D0:
            t5 = Pixelfactor.IP.Engine.Fleet.RequestInterceptionInternal(this, requestor, target, (requestorsDistToTarget & 1), x4, x5);
            if ((t5 & 1) == 0) goto L_1F7E8B8;
            L_1F7E8F0:
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 5);
            t6 = UnityEngine.Time.get_time();
            this.combatInterceptionTimeout = (t6 + 0x42b40000);
            x0 = 1;
            goto L_1F7E8BC;
            L_1F7E91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7E920 Offset: 0x1F7E920
        private bool CanMoveIntoCombatState()
        {
            if (this.curState > 5) goto L_1F7E95C;
            if (((1 << this.curState) & 0x27) == 0) goto L_1F7E95C;
            t1 = Pixelfactor.IP.Engine.Fleet.AllowAttack(this);
            if ((t1 & 1) == 0) goto L_1F7E95C;
            return Pixelfactor.IP.Engine.Fleet.AllowCombatInterception(this); // tail call
            L_1F7E95C:
            return 0;
        }

        // RVA: 0x1F7E968 Offset: 0x1F7E968
        public bool AllControllersDockCooldownElapsed()
        {
            if ((*(0x3B0AF82) & 1) != 0) {
                x19 = this;
                goto L_1F7E9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF82) = 1;
            L_1F7E9BC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7EA64;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7E9F0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7EA34;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F7EA5C;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1F7EA60;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(MEM64(this + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7E9F0;
            }
            t4 = Pixelfactor.IP.Engine.NpcPilot.DockCooldownElapsed(this);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1F7E9F0;
            }
            x0 = t4;
            x19 = 4;
            goto L_1F7EA38;
            L_1F7EA34:
            x19 = 5;
            L_1F7EA38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F7EA44:
            return (x19 != 4 ? 1 : 0);
            L_1F7EA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7EA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7EA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7EA78;
            L_1F7EA78:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7EAB4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F7EABC;
            }
            x19 = 0;
            goto L_1F7EA44;
            L_1F7EAB4:
            x20 = 0;
            goto L_1F7EAC8;
            L_1F7EABC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F7EAC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F7EAE8;
            _Unwind_Resume(x19);
            L_1F7EAE8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7EAF4 Offset: 0x1F7EAF4
        public void UndockAll()
        {
            if ((*(0x3B0AF83) & 1) != 0) {
                x19 = this;
                goto L_1F7EB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF83) = 1;
            L_1F7EB48:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7EBF8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7EB8C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7EBD0;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F7EBF0;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1F7EBF4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x88);
                goto L_1F7EBEC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(MEM64(MEM64(this + 0x18) + 0x88));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7EB8C;
            }
            Pixelfactor.IP.Engine.NpcPilot.SetDockCooldownTime(this);
            goto L_1F7EB8C;
            L_1F7EBD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7EBDC:
            return;
            L_1F7EBEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7EBF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7EBF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7EBF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7EC10;
            L_1F7EC10:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7EC4C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F7EBDC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F7EC4C:
            x20 = 0;
            goto L_1F7EC58;
            L_1F7EC58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7EC78;
            _Unwind_Resume(x19);
            L_1F7EC78:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7EC84 Offset: 0x1F7EC84
        public void DockAll(Unit dock)
        {
            if ((*(0x3B0AF84) & 1) != 0) {
                x1 = dock;
                x19 = this;
                x20 = dock;
                goto L_1F7ECE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF84) = 1;
            L_1F7ECE0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7EDA0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7ED24:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7ED6C;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1F7ED98;
            }
            if (*(0x3B0A018) == 0) {
                x0 = t2;
                goto L_1F7ED9C;
            }
            if (MEM64(*(0x3B0A018) + 0x88) == 0) {
                x0 = MEM64(*(0x3B0A018) + 0x88);
                goto L_1F7ED94;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(*(0x3B0A018) + 0x88), dock);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7ED24;
            }
            Pixelfactor.IP.Engine.NpcPilot.SetDockCooldownTime(0x3b0a000);
            goto L_1F7ED24;
            L_1F7ED6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7ED78:
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this);
            return;
            L_1F7ED94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7ED98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7ED9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7EDA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7EDB8;
            L_1F7EDB8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F7EDEC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F7ED78;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F7EDEC:
            x21 = 0;
            goto L_1F7EDF8;
            L_1F7EDF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F7EE10;
            _Unwind_Resume(x20);
            L_1F7EE10:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7EE1C Offset: 0x1F7EE1C
        public bool CanDockAllAtUnit(Unit dock)
        {
            if ((*(0x3B0AF85) & 1) != 0) {
                x1 = dock;
                x19 = this;
                x20 = dock;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F7EE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AF85) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F7EE64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7EE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7EE7C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(dock);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F7EEA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1F7EEA0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F7EEE8;
            if (dock == 0) {
                x0 = t2;
                goto L_1F7EEFC;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(dock);
            if ((t3 & 1) == 0) goto L_1F7EEE8;
            if (x21 == 0) {
                x0 = t3;
                goto L_1F7EEFC;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(x21, this.npcShips); // tail call
            L_1F7EEE8:
            return 0;
            L_1F7EEFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7EF00 Offset: 0x1F7EF00
        public bool CanDockAllAtUnitIgnoreOccupancy(Unit dock)
        {
            if ((*(0x3B0AF86) & 1) != 0) {
                x1 = dock;
                x19 = this;
                x20 = dock;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F7EF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AF86) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F7EF48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7EF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7EF60:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(dock);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F7EF84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F7EF84:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F7EFB8;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F7EFCC;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangarIgnoreOccupancy(x20, this.npcShips); // tail call
            L_1F7EFB8:
            return 0;
            L_1F7EFCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7EFD0 Offset: 0x1F7EFD0
        public List<UnitComponentHolder> get_Ships()
        {
            return this.npcShips;
        }

        // RVA: 0x1F7EFD8 Offset: 0x1F7EFD8
        public void DockAllAtHomeBase()
        {
            if ((*(0x3B0AF87) & 1) != 0) {
                x19 = this;
                goto L_1F7F030;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AF87) = 1;
            L_1F7F030:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7F0F4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7F074:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7F0C8;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1F7F0E8;
            }
            if (*(0x3B0A018) == 0) {
                x0 = t2;
                goto L_1F7F0EC;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(this);
            if (MEM64(*(0x3B0A018) + 0x88) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_1F7F0F0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(*(0x3B0A018) + 0x88), t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7F074;
            }
            Pixelfactor.IP.Engine.NpcPilot.SetDockCooldownTime(0x3b0a000);
            goto L_1F7F074;
            L_1F7F0C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7F0D4:
            return;
            L_1F7F0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7F0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7F0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7F0F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7F110;
            L_1F7F110:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7F144;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F7F0D4;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F7F144:
            x20 = 0;
            goto L_1F7F150;
            L_1F7F150:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7F168;
            _Unwind_Resume(x19);
            L_1F7F168:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F76954 Offset: 0x1F76954
        public void ClearTarget()
        {
            if (this.navTarget == 0) {
                x0 = this;
                goto L_1F7696C;
            }
            MEM8(this.navTarget + 0x28) = 0;
            return;
            L_1F7696C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F7F174 Offset: 0x1F7F174
        public void SetTargetToUnit(ActiveFleetOrder requestor, Unit unit)
        {
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorObject(this, requestor, unit);
            if (unit == 0) goto L_1F7F220;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t1 & 1) == 0) goto L_1F7F20C;
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            local_10 = f0;
            local_0 = f1;
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F7F220;
            }
            if (MEM64(t2 + 0xE0) == 0) {
                x0 = t2;
                goto L_1F7F220;
            }
            if (MEM64(MEM64(t2 + 0xE0) + 0x40) == 0) {
                x0 = t2;
                goto L_1F7F220;
            }
            if (this.navTarget == 0) {
                x0 = t2;
                goto L_1F7F220;
            }
            MEM64(this.navTarget + 0x38) = ((f1 * MEM32(MEM64(MEM64(t2 + 0xE0) + 0x40) + 0x34)) * ?);
            MEM32(this.navTarget + 0x40) = ((f2 * MEM32(MEM64(MEM64(t2 + 0xE0) + 0x40) + 0x34)) * ?);
            L_1F7F20C:
            return;
            L_1F7F220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F350 Offset: 0x1F7F350
        public void SetTargetToFleet(ActiveFleetOrder requestor, Fleet fleet)
        {
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorObject(this, requestor, fleet); // tail call
            return;
        }

        // RVA: 0x1F7F224 Offset: 0x1F7F224
        public void SetTargetToSectorObject(ActiveFleetOrder requestor, SectorObject t)
        {
            if ((*(0x3B0AF88) & 1) != 0) {
                x1 = requestor;
                x19 = requestor;
                x2 = t;
                x20 = this;
                x21 = t;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F7F27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} given target object from {1} which is null" /* string literal */);
            *(0x3B0AF88) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7F27C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F7F28C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F7F28C:
            t1 = UnityEngine.Object.op_Equality(t, 0);
            if ((t1 & 1) == 0) goto L_1F7F2EC;
            t2 = System.String.Format("Fleet {0} given target object from {1} which is null" /* string literal */, this, requestor);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = t2;
                goto L_1F7F2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = t2;
            L_1F7F2DC:
            UnityEngine.Debug.LogError(x22, this);
            L_1F7F2EC:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F34C;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.Reset(this.navTarget);
            if (t == 0) goto L_1F7F34C;
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F34C;
            }
            MEM64(this.navTarget + 0x48) = MEM64(t + 0x20);
            IL2CPP_WRITE_BARRIER((this.navTarget + 0x48), MEM64(t + 0x20));
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F34C;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.set_TargetSectorObject(this.navTarget, t);
            if (this.navTarget == 0) goto L_1F7F34C;
            MEM32(this.navTarget + 0x68) = 0;
            Pixelfactor.IP.Engine.Fleet.OnTargetSet(this, requestor); // tail call
            return;
            L_1F7F34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F3F4 Offset: 0x1F7F3F4
        public void SetTargetToCurrentSectorPosition(ActiveFleetOrder requestor)
        {
            if (this.leader == 0) {
                x0 = this;
                x1 = requestor;
                goto L_1F7F444;
            }
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = MEM64(this.leader + 0x18);
                goto L_1F7F444;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(this.leader + 0x18));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F7F444;
            }
            UnityEngine.Transform.get_position(t1);
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorWorldPosition(this, requestor, MEM64(this + 0x20), x3); // tail call
            return;
            L_1F7F444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A268 Offset: 0x1F7A268
        public void SetTargetToGroupLeader()
        {
            if ((*(0x3B0AF89) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F7A2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Group does not have a leader. Cannot set target" /* string literal */);
            *(0x3B0AF89) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F7A2B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F7A2C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.leader;
            L_1F7A2C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7A330;
            if (this.leader == 0) {
                x0 = t1;
                goto L_1F7A3A8;
            }
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = MEM64(this.leader + 0x18);
                goto L_1F7A3A8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(this.leader + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7A368;
            }
            if (this.leader == 0) {
                x0 = t2;
                goto L_1F7A3A8;
            }
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = t2;
                goto L_1F7A3A8;
            }
            if (MEM64(MEM64(this.leader + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(this.leader + 0x18) + 0x88);
                goto L_1F7A3A8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(this.leader + 0x18) + 0x88));
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(this, 0, t3); // tail call
            return;
            L_1F7A330:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Group does not have a leader. Cannot set target" /* string literal */);
                goto L_1F7A350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Group does not have a leader. Cannot set target" /* string literal */);
            L_1F7A350:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F7A368:
            if (this.leader == 0) goto L_1F7A3A8;
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = MEM64(this.leader + 0x18);
                goto L_1F7A3A8;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(this.leader + 0x18));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F7A3A8;
            }
            UnityEngine.Transform.get_position(t4);
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorWorldPosition(this, 0, MEM64(this + 0x20), x3); // tail call
            return;
            L_1F7A3A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F4BC Offset: 0x1F7F4BC
        public void SetTargetToDock(ActiveFleetOrder requestor, Unit dockTarget)
        {
            if ((*(0x3B0AF8A) & 1) != 0) {
                x1 = requestor;
                x19 = this;
                x2 = dockTarget;
                x20 = requestor;
                x21 = dockTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F7F520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Attempting to set group dock target to null dock target" /* string literal */);
            *(0x3B0AF8A) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7F520:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F7F530;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F7F530:
            t1 = UnityEngine.Object.op_Inequality(dockTarget, 0);
            if ((t1 & 1) == 0) goto L_1F7F570;
            if (dockTarget == 0) {
                x0 = t1;
                goto L_1F7F648;
            }
            if (MEM8(dockTarget + 0x30) == 0) goto L_1F7F560;
            t2 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(this, dockTarget);
            if ((t2 & 1) == 0) goto L_1F7F5FC;
            L_1F7F560:
            return;
            L_1F7F570:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1F7F648;
            if (this == 0) {
                x20 = x0;
                goto L_1F7F5A4;
            }
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_1F7F650;
            x20 = x0;
            L_1F7F5A4:
            if (MEM32(x20 + 0x18) == 0) goto L_1F7F64C;
            MEM64(x20 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("{0}: Attempting to set group dock target to null dock target" /* string literal */);
                goto L_1F7F5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("{0}: Attempting to set group dock target to null dock target" /* string literal */);
            L_1F7F5DC:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x21), x20); // tail call
            return;
            L_1F7F5FC:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F648;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.Reset(this.navTarget);
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F648;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.set_TargetSectorObject(this.navTarget, x21);
            if (this.navTarget == 0) goto L_1F7F648;
            MEM32(this.navTarget + 0x68) = 1;
            Pixelfactor.IP.Engine.Fleet.OnTargetSet(this, x20); // tail call
            return;
            L_1F7F648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7F64C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F7F650:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F7F65C Offset: 0x1F7F65C
        public void SetTargetToSectorPosition(ActiveFleetOrder requestor, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0AF8B) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = requestor;
                x19 = this;
                x2 = sector;
                x20 = requestor;
                x21 = sector;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = sectorPosition;
                goto L_1F7F6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0}: Null sector specified. Ignoring request" /* string literal */);
            *(0x3B0AF8B) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7F6C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F7F6D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F7F6D8:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) == 0) goto L_1F7F744;
            t2 = System.String.Format("Fleet {0}: Null sector specified. Ignoring request" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F7F724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_1F7F724:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_1F7F744:
            if (MEM64(x19 + 0x190) == 0) {
                x0 = MEM64(x19 + 0x190);
                goto L_1F7F7A4;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.Reset(MEM64(x19 + 0x190));
            if (MEM64(x19 + 0x190) == 0) {
                x0 = MEM64(x19 + 0x190);
                goto L_1F7F7A4;
            }
            MEM64(MEM64(x19 + 0x190) + 0x48) = sector;
            IL2CPP_WRITE_BARRIER((MEM64(x19 + 0x190) + 0x48), sector);
            if (MEM64(x19 + 0x190) == 0) goto L_1F7F7A4;
            MEM64(MEM64(x19 + 0x190) + 0x2C) = f10;
            MEM64(MEM64(x19 + 0x190) + 0x34) = f9;
            MEM32(MEM64(x19 + 0x190) + 0x34) = f8;
            if (MEM64(x19 + 0x190) == 0) goto L_1F7F7A4;
            MEM32(MEM64(x19 + 0x190) + 0x68) = 0;
            Pixelfactor.IP.Engine.Fleet.OnTargetSet(x19, x20); // tail call
            return;
            L_1F7F7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F448 Offset: 0x1F7F448
        public void SetTargetToSectorWorldPosition(ActiveFleetOrder requestor, Sector sector, Vector3 worldPosition)
        {
            if (sector == 0) {
                x0 = this;
                x1 = requestor;
                x2 = sector;
                x3 = worldPosition;
                goto L_1F7F4B8;
            }
            t1 = UnityEngine.Component.get_transform(sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F7F4B8;
            }
            UnityEngine.Transform.get_position(t1);
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(this, requestor, sector, x3); // tail call
            return;
            L_1F7F4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F7A8 Offset: 0x1F7F7A8
        public void SetTargetToWormhole(ActiveFleetOrder requestor, Wormhole wormhole)
        {
            if ((*(0x3B0AF8C) & 1) != 0) {
                x1 = requestor;
                x19 = requestor;
                x2 = wormhole;
                x20 = this;
                x21 = wormhole;
                goto L_1F7F7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF8C) = 1;
            L_1F7F7E0:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F890;
            }
            if (MEM8(this.navTarget + 0x28) == 0) {
                x0 = this.navTarget;
                goto L_1F7F848;
            }
            if (MEM32(this.navTarget + 0x68) != 2) {
                x0 = this.navTarget;
                goto L_1F7F848;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.navTarget + 0x60);
                goto L_1F7F81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.navTarget + 0x60);
            L_1F7F81C:
            t1 = UnityEngine.Object.op_Equality(x22, wormhole);
            if ((t1 & 1) == 0) goto L_1F7F840;
            return;
            L_1F7F840:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F890;
            }
            x0 = this.navTarget;
            L_1F7F848:
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.Reset(x0);
            if (wormhole == 0) goto L_1F7F890;
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F890;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.set_TargetSectorObject(this.navTarget, MEM64(wormhole + 0x68));
            if (this.navTarget == 0) goto L_1F7F890;
            MEM32(this.navTarget + 0x68) = 2;
            Pixelfactor.IP.Engine.Fleet.OnTargetSet(this, requestor); // tail call
            return;
            L_1F7F890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7AA24 Offset: 0x1F7AA24
        public bool FindPathToTargetWrapper()
        {
            if (this.navTarget == 0) {
                x0 = this;
                goto L_1F7AAC4;
            }
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F7AAB0;
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(this.navTarget);
            MEM64(this.navTarget + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((this.navTarget + 0x20), t1);
            if (this.navTarget == 0) goto L_1F7AAC4;
            MEM8(this.navTarget + 0x1D) = 1;
            t2 = UnityEngine.Time.get_time();
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F7AAC4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F7AAC4;
            }
            this.nextOrderPathFind = (t2 + MEM32(t3 + 0x38C));
            t4 = Pixelfactor.IP.Engine.Fleet.FindPathToTarget(this);
            if ((t4 & 1) == 0) goto L_1F7AAB0;
            x0 = 1;
            goto L_1F7AAB4;
            L_1F7AAB0:
            x0 = 0;
            L_1F7AAB4:
            return x0;
            L_1F7AAC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A9F8 Offset: 0x1F7A9F8
        public bool RequiresPathFind()
        {
            if (this.navTarget == 0) {
                x0 = this;
                goto L_1F7AA20;
            }
            if (MEM8(this.navTarget + 0x28) == 0) {
                x8 = MEM8(this.navTarget + 0x28);
                goto L_1F7AA14;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.AllShipsDockedAtNavTarget(this);
            x0 = t1;
            x8 = (t1 ^ 1);
            L_1F7AA14:
            return (x8 & 1);
            L_1F7AA20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80010 Offset: 0x1F80010
        private bool AllShipsDockedAtNavTarget()
        {
            if ((*(0x3B0AF8D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F8003C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF8D) = 1;
            L_1F8003C:
            if (this.navTarget == 0) goto L_1F800E0;
            if (MEM32(this.navTarget + 0x68) != 1) goto L_1F800C0;
            if (this.leader == 0) goto L_1F800E0;
            if (MEM64(this.leader + 0x20) == 0) {
                x0 = MEM64(this.leader + 0x20);
                goto L_1F800E0;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(MEM64(this.leader + 0x20));
            if ((t1 & 1) == 0) goto L_1F800C0;
            if (this.leader == 0) {
                x0 = t1;
                goto L_1F800E0;
            }
            if (MEM64(this.leader + 0x20) == 0) {
                x0 = MEM64(this.leader + 0x20);
                goto L_1F800E0;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(this.leader + 0x20));
            if (this.navTarget == 0) {
                x0 = t2;
                goto L_1F800E0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(this.navTarget + 0x60);
                goto L_1F800AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = MEM64(this.navTarget + 0x60);
            L_1F800AC:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1F800D0;
            L_1F800C0:
            return 0;
            L_1F800D0:
            return Pixelfactor.IP.Engine.Fleet.ArePilotsAllAtSameDock(this); // tail call
            L_1F800E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F894 Offset: 0x1F7F894
        public bool FindPathToTarget()
        {
            if ((*(0x3B0AF8E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7F950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0}: Pathfind from {1} to {2} has failed for order {3}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trying to pathfind but don't have start or end scene. Scene: {0} TargetScene: {1}" /* string literal */);
            *(0x3B0AF8E) = 1;
            L_1F7F950:
            local_48 = 0;
            local_44 = 0;
            local_38 = 0;
            local_30 = 0;
            local_20 = 0;
            local_28 = 0;
            local_0 = f0;
            local_8 = f0;
            if (this.navTarget == 0) goto L_1F7FFFC;
            if (MEM64(this.navTarget + 0x70) == 0) goto L_1F7FFFC;
            MEM32(MEM64(this.navTarget + 0x70) + 0x18) = 0;
            MEM32(MEM64(this.navTarget + 0x70) + 0x1C) = (MEM32(MEM64(this.navTarget + 0x70) + 0x1C) + 1);
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) {
                x2 = MEM32(MEM64(this.navTarget + 0x70) + 0x18);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F7F9A8;
            }
            System.Array.Clear(MEM64(MEM64(this.navTarget + 0x70) + 0x10), 0, MEM32(MEM64(this.navTarget + 0x70) + 0x18));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F7F9A8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F7F9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.leader;
            L_1F7F9BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7FD34;
            if (this.leader == 0) {
                x0 = t1;
                goto L_1F7FFFC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this.leader + 0x18);
                goto L_1F7F9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this.leader + 0x18);
            L_1F7F9EC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F7FD34;
            if (this.leader == 0) {
                x0 = t2;
                goto L_1F7FFFC;
            }
            if (MEM64(this.leader + 0x18) == 0) {
                x0 = t2;
                goto L_1F7FFFC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                x21 = MEM64(MEM64(this.leader + 0x18) + 0x20);
                goto L_1F7FA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this + 0x20);
            x21 = MEM64(MEM64(this.leader + 0x18) + 0x20);
            L_1F7FA28:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1F7FA44;
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this);
            L_1F7FA44:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7FFFC;
            }
            t4 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(this.navTarget);
            local_48 = t4;
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7FFFC;
            }
            local_44 = MEM32(this.navTarget + 0x68);
            local_38 = MEM64(this.navTarget + 0x60);
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSectorPosition(this.navTarget);
            local_28 = f0;
            local_30 = f1;
            local_30 = f2;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this.navTarget + 0x60);
                goto L_1F7FA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this.navTarget + 0x60);
            L_1F7FA90:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F7FB00;
            if (x20 == 0) {
                x0 = t5;
                goto L_1F7FFFC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1F8))(x20, MEM64(MEM64(x20) + 0x200), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) != 0) goto L_1F7FB00;
            if (this.navTarget == 0) {
                x0 = t6;
                goto L_1F7FFFC;
            }
            if (MEM64(this.navTarget + 0x60) == 0) {
                x1 = MEM64(this.navTarget + 0x60);
                goto L_1F7FB00;
            }
            if (MEM8(MEM64(MEM64(this.navTarget + 0x60)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x1 = MEM64(this.navTarget + 0x60);
                goto L_1F7FB00;
            }
            if (MEM64((MEM64(MEM64(MEM64(this.navTarget + 0x60)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Unit)) {
                x1 = MEM64(this.navTarget + 0x60);
                goto L_1F7FF18;
            }
            x1 = MEM64(this.navTarget + 0x60);
            L_1F7FB00:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_1F7FB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this + 0x20);
            L_1F7FB14:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_1F7FCF0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_1F7FB44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x25 = &slot(typeof(UnityEngine.Debug));
            L_1F7FB44:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1F7FCF0;
            t9 = INDIRECT_CALL(MEM64(this.cargoBayClassesCache + 0x1B8))(this, MEM64(this.cargoBayClassesCache + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.navTarget == 0) {
                x0 = t9;
                goto L_1F7FFFC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(this + 0x20);
                x22 = MEM64(this.navTarget + 0x70);
                x23 = this.faction;
                goto L_1F7FBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(this + 0x20);
            x22 = MEM64(this.navTarget + 0x70);
            x23 = this.faction;
            L_1F7FBAC:
            t10 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.Pathfind(x20, x21, x23, 0, x22, 0, x6);
            if (((t10 >> 32) & 1) != 0) {
                x0 = t10;
                goto L_1F7FD5C;
            }
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1F7FFFC;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_1F80004;
            if (MEM32(x0 + 0x18) == 0) goto L_1F80000;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM64(this + 0x20) == 0) {
                x20 = x0;
                x21 = MEM64(this + 0x20);
                goto L_1F7FC48;
            }
            il2cpp_helper_0xB0EA84(MEM64(this + 0x20));
            if (x0 == 0) goto L_1F80004;
            x20 = x0;
            x21 = MEM64(this + 0x20);
            L_1F7FC48:
            if (MEM32(x20 + 0x18) <= 1) goto L_1F80000;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            if (x21 == 0) goto L_1F7FC80;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_1F80004;
            L_1F7FC80:
            if (MEM32(x20 + 0x18) <= 2) goto L_1F80000;
            MEM64(x20 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x21);
            if (this.activeOrder == 0) {
                x21 = this.activeOrder;
                goto L_1F7FCB8;
            }
            il2cpp_helper_0xB0EA84(this.activeOrder);
            if (x0 == 0) goto L_1F80004;
            x21 = this.activeOrder;
            L_1F7FCB8:
            if (MEM32(x20 + 0x18) <= 3) goto L_1F80000;
            MEM64(x20 + 0x38) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x21);
            t11 = System.String.Format("Fleet {0}: Pathfind from {1} to {2} has failed for order {3}" /* string literal */, x20);
            x0 = t11;
            goto L_1F7FD0C;
            L_1F7FCF0:
            t12 = System.String.Format("Trying to pathfind but don't have start or end scene. Scene: {0} TargetScene: {1}" /* string literal */, MEM64(this + 0x20), t4);
            x0 = t12;
            L_1F7FD0C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F7FD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = x0;
            L_1F7FD24:
            UnityEngine.Debug.LogWarning(x20, this);
            L_1F7FD34:
            x0 = 0;
            L_1F7FD38:
            return x0;
            L_1F7FD5C:
            if (this.navTarget == 0) goto L_1F7FFFC;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7FFFC;
            }
            if (MEM32(x20 + 0x18) < 3) goto L_1F7FD34;
            t13 = System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), (MEM32(MEM64(this.navTarget + 0x70) + 0x18) - 1));
            local_0 = local_50;
            local_8 = local_58;
            local_18 = MEM64(this.navTarget + 0x60);
            local_20 = local_70;
            IL2CPP_WRITE_BARRIER((sp + 0x18), MEM64(this.navTarget + 0x60));
            local_20 = MEM32(this.navTarget + 0x68);
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7FFFC;
            }
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = this.navTarget;
                goto L_1F7FFFC;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) <= 1) {
                x0 = this.navTarget;
                x22 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
                goto L_1F7FDDC;
            }
            x0 = this.navTarget;
            L_1F7FDD0:
            local_24 = MEM32(x0 + 0x18);
            goto L_1F7FED4;
            L_1F7FDDC:
            t14 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                x21 = t14;
                goto L_1F7FE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this + 0x20);
            x21 = t14;
            L_1F7FE00:
            t15 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F7FED4;
            }
            t16 = INDIRECT_CALL(MEM64(this.cargoBayClassesCache + 0x1B8))(this, MEM64(this.cargoBayClassesCache + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.navTarget == 0) {
                x0 = t16;
                goto L_1F7FFFC;
            }
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7FFFC;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F7FE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F7FE78:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f12);
                f9 = (f9 - f13);
                goto L_1F7FE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f12);
            f9 = (f9 - f13);
            L_1F7FE9C:
            t17 = Pixelfactor.IP.Engine.Fleet.GetRequiredDistToTarget(this, sp);
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) <= t17) goto L_1F7FED4;
            if (this.navTarget != 0) {
                x0 = this.navTarget;
                goto L_1F7FDD0;
            }
            x0 = this.navTarget;
            goto L_1F7FFFC;
            L_1F7FED4:
            if (this.navTarget == 0) goto L_1F7FFFC;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7FFFC;
            }
            local_50 = local_50;
            local_58 = local_58;
            local_70 = MEM32(this.navTarget + 0x68);
            System.Collections.Generic.List<WorldNavpoint>.set_Item(MEM64(this.navTarget + 0x70), (MEM32(MEM64(this.navTarget + 0x70) + 0x18) - 1), (sp + 0x50));
            x0 = 1;
            goto L_1F7FD38;
            L_1F7FF18:
            t18 = Pixelfactor.IP.Engine.Fleet.AdjustTargetForLastKnownPosition(this, x1, (sp + 0x48), (sp + 0x28), (sp + 0x38), (sp + 0x44), x6);
            if ((t18 & 1) == 0) goto L_1F7FD34;
            if (this.navTarget == 0) {
                x0 = t18;
                goto L_1F7FFFC;
            }
            if (*(0x3B0666F) != 0) {
                f8 = MEM32(this.navTarget + 0x38);
                f9 = MEM64(this.navTarget + 0x3C);
                goto L_1F7FF64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f8 = MEM32(this.navTarget + 0x38);
            f9 = MEM64(this.navTarget + 0x3C);
            L_1F7FF64:
            if ((((f9 - MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))) + (((f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8))) * (f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)))) + ((f9 - MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))))) < 0) goto L_1F7FB00;
            if (MEM64(this.navTarget + 0x60) == 0) {
                x0 = MEM64(this.navTarget + 0x60);
                goto L_1F7FFFC;
            }
            t19 = UnityEngine.Component.get_transform(MEM64(this.navTarget + 0x60));
            if (t19 == 0) {
                x0 = t19;
                goto L_1F7FFFC;
            }
            t20 = UnityEngine.Transform.get_localRotation(t19);
            if (this.navTarget == 0) {
                x0 = t20;
                goto L_1F7FFFC;
            }
            UnityEngine.Quaternion.op_Multiply(0, x1);
            local_28 = (f8 + f1);
            local_30 = (f9 + f2);
            goto L_1F7FB00;
            L_1F7FFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F80000:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F80004:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F800E4 Offset: 0x1F800E4
        private bool AdjustTargetForLastKnownPosition(Unit targetUnit, ref Sector targetSector, ref Vector3 targetSectorPosition, ref SectorObject targetSectorObject, ref WorldNavpointTargetType targetType, ref float targetArrivalThreshold)
        {
            if ((*(0x3B0AF8F) & 1) != 0) {
                x0 = this;
                x1 = targetUnit;
                x19 = targetSectorPosition;
                x2 = targetSector;
                x20 = targetSector;
                x21 = this;
                x22 = targetType;
                x23 = targetUnit;
                x24 = targetSectorObject;
                x3 = targetSectorPosition;
                x4 = targetSectorObject;
                x5 = targetType;
                x6 = targetArrivalThreshold;
                goto L_1F80150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF8F) = 1;
            L_1F80150:
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            local_38 = 0;
            if (this.faction == 0) goto L_1F80338;
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_1F80338;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetLastKnownPosition(MEM64(this.faction + 0xA0), targetUnit, (sp + 0x38), 0);
            local_40 = local_8;
            local_50 = local_18;
            local_58 = local_28;
            if (local_8 == 0) goto L_1F80314;
            t2 = System.Nullable<WorldNavpoint>.get_Value((sp + 0x40));
            if (local_28 != 2) {
                x25 = 0x3b0a000;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1F80248;
            }
            if (targetUnit == 0) {
                x0 = t2;
                goto L_1F80338;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this + 0x20);
                x25 = 0x3b0a000;
                x26 = MEM64(targetUnit + 0x20);
                goto L_1F80200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this + 0x20);
            x25 = 0x3b0a000;
            x26 = MEM64(targetUnit + 0x20);
            L_1F80200:
            t3 = UnityEngine.Object.op_Equality(x26, x21);
            if ((t3 & 1) == 0) goto L_1F8030C;
            MEM64(targetSectorObject) = targetUnit;
            IL2CPP_WRITE_BARRIER(targetSectorObject, targetUnit);
            MEM64(targetSector) = x25;
            IL2CPP_WRITE_BARRIER(targetSector, x25);
            MEM32(targetSectorPosition) = x29;
            MEM32(targetSectorPosition + 0x4) = x28;
            MEM32(targetSectorPosition + 0x8) = x27;
            MEM32(targetType) = 2;
            goto L_1F8030C;
            L_1F80248:
            MEM64(targetSector) = x25;
            IL2CPP_WRITE_BARRIER(targetSector, x25);
            MEM32(targetSectorPosition) = x29;
            MEM32(targetSectorPosition + 0x4) = x28;
            MEM32(targetSectorPosition + 0x8) = x27;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F80270;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F80270:
            t4 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t4 & 1) == 0) goto L_1F8030C;
            if (targetUnit == 0) {
                x0 = t4;
                goto L_1F80338;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(targetUnit);
            if (t5 != 1) goto L_1F8030C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = MEM64(targetSector);
                x22 = MEM64(x21 + 0x20);
                goto L_1F802B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = MEM64(targetSector);
            x22 = MEM64(x21 + 0x20);
            L_1F802B4:
            t6 = UnityEngine.Object.op_Equality(x20, x22);
            if ((t6 & 1) == 0) goto L_1F8030C;
            if (0 <= 0x406e000000000000) goto L_1F8030C;
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t8 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            if (t8 < 0) goto L_1F80314;
            L_1F8030C:
            x0 = 1;
            goto L_1F80318;
            L_1F80314:
            x0 = 0;
            L_1F80318:
            return x0;
            L_1F80338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F803EC Offset: 0x1F803EC
        public bool RequestGateEntry(NpcPilot pilot)
        {
            return 1;
        }

        // RVA: 0x1F7B314 Offset: 0x1F7B314
        public bool ArePilotsAllAtSameDock()
        {
            if ((*(0x3B0AF90) & 1) != 0) {
                x19 = this;
                goto L_1F7B37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF90) = 1;
            L_1F7B37C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7B530;
            }
            System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F7B3CC:
            x19 = x0;
            L_1F7B3D0:
            t1 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F7B4B4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F7B3F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F7B3F4:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7B450;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F7B518;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = t2;
                goto L_1F7B51C;
            }
            if (MEM64(MEM64(x24 + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(x24 + 0x18) + 0x88);
                goto L_1F7B520;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(x24 + 0x18) + 0x88));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F7B438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1F7B438:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7B3D0;
            }
            x0 = t4;
            goto L_1F7B498;
            L_1F7B450:
            if (x24 == 0) goto L_1F7B524;
            if (MEM64(x24 + 0x18) == 0) goto L_1F7B514;
            if (MEM64(MEM64(x24 + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(x24 + 0x18) + 0x88);
                goto L_1F7B510;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(x24 + 0x18) + 0x88));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_1F7B480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_1F7B480:
            t6 = UnityEngine.Object.op_Inequality(x20, x19);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F7B3D0;
            }
            x0 = t6;
            goto L_1F7B4E4;
            L_1F7B498:
            if (MEM64(x24 + 0x18) == 0) goto L_1F7B528;
            if (MEM64(MEM64(x24 + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(x24 + 0x18) + 0x88);
                goto L_1F7B52C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(x24 + 0x18) + 0x88));
            x0 = t7;
            goto L_1F7B3CC;
            L_1F7B4B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7B4C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F7B4D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F7B4D0:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            x0 = t8;
            goto L_1F7B4F4;
            L_1F7B4E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x0 = 0;
            L_1F7B4F4:
            return (x0 & 1);
            L_1F7B510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B51C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7B574;
            L_1F7B574:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F7B5B0;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1F7B4C0;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1F7B5B0:
            x21 = 0;
            goto L_1F7B5BC;
            L_1F7B5BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F7B5DC;
            _Unwind_Resume(x20);
            L_1F7B5DC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F803F4 Offset: 0x1F803F4
        public void DestroyPilots()
        {
            if ((*(0x3B0AF91) & 1) != 0) {
                x19 = this;
                goto L_1F80420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.ToArray()));
            *(0x3B0AF91) = 1;
            L_1F80420:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F804B0;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(this.pilots);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F804B0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F804A4;
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1F80450:
            if (x20 >= x8) goto L_1F804B4;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_1F804B0;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64((x19 + x20) + 0x20), 0);
            if (x20 >= MEM32(x19 + 0x18)) goto L_1F804B4;
            if (MEM64(((x19 + x20) + 0x20)) == 0) goto L_1F804B0;
            if (MEM64(MEM64(((x19 + x20) + 0x20)) + 0x58) == 0) {
                x0 = MEM64(MEM64(((x19 + x20) + 0x20)) + 0x58);
                goto L_1F804B0;
            }
            Pixelfactor.IP.Engine.Person.SafeDestroy(MEM64(MEM64(((x19 + x20) + 0x20)) + 0x58));
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x21 = ((x19 + x20) + 0x20);
                x8 = MEM32(x19 + 0x18);
                goto L_1F80450;
            }
            L_1F804A4:
            return;
            L_1F804B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F804B4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F804B8 Offset: 0x1F804B8
        public void DestroyPilotsAndShips()
        {
            if ((*(0x3B0AF92) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F804F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF92) = 1;
            x20 = 0x3b0a000;
            L_1F804F4:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F805C4;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(this.pilots);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F805C4;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F805B4;
            x0 = t1;
            x19 = t1;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            x8 = MEM32(t1 + 0x18);
            L_1F8052C:
            if (x21 >= x8) goto L_1F805C8;
            if (MEM64((x19 + x21) + 0x20) == 0) {
                x0 = MEM64((x19 + x21) + 0x20);
                goto L_1F805C4;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64((x19 + x21) + 0x20), 0);
            if (x21 >= MEM32(x19 + 0x18)) goto L_1F805C8;
            if (MEM64(((x19 + x21) + 0x20)) == 0) goto L_1F805C4;
            if (MEM64(MEM64(((x19 + x21) + 0x20)) + 0x58) == 0) {
                x0 = MEM64(MEM64(((x19 + x21) + 0x20)) + 0x58);
                goto L_1F805C4;
            }
            Pixelfactor.IP.Engine.Person.SafeDestroy(MEM64(MEM64(((x19 + x21) + 0x20)) + 0x58));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(((x19 + x21) + 0x20)) + 0x18);
                goto L_1F80584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(((x19 + x21) + 0x20)) + 0x18);
            L_1F80584:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F805A4;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_1F805C4;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(x20);
            L_1F805A4:
            if ((x21 + 1) < MEM32(x19 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F8052C;
            }
            L_1F805B4:
            return;
            L_1F805C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F805C8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F805CC Offset: 0x1F805CC
        public Sector GetHomeSectorOrCurrent()
        {
            if ((*(0x3B0AF93) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F80600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF93) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F80600:
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F80620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F80620:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) != 0) goto L_1F806AC;
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F806BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x1A0);
                goto L_1F80650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.faction + 0x1A0);
            L_1F80650:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F806A4;
            if (this.faction == 0) {
                x0 = t3;
                goto L_1F806BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x70);
                goto L_1F80680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.faction + 0x70);
            L_1F80680:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F806A4;
            if (this.faction == 0) {
                x0 = t4;
                goto L_1F806BC;
            }
            x8 = (this.faction + 0x70);
            goto L_1F806A8;
            L_1F806A4:
            x8 = (this + 0x20);
            L_1F806A8:
            x20 = MEM64(x8);
            L_1F806AC:
            return x20;
            L_1F806BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F806C0 Offset: 0x1F806C0
        public Vector3 GetHomeSectorPositionOrCurrent()
        {
            if ((*(0x3B0AF94) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F806F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF94) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F806F4:
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F80714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F80714:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F80748;
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F80768;
            }
            goto MEM64(MEM64(t3) + 0x1B8); // indirect jump / switch
            L_1F80748:
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F80768;
            }
            return UnityEngine.Transform.get_localPosition(t4); // tail call
            L_1F80768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8076C Offset: 0x1F8076C
        public void AutoNameGameObject()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.Engine.Fleet.GetGameObjectName(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F807A8;
            }
            UnityEngine.Object.set_name(t1, t2); // tail call
            return;
            L_1F807A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F807AC Offset: 0x1F807AC
        public string GetGameObjectName()
        {
            if ((*(0x3B0AF95) & 1) != 0) {
                x20 = this;
                goto L_1F80834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("_{0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("_" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("no_faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet" /* string literal */);
            *(0x3B0AF95) = 1;
            L_1F80834:
            if (((this.UniqueId >> 31) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(typeof(string));
                goto L_1F80888;
            }
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("_{0}" /* string literal */, x0);
            x19 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(string));
            x22 = t1;
            goto L_1F80894;
            L_1F80888:
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8));
            L_1F80894:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.faction;
                goto L_1F808A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.faction;
            L_1F808A8:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F808D4;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F80A98;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this.faction);
            x19 = t3;
            goto L_1F808E0;
            L_1F808D4:
            x19 = "no_faction" /* string literal */;
            L_1F808E0:
            t4 = System.String.IsNullOrWhiteSpace(this.Name);
            if ((t4 & 1) == 0) {
                x23 = &slot("_" /* string literal */);
                x24 = &slot(typeof(string[]));
                goto L_1F80910;
            }
            x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
            x23 = &slot("_" /* string literal */);
            x24 = &slot(typeof(string[]));
            goto L_1F80924;
            L_1F80910:
            t5 = System.String.Concat(MEM64(x23), MEM64(x20 + 0x88));
            x20 = t5;
            L_1F80924:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_1F80A98;
            if ("Fleet" /* string literal */ == 0) {
                x1 = "Fleet" /* string literal */;
                x21 = x0;
                goto L_1F8096C;
            }
            il2cpp_helper_0xB0EA84("Fleet" /* string literal */);
            if (x0 == 0) goto L_1F80A8C;
            x1 = "Fleet" /* string literal */;
            x21 = x0;
            x8 = "Fleet" /* string literal */;
            goto L_1F80970;
            L_1F8096C:
            x8 = 0;
            L_1F80970:
            if (MEM32(x21 + 0x18) == 0) goto L_1F80A88;
            MEM64(x21 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x1);
            if (x22 == 0) goto L_1F8099C;
            il2cpp_helper_0xB0EA84(x22);
            if (x0 == 0) goto L_1F80A8C;
            L_1F8099C:
            if (MEM32(x21 + 0x18) <= 1) goto L_1F80A88;
            MEM64(x21 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x22);
            if (MEM64(x23) == 0) {
                x1 = MEM64(x23);
                goto L_1F809E4;
            }
            il2cpp_helper_0xB0EA84(MEM64(x23));
            if (x0 == 0) goto L_1F80A8C;
            x1 = MEM64(x23);
            x8 = MEM64(x23);
            goto L_1F809E8;
            L_1F809E4:
            x8 = 0;
            L_1F809E8:
            if (MEM32(x21 + 0x18) <= 2) goto L_1F80A88;
            MEM64(x21 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x1);
            if (x19 == 0) goto L_1F80A18;
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_1F80A8C;
            L_1F80A18:
            if (MEM32(x21 + 0x18) <= 3) goto L_1F80A88;
            MEM64(x21 + 0x38) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x19);
            if (x20 == 0) goto L_1F80A4C;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_1F80A8C;
            L_1F80A4C:
            if (MEM32(x21 + 0x18) <= 4) goto L_1F80A88;
            MEM64(x21 + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x20);
            t6 = System.String.Concat(x21);
            return t6;
            L_1F80A88:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F80A8C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F80A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F76EDC Offset: 0x1F76EDC
        public bool get_HasAnyOrders()
        {
            if ((*(0x3B0AF96) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F76F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF96) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F76F1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F76F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F76F30:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F76F4C;
            }
            x0 = 1;
            goto L_1F76F60;
            L_1F76F4C:
            if (this.OrderQueue == 0) goto L_1F76F6C;
            x0 = (MEM32(this.OrderQueue + 0x18) > 0 ? 1 : 0);
            L_1F76F60:
            return x0;
            L_1F76F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80A9C Offset: 0x1F80A9C
        public bool ContainsUnit(Unit unit)
        {
            if ((*(0x3B0AF97) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F80AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF97) = 1;
            L_1F80AEC:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F80B5C;
            }
            x0 = this.pilots;
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F80B08:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F80B60;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F80B5C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(t1 + 0x18);
                goto L_1F80B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(t1 + 0x18);
            L_1F80B3C:
            t2 = UnityEngine.Object.op_Equality(x22, unit);
            if ((t2 & 1) != 0) goto L_1F80B68;
            if (this.pilots != 0) {
                x0 = this.pilots;
                x21 = (x21 + 1);
                goto L_1F80B08;
            }
            x0 = this.pilots;
            L_1F80B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F80B60:
            x0 = 0;
            goto L_1F80B6C;
            L_1F80B68:
            x0 = 1;
            L_1F80B6C:
            return x0;
        }

        // RVA: 0x1F80B80 Offset: 0x1F80B80
        public void EnqueueOrder(FleetOrder order, bool raiseDialog = True)
        {
            if ((*(0x3B0AF98) & 1) != 0) {
                x0 = this;
                x1 = order;
                x19 = raiseDialog;
                x2 = raiseDialog;
                x20 = this;
                x21 = order;
                goto L_1F80BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            *(0x3B0AF98) = 1;
            L_1F80BB8:
            if (this.OrderQueue == 0) goto L_1F80C00;
            Pixelfactor.IP.Engine.Fleet.InsertOrderInQueue(this, order, MEM32(this.OrderQueue + 0x18));
            if (MEM32(this.OrderQueue + 0x18) != 0) goto L_1F80BF0;
            if ((raiseDialog & 1) == 0) goto L_1F80BF0;
            Pixelfactor.IP.Engine.Fleet.RaiseDialogForNewOrder(this); // tail call
            return;
            L_1F80BF0:
            return;
            L_1F80C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80CC8 Offset: 0x1F80CC8
        private void ValidateNewOrder(FleetOrder order)
        {
            if ((*(0x3B0AF99) & 1) != 0) {
                x0 = this;
                x1 = order;
                x19 = order;
                x20 = this;
                goto L_1F80D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0}: Validation failed for order {1}: {2}" /* string literal */);
            *(0x3B0AF99) = 1;
            L_1F80D04:
            if (order == 0) goto L_1F80D84;
            t1 = INDIRECT_CALL(MEM64(MEM64(order) + 0x218))(order, this, MEM64(MEM64(order) + 0x220), x3, x4, x5, x6, x7);
            if (t1 == 0) goto L_1F80D78;
            t2 = System.String.Format("Fleet {0}: Validation failed for order {1}: {2}" /* string literal */, this, order, t1);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F80D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_1F80D64:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_1F80D78:
            return;
            L_1F80D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80D88 Offset: 0x1F80D88
        public void InsertOrderAndRequeueActive(FleetOrder order)
        {
            if ((*(0x3B0AF9A) & 1) != 0) {
                x1 = order;
                x19 = order;
                x20 = this;
                goto L_1F80DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF9A) = 1;
            L_1F80DD4:
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F80EC0;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.OrderQueue, order);
            if ((t1 & 1) != 0) goto L_1F80E24;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.activeOrder;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F80E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.activeOrder;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F80E10:
            t2 = UnityEngine.Object.op_Equality(order, x21);
            if ((t2 & 1) == 0) goto L_1F80E34;
            L_1F80E24:
            return;
            L_1F80E34:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.activeOrder;
                goto L_1F80E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.activeOrder;
            L_1F80E48:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F80EA4;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F80EC0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_FleetOrder(this.activeOrder, 0);
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F80EC0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.SafeDestroy(this.activeOrder);
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F80EC0;
            }
            System.Collections.Generic.List<object>.Insert(this.OrderQueue, 0, MEM64(this.activeOrder + 0x40));
            L_1F80EA4:
            Pixelfactor.IP.Engine.Fleet.InitOrderAndInsertInQueue(this, order, 0); // tail call
            return;
            L_1F80EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80EC4 Offset: 0x1F80EC4
        private void InitOrderAndInsertInQueue(FleetOrder order, int index)
        {
            if ((*(0x3B0AF9B) & 1) != 0) {
                x0 = this;
                x1 = order;
                x19 = order;
                x2 = index;
                x20 = this;
                x21 = index;
                goto L_1F80EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Insert()));
            *(0x3B0AF9B) = 1;
            L_1F80EFC:
            if (order == 0) goto L_1F80FC0;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.Init(order);
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F80FC0;
            }
            System.Collections.Generic.List<object>.Insert(this.OrderQueue, index, order);
            t1 = UnityEngine.Component.get_transform(order);
            t2 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F80FC0;
            }
            UnityEngine.Transform.SetParent(t1, t2);
            t3 = UnityEngine.Component.get_transform(order);
            if (*(0x3B0666F) != 0) {
                x0 = t3;
                x19 = t3;
                goto L_1F80F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t3;
            L_1F80F8C:
            if (x19 == 0) goto L_1F80FC0;
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_1F80FC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80C04 Offset: 0x1F80C04
        public void InsertOrderInQueue(FleetOrder order, int index)
        {
            if ((*(0x3B0AF9C) & 1) != 0) {
                x1 = order;
                x19 = index;
                x2 = index;
                x20 = order;
                x21 = this;
                goto L_1F80C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF9C) = 1;
            L_1F80C48:
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F80CC4;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.OrderQueue, order);
            if ((t1 & 1) != 0) goto L_1F80C98;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = this.activeOrder;
                goto L_1F80C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = this.activeOrder;
            L_1F80C84:
            t2 = UnityEngine.Object.op_Equality(order, x22);
            if ((t2 & 1) == 0) goto L_1F80CA8;
            L_1F80C98:
            return;
            L_1F80CA8:
            Pixelfactor.IP.Engine.Fleet.InitOrderAndInsertInQueue(this, order, index); // tail call
            return;
            L_1F80CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F80FC4 Offset: 0x1F80FC4
        public void ValidateShouldBeAddingOrder()
        {
            if ((*(0x3B0AF9D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F81040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Shouldn't be ordering this fleet {0} right now - about to enter gate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Shouldn't be ordering this fleet {0} right now - max order cap reached" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Shouldn't be ordering this fleet {0} right now - order cooldown hasn't elapsed" /* string literal */);
            *(0x3B0AF9D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F81040:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F81054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1F81054:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F81148;
            if (this.faction == 0) {
                x0 = t1;
                goto L_1F81154;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x1A0);
                goto L_1F81084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.faction + 0x1A0);
            L_1F81084:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F81148;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_1F810B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_1F810B0:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.HasFleetOrderCooldownTimeElapsed(this);
            if ((t3 & 1) == 0) {
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1F810E0;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsAboutToEnterGate(this);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_1F81128;
            }
            x20 = &slot(typeof(UnityEngine.Debug));
            x8 = &slot("Shouldn't be ordering this fleet {0} right now - about to enter gate" /* string literal */);
            goto L_1F810E8;
            L_1F810E0:
            x8 = &slot("Shouldn't be ordering this fleet {0} right now - order cooldown hasn't elapsed" /* string literal */);
            L_1F810E8:
            t5 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t5;
                goto L_1F81110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t5;
            L_1F81110:
            UnityEngine.Debug.LogWarning(x20, this); // tail call
            return;
            L_1F81128:
            if (this.OrderQueue == 0) goto L_1F81154;
            if (MEM32(this.OrderQueue + 0x18) < 8) goto L_1F81148;
            x8 = &slot("Shouldn't be ordering this fleet {0} right now - max order cap reached" /* string literal */);
            goto L_1F810E8;
            L_1F81148:
            return;
            L_1F81154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F81158 Offset: 0x1F81158
        public bool AllUnitsInSector(Sector scene)
        {
            if ((*(0x3B0AF9E) & 1) != 0) {
                x1 = scene;
                x19 = scene;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F811C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF9E) = 1;
            x21 = 0x3b0a000;
            L_1F811C4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F812C0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F81210:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F81288;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F812B8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x18);
                goto L_1F8123C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x18);
            L_1F8123C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F81210;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = t3;
                goto L_1F812BC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x24 + 0x18) + 0x20);
                goto L_1F8126C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x24 + 0x18) + 0x20);
            L_1F8126C:
            t4 = UnityEngine.Object.op_Inequality(x20, scene);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F81210;
            }
            x0 = t4;
            x19 = 4;
            goto L_1F8128C;
            L_1F81288:
            x19 = 5;
            L_1F8128C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F81298:
            return (x19 != 4 ? 1 : 0);
            L_1F812B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F812BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F812C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F812DC;
            L_1F812DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F81310;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F81318;
            }
            x19 = 0;
            goto L_1F81298;
            L_1F81310:
            x20 = 0;
            goto L_1F81324;
            L_1F81318:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F81324:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F8133C;
            _Unwind_Resume(x19);
            L_1F8133C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7A05C Offset: 0x1F7A05C
        public bool AllUnitsAtDock(Unit unit)
        {
            if ((*(0x3B0AF9F) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F7A0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF9F) = 1;
            x21 = 0x3b0a000;
            L_1F7A0C8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7A1D8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7A114:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7A19C;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F7A1CC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x18);
                goto L_1F7A140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x18);
            L_1F7A140:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7A114;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = t3;
                goto L_1F7A1D4;
            }
            if (MEM64(MEM64(x24 + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(x24 + 0x18) + 0x88);
                goto L_1F7A1D0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(MEM64(x24 + 0x18) + 0x88));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F7A180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_1F7A180:
            t5 = UnityEngine.Object.op_Inequality(x20, unit);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F7A114;
            }
            x0 = t5;
            x19 = 4;
            goto L_1F7A1A0;
            L_1F7A19C:
            x19 = 5;
            L_1F7A1A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7A1AC:
            return (x19 != 4 ? 1 : 0);
            L_1F7A1CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7A1D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7A1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7A1D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7A1FC;
            L_1F7A1FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7A230;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_1F7A238;
            }
            x19 = 0;
            goto L_1F7A1AC;
            L_1F7A230:
            x20 = 0;
            goto L_1F7A244;
            L_1F7A238:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F7A244:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7A25C;
            _Unwind_Resume(x19);
            L_1F7A25C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F81348 Offset: 0x1F81348
        public bool GetPrefersCloak()
        {
            if ((*(0x3B0AFA0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F8137C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F8137C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F81390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F81390:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F813DC;
            }
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F8140C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.activeOrder) + 0x318))(this.activeOrder, MEM64(MEM64(this.activeOrder) + 0x320), x2, x3, x4, x5, x6, x7);
            if (t2 == 1) goto L_1F81404;
            if (t2 == 3) goto L_1F813FC;
            if (t2 != 2) {
                x0 = t2;
                goto L_1F813DC;
            }
            x0 = 1;
            goto L_1F813F0;
            L_1F813DC:
            if (this.Settings == 0) goto L_1F8140C;
            x8 = MEM8(this.Settings + 0x2C);
            L_1F813E8:
            x0 = (x8 != 0 ? 1 : 0);
            L_1F813F0:
            return x0;
            L_1F813FC:
            x8 = this.canAllUnitsCloak;
            goto L_1F813E8;
            L_1F81404:
            x0 = 0;
            goto L_1F813F0;
            L_1F8140C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7C080 Offset: 0x1F7C080
        private bool CheckCanAllUnitCloak()
        {
            if ((*(0x3B0AFA1) & 1) != 0) {
                x19 = this;
                goto L_1F7C0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA1) = 1;
            L_1F7C0E4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7C1E4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F7C130:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7C1A8;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F7C1D4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x20);
                goto L_1F7C15C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x20);
            L_1F7C15C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7C130;
            }
            if (MEM64(x23 + 0x20) == 0) {
                x0 = t3;
                goto L_1F7C1DC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x23 + 0x20) + 0xD8);
                goto L_1F7C18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x23 + 0x20) + 0xD8);
            L_1F7C18C:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7C130;
            }
            x0 = t4;
            x19 = 4;
            goto L_1F7C1AC;
            L_1F7C1A8:
            x19 = 5;
            L_1F7C1AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F7C1B8:
            return (x19 != 4 ? 1 : 0);
            L_1F7C1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7C1DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F7C1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7C204;
            L_1F7C204:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7C238;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F7C240;
            }
            x19 = 0;
            goto L_1F7C1B8;
            L_1F7C238:
            x20 = 0;
            goto L_1F7C24C;
            L_1F7C240:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F7C24C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F7C264;
            _Unwind_Resume(x19);
            L_1F7C264:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F81410 Offset: 0x1F81410
        public void SetPilotsFleet(Fleet fleet)
        {
            if ((*(0x3B0AFA2) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_1F81454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA2) = 1;
            L_1F81454:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F81500;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(this.pilots);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F81500;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_1F814E8;
            x0 = t1;
            x20 = t1;
            x22 = 0;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_1F81494:
            if (x22 >= x8) goto L_1F814FC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x24[x22]);
                goto L_1F814B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x24[x22]);
            L_1F814B0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F814D8;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_1F81500;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x21, fleet);
            L_1F814D8:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F81494;
            }
            L_1F814E8:
            return;
            L_1F814FC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F81500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7CD60 Offset: 0x1F7CD60
        public void ClearOrders()
        {
            if ((*(0x3B0AFA3) & 1) != 0) {
                x19 = this;
                goto L_1F7CDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            *(0x3B0AFA3) = 1;
            L_1F7CDC0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            Pixelfactor.IP.Engine.Fleet.set_ActiveOrder(this, 0);
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F7CE74;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.OrderQueue);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            L_1F7CE00:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7CE28;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F7CE70;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SafeDestroy(0, this);
            goto L_1F7CE00;
            L_1F7CE28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F7CE34:
            if (this.OrderQueue == 0) goto L_1F7CE74;
            MEM32(this.OrderQueue + 0x18) = 0;
            MEM32(this.OrderQueue + 0x1C) = (MEM32(this.OrderQueue + 0x1C) + 1);
            if (MEM32(this.OrderQueue + 0x18) < 1) goto L_1F7CE60;
            System.Array.Clear(MEM64(this.OrderQueue + 0x10), 0, MEM32(this.OrderQueue + 0x18));
            L_1F7CE60:
            return;
            L_1F7CE70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7CE74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7CE80;
            L_1F7CE80:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F7CEBC;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F7CE34;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1F7CEBC:
            x21 = 0;
            goto L_1F7CEC8;
            L_1F7CEC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F7CEE8;
            _Unwind_Resume(x20);
            L_1F7CEE8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F81504 Offset: 0x1F81504
        public Nullable<WorldNavpoint> GetCurrentWaypoint()
        {
            if ((*(0x3B0AFA4) & 1) != 0) {
                x0 = this;
                x19 = x8;
                x20 = this;
                goto L_1F81550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>..ctor()));
            *(0x3B0AFA4) = 1;
            x19 = x8;
            L_1F81550:
            if (this.navTarget == 0) goto L_1F815EC;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F815D0;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F815EC;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F815D0;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            local_0 = local_30;
            local_8 = local_38;
            MEM64(x19 + 0x10) = f2;
            MEM64(x19 + 0x18) = f2;
            MEM64(x19) = f2;
            local_20 = local_50;
            local_30 = local_30;
            local_38 = local_38;
            local_50 = local_50;
            System.Nullable<WorldNavpoint>.ctor(x19, (sp + 0x30));
            goto L_1F815DC;
            L_1F815D0:
            MEM64(x19 + 0x10) = f0;
            MEM64(x19 + 0x18) = f0;
            MEM64(x19) = f0;
            L_1F815DC:
            return x0;
            L_1F815EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F815F0 Offset: 0x1F815F0
        public FleetOrder GetCurrentOrNextOrder()
        {
            if ((*(0x3B0AFA5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F8163C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F8163C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F81650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeOrder;
            L_1F81650:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F81674;
            if (this.activeOrder == 0) {
                x0 = t1;
                goto L_1F816B4;
            }
            x0 = MEM64(this.activeOrder + 0x40);
            goto L_1F816A8;
            L_1F81674:
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F816B4;
            }
            if (MEM32(this.OrderQueue + 0x18) < 1) goto L_1F816A4;
            return System.Collections.Generic.List<object>.get_Item(this.OrderQueue, 0); // tail call
            L_1F816A4:
            x0 = 0;
            L_1F816A8:
            return x0;
            L_1F816B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F816B8 Offset: 0x1F816B8
        public FleetOrder GetLastOrder()
        {
            if ((*(0x3B0AFA6) & 1) != 0) {
                x19 = this;
                goto L_1F816FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA6) = 1;
            L_1F816FC:
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F81778;
            }
            if (cond_LT) {
                x1 = (MEM32(this.OrderQueue + 0x18) - 1);
                goto L_1F81728;
            }
            return System.Collections.Generic.List<object>.get_Item(this.OrderQueue, (MEM32(this.OrderQueue + 0x18) - 1)); // tail call
            L_1F81728:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeOrder;
                goto L_1F81744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeOrder;
            L_1F81744:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F8176C;
            }
            if (this.activeOrder == 0) {
                x0 = 0;
                goto L_1F81778;
            }
            x0 = MEM64(this.activeOrder + 0x40);
            L_1F8176C:
            return x0;
            L_1F81778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7A4DC Offset: 0x1F7A4DC
        private bool HasPilotsIntercepting()
        {
            if ((*(0x3B0AFA7) & 1) != 0) {
                x19 = this;
                goto L_1F7A540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA7) = 1;
            L_1F7A540:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7A60C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F7A57C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7A5D4;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F7A608;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0xC0);
                goto L_1F7A5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0xC0);
            L_1F7A5A8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7A57C;
            }
            if (MEM32(x23 + 0xB8) != 1) {
                x0 = t3;
                goto L_1F7A57C;
            }
            x0 = t3;
            x19 = 1;
            x21 = 4;
            goto L_1F7A5DC;
            L_1F7A5D4:
            x19 = 0;
            x21 = 5;
            L_1F7A5DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F7A5E8:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_1F7A608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7A60C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7A61C;
            L_1F7A61C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F7A65C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F7A664;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F7A5E8;
            L_1F7A65C:
            x20 = 0;
            goto L_1F7A670;
            L_1F7A664:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F7A670:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F7A690;
            _Unwind_Resume(x19);
            L_1F7A690:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F8177C Offset: 0x1F8177C
        private void ClearTargetIfInvalid()
        {
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F817B4;
            }
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F817AC;
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetIsValid(this.navTarget);
            if (t1 == 0) goto L_1F817AC;
            if (this.navTarget == 0) {
                x0 = t1;
                goto L_1F817B4;
            }
            MEM8(this.navTarget + 0x28) = 0;
            L_1F817AC:
            return;
            L_1F817B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7B698 Offset: 0x1F7B698
        private int GetPilotsNotInGateTargetSector()
        {
            if ((*(0x3B0AFA8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7B700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFA8) = 1;
            L_1F7B700:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.enteringGate == 0) goto L_1F7B7CC;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7B7CC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            x0 = t1;
            x19 = 0;
            x20 = MEM64(this.enteringGate + 0x18);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F7B74C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F7B79C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F7B7C4;
            }
            if (*(0x18) == 0) {
                x0 = t2;
                goto L_1F7B7C8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(*(0x18) + 0x20);
                goto L_1F7B780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(*(0x18) + 0x20);
            L_1F7B780:
            t3 = UnityEngine.Object.op_Inequality(x21, x20);
            x0 = t3;
            x19 = (x19 + (t3 & 1));
            goto L_1F7B74C;
            L_1F7B79C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F7B7A8:
            return x19;
            L_1F7B7C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B7C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7B7CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F7B7E0;
            L_1F7B7E0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F7B814;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F7B7A8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F7B814:
            x21 = 0;
            goto L_1F7B820;
            L_1F7B820:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F7B838;
            _Unwind_Resume(x20);
            L_1F7B838:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F7BA18 Offset: 0x1F7BA18
        private void RemoveNextWaypoint()
        {
            if ((*(0x3B0AFA9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7BA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            *(0x3B0AFA9) = 1;
            L_1F7BA50:
            if (this.navTarget == 0) goto L_1F7BA94;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7BA94;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) goto L_1F7BA88;
            System.Collections.Generic.List<WorldNavpoint>.RemoveAt(MEM64(this.navTarget + 0x70), 0); // tail call
            return;
            L_1F7BA88:
            return;
            L_1F7BA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7BBAC Offset: 0x1F7BBAC
        private void InitGateEntry()
        {
            if ((*(0x3B0AFAA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F7BC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<DialogRequestArguments>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("TargetSector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Group is entering gate but TargetUnit does not have a JumpGate component" /* string literal */);
            *(0x3B0AFAA) = 1;
            L_1F7BC34:
            if (this.navTarget == 0) goto L_1F7BE1C;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F7BE1C;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            if (local_20 == 0) {
                x0 = local_20;
                goto L_1F7BE1C;
            }
            t1 = UnityEngine.Component.GetComponent<object>(local_20);
            Pixelfactor.IP.Engine.Fleet.set_WormholeBeingEntered(this, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.enteringGate;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7BC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.enteringGate;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7BC9C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F7BCE0;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Group is entering gate but TargetUnit does not have a JumpGate component" /* string literal */);
                goto L_1F7BCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Group is entering gate but TargetUnit does not have a JumpGate component" /* string literal */);
            L_1F7BCD0:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_1F7BCE0:
            if (MEM8(this + 0x18) == 0) goto L_1F7BDFC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.leader;
                goto L_1F7BCFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.leader;
            L_1F7BCFC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F7BDFC;
            t4 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(this);
            if (t4 < 2) goto L_1F7BDFC;
            if (this.inCombat != 0) goto L_1F7BDFC;
            if (this.leader == 0) {
                x0 = t4;
                goto L_1F7BE1C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.leader + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F7BD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.leader + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F7BD4C:
            if (*(0x3B067FB) != 0) goto L_1F7BD6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F7BD6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F7BD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F7BD80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F7BE1C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F7BE1C;
            if (this.enteringGate == 0) goto L_1F7BE1C;
            if (MEM64(this.enteringGate + 0x18) == 0) goto L_1F7BE1C;
            t5 = Pixelfactor.IP.Engine.Dialog.DialogRequestArguments.Init("TargetSector" /* string literal */, MEM64(MEM64(this.enteringGate + 0x18) + 0xB0));
            local_8 = 0;
            local_10 = 0;
            System.Nullable<DialogRequestArguments>.ctor((sp + 8), t5);
            if (x20 == 0) goto L_1F7BE1C;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xD8), 0, 0, 0);
            L_1F7BDFC:
            Pixelfactor.IP.Engine.Fleet.set_CurState(this, 3);
            return;
            L_1F7BE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7AAC8 Offset: 0x1F7AAC8
        private bool NavigateToWaypoint(ref WorldNavpoint worldNavpoint, float elapsedTime, bool isLastWaypoint)
        {
            if ((*(0x3B0AFAB) & 1) != 0) {
                f8 = f0;
                x1 = worldNavpoint;
                x19 = this;
                x2 = elapsedTime;
                x20 = elapsedTime;
                x21 = worldNavpoint;
                x3 = isLastWaypoint;
                goto L_1F7AB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Quaternion>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Quaternion>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFAB) = 1;
            f8 = f0;
            L_1F7AB2C:
            if (*(0x3B0666F) != 0) {
                x22 = 0x3b06000;
                goto L_1F7AB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = 0x3b06000;
            L_1F7AB4C:
            if (MEM32(worldNavpoint + 0x20) != 2) goto L_1F7ABE4;
            if (MEM64(worldNavpoint + 0x18) == 0) {
                x0 = MEM64(worldNavpoint + 0x18);
                goto L_1F7B078;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(worldNavpoint + 0x18)) + 0x1B8))(MEM64(worldNavpoint + 0x18), MEM64(MEM64(MEM64(worldNavpoint + 0x18)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(worldNavpoint + 0x18) == 0) {
                x0 = MEM64(worldNavpoint + 0x18);
                goto L_1F7B078;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(worldNavpoint + 0x18));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F7B078;
            }
            UnityEngine.Transform.get_forward(t2);
            if (MEM64(worldNavpoint + 0x18) == 0) {
                x0 = MEM64(worldNavpoint + 0x18);
                goto L_1F7B078;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(worldNavpoint + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F7B078;
            }
            UnityEngine.Transform.get_right(t3);
            f12 = ((f2 + (f2 * 0x43480000)) + (f2 * this.offsetFromJumpgate));
            f14 = ((f0 + (f0 * 0x43480000)) + (f0 * this.offsetFromJumpgate));
            goto L_1F7ABEC;
            L_1F7ABE4:
            f12 = MEM32(worldNavpoint + 0x10);
            f14 = MEM32(worldNavpoint + 0x8);
            L_1F7ABEC:
            t4 = INDIRECT_CALL(MEM64(this.cargoBayClassesCache + 0x1B8))(this, MEM64(this.cargoBayClassesCache + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B067B8) != 0) {
                f10 = f0;
                f11 = f2;
                f9 = f1;
                goto L_1F7AC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f0;
            f11 = f2;
            f9 = f1;
            L_1F7AC28:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x23 = &slot(typeof(System.Math));
                goto L_1F7AC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x23 = &slot(typeof(System.Math));
            L_1F7AC40:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1F7B078;
            }
            t5 = Pixelfactor.IP.Engine.Sector.get_IsActive(MEM64(this + 0x20));
            if ((t5 & 1) != 0) {
                f13 = (this.movementSpeed * f8);
                goto L_1F7AC78;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F7B078;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F7B078;
            }
            f13 = ((this.movementSpeed * f8) * MEM32(t6 + 0x42C));
            L_1F7AC78:
            t7 = Pixelfactor.IP.Engine.Fleet.GetRequiredDistToTarget(this, worldNavpoint);
            if (f13 <= (sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9))))) - t7)) {
                f10 = (f12 - f11);
                f11 = sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9)))));
                f8 = (f14 - f10);
                f9 = (0 - f9);
                goto L_1F7AD5C;
            }
            if ((elapsedTime & 1) == 0) {
                f10 = (f12 - f11);
                f11 = sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9)))));
                f12 = (sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9))))) - t7);
                f8 = (f14 - f10);
                f9 = (0 - f9);
                goto L_1F7AE7C;
            }
            if (this.navTarget == 0) goto L_1F7B078;
            if (MEM8(this.navTarget + 0x29) == 0) {
                f10 = (f12 - f11);
                f11 = sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9)))));
                f12 = (sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9))))) - t7);
                f8 = (f14 - f10);
                f9 = (0 - f9);
                goto L_1F7ADF0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = (f12 - f11);
                f11 = sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9)))));
                f12 = (sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9))))) - t7);
                f8 = (f14 - f10);
                f9 = (0 - f9);
                x20 = MEM64(this.navTarget + 0x60);
                goto L_1F7ACE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = (f12 - f11);
            f11 = sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9)))));
            f12 = (sqrt((((f12 - f11) * (f12 - f11)) + (((f14 - f10) * (f14 - f10)) + ((0 - f9) * (0 - f9))))) - t7);
            f8 = (f14 - f10);
            f9 = (0 - f9);
            x20 = MEM64(this.navTarget + 0x60);
            L_1F7ACE8:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F7ADF0;
            }
            if (this.navTarget == 0) {
                x0 = t8;
                goto L_1F7B078;
            }
            if (MEM64(this.navTarget + 0x60) == 0) {
                x0 = MEM64(this.navTarget + 0x60);
                goto L_1F7B078;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.navTarget + 0x60)) + 0x188))(MEM64(this.navTarget + 0x60), MEM64(MEM64(MEM64(this.navTarget + 0x60)) + 0x190), x2, x3, x4, x5, x6, x7);
            if (f0 >= 0) {
                x0 = t9;
                goto L_1F7ADF0;
            }
            t10 = UnityEngine.Component.get_transform(this);
            if (this.navTarget == 0) {
                x0 = t10;
                goto L_1F7B078;
            }
            if (MEM64(this.navTarget + 0x60) == 0) {
                x0 = MEM64(this.navTarget + 0x60);
                goto L_1F7B078;
            }
            t11 = UnityEngine.Component.get_transform(MEM64(this.navTarget + 0x60));
            if (t11 == 0) {
                x0 = t11;
                goto L_1F7B078;
            }
            UnityEngine.Transform.get_rotation(t11);
            x20 = t10;
            goto L_1F7AE2C;
            L_1F7AD5C:
            if (f13 <= 0) goto L_1F7AFCC;
            this.cumulativeMovementSinceLastIdle = (f13 + this.cumulativeMovementSinceLastIdle);
            if ((f13 + this.cumulativeMovementSinceLastIdle) <= 0x43fa0000) goto L_1F7AD98;
            if (this.activeOrder == 0) {
                x0 = this.activeOrder;
                goto L_1F7B078;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this.activeOrder, 0);
            this.cumulativeMovementSinceLastIdle = 0;
            L_1F7AD98:
            if (*(0x3B0670F) != 0) goto L_1F7ADB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            L_1F7ADB8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F7ADC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F7ADC8:
            if (f11 <= *(0x2ADDC54)) {
                x21 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F7AEF0;
            }
            f10 = (f10 / f11);
            f8 = (f8 / f11);
            f9 = (f9 / f11);
            x21 = &slot(typeof(UnityEngine.Vector3));
            goto L_1F7AF1C;
            L_1F7ADF0:
            if (this.navTarget == 0) goto L_1F7B078;
            if (MEM8(this.navTarget + 0x78) == 0) goto L_1F7AE7C;
            t12 = UnityEngine.Component.get_transform(this);
            if (this.navTarget == 0) {
                x0 = t12;
                goto L_1F7B078;
            }
            System.Nullable<Quaternion>.get_Value((this.navTarget + 0x78));
            x20 = t12;
            L_1F7AE2C:
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t13 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (x20 == 0) {
                x0 = t13;
                goto L_1F7B078;
            }
            UnityEngine.Transform.set_localRotation(x20, 0);
            L_1F7AE7C:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1F7B078;
            }
            t14 = Pixelfactor.IP.Engine.Sector.get_IsActive(MEM64(this + 0x20));
            if (f12 <= 0) {
                x0 = 1;
                goto L_1F7B058;
            }
            if ((t14 & 1) != 0) {
                x0 = 1;
                goto L_1F7B058;
            }
            if (*(0x3B0670F) != 0) goto L_1F7AEC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            L_1F7AEC0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F7AED0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F7AED0:
            if (f11 <= *(0x2ADDC54)) goto L_1F7AFE0;
            f10 = (f10 / f11);
            f8 = (f8 / f11);
            f9 = (f9 / f11);
            goto L_1F7B014;
            L_1F7AEF0:
            if (MEM8(x22 + 0x66F) != 0) goto L_1F7AF0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x22 + 0x66F) = 1;
            L_1F7AF0C:
            f10 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            L_1F7AF1C:
            t15 = UnityEngine.Component.get_transform(this);
            if (t15 == 0) {
                x0 = t15;
                goto L_1F7B078;
            }
            UnityEngine.Transform.get_localPosition(t15);
            t16 = UnityEngine.Component.get_transform(this);
            if (t16 == 0) {
                x0 = t16;
                goto L_1F7B078;
            }
            UnityEngine.Transform.set_localPosition(t16, 0);
            t17 = UnityEngine.Component.get_transform(this);
            if (*(0x3B06671) != 0) {
                x20 = t17;
                goto L_1F7AF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            x20 = t17;
            L_1F7AF98:
            t18 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x20 == 0) {
                x0 = t18;
                goto L_1F7B078;
            }
            UnityEngine.Transform.set_localRotation(x20, 0);
            L_1F7AFCC:
            this.cumulativeMovement = (f13 + this.cumulativeMovement);
            x0 = 0;
            goto L_1F7B058;
            L_1F7AFE0:
            if (MEM8(x22 + 0x66F) != 0) goto L_1F7AFFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x22 + 0x66F) = 1;
            L_1F7AFFC:
            il2cpp_helper_0x1F857B0(x0); // tail call
            return x0;
            L_1F7B014:
            t19 = UnityEngine.Component.get_transform(this);
            if (t19 == 0) {
                x0 = t19;
                goto L_1F7B078;
            }
            UnityEngine.Transform.get_localPosition(t19);
            UnityEngine.Transform.set_localPosition(t19, 0);
            x0 = 1;
            L_1F7B058:
            return x0;
            L_1F7B078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8033C Offset: 0x1F8033C
        private float GetRequiredDistToTarget(ref WorldNavpoint worldNavpoint)
        {
            if ((*(0x3B0AFAC) & 1) != 0) {
                x1 = worldNavpoint;
                x19 = worldNavpoint;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8037C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFAC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8037C:
            t1 = Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t1;
                f9 = MEM32(worldNavpoint + 0x24);
                x20 = MEM64(worldNavpoint + 0x18);
                goto L_1F803A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t1;
            f9 = MEM32(worldNavpoint + 0x24);
            x20 = MEM64(worldNavpoint + 0x18);
            L_1F803A0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                f8 = (f9 + f8);
                x0 = t2;
                goto L_1F803D0;
            }
            if (MEM64(worldNavpoint + 0x18) == 0) {
                x0 = MEM64(worldNavpoint + 0x18);
                goto L_1F803E8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(worldNavpoint + 0x18)) + 0x1E8))(MEM64(worldNavpoint + 0x18), MEM64(MEM64(MEM64(worldNavpoint + 0x18)) + 0x1F0), x2, x3, x4, x5, x6, x7);
            f8 = ((f9 + f8) + f0);
            x0 = t3;
            L_1F803D0:
            return x0;
            L_1F803E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7D464 Offset: 0x1F7D464
        private void AssignCachedFormationPositions()
        {
            if ((*(0x3B0AFAD) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F7D4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            *(0x3B0AFAD) = 1;
            x20 = 0x3b0a000;
            L_1F7D4B4:
            if (this.pilots == 0) goto L_1F7D6CC;
            if (this.fleetFormation == 0) goto L_1F7D6CC;
            if (MEM64(this.fleetFormation + 0x18) == 0) {
                x0 = MEM64(this.fleetFormation + 0x18);
                goto L_1F7D6CC;
            }
            t1 = System.Array.GetLength(MEM64(this.fleetFormation + 0x18), 0);
            if ((MEM32(this.pilots + 0x18) - 2) < t1) {
                x0 = t1;
                x20 = (MEM32(this.pilots + 0x18) - 2);
                goto L_1F7D508;
            }
            if (this.fleetFormation == 0) {
                x0 = t1;
                goto L_1F7D6CC;
            }
            if (MEM64(this.fleetFormation + 0x18) == 0) {
                x0 = MEM64(this.fleetFormation + 0x18);
                goto L_1F7D6CC;
            }
            t2 = System.Array.GetLength(MEM64(this.fleetFormation + 0x18), 0);
            x0 = t2;
            x20 = (t2 - 1);
            L_1F7D508:
            if (this.fleetFormation == 0) goto L_1F7D6CC;
            if (MEM64(this.fleetFormation + 0x18) == 0) goto L_1F7D6CC;
            if (x20 >= MEM32(MEM64(this.fleetFormation + 0x18) + 0x18)) goto L_1F7D6F4;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F7D6CC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F7D6CC;
            }
            if (MEM64(t3 + 0x130) == 0) {
                x0 = t3;
                goto L_1F7D6CC;
            }
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7D6CC;
            }
            f8 = MEM32(MEM64(t3 + 0x130) + 0x18);
            f9 = 0;
            x0 = this.pilots;
            x20 = 0;
            x22 = MEM64((MEM64(this.fleetFormation + 0x18) + x20) + 0x20);
            x23 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            L_1F7D564:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F7D5B0;
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F7D6CC;
            }
            if (MEM64(t4 + 0x18) == 0) {
                x0 = t4;
                goto L_1F7D6CC;
            }
            if (MEM64(MEM64(t4 + 0x18) + 0xE0) == 0) {
                x0 = MEM64(MEM64(t4 + 0x18) + 0xE0);
                goto L_1F7D6CC;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(MEM64(t4 + 0x18) + 0xE0));
            if (this.pilots != 0) {
                f9 = (f9 > t5 ? f9 : t5);
                x0 = this.pilots;
                x20 = (x20 + 1);
                goto L_1F7D564;
            }
            x0 = this.pilots;
            goto L_1F7D6CC;
            L_1F7D5B0:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F7D6CC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F7D6CC;
            }
            if (MEM64(t6 + 0x130) == 0) {
                x0 = t6;
                goto L_1F7D6CC;
            }
            if (this.fleetFormation == 0) {
                x0 = t6;
                goto L_1F7D6CC;
            }
            if (MEM64(this.fleetFormation + 0x10) == 0) {
                x0 = t6;
                goto L_1F7D6CC;
            }
            if (this.pilots == 0) {
                x0 = t6;
                goto L_1F7D6CC;
            }
            f10 = (((f8 > (f9 * MEM32(MEM64(t6 + 0x130) + 0x1C)) ? f8 : (f9 * MEM32(MEM64(t6 + 0x130) + 0x1C))) * MEM32(MEM64(this.fleetFormation + 0x10) + 0x38)) * 0);
            f11 = ?;
            f8 = 0;
            f9 = ((f8 > (f9 * MEM32(MEM64(t6 + 0x130) + 0x1C)) ? f8 : (f9 * MEM32(MEM64(t6 + 0x130) + 0x1C))) * MEM32(MEM64(this.fleetFormation + 0x10) + 0x38));
            x0 = t6;
            x20 = 0;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x24 = (x22 + 0x28);
            x25 = 0x3b06000;
            x26 = 1;
            x27 = 12;
            x8 = this.pilots;
            x9 = MEM64(this.fleetFormation + 0x10);
            L_1F7D624:
            if (x20 >= MEM64(x8 + 0x18)) goto L_1F7D6D0;
            if (MEM8(x25 + 0x66F) != 0) goto L_1F7D644;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x66F) = x26;
            L_1F7D644:
            if (x22 == 0) goto L_1F7D6CC;
            if (x20 >= (MEM64(x22 + 0x18) & 0xffffffff)) {
                x8 = MEM64(x22 + 0x18);
                goto L_1F7D66C;
            }
            if (x20 >= (MEM64(x22 + 0x18) & 0xffffffff)) goto L_1F7D6F4;
            f12 = MEM32(x24 - 0x8);
            f13 = MEM32(x24);
            goto L_1F7D694;
            L_1F7D66C:
            if ((x20 - ((x20 / x8) * x8)) >= x8) goto L_1F7D6F4;
            f12 = (MEM32((x22 + ((int)((x20 - ((x20 / x8) * x8))) * x27)) + 0x20) + f8);
            f13 = (MEM32((x22 + ((int)((x20 - ((x20 / x8) * x8))) * x27)) + 0x28) + f11);
            L_1F7D694:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F7D6CC;
            }
            t7 = System.Collections.Generic.List<object>.get_Item(this.pilots, x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F7D6CC;
            }
            MEM64(t7 + 0xFC) = (f9 * f12);
            MEM64(t7 + 0x104) = f10;
            MEM32(t7 + 0x104) = (f9 * f13);
            if (this.pilots != 0) {
                x0 = t7;
                x20 = (x20 + 1);
                x24 = (x24 + 12);
                x8 = this.pilots;
                goto L_1F7D624;
            }
            x0 = t7;
            L_1F7D6CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7D6D0:
            return;
            L_1F7D6F4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F7D788 Offset: 0x1F7D788
        private float CalculatePreferredSpeed()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(this);
            return Pixelfactor.IP.Engine.Fleet.CalculatePreferredMoveSpeed(this, x1); // tail call
        }

        // RVA: 0x1F76330 Offset: 0x1F76330
        public float GetCachedMinMoveSpeed()
        {
            if (this.minMoveSpeed < 0) {
                x19 = this;
                goto L_1F76360;
            }
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastGroupMinMoveSpeedCalculation) <= ?) goto L_1F7637C;
            L_1F76360:
            t2 = Pixelfactor.IP.Engine.AI.AIGroupMinMoveSpeedCalculator.Calculate(this);
            this.minMoveSpeed = t2;
            t3 = UnityEngine.Time.get_time();
            this.lastGroupMinMoveSpeedCalculation = t3;
            L_1F7637C:
            return x0;
        }

        // RVA: 0x1F7DD68 Offset: 0x1F7DD68
        private ActiveFleetOrder TakeNextOrder()
        {
            if ((*(0x3B0AFAE) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
                x22 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.RemoveAt()));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F7DDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFAE) = 1;
            x21 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.RemoveAt()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7DDD4:
            if (this.OrderQueue == 0) {
                x0 = this.OrderQueue;
                goto L_1F7DE64;
            }
            if (MEM32(this.OrderQueue + 0x18) <= 0) goto L_1F7DE50;
            t1 = System.Collections.Generic.List<object>.get_Item(this.OrderQueue, 0);
            if (this.OrderQueue == 0) {
                x0 = t1;
                goto L_1F7DE64;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.OrderQueue, 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F7DE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            L_1F7DE20:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F7DDD4;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F7DE64;
            }
            return Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.CreateActiveFleetOrder(x20); // tail call
            L_1F7DE50:
            return 0;
            L_1F7DE64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F81800 Offset: 0x1F81800
        public float CalculateCargoUsage()
        {
            if ((*(0x3B0AFAF) & 1) != 0) {
                x19 = this;
                goto L_1F81868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFAF) = 1;
            L_1F81868:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F81998;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F818B8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F81950;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F81978;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x18);
                goto L_1F818E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x18);
            L_1F818E4:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F818B8;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F81980;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_1F8191C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_1F8191C:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F818B8;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F81988;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F81990;
            }
            f8 = (f8 + MEM32(t6 + 0x30));
            x0 = t6;
            goto L_1F818B8;
            L_1F81950:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F8195C:
            return x0;
            L_1F81978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81980:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F81998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F819C4;
            L_1F819C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F819F8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F8195C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1F819F8:
            x20 = 0;
            goto L_1F81A04;
            L_1F81A04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F81A1C;
            _Unwind_Resume(x19);
            L_1F81A1C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F81A28 Offset: 0x1F81A28
        public int GetTotalCapacityForCargoCount(CargoClass cargoClass)
        {
            if ((*(0x3B0AFB0) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x20 = cargoClass;
                goto L_1F81A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AFB0) = 1;
            L_1F81A84:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F81B3C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F81ACC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F81B0C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F81B34;
            }
            if (MEM64(local_18 + 0x18) == 0) {
                x0 = MEM64(local_18 + 0x18);
                goto L_1F81B38;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(local_18 + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F81B30;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(t3, cargoClass);
            x0 = t4;
            x19 = (t4 + x19);
            goto L_1F81ACC;
            L_1F81B0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F81B18:
            return x19;
            L_1F81B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81B3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F81B54;
            L_1F81B54:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F81B90;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F81B18;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F81B90:
            x21 = 0;
            goto L_1F81B9C;
            L_1F81B9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F81BBC;
            _Unwind_Resume(x20);
            L_1F81BBC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F81BC8 Offset: 0x1F81BC8
        public float CalculateTotalCargoCapacity()
        {
            if ((*(0x3B0AFB1) & 1) != 0) {
                x19 = this;
                goto L_1F81C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB1) = 1;
            L_1F81C30:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F81D38;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F81C80:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F81D04;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F81D2C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(local_18 + 0x20);
                goto L_1F81CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(local_18 + 0x20);
            L_1F81CAC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F81C80;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_1F81D30;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0xC8);
                goto L_1F81CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0xC8);
            L_1F81CD8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F81C80;
            }
            if (MEM64(x19 + 0xC8) == 0) {
                x0 = MEM64(x19 + 0xC8);
                goto L_1F81D34;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(MEM64(x19 + 0xC8));
            f8 = (f8 + t5);
            goto L_1F81C80;
            L_1F81D04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F81D10:
            return x0;
            L_1F81D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F81D5C;
            L_1F81D5C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F81D90;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F81D10;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F81D90:
            x20 = 0;
            goto L_1F81D9C;
            L_1F81D9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F81DB4;
            _Unwind_Resume(x19);
            L_1F81DB4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F81DC0 Offset: 0x1F81DC0
        public float GetCachedTotalCargoCapacity()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeCachedTotalCargoCapacity + 0x42f00000)) {
                x19 = this;
                goto L_1F81E00;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.CalculateTotalCargoCapacity(this);
            this.cachedTotalCargoCapacity = t2;
            t3 = UnityEngine.Time.get_time();
            this.lastTimeCachedTotalCargoCapacity = t3;
            L_1F81E00:
            return x0;
        }

        // RVA: 0x1F81E0C Offset: 0x1F81E0C
        public float GetFreeCargoSpace()
        {
            if ((*(0x3B0AFB2) & 1) != 0) {
                x19 = this;
                goto L_1F81E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB2) = 1;
            L_1F81E74:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F81FA8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F81EC4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F81F60;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F81F88;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x18);
                goto L_1F81EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x18);
            L_1F81EF0:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F81EC4;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F81F90;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_1F81F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_1F81F28:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F81EC4;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F81F98;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F81FA0;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t6);
            f8 = (f8 + t7);
            goto L_1F81EC4;
            L_1F81F60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F81F6C:
            return x0;
            L_1F81F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F81FA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F81FA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F81FD8;
            L_1F81FD8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F8200C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1F81F6C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1F8200C:
            x20 = 0;
            goto L_1F82018;
            L_1F82018:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F82030;
            _Unwind_Resume(x19);
            L_1F82030:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F8203C Offset: 0x1F8203C
        public float GetCachedFreeCargoSpace()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeCachedCargoUsageStats + 0x42700000)) {
                x19 = this;
                goto L_1F82078;
            }
            Pixelfactor.IP.Engine.Fleet.CacheCargoUsageStats(this);
            t2 = UnityEngine.Time.get_time();
            this.lastTimeCachedCargoUsageStats = t2;
            L_1F82078:
            return x0;
        }

        // RVA: 0x1F820C8 Offset: 0x1F820C8
        public float GetCachedCargoUsage()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.GetCachedTotalCargoCapacity(this);
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedFreeCargoSpace(this);
            return x0;
        }

        // RVA: 0x1F82084 Offset: 0x1F82084
        public void CacheCargoUsageStats()
        {
            Pixelfactor.IP.Engine.Fleet.GetEquipmentCargo(this, (this + 0x78), (this + 0x74), (this + 0x7c));
            t1 = Pixelfactor.IP.Engine.Fleet.GetTradableCargoValue(this);
            this.cachedTradableCargoValue = t1;
            t2 = Pixelfactor.IP.Engine.Fleet.GetFreeCargoSpace(this);
            this.cachedFreeCargoCapacity = t2;
            t3 = Pixelfactor.IP.Engine.Fleet.GetTradableCargoLoad(this);
            this.cachedTradableCargoLoad = t3;
            return;
        }

        // RVA: 0x1F820F4 Offset: 0x1F820F4
        public void GetEquipmentCargo(out float incompatibleEquipmentLoad, out float incompatibleEquipmentValue, out float compatibleEquipmentLoad)
        {
            if ((*(0x3B0AFB3) & 1) != 0) {
                x1 = incompatibleEquipmentLoad;
                x19 = this;
                x2 = incompatibleEquipmentValue;
                x20 = compatibleEquipmentLoad;
                x21 = incompatibleEquipmentValue;
                x22 = incompatibleEquipmentLoad;
                x3 = compatibleEquipmentLoad;
                goto L_1F821B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB3) = 1;
            L_1F821B8:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            MEM32(incompatibleEquipmentLoad) = 0;
            MEM32(incompatibleEquipmentValue) = 0;
            MEM32(compatibleEquipmentLoad) = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F82624;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_30 = local_10;
            local_40 = local_20;
            x0 = t1;
            x19 = 0;
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F82218:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F8252C;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                x23 = 0x3b0a000;
                goto L_1F825E0;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = 0x3b0a000;
                x24 = *(0x3B0A018);
                goto L_1F82244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = 0x3b0a000;
            x24 = *(0x3B0A018);
            L_1F82244:
            t3 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F82218;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F825E8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t4;
                goto L_1F8227C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t4;
            L_1F8227C:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F82218;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F825F0;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F825F8;
            }
            if (MEM32(t6 + 0x34) <= 0) {
                x0 = t6;
                goto L_1F82218;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F82600;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (t7 == 0) {
                x0 = t7;
                goto L_1F82608;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F82610;
            }
            if (MEM16(MEM64(t8) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x24 = t8;
                goto L_1F8230C;
            }
            x0 = t8;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t8) + 0xB0) + 8);
            x24 = t8;
            x8 = MEM64(t8);
            x9 = MEM16(MEM64(t8) + 0x12A);
            L_1F822F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8231C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F822F4;
            }
            L_1F8230C:
            il2cpp_helper_0xB00148(x24);
            goto L_1F82328;
            L_1F8231C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F82328:
            t9 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F824E8;
            }
            x0 = t9;
            x19 = t9;
            L_1F8233C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_1F8236C;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F82354:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8237C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F82354;
            }
            L_1F8236C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F82388;
            L_1F8237C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F82388:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F82468;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1F823C8;
            }
            x0 = t10;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F823B0:
            if (MEM64(x10 - 0x8) == x1) goto L_1F823D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F823B0;
            }
            L_1F823C8:
            il2cpp_helper_0xB00148(x19);
            goto L_1F823E4;
            L_1F823D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F823E4:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t12 = Pixelfactor.IP.Engine.NpcPilot.IsCargoClassCompatible(x23, t11);
            if ((t12 & 1) == 0) {
                x0 = t12;
                x24 = x1;
                x25 = t11;
                goto L_1F8242C;
            }
            if (t11 == 0) {
                x0 = t12;
                goto L_1F824D8;
            }
            f0 = (MEM32(compatibleEquipmentLoad) + (MEM32(t11 + 0x64) * (float)(x1)));
            x0 = t12;
            x8 = compatibleEquipmentLoad;
            goto L_1F82460;
            L_1F8242C:
            if (x25 == 0) goto L_1F824E0;
            MEM32(incompatibleEquipmentLoad) = (MEM32(incompatibleEquipmentLoad) + (MEM32(x25 + 0x64) * (float)(x24)));
            f0 = (MEM32(incompatibleEquipmentValue) + (float)((MEM32(x25 + 0x28) * x24)));
            x8 = incompatibleEquipmentValue;
            L_1F82460:
            MEM32(incompatibleEquipmentValue) = f0;
            goto L_1F8233C;
            L_1F82468:
            if (x19 == 0) {
                x23 = 0;
                goto L_1F824D0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x23 = 0;
                goto L_1F824A8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x23 = 0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F82490:
            if (MEM64(x10 - 0x8) == x1) goto L_1F824B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F82490;
            }
            L_1F824A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1F824C4;
            L_1F824B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F824C4:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t13;
            L_1F824D0:
            if (x23 == 0) goto L_1F82218;
            goto L_1F82618;
            L_1F824D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82600;
            L_1F824E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82600;
            L_1F824E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82624;
            L_1F8252C:
            local_28 = x19;
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F82544:
            return;
            L_1F825E0:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F825E8:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F825F0:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F825F8:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82600:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82608:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82610:
            local_28 = x19;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82618:
            local_28 = x19;
            il2cpp_helper_0xAF5570(x23);
            L_1F82624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82644;
            L_1F82644:
            x24 = x0;
            goto L_1F82684;
            L_1F82684:
            if (x1 != 1) goto L_1F826BC;
            t14 = __cxa_begin_catch(x24);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t14) == 0) goto L_1F82544;
            il2cpp_helper_0xAF5570(MEM64(t14));
            L_1F826BC:
            x19 = 0;
            goto L_1F826C8;
            L_1F826C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x19 != 0) goto L_1F826E8;
            _Unwind_Resume(x24);
            L_1F826E8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F826F4 Offset: 0x1F826F4
        public float GetTradableCargoValue()
        {
            if ((*(0x3B0AFB4) & 1) != 0) {
                x19 = this;
                goto L_1F8275C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB4) = 1;
            L_1F8275C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F8288C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F827AC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F82844;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F8286C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x18);
                goto L_1F827D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x18);
            L_1F827D8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F827AC;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F82874;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_1F82810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_1F82810:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F827AC;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F8287C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F82884;
            }
            f8 = (f8 + MEM32(t6 + 0x3C));
            x0 = t6;
            goto L_1F827AC;
            L_1F82844:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F82850:
            return x0;
            L_1F8286C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8287C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F8288C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F828B8;
            L_1F828B8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F828EC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F82850;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1F828EC:
            x20 = 0;
            goto L_1F828F8;
            L_1F828F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F82910;
            _Unwind_Resume(x19);
            L_1F82910:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F8291C Offset: 0x1F8291C
        public float GetTradableCargoLoad()
        {
            if ((*(0x3B0AFB5) & 1) != 0) {
                x19 = this;
                goto L_1F82984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB5) = 1;
            L_1F82984:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F82AB4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F829D4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F82A6C;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F82A94;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x18);
                goto L_1F82A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x18);
            L_1F82A00:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F829D4;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F82A9C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_1F82A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_1F82A38:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F829D4;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_1F82AA4;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(x23 + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F82AAC;
            }
            f8 = (f8 + MEM32(t6 + 0x38));
            x0 = t6;
            goto L_1F829D4;
            L_1F82A6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F82A78:
            return x0;
            L_1F82A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1F82AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82AE0;
            L_1F82AE0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F82B14;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F82A78;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1F82B14:
            x20 = 0;
            goto L_1F82B20;
            L_1F82B20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F82B38;
            _Unwind_Resume(x19);
            L_1F82B38:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F82B44 Offset: 0x1F82B44
        public float GetCachedTradableCargoLoad()
        {
            Pixelfactor.IP.Engine.Fleet.CacheCargoStatsIfStale(this);
            return x0;
        }

        // RVA: 0x1F82BA0 Offset: 0x1F82BA0
        public float GetCachedTradableCargoValue()
        {
            Pixelfactor.IP.Engine.Fleet.CacheCargoStatsIfStale(this);
            return x0;
        }

        // RVA: 0x1F82BB8 Offset: 0x1F82BB8
        public float GetCachedIncompatibleEquipmentValue()
        {
            Pixelfactor.IP.Engine.Fleet.CacheCargoStatsIfStale(this);
            return x0;
        }

        // RVA: 0x1F82BD0 Offset: 0x1F82BD0
        public float GetCachedIncompatibleEquipmentLoad()
        {
            Pixelfactor.IP.Engine.Fleet.CacheCargoUsageStats(this);
            return x0;
        }

        // RVA: 0x1F82BE8 Offset: 0x1F82BE8
        public float GetCachedCompatibleEquipmentLoad()
        {
            Pixelfactor.IP.Engine.Fleet.CacheCargoUsageStats(this);
            return x0;
        }

        // RVA: 0x1F82B5C Offset: 0x1F82B5C
        private void CacheCargoStatsIfStale()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeCachedCargoUsageStats + 0x42700000)) goto L_1F82B98;
            Pixelfactor.IP.Engine.Fleet.CacheCargoUsageStats(this);
            t2 = UnityEngine.Time.get_time();
            this.lastTimeCachedCargoUsageStats = t2;
            L_1F82B98:
            return;
        }

        // RVA: 0x1F82C00 Offset: 0x1F82C00
        public float GetFreeCargoSpace01()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.CalculateTotalCargoCapacity(this);
            if (t1 <= 0) goto L_1F82C2C;
            t2 = Pixelfactor.IP.Engine.Fleet.GetFreeCargoSpace(this);
            L_1F82C2C:
            return x0;
        }

        // RVA: 0x1F7C7AC Offset: 0x1F7C7AC
        public void InvalidateCargoCapacityStats()
        {
            this.lastTimeCachedCargoUsageStats = -0x800001;
            this.lastTimeCachedTotalCargoCapacity = -0x800001;
            return;
        }

        // RVA: 0x1F7C7A0 Offset: 0x1F7C7A0
        public void InvalidateCargoUsageStats()
        {
            this.lastTimeCachedCargoUsageStats = -0x800001;
            return;
        }

        // RVA: 0x1F82C38 Offset: 0x1F82C38
        public float GetCachedFreeCargoSpace01()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.GetCachedTotalCargoCapacity(this);
            if (t1 <= 0) goto L_1F82C64;
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedFreeCargoSpace(this);
            L_1F82C64:
            return x0;
        }

        // RVA: 0x1F82C70 Offset: 0x1F82C70
        public int GetCargoCount(CargoClass cargoClass)
        {
            if ((*(0x3B0AFB6) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x20 = cargoClass;
                goto L_1F82CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0AFB6) = 1;
            L_1F82CCC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F82D84;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1F82D14:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F82D54;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F82D7C;
            }
            if (MEM64(local_18 + 0x18) == 0) {
                x0 = MEM64(local_18 + 0x18);
                goto L_1F82D80;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(local_18 + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F82D78;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t3, cargoClass);
            x0 = t4;
            x19 = (t4 + x19);
            goto L_1F82D14;
            L_1F82D54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F82D60:
            return x19;
            L_1F82D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82D9C;
            L_1F82D9C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F82DD8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F82D60;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F82DD8:
            x21 = 0;
            goto L_1F82DE4;
            L_1F82DE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F82E04;
            _Unwind_Resume(x20);
            L_1F82E04:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F77A54 Offset: 0x1F77A54
        private void OnFactionChanged(Faction oldFaction)
        {
            if ((*(0x3B0AFB7) & 1) != 0) {
                x1 = oldFaction;
                x19 = this;
                x20 = oldFaction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F77AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB7) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F77AA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F77AB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F77AB8:
            t1 = UnityEngine.Object.op_Inequality(oldFaction, 0);
            if ((t1 & 1) == 0) goto L_1F77AEC;
            if (oldFaction == 0) {
                x0 = t1;
                goto L_1F77BAC;
            }
            if (MEM64(oldFaction + 0x1A8) == 0) {
                x0 = MEM64(oldFaction + 0x1A8);
                goto L_1F77BAC;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(oldFaction + 0x1A8), this);
            L_1F77AEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F77B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1F77B00:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F77B7C;
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F77BAC;
            }
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_1F77BAC;
            }
            MEM32(MEM64(this.faction + 0x1A8) + 0x1C) = (MEM32(MEM64(this.faction + 0x1A8) + 0x1C) + 1);
            if (MEM64(MEM64(this.faction + 0x1A8) + 0x10) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_1F77BAC;
            }
            if (MEM64(MEM64(this.faction + 0x1A8) + 0x18) >= MEM32(MEM64(MEM64(this.faction + 0x1A8) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Fleet>.Add());
                goto L_1F77B8C;
            }
            MEM32(MEM64(this.faction + 0x1A8) + 0x18) = (MEM64(MEM64(this.faction + 0x1A8) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.faction + 0x1A8) + 0x10) + MEM64(MEM64(this.faction + 0x1A8) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.faction + 0x1A8) + 0x10) + MEM64(MEM64(this.faction + 0x1A8) + 0x18)) + 0x20), this); // tail call
            return;
            L_1F77B7C:
            return;
            L_1F77B8C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.faction + 0x1A8) + 0x10) + MEM64(MEM64(this.faction + 0x1A8) + 0x18)) + 0x20), this); // tail call
            return;
            L_1F77BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7F354 Offset: 0x1F7F354
        private void OnTargetSet(ActiveFleetOrder requestor)
        {
            if ((*(0x3B0AFB8) & 1) != 0) {
                x1 = requestor;
                x19 = requestor;
                x20 = this;
                goto L_1F7F384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            *(0x3B0AFB8) = 1;
            L_1F7F384:
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F3F0;
            }
            MEM8(this.navTarget + 0x6C) = 0;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = this.navTarget;
                goto L_1F7F3F0;
            }
            MEM32(MEM64(this.navTarget + 0x70) + 0x18) = 0;
            MEM32(MEM64(this.navTarget + 0x70) + 0x1C) = (MEM32(MEM64(this.navTarget + 0x70) + 0x1C) + 1);
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) {
                x0 = this.navTarget;
                x2 = MEM32(MEM64(this.navTarget + 0x70) + 0x18);
                goto L_1F7F3C4;
            }
            System.Array.Clear(MEM64(MEM64(this.navTarget + 0x70) + 0x10), 0, MEM32(MEM64(this.navTarget + 0x70) + 0x18));
            if (this.navTarget == 0) {
                x0 = this.navTarget;
                goto L_1F7F3F0;
            }
            x0 = this.navTarget;
            L_1F7F3C4:
            MEM64(x0 + 0x58) = requestor;
            IL2CPP_WRITE_BARRIER((x0 + 0x58), requestor);
            if (this.navTarget == 0) goto L_1F7F3F0;
            MEM8(this.navTarget + 0x28) = 1;
            MEM8(this.navTarget + 0x1D) = 0;
            return;
            L_1F7F3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F82E10 Offset: 0x1F82E10
        public float GetCachedSimpleCombatRating()
        {
            return this;
        }

        // RVA: 0x1F7C788 Offset: 0x1F7C788
        public void UpdateSimpleCombatRating()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.CalculateSimpleCombatRating(this);
            this.cachedCombatRating = t1;
            return;
        }

        // RVA: 0x1F82E18 Offset: 0x1F82E18
        public float CalculateSimpleCombatRating()
        {
            if ((*(0x3B0AFB9) & 1) != 0) {
                x19 = this;
                goto L_1F82E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFB9) = 1;
            L_1F82E80:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F82F60;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F82ED0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F82F2C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F82F54;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(local_18 + 0x20);
                goto L_1F82EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(local_18 + 0x20);
            L_1F82EFC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F82ED0;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_1F82F58;
            }
            if (MEM64(x19 + 0x188) == 0) {
                x0 = MEM64(x19 + 0x188);
                goto L_1F82F5C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CombatRating(MEM64(x19 + 0x188));
            f8 = (f8 + t4);
            goto L_1F82ED0;
            L_1F82F2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F82F38:
            return x0;
            L_1F82F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F82F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F82F7C;
            L_1F82F7C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F82FB8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F82F38;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F82FB8:
            x20 = 0;
            goto L_1F82FC4;
            L_1F82FC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F82FE4;
            _Unwind_Resume(x19);
            L_1F82FE4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F82FF0 Offset: 0x1F82FF0
        internal IEnumerable<CargoClass> GetCargoBayClasses()
        {
            if ((*(0x3B0AFBA) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleet));
                goto L_1F830C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFBA) = 1;
            x20 = 0x3b0a000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleet));
            L_1F830C8:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F830E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F830E4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F83544;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1F83114;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1F83114:
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F83544;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            L_1F83180:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F83468;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_1F8352C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(local_28 + 0x18);
                goto L_1F831AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(local_28 + 0x18);
            L_1F831AC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F83180;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_1F83530;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x19);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F83534;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_CargoClasses(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F83538;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x19 = t5;
                goto L_1F83214;
            }
            x0 = t5;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x19 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F831FC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F83224;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F831FC;
            }
            L_1F83214:
            il2cpp_helper_0xB00148(x19);
            goto L_1F83230;
            L_1F83224:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F83230:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8342C;
            }
            x0 = t6;
            x19 = t6;
            L_1F83244:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_1F83274;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F8325C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F83284;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F8325C;
            }
            L_1F83274:
            il2cpp_helper_0xB00148(x19);
            goto L_1F83290;
            L_1F83284:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F83290:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F833AC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F832D0;
            }
            x0 = t7;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F832B8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F832E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F832B8;
            }
            L_1F832D0:
            il2cpp_helper_0xB00148(x19);
            goto L_1F832EC;
            L_1F832E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F832EC:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = t8;
                goto L_1F83310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = t8;
            L_1F83310:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F83414;
            }
            t9 = System.Collections.Generic.List<object>.Contains(MEM64(MEM64(x0 + 0xB8)), x20);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_1F83244;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F83340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F83340:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F8341C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F83424;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x9 = MEM64(x22);
                goto L_1F83394;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x20);
            goto L_1F83244;
            L_1F83394:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_1F83244;
            L_1F833AC:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F8340C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x20 = 0;
                goto L_1F833E4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x20 = 0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F833CC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F833F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F833CC;
            }
            L_1F833E4:
            il2cpp_helper_0xB00148(x19);
            goto L_1F83400;
            L_1F833F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F83400:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t10;
            L_1F8340C:
            if (x20 == 0) goto L_1F83180;
            goto L_1F8353C;
            L_1F83414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F8352C;
            L_1F8341C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F8352C;
            L_1F83424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F8352C;
            L_1F8342C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F83544;
            L_1F83468:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F8347C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F83490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F83490:
            return MEM64(MEM64(x0 + 0xB8));
            L_1F8352C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8353C:
            il2cpp_helper_0xAF5570(x20);
            L_1F83544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F83580;
            L_1F83580:
            if (x1 != 1) goto L_1F835B4;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t11) == 0) goto L_1F8347C;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_1F835B4:
            x19 = 0;
            x20 = x0;
            goto L_1F835C4;
            L_1F835C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x19 != 0) goto L_1F835E4;
            _Unwind_Resume(x20);
            L_1F835E4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F835F0 Offset: 0x1F835F0
        public bool HasTradableCargosUsingCache()
        {
            Pixelfactor.IP.Engine.Fleet.CacheCargoStatsIfStale(this);
            return (this.cachedTradableCargoValue > 0 ? 1 : 0);
        }

        // RVA: 0x1F83610 Offset: 0x1F83610
        public bool CalculateHasTradableCargos()
        {
            if ((*(0x3B0AFBB) & 1) != 0) {
                x19 = this;
                goto L_1F83674;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFBB) = 1;
            L_1F83674:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.pilots == 0) {
                x0 = this.pilots;
                goto L_1F83764;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.pilots);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F836C0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F83724;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1F83758;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(local_18 + 0x20);
                goto L_1F836EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(local_18 + 0x20);
            L_1F836EC:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F836C0;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_1F8375C;
            }
            if (MEM64(x19 + 0xC8) == 0) {
                x0 = MEM64(x19 + 0xC8);
                goto L_1F83760;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.HasTradableCargos(MEM64(x19 + 0xC8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F836C0;
            }
            x0 = t4;
            x19 = 1;
            x21 = 4;
            goto L_1F8372C;
            L_1F83724:
            x19 = 0;
            x21 = 5;
            L_1F8372C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F83738:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_1F83758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8375C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F83780;
            L_1F83780:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F837C0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F837C8;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F83738;
            L_1F837C0:
            x20 = 0;
            goto L_1F837D4;
            L_1F837C8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F837D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F837F4;
            _Unwind_Resume(x19);
            L_1F837F4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F83800 Offset: 0x1F83800
        public bool get_IsMobile()
        {
            return 1;
        }

        // RVA: 0x1F7C2BC Offset: 0x1F7C2BC
        public bool get_IdleAndNoObjectives()
        {
            if (this.curState != 0) {
                x0 = this;
                goto L_1F7C2D8;
            }
            if (this.navTarget == 0) goto L_1F7C2F4;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F7C2E8;
            L_1F7C2D8:
            x8 = 0;
            L_1F7C2DC:
            return (x8 & 1);
            L_1F7C2E8:
            t1 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(x0);
            x0 = t1;
            x8 = (t1 ^ 1);
            goto L_1F7C2DC;
            L_1F7C2F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F83808 Offset: 0x1F83808
        public override bool get_IsValid()
        {
            if ((*(0x3B0AFBC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8383C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFBC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8383C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F83850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F83850:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8389C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_1F83878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x20);
            L_1F83878:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8389C;
            x0 = ((-this.UniqueId) >> 31);
            goto L_1F838A0;
            L_1F8389C:
            x0 = 0;
            L_1F838A0:
            return x0;
        }

        // RVA: 0x1F838AC Offset: 0x1F838AC
        public List<ShipHullType> get_NpcShipHullTypes()
        {
            return this.npcShipHullTypes;
        }

        // RVA: 0x1F838B4 Offset: 0x1F838B4
        public float get_LastTimeInCombat()
        {
            return this;
        }

        // RVA: 0x1F838BC Offset: 0x1F838BC
        public void set_LastTimeInCombat(float value)
        {
            this.lastTimeInCombat = f0;
            return;
        }

        // RVA: 0x1F838C4 Offset: 0x1F838C4
        public Wormhole get_WormholeBeingEntered()
        {
            return this.enteringGate;
        }

        // RVA: 0x1F77478 Offset: 0x1F77478
        public void set_WormholeBeingEntered(Wormhole value)
        {
            if ((*(0x3B0AFBD) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F774B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFBD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F774B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.enteringGate;
                goto L_1F774C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.enteringGate;
            L_1F774C8:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F77530;
            MEM64((this + 0x140)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x140), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x140));
                goto L_1F77504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x140));
            L_1F77504:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F77530;
            Pixelfactor.IP.Engine.Fleet.UpdateRandomWormholeExitPosition(this, this.enteringGate); // tail call
            return;
            L_1F77530:
            return;
        }

        // RVA: 0x1F838CC Offset: 0x1F838CC
        public bool get_RecentlyTimedOutObjective()
        {
            if ((*(0x3B0AFBE) & 1) != 0) {
                x19 = this;
                goto L_1F83910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0AFBE) = 1;
            L_1F83910:
            if (this.LastTimeoutTime == 0) goto L_1F8396C;
            t1 = UnityEngine.Time.get_time();
            if (this.LastTimeoutTime == 0) {
                x8 = this.LastTimeoutTime;
                goto L_1F83974;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x8 = ((0 & 0xff) != 0 ? 1 : 0);
            x9 = (local_c < 0 ? 1 : 0);
            goto L_1F83978;
            L_1F8396C:
            x0 = 0;
            goto L_1F8397C;
            L_1F83974:
            x9 = 1;
            L_1F83978:
            x0 = (x9 & x8);
            L_1F8397C:
            return x0;
        }

        // RVA: 0x1F817B8 Offset: 0x1F817B8
        public int get_PilotCount()
        {
            if ((*(0x3B0AFBF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F817E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            *(0x3B0AFBF) = 1;
            L_1F817E4:
            if (this.pilots == 0) goto L_1F817FC;
            return MEM32(this.pilots + 0x18);
            L_1F817FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F83988 Offset: 0x1F83988
        public void SetOrder(FleetOrder order)
        {
            Pixelfactor.IP.Engine.Fleet.ClearOrders(this);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(this, order, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(this); // tail call
            return;
        }

        // RVA: 0x1F839BC Offset: 0x1F839BC
        public void OnFleetOrderMaxDurationReached(ActiveFleetOrder order)
        {
            if ((*(0x3B0AFC0) & 1) != 0) {
                x1 = order;
                x19 = order;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F83A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC0) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F83A04:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F83A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F83A18:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F83AF0;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F83B00;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this.faction);
            if ((t2 & 1) == 0) goto L_1F83AF0;
            if (order == 0) {
                x0 = t2;
                goto L_1F83B00;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(order + 0x38);
                goto L_1F83A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(order + 0x38);
            L_1F83A58:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F83AF0;
            if (MEM64(order + 0x38) == 0) {
                x0 = MEM64(order + 0x38);
                goto L_1F83B00;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(MEM64(order + 0x38));
            if (t4 < 1) goto L_1F83AF0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F83A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F83A98:
            if (*(0x3B067FB) != 0) goto L_1F83AB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F83AB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F83ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F83ACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F83B00;
            }
            Pixelfactor.IP.Engine.EngineASX.OnPlayerFleetMaxDurationReached(MEM64(MEM64(x0 + 0xB8) + 0x10), order); // tail call
            return;
            L_1F83AF0:
            return;
            L_1F83B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F83B04 Offset: 0x1F83B04
        public void OnInvalidFleetOrder(ActiveFleetOrder order, string message)
        {
            if ((*(0x3B0AFC1) & 1) != 0) {
                x1 = order;
                x19 = message;
                x2 = message;
                x20 = order;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F83B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC1) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F83B50:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.faction;
                goto L_1F83B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.faction;
            L_1F83B64:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F83C40;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F83C50;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this.faction);
            if ((t2 & 1) == 0) goto L_1F83C40;
            if (order == 0) {
                x0 = t2;
                goto L_1F83C50;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(order + 0x38);
                goto L_1F83BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(order + 0x38);
            L_1F83BA4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F83C40;
            if (MEM64(order + 0x38) == 0) {
                x0 = MEM64(order + 0x38);
                goto L_1F83C50;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(MEM64(order + 0x38));
            if (t4 < 1) goto L_1F83C40;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F83BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F83BE4:
            if (*(0x3B067FB) != 0) goto L_1F83C04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F83C04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F83C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F83C18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F83C50;
            }
            Pixelfactor.IP.Engine.EngineASX.OnPlayerFleetInvalidOrder(MEM64(MEM64(x0 + 0xB8) + 0x10), order, message); // tail call
            return;
            L_1F83C40:
            return;
            L_1F83C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F83C54 Offset: 0x1F83C54
        public bool HasAnyShipGotAMiningTurret()
        {
            if ((*(0x3B0AFC2) & 1) != 0) {
                x19 = this;
                goto L_1F83CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AFC2) = 1;
            L_1F83CC8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F83DEC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F83D1C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F83DB0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F83D40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F83D40:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F83D1C;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F83DE8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.preferredSpeed;
                goto L_1F83D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.preferredSpeed;
            L_1F83D6C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F83D1C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = this.preferredSpeed;
                goto L_1F83D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = this.preferredSpeed;
            L_1F83D94:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.HasMiningLaser(x19);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F83D1C;
            }
            x0 = t5;
            x19 = 1;
            x20 = 4;
            goto L_1F83DB8;
            L_1F83DB0:
            x19 = 0;
            x20 = 5;
            L_1F83DB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F83DC4:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1F83DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F83E0C;
            L_1F83E0C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F83E40;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_1F83E48;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_1F83DC4;
            L_1F83E40:
            x20 = 0;
            goto L_1F83E54;
            L_1F83E48:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F83E54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F83E6C;
            _Unwind_Resume(x19);
            L_1F83E6C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F83E78 Offset: 0x1F83E78
        public bool HasAnyShipGotATractorTurret()
        {
            if ((*(0x3B0AFC3) & 1) != 0) {
                x19 = this;
                goto L_1F83EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC3) = 1;
            L_1F83EDC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F83FF8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F83F28:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F83FC0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F83F4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F83F4C:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F83F28;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F83FF4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.preferredSpeed;
                goto L_1F83F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.preferredSpeed;
            L_1F83F78:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F83F28;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.inCombat;
                goto L_1F83FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.inCombat;
            L_1F83FA0:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F83F28;
            }
            x0 = t5;
            x19 = 1;
            x20 = 4;
            goto L_1F83FC8;
            L_1F83FC0:
            x19 = 0;
            x20 = 5;
            L_1F83FC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F83FD4:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1F83FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F83FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F84018;
            L_1F84018:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F8404C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_1F84054;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_1F83FD4;
            L_1F8404C:
            x20 = 0;
            goto L_1F84060;
            L_1F84054:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F84060:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F84078;
            _Unwind_Resume(x19);
            L_1F84078:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F84084 Offset: 0x1F84084
        public bool HasMiningEquipment()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.HasAnyShipGotAMiningTurret(this);
            if ((t1 & 1) == 0) goto L_1F840A0;
            return Pixelfactor.IP.Engine.Fleet.HasAnyShipGotATractorTurret(this); // tail call
            L_1F840A0:
            return 0;
        }

        // RVA: 0x1F840AC Offset: 0x1F840AC
        public bool IsAnyShipDocked()
        {
            if ((*(0x3B0AFC4) & 1) != 0) {
                x19 = this;
                goto L_1F84110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC4) = 1;
            L_1F84110:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F841DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F8414C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F841A4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F84170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F84170:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F8414C;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F841D8;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F8414C;
            }
            x0 = t4;
            x19 = 1;
            x21 = 4;
            goto L_1F841AC;
            L_1F841A4:
            x19 = 0;
            x21 = 5;
            L_1F841AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F841B8:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_1F841D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F841DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F841F0;
            L_1F841F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F84230;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F84238;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F841B8;
            L_1F84230:
            x20 = 0;
            goto L_1F84244;
            L_1F84238:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F84244:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F84264;
            _Unwind_Resume(x19);
            L_1F84264:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F84270 Offset: 0x1F84270
        public bool AreAllShipsUndocked()
        {
            if ((*(0x3B0AFC5) & 1) != 0) {
                x19 = this;
                goto L_1F842D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC5) = 1;
            L_1F842D4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F84394;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F84310:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F84364;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F84334;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F84334:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F84310;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F84390;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F84310;
            }
            x0 = t4;
            x19 = 4;
            goto L_1F84368;
            L_1F84364:
            x19 = 5;
            L_1F84368:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F84374:
            return (x19 != 4 ? 1 : 0);
            L_1F84390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F843A8;
            L_1F843A8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F843E4;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F843EC;
            }
            x19 = 0;
            goto L_1F84374;
            L_1F843E4:
            x20 = 0;
            goto L_1F843F8;
            L_1F843EC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F843F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F84418;
            _Unwind_Resume(x19);
            L_1F84418:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F84424 Offset: 0x1F84424
        public string GetFriendlyName(bool shortName = True)
        {
            if ((*(0x3B0AFC6) & 1) != 0) {
                x19 = this;
                x20 = shortName;
                goto L_1F84454;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Fleet " /* string literal */);
            *(0x3B0AFC6) = 1;
            L_1F84454:
            t1 = System.String.IsNullOrEmpty(this.Name);
            if ((t1 & 1) == 0) goto L_1F84488;
            if ((shortName & 1) == 0) {
                x1 = this.designation;
                x21 = &slot("Fleet " /* string literal */);
                goto L_1F84498;
            }
            if (this.designation != 0) {
                x21 = &slot("Fleet " /* string literal */);
                goto L_1F84480;
            }
            Pixelfactor.IP.Engine.Fleet.UpdateDesignation(this);
            x21 = &slot("Fleet " /* string literal */);
            L_1F84480:
            goto L_1F844A8;
            L_1F84488:
            return this.Name;
            L_1F84498:
            if (x1 != 0) goto L_1F844A8;
            Pixelfactor.IP.Engine.Fleet.UpdateDesignation(this);
            L_1F844A8:
            return System.String.Concat(MEM64(x21), this.designation); // tail call
        }

        // RVA: 0x1F84504 Offset: 0x1F84504
        public string GetFriendlyNameNoPrefix(bool shortName = False)
        {
            t1 = System.String.IsNullOrEmpty(this.Name);
            if ((t1 & 1) == 0) {
                x21 = (this + 0x88);
                goto L_1F84554;
            }
            if ((shortName & 1) == 0) {
                x0 = this.designation;
                x19 = this;
                x21 = (this + 0x98);
                goto L_1F84548;
            }
            if (this.designation != 0) {
                x21 = (this + 0x98);
                goto L_1F84540;
            }
            Pixelfactor.IP.Engine.Fleet.UpdateDesignation(this);
            x21 = (this + 0x98);
            L_1F84540:
            x21 = (this + 0xa0);
            goto L_1F84554;
            L_1F84548:
            if (x0 != 0) goto L_1F84558;
            Pixelfactor.IP.Engine.Fleet.UpdateDesignation(this);
            L_1F84554:
            x0 = MEM64(x21);
            L_1F84558:
            return x0;
        }

        // RVA: 0x1F844BC Offset: 0x1F844BC
        public string GetShortDesignation()
        {
            if (this.designation != 0) {
                x19 = this;
                goto L_1F844D4;
            }
            Pixelfactor.IP.Engine.Fleet.UpdateDesignation(this);
            L_1F844D4:
            return this.shortDesignation;
        }

        // RVA: 0x1F844E0 Offset: 0x1F844E0
        public string GetDesignation()
        {
            if (this.designation != 0) {
                x0 = this.designation;
                goto L_1F844FC;
            }
            Pixelfactor.IP.Engine.Fleet.UpdateDesignation(this);
            x0 = this.designation;
            L_1F844FC:
            return x0;
        }

        // RVA: 0x1F84564 Offset: 0x1F84564
        private void UpdateDesignation()
        {
            if ((*(0x3B0AFC7) & 1) != 0) {
                x19 = this;
                goto L_1F845A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("Seed was not set" /* string literal */);
            *(0x3B0AFC7) = 1;
            L_1F845A8:
            if (((this.Seed >> 31) & 1) == 0) {
                x20 = this.Seed;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_1F845EC;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Seed was not set" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_1F845D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Seed was not set" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_1F845D8:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            x20 = this.Seed;
            L_1F845EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0xa0);
                x21 = (this + 0x98);
                goto L_1F84604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0xa0);
            x21 = (this + 0x98);
            L_1F84604:
            Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.CalculateFleetDesignation(x20, x21, x19); // tail call
            return;
        }

        // RVA: 0x1F84620 Offset: 0x1F84620
        public override bool get_ShouldZeroPositionY()
        {
            return 1;
        }

        // RVA: 0x1F84628 Offset: 0x1F84628
        public float GetActualMaxHealth()
        {
            if ((*(0x3B0AFC8) & 1) != 0) {
                x19 = this;
                goto L_1F84690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC8) = 1;
            L_1F84690:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F8476C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F846E0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F84738;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F84704;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F84704:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F846E0;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F84760;
            }
            if (this.preferredSpeed == 0) {
                x0 = t3;
                goto L_1F84764;
            }
            if (MEM64(this.preferredSpeed + 0x90) == 0) {
                x0 = t3;
                goto L_1F84768;
            }
            f8 = (f8 + MEM32(MEM64(this.preferredSpeed + 0x90) + 0x3C));
            x0 = t3;
            goto L_1F846E0;
            L_1F84738:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F84744:
            return x0;
            L_1F84760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8476C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F84784;
            L_1F84784:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F847C0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F84744;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F847C0:
            x20 = 0;
            goto L_1F847CC;
            L_1F847CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F847EC;
            _Unwind_Resume(x19);
            L_1F847EC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F847F8 Offset: 0x1F847F8
        public float GetActualHealth()
        {
            if ((*(0x3B0AFC9) & 1) != 0) {
                x19 = this;
                goto L_1F84860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFC9) = 1;
            L_1F84860:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F84998;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F848B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F84960;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F848D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F848D4:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F848B0;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F84988;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.preferredSpeed;
                goto L_1F84900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.preferredSpeed;
            L_1F84900:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F848B0;
            }
            if (this.preferredSpeed == 0) {
                x0 = t4;
                goto L_1F8498C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.preferredSpeed + 0x90);
                goto L_1F84930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.preferredSpeed + 0x90);
            L_1F84930:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F848B0;
            }
            if (this.preferredSpeed == 0) {
                x0 = t5;
                goto L_1F84990;
            }
            if (MEM64(this.preferredSpeed + 0x90) == 0) {
                x0 = t5;
                goto L_1F84994;
            }
            f8 = (f8 + MEM32(MEM64(this.preferredSpeed + 0x90) + 0x38));
            x0 = t5;
            goto L_1F848B0;
            L_1F84960:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F8496C:
            return x0;
            L_1F84988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8498C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F849C4;
            L_1F849C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F849F8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F8496C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F849F8:
            x20 = 0;
            goto L_1F84A04;
            L_1F84A04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F84A1C;
            _Unwind_Resume(x19);
            L_1F84A1C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F84A28 Offset: 0x1F84A28
        public float GetActualMaxShieldHealth()
        {
            if ((*(0x3B0AFCA) & 1) != 0) {
                x19 = this;
                goto L_1F84A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFCA) = 1;
            L_1F84A90:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F84B94;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F84AE0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F84B60;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F84B04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F84B04:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F84AE0;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F84B88;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.homeBase;
                goto L_1F84B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.homeBase;
            L_1F84B30:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F84AE0;
            }
            if (this.homeBase == 0) {
                x0 = t4;
                goto L_1F84B8C;
            }
            if (MEM64(this.homeBase + 0x60) == 0) {
                x0 = t4;
                goto L_1F84B90;
            }
            f8 = (f8 + MEM32(MEM64(this.homeBase + 0x60) + 0x9C));
            x0 = t4;
            goto L_1F84AE0;
            L_1F84B60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F84B6C:
            return x0;
            L_1F84B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F84BB4;
            L_1F84BB4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F84BE8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F84B6C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F84BE8:
            x20 = 0;
            goto L_1F84BF4;
            L_1F84BF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F84C0C;
            _Unwind_Resume(x19);
            L_1F84C0C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F84C18 Offset: 0x1F84C18
        public float GetActualShieldHealth()
        {
            if ((*(0x3B0AFCB) & 1) != 0) {
                x19 = this;
                goto L_1F84C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFCB) = 1;
            L_1F84C80:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.npcShips == 0) {
                x0 = this.npcShips;
                goto L_1F84D78;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.npcShips);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F84CD0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F84D48;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F84CF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F84CF4:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F84CD0;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F84D70;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.homeBase;
                goto L_1F84D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.homeBase;
            L_1F84D20:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F84CD0;
            }
            if (this.homeBase == 0) {
                x0 = t4;
                goto L_1F84D74;
            }
            f8 = (f8 + MEM32(this.homeBase + 0x70));
            x0 = t4;
            goto L_1F84CD0;
            L_1F84D48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F84D54:
            return x0;
            L_1F84D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F84D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F84D94;
            L_1F84D94:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F84DC8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F84D54;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F84DC8:
            x20 = 0;
            goto L_1F84DD4;
            L_1F84DD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F84DEC;
            _Unwind_Resume(x19);
            L_1F84DEC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F84DF8 Offset: 0x1F84DF8
        public float GetCachedMaxHealth()
        {
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedHealthStatsTime) <= ?) {
                x19 = this;
                goto L_1F84E24;
            }
            Pixelfactor.IP.Engine.Fleet.CacheHealthStats(this);
            L_1F84E24:
            return x0;
        }

        // RVA: 0x1F84EA4 Offset: 0x1F84EA4
        public float GetCachedHealth()
        {
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedHealthStatsTime) <= ?) {
                x19 = this;
                goto L_1F84ED0;
            }
            Pixelfactor.IP.Engine.Fleet.CacheHealthStats(this);
            L_1F84ED0:
            return x0;
        }

        // RVA: 0x1F84EDC Offset: 0x1F84EDC
        public float GetCachedMaxShieldHealth()
        {
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedHealthStatsTime) <= ?) {
                x19 = this;
                goto L_1F84F08;
            }
            Pixelfactor.IP.Engine.Fleet.CacheHealthStats(this);
            L_1F84F08:
            return x0;
        }

        // RVA: 0x1F84F14 Offset: 0x1F84F14
        public float GetCachedShieldHealth()
        {
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedHealthStatsTime) <= ?) {
                x19 = this;
                goto L_1F84F40;
            }
            Pixelfactor.IP.Engine.Fleet.CacheHealthStats(this);
            L_1F84F40:
            return x0;
        }

        // RVA: 0x1F84E30 Offset: 0x1F84E30
        private bool HealthStatsStale()
        {
            t1 = UnityEngine.Time.get_time();
            return ((t1 - this.lastCachedHealthStatsTime) > ? ? 1 : 0);
        }

        // RVA: 0x1F84E5C Offset: 0x1F84E5C
        public void CacheHealthStats()
        {
            t1 = Pixelfactor.IP.Engine.Fleet.GetActualHealth(this);
            this.lastCachedHealth = t1;
            t2 = Pixelfactor.IP.Engine.Fleet.GetActualMaxHealth(this);
            this.lastCachedMaxHealth = t2;
            t3 = Pixelfactor.IP.Engine.Fleet.GetActualShieldHealth(this);
            this.lastCachedShieldHealth = t3;
            t4 = Pixelfactor.IP.Engine.Fleet.GetActualMaxShieldHealth(this);
            this.lastCachedMaxShieldHealth = t4;
            t5 = UnityEngine.Time.get_time();
            this.lastCachedHealthStatsTime = t5;
            return;
        }

        // RVA: 0x1F84F4C Offset: 0x1F84F4C
        public Unit get_CurrentNavpointTargetUnit()
        {
            if ((*(0x3B0AFCC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F84F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0AFCC) = 1;
            L_1F84F94:
            if (this.curState != 1) goto L_1F85004;
            if (this.navTarget == 0) goto L_1F85030;
            if (MEM8(this.navTarget + 0x28) == 0) goto L_1F85004;
            if (MEM64(this.navTarget + 0x70) == 0) {
                x0 = MEM64(this.navTarget + 0x70);
                goto L_1F85030;
            }
            if (MEM32(MEM64(this.navTarget + 0x70) + 0x18) < 1) goto L_1F85004;
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(this.navTarget + 0x70), 0);
            if (local_20 == 0) goto L_1F85004;
            if (MEM8(MEM64(local_20) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x10 = MEM64(local_20);
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C);
                x8 = local_20;
                x9 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_1F85018;
            }
            L_1F85004:
            x0 = 0;
            L_1F85008:
            return x0;
            L_1F85018:
            x0 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            goto L_1F85008;
            L_1F85030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F85034 Offset: 0x1F85034
        public bool get_IsArmed()
        {
            return this.isArmed;
        }

        // RVA: 0x1F8503C Offset: 0x1F8503C
        public void SetHomeBaseToUnit(Unit unit)
        {
            t1 = Pixelfactor.IP.Engine.SectorTarget.FromUnit(unit);
            this.homeBase = t1;
            IL2CPP_WRITE_BARRIER((this + 0x158), t1); // tail call
            return;
        }

        // RVA: 0x1F85064 Offset: 0x1F85064
        public void SetHomeBaseToSectorPosition(Sector sector, Vector3 sectorPosition)
        {
            t1 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(sector, 0);
            this.homeBase = t1;
            IL2CPP_WRITE_BARRIER((this + 0x158), t1); // tail call
            return;
        }

        // RVA: 0x1F8508C Offset: 0x1F8508C
        public void SetHomeBase(SectorTarget sectorTarget)
        {
            this.homeBase = sectorTarget;
            IL2CPP_WRITE_BARRIER((this + 0x158), sectorTarget); // tail call
            return;
        }

        // RVA: 0x1F8509C Offset: 0x1F8509C
        public bool get_HasHomeBase()
        {
            return (this.homeBase != 0 ? 1 : 0);
        }

        // RVA: 0x1F850AC Offset: 0x1F850AC
        public SectorTarget get_HomeBase()
        {
            return this.homeBase;
        }

        // RVA: 0x1F850B4 Offset: 0x1F850B4
        public static bool IsHomeBaseUnitValid(Unit unit, Fleet fleet)
        {
            if ((*(0x3B0AFCD) & 1) != 0) {
                x1 = fleet;
                x19 = unit;
                x20 = fleet;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F850F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFCD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F850F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F85100;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F85100:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F85188;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1F851B8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F85188;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1F8513C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            L_1F8513C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F85188;
            }
            if (fleet == 0) {
                x0 = t3;
                goto L_1F851B8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x22 = MEM64(fleet + 0x148);
                goto L_1F8516C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            x22 = MEM64(fleet + 0x148);
            L_1F8516C:
            t4 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t4 & 1) == 0) goto L_1F851A0;
            x0 = t4;
            x8 = 1;
            goto L_1F8518C;
            L_1F85188:
            x8 = 0;
            L_1F8518C:
            return (x8 & 1);
            L_1F851A0:
            t5 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(unit, MEM64(fleet + 0x148));
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_1F8518C;
            L_1F851B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F851BC Offset: 0x1F851BC
        public bool get_IsHomeBaseValid()
        {
            if ((*(0x3B0AFCE) & 1) != 0) {
                x19 = this;
                goto L_1F851F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFCE) = 1;
            L_1F851F4:
            if (this.homeBase == 0) {
                x0 = this.homeBase;
                goto L_1F85284;
            }
            t1 = Pixelfactor.IP.Engine.SectorTarget.IsValid(this.homeBase);
            if ((t1 & 1) == 0) goto L_1F85278;
            if (this.homeBase == 0) {
                x0 = t1;
                goto L_1F85290;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.homeBase + 0x40);
                goto L_1F8522C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.homeBase + 0x40);
            L_1F8522C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F85280;
            if (this.homeBase == 0) {
                x0 = t2;
                goto L_1F85290;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Fleet) + 0xE0) != 0) {
                x20 = MEM64(this.homeBase + 0x40);
                goto L_1F85264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Fleet));
            x20 = MEM64(this.homeBase + 0x40);
            L_1F85264:
            return Pixelfactor.IP.Engine.Fleet.IsHomeBaseUnitValid(x20, this); // tail call
            L_1F85278:
            x0 = 0;
            goto L_1F85284;
            L_1F85280:
            x0 = 1;
            L_1F85284:
            return x0;
            L_1F85290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F85294 Offset: 0x1F85294
        public override float get_ObjectRadius()
        {
            return Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(this); // tail call
        }

        // RVA: 0x1F85298 Offset: 0x1F85298
        public FleetTargetScanner get_TargetScanner()
        {
            return this.targetScanner;
        }

        // RVA: 0x1F852A0 Offset: 0x1F852A0
        public FleetFormation get_FleetFormation()
        {
            return this.fleetFormation;
        }

        // RVA: 0x1F852A8 Offset: 0x1F852A8
        public void set_FleetFormation(FleetFormation value)
        {
            this.fleetFormation = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1F852B0 Offset: 0x1F852B0
        public bool CanUnitsFitInHangarIgnoreOccupancy(Unit unit)
        {
            if ((*(0x3B0AFCF) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F852F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AFCF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F852F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F85310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F85310:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F85334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F85334:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F85368;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F8537C;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangarIgnoreOccupancy(x20, this.npcShipHullTypes); // tail call
            L_1F85368:
            return 0;
            L_1F8537C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F85380 Offset: 0x1F85380
        public string GetFleetStatus()
        {
            if ((*(0x3B0AFD0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Fleet));
                goto L_1F853B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            *(0x3B0AFD0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Fleet));
            L_1F853B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.curState;
                goto L_1F853C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.curState;
            L_1F853C8:
        }

        // RVA: 0x1F853D8 Offset: 0x1F853D8
        public static string GetFleetStatusText(FleetState fleetState)
        {
            if ((*(0x3B0AFD1) & 1) != 0) {
                x19 = fleetState;
                x8 = *(0x3B0AFD1);
                goto L_1F85428;
            }
            IL2CPP_RUNTIME_CLASS_INIT("In Combat" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Entering wormhole" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Docking" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Regrouping" /* string literal */);
            *(0x3B0AFD1) = 1;
            x8 = 1;
            L_1F85428:
            if ((fleetState - 2) > 3) goto L_1F85458;
            goto (0x1f8544c + MEM8(0x2b42c06[(fleetState - 2)])); // indirect jump / switch
            L_1F85458:
            x0 = 0;
            goto L_1F85484;
            L_1F85484:
            return x0;
        }

        // RVA: 0x1F7E138 Offset: 0x1F7E138
        public bool get_IsOwnedByPlayer()
        {
            if ((*(0x3B0AFD2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F7E17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFD2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F7E17C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F7E190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1F7E190:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F7E23C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F7E1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F7E1BC:
            if (*(0x3B067FB) != 0) goto L_1F7E1DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F7E1DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F7E1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F7E1F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F7E250;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.faction;
                x20 = t2;
                goto L_1F7E220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.faction;
            x20 = t2;
            L_1F7E220:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1F7E23C:
            return 0;
            L_1F7E250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F85490 Offset: 0x1F85490
        public void .ctor()
        {
            if ((*(0x3B0AFD3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ShipHullType>));
                goto L_1F85524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipHullType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<NpcPilot>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ShipHullType>));
            *(0x3B0AFD3) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ShipHullType>));
            L_1F85524:
            this.lastTimeActiveOrderChanged = -0x3d380000;
            this.lastCachedShieldHealth = 0xbf80bf80;
            this.lastTimeCachedTotalCargoCapacity = -0x800001;
            this.lastTimeCachedCargoUsageStats = -0x800001;
            this.Seed = -1;
            this.lastStateChangeTime = *(0x2B42BF0);
            this.lastAiIssuedOrderTime = -0x800001;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F85710;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.npcShipHullTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            MEM32((this + 0xB0) + 0x2C) = -0x40800000;
            if (*(0x3B0666F) != 0) goto L_1F855B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F855B8:
            this.wormholeExitSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xE8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (*(0x3B06670) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<NpcPilot>));
                goto L_1F85600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<NpcPilot>));
            L_1F85600:
            this.wormholeExitRotation = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F85710;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.pilots = x0;
            IL2CPP_WRITE_BARRIER((this + 0x120), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            if (x0 == 0) goto L_1F85710;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.npcShips = x0;
            IL2CPP_WRITE_BARRIER((this + 0x128), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FleetOrder>));
            if (x0 == 0) goto L_1F85710;
            System.Collections.Generic.List<object>.ctor(x0, 3);
            this.OrderQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x180), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget));
            if (x0 == 0) goto L_1F85710;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.ctor(x0);
            this.navTarget = x0;
            IL2CPP_WRITE_BARRIER((this + 0x190), x0);
            this.UniqueId = -1;
            Pixelfactor.IP.Engine.SectorObject.ctor(this); // tail call
            return;
            L_1F85710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F85714 Offset: 0x1F85714
        private static void .cctor()
        {
            if ((*(0x3B0AFD4) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_1F8575C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            *(0x3B0AFD4) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_1F8575C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F857A8;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Fleet) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Fleet) + 0xB8), x0); // tail call
            return;
            L_1F857A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.UI.JobBoardScreen.<>c..cctor(); // tail call
            return;
        }
    }
}
