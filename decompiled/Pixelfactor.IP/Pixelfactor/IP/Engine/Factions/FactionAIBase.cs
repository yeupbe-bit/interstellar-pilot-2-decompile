// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1928
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIBase : MonoBehaviour
    {
        // ---- Fields ----
        internal double rearmCooldownTime; // 0x18
        private float mostPowerfulFleetCombatRating; // 0x20
        private FactionStationBuildRequestProcessor stationBuildRequestProcessor; // 0x28
        private float lastExpansionSearchTime; // 0x30
        private FactionEmpireExpansionSearch expansionSearch; // 0x38
        private FactionAIAttackModule attackModule; // 0x40
        public const int MinEquipmentDealerPatrolNodesInSector = 1;
        public const int MaxEquipmentDealerPatrolNodesInSector = 1;
        private FactionAIStrategy strategy; // 0x48
        private Queue<FactionAIBase.RecentlyLostUnit> recentlyLostUnits; // 0x50
        internal HashSet<int> cachedBuildableUnitClasses; // 0x58
        private const float stealCargoVirtueThreshold = 0.38;
        private const float ratOnBountyTargetThreshold = 0;
        private const float stealHostilesCargoVirtueThreshold = 0.98;
        private MercenaryHireInfo mercenaryHireInfo; // 0x60
        protected List<Broadcast> recentDistressCalls; // 0x68
        private DynamicCommsHandler commsHandler; // 0x70
        private FactionStationBuilder stationBuilder; // 0x78
        private FactionShipBuilder shipBuilder; // 0x80
        private const int MaxFactionAlliances = 6;
        private double lastOrderedPatrolTime; // 0x88
        public const float TimeBetweenBanditPatrols = 360;
        private double lastBuiltUnitTime; // 0x90
        public const int MinCreditsForTrading = 2000;
        public const int PlaceBountyMinCreditsReserve = 10000;
        public const int MaxPlaceableBounty = 25000;
        public const int DefaultMaxJumpDistance = 5;
        private const float stolenCargoValueToBountyConversion = 0.5;
        private const float destroyedShipValueToBountyConversion = 0.1;
        private const float CheckForRepairsFrequency = 0.7;
        private const float CheckForIdleFrequency = 5;
        private float nextCheckForRepairsTime; // 0x98
        private float nextCheckForIdles; // 0x9C
        public const int DefaultShipBuildCap = 4;
        public const float ForeignDockRequiredOpinion = -0.75;
        protected EngineASX engine; // 0xA0
        protected Faction faction; // 0xA8
        protected double nextBuildUnitsTime; // 0xB0
        private int numFleetsSpawned; // 0xB8
        private int numUnitsSpawned; // 0xBC
        public FactionSpawnMode ShipBuildSectorMode; // 0xC0
        public bool ShipBuildOnlyAtOwnedDocks; // 0xC4
        public List<Sector> ShipBuildSectors; // 0xC8
        private FactionAIUnitsUnderAttackProcessor unitsUnderAttackProcessor; // 0xD0
        private Queue<Fleet> idleFleetQueueChecker; // 0xD8
        private FactionAISettings aISettings; // 0xE0
        private FactionAIRearmer fleetRearmer; // 0xE8
        private Dictionary<int, double> lastSentDistressCallTimes; // 0xF0
        private static List<FactionAIBase.WeightedUnit> defendUnitCache; // 0x0
        private Dictionary<int, float> defendTargetCooldownTime; // 0xF8
        private static readonly PriorityQueue<Unit, float> <IdleUnitCache>k__BackingField; // 0x8
        public static Queue<Unit> DismantleCache; // 0x10
        private int repairFleetIndex; // 0x100
        private static HashSet<int> protectedFleetCached; // 0x18
        public float MinInterceptionDistance; // 0x104
        public float MaxInterceptionDistance; // 0x108
        private int lastRpProvision; // 0x10C
        private int lastRpUsage; // 0x110

        // ---- Methods ----

        // RVA: 0x20CFD18 Offset: 0x20CFD18
        public FactionAIStrategy get_Strategy()
        {
            return this.strategy;
        }

        // RVA: 0x20CFD20 Offset: 0x20CFD20
        public void OnClaimedUnit(Unit targetUnit, Fleet claimerFleet)
        {
            if ((*(0x3B0BAC4) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x2 = claimerFleet;
                x20 = claimerFleet;
                x21 = this;
                x22 = 0x3b0b000;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20CFDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BAC4) = 1;
            x22 = 0x3b0b000;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20CFDC4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CFDDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CFDDC:
            t1 = UnityEngine.Object.op_Equality(claimerFleet, 0);
            if ((t1 & 1) != 0) goto L_20D0030;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20CFE08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20CFE08:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsNormalShip(targetUnit);
            if ((t2 & 1) == 0) goto L_20D0030;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20CFE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20CFE30:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_20CFE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_20CFE50:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20CFE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20CFE64:
            if (targetUnit == 0) goto L_20D0050;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D0050;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(targetUnit + 0xE0));
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(targetUnit);
            if (t4 != 1) goto L_20D0030;
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanUseShip(this, targetUnit);
            if ((t5 & 1) == 0) goto L_20D0030;
            if (claimerFleet == 0) {
                x0 = t5;
                x22 = t3;
                goto L_20D0050;
            }
            if ((MEM32(claimerFleet + 0x40) & t3) == 0) goto L_20D0030;
            t6 = System.Linq.Enumerable.ToList<object>(MEM64(claimerFleet + 0x128));
            if (t6 == 0) {
                x0 = t6;
                x22 = t3;
                goto L_20D0050;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(t6);
            local_20 = local_8;
            local_30 = local_18;
            f9 = ?;
            x0 = t7;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_20CFF08:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20D0024;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CFF2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CFF2C:
            t9 = UnityEngine.Object.op_Inequality(claimerFleet, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20CFF08;
            }
            if (claimerFleet == 0) {
                x0 = t9;
                goto L_20D0054;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(claimerFleet);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t10;
                goto L_20CFF64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t10;
            L_20CFF64:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20CFF08;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CombatRating(targetUnit);
            t13 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CombatRating(claimerFleet);
            if (t12 <= (t13 * f9)) goto L_20CFF08;
            t14 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(claimerFleet);
            if (MEM64(targetUnit + 0x88) == 0) {
                x0 = t14;
                x1 = t14;
                goto L_20D0058;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotNpc(MEM64(targetUnit + 0x88), t14);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20CFFD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20CFFD4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20CFFF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20CFFF0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20D0004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20D0004:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D005C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D0060;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x194) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x194) + 1);
            L_20D0024:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20D0030:
            return;
            L_20D0050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D005C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D008C;
            L_20D008C:
            if (x1 != 1) {
                x19 = x0;
                goto L_20D00C0;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t15) == 0) goto L_20D0030;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x19 = x0;
            L_20D00C0:
            x20 = 0;
            goto L_20D00CC;
            L_20D00CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20D00E4;
            _Unwind_Resume(x19);
            L_20D00E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D019C Offset: 0x20D019C
        public virtual int GetMaxShipBuildDistFromHomeSector()
        {
            return 6;
        }

        // RVA: 0x20D01A4 Offset: 0x20D01A4
        public void HandleUnitUnderAttack(Unit attackedUnit, Faction attackingFaction, Unit attackerUnit, RecentAttackType attackType)
        {
            if ((*(0x3B0BAC5) & 1) != 0) {
                x1 = attackedUnit;
                x19 = attackedUnit;
                x2 = attackingFaction;
                x20 = attackingFaction;
                x21 = this;
                x22 = attackType;
                x23 = attackerUnit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = attackerUnit;
                x4 = attackType;
                goto L_20D0214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BAC5) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D0214:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20D022C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20D022C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(attackedUnit);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t1;
                goto L_20D0250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t1;
            L_20D0250:
            t2 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D0298;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20D027C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D027C:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x24);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D0298;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderUnitToRespondToAttack(this, x24, attackerUnit, x3);
            L_20D0298:
            if (attackType != 2) goto L_20D02C8;
            if (this.faction == 0) goto L_20D0430;
            if (MEM64(this.faction + 0x1A8) == 0) goto L_20D0430;
            if (MEM32(MEM64(this.faction + 0x1A8) + 0x18) < 2) goto L_20D02C8;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderOtherFleetsToDefendAttackedUnit(this, attackedUnit);
            L_20D02C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D02D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D02D8:
            t4 = UnityEngine.Object.op_Inequality(attackingFaction, 0);
            if ((t4 & 1) == 0) goto L_20D041C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D0430;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.faction, attackingFaction);
            if (t5 == 1) goto L_20D041C;
            if ((attackType | 2) != 2) goto L_20D041C;
            t6 = UnityEngine.Random.get_value();
            if (t6 >= 0) goto L_20D041C;
            if (attackedUnit == 0) goto L_20D0430;
            if (MEM64(attackedUnit + 0x20) == 0) goto L_20D0430;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D0430;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(this.faction);
            if ((t7 & 1) == 0) goto L_20D041C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(attackedUnit + 0x20) + 0x110);
                goto L_20D0354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(attackedUnit + 0x20) + 0x110);
            L_20D0354:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) goto L_20D041C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = this.faction;
                goto L_20D037C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = this.faction;
            L_20D037C:
            t9 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t9 & 1) == 0) goto L_20D041C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D0430;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, x22);
            if (t10 == 0) goto L_20D03B4;
            if (MEM32(t10 + 0x1C) <= ?) goto L_20D041C;
            L_20D03B4:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D0430;
            }
            t11 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.faction, x22);
            if (t11 == 1) goto L_20D041C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D03DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D03DC:
            t12 = UnityEngine.Object.op_Inequality(attackedUnit, 0);
            if ((t12 & 1) == 0) goto L_20D03F8;
            L_20D03F8:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AppealToHelpFromControllingFaction(this, x22, attackingFaction, attackedUnit, MEM64(attackedUnit + 0x20)); // tail call
            return;
            L_20D041C:
            return;
            L_20D0430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D1148 Offset: 0x20D1148
        private void AppealToHelpFromControllingFaction(Faction sectorController, Faction attackingFaction, Unit attackedUnit, Sector attackSector)
        {
            if ((*(0x3B0BAC6) & 1) != 0) {
                x1 = sectorController;
                x19 = attackSector;
                x2 = attackingFaction;
                x20 = attackedUnit;
                x21 = attackingFaction;
                x22 = this;
                x23 = sectorController;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = attackedUnit;
                x4 = attackSector;
                goto L_20D1194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BAC6) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D1194:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D11A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D11A4:
            if (*(0x3B067FB) != 0) goto L_20D11C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D11C4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20D11D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20D11D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D1224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D1224;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C8) + 1);
            if (sectorController == 0) goto L_20D1224;
            Pixelfactor.IP.Engine.Factions.Faction.RequestHelpAgainstAttackingFactionInControlledSector(sectorController, this, attackingFaction, attackedUnit, attackSector); // tail call
            return;
            L_20D1224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CEC5C Offset: 0x20CEC5C
        public static float GetUnitDefendOrderPriority(Unit unit)
        {
            if ((*(0x3B0BAC7) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20CECA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            *(0x3B0BAC7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20CECA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20CECB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20CECB4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsStation(unit);
            if (unit == 0) {
                x0 = t1;
                goto L_20CEDDC;
            }
            if ((t1 & 1) == 0) {
                f8 = ?;
                goto L_20CECEC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstruction(unit);
            if ((t2 & 1) == 0) {
                f8 = ?;
                f9 = ?;
                goto L_20CED24;
            }
            f10 = *(0x2B421DC);
            f8 = ?;
            f9 = ?;
            x0 = t2;
            goto L_20CED50;
            L_20CECEC:
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_20CEDDC;
            }
            t3 = Pixelfactor.IP.Engine.DestructableUnit.get_NormalizedDamage(MEM64(unit + 0x90));
            if (MEM64(unit + 0xE0) == 0) goto L_20CEDDC;
            f0 = 0;
            f9 = (t3 * ((MEM32(MEM64(unit + 0xE0) + 0x18) * ?) + ?));
            goto L_20CEDB4;
            L_20CED24:
            t4 = Pixelfactor.IP.Engine.Unit.get_CombatRating(unit);
            f10 = ((t4 / f9) >= 0 ? ((min((t4 / f9), f8) * ?) + 0) : 0);
            L_20CED50:
            if (MEM64(unit + 0xE0) == 0) goto L_20CEDDC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x20 = MEM32(MEM64(unit + 0xE0) + 0x38);
                goto L_20CED74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x20 = MEM32(MEM64(unit + 0xE0) + 0x38);
            L_20CED74:
            t5 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetStationPurposeDefensePriority(x20);
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_20CEDDC;
            }
            t6 = Pixelfactor.IP.Engine.DestructableUnit.get_NormalizedDamage(MEM64(unit + 0x90));
            f0 = (t6 * ?);
            f9 = (f10 + ((t5 / f9) >= 0 ? (min((t5 / f9), f8) * ?) : 0));
            L_20CEDB4:
            return x0;
            L_20CEDDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D0DE4 Offset: 0x20D0DE4
        private void OrderOtherFleetsToDefendAttackedUnit(Unit attackedUnit)
        {
            if ((*(0x3B0BAC8) & 1) != 0) {
                x1 = attackedUnit;
                x19 = attackedUnit;
                x20 = this;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20D0E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BAC8) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D0E88:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D0EA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D0EA0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(attackedUnit);
            if ((t1 & 1) == 0) goto L_20D106C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20D0EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D0EC8:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetUnitDefendOrderPriority(attackedUnit);
            if (t2 <= 0) goto L_20D106C;
            if (this.faction == 0) goto L_20D1094;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20D1094;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            f8 = t2;
            f9 = ?;
            x0 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0x3b06000;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_20D0F34:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D1058;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_20D1090;
            }
            t5 = Pixelfactor.IP.Common.FactionStrategyExtensions.IsPeaceful(MEM32(x22 + 0x40));
            if (MEM8(x22 + 0x44) == 0) {
                f8 = ((t5 & 1) != 0 ? (f8 * f9) : f8);
                x0 = t5;
                goto L_20D0F34;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = ((t5 & 1) != 0 ? (f8 * f9) : f8);
                goto L_20D0F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = ((t5 & 1) != 0 ? (f8 * f9) : f8);
            L_20D0F7C:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(attackedUnit);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t6;
                goto L_20D0F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t6;
            L_20D0F9C:
            t7 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D0F34;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20D0FC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20D0FC0:
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x22);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20D0F34;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(t8, x22, x2);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20D0F34;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20D0FEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20D0FEC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20D1004;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = 1;
            L_20D1004:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20D1018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20D1018:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D1098;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D109C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xBC) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xBC) + 1);
            t10 = Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToProtectUnit(this, x22, attackedUnit, x3);
            if (x29 != 3) {
                x0 = t10;
                goto L_20D0F34;
            }
            x0 = t10;
            L_20D1058:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20D106C:
            return;
            L_20D1090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D109C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D10D4;
            L_20D10D4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20D1110;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_20D106C;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_20D1110:
            x20 = 0;
            goto L_20D111C;
            L_20D111C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20D113C;
            _Unwind_Resume(x19);
            L_20D113C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D1354 Offset: 0x20D1354
        public int GetHiredMercenaryHours(Fleet mercenaryFleet, FactionAIMercenary mercenaryFaction)
        {
            if (mercenaryFaction == 0) {
                x0 = this;
                x1 = mercenaryFleet;
                x2 = mercenaryFaction;
                goto L_20D13A8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetHourlyRate(mercenaryFaction, mercenaryFleet, this.faction);
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D13A8;
            }
            return UnityEngine.Random.Range(1, (((MEM32(this.faction + 0x160) + -0x2710) / t1) < 0x18 ? ((MEM32(this.faction + 0x160) + -0x2710) / t1) : 0x18)); // tail call
            L_20D13A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D13AC Offset: 0x20D13AC
        private int GetMaxMercenaryHireHours(int hourlyRate)
        {
            if (this.faction == 0) {
                x0 = this;
                x1 = hourlyRate;
                goto L_20D13D0;
            }
            return ((MEM32(this.faction + 0x160) + -0x2710) / hourlyRate);
            L_20D13D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D13D4 Offset: 0x20D13D4
        public bool RequestHireMercenary(Fleet mercenaryFleet, Fleet targetFleet, FactionAIMercenary factionAIMercenary)
        {
            if ((*(0x3B0BAC9) & 1) != 0) {
                x0 = this;
                x1 = mercenaryFleet;
                x19 = factionAIMercenary;
                x2 = targetFleet;
                x20 = this;
                x21 = targetFleet;
                x22 = mercenaryFleet;
                x3 = factionAIMercenary;
                goto L_20D1428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0BAC9) = 1;
            L_20D1428:
            if (factionAIMercenary == 0) goto L_20D1550;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetHourlyRate(factionAIMercenary, mercenaryFleet, this.faction);
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D1550;
            }
            if (((MEM32(this.faction + 0x160) + -0x2710) / t1) < 3) goto L_20D1520;
            if (MEM32(this.faction + 0x1B4) == 0x10) {
                x0 = 0;
                goto L_20D1524;
            }
            if (MEM32(this.faction + 0x1B4) == 0x100) {
                x0 = 0;
                goto L_20D1524;
            }
            if (MEM32(this.faction + 0x1B4) == 0x400) {
                x0 = 0;
                goto L_20D1524;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x22 = this.faction;
                goto L_20D1498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x22 = this.faction;
            L_20D1498:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(x22);
            if ((t2 & 1) != 0) goto L_20D14BC;
            if (targetFleet == 0) {
                x0 = t2;
                goto L_20D1550;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(targetFleet);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D1534;
            }
            L_20D14BC:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D1550;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(this.faction, MEM64(factionAIMercenary + 0xA8));
            if (t4 == 1) goto L_20D1520;
            if (MEM64(factionAIMercenary + 0xA8) == 0) {
                x0 = MEM64(factionAIMercenary + 0xA8);
                goto L_20D1550;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(MEM64(factionAIMercenary + 0xA8), this.faction);
            if (t5 == 1) goto L_20D1520;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D1550;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(this.faction, MEM64(factionAIMercenary + 0xA8));
            x0 = (((t6 & 0xff) != 0 ? 1 : 0) & ((t6 >> 32) > ? ? 1 : 0));
            goto L_20D1524;
            L_20D1520:
            x0 = 0;
            L_20D1524:
            return x0;
            L_20D1534:
            x0 = ((MEM32(targetFleet + 0x40) == 4 ? 1 : 0) | (MEM32(targetFleet + 0x40) == 0x10 ? 1 : 0));
            goto L_20D1524;
            L_20D1550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D1554 Offset: 0x20D1554
        protected ReturnToBaseOrder OrderFleetReturnToBase(Fleet fleet)
        {
            if ((*(0x3B0BACA) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
                goto L_20D1588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            *(0x3B0BACA) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            L_20D1588:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20D15D8;
            }
            MEM32(t1 + 0x38) = 1;
            MEM32(t1 + 0x30) = 0x44160000;
            if (fleet == 0) {
                x0 = t1;
                goto L_20D15D8;
            }
            Pixelfactor.IP.Engine.Fleet.SetOrder(fleet, t1);
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return t1;
            L_20D15D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D0548 Offset: 0x20D0548
        private void TryOrderUnitToRespondToAttack(Fleet fleet, Unit attackerUnit, RecentAttackType attackType)
        {
            if ((*(0x3B0BACB) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = attackerUnit;
                x20 = attackerUnit;
                x21 = this;
                x3 = attackType;
                goto L_20D0634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DockOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0BACB) = 1;
            L_20D0634:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20D0C78;
            if (MEM32(fleet + 0x130) == 5) goto L_20D0C50;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D0C78;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this.faction, attackerUnit);
            if ((t1 & 1) == 0) goto L_20D0C50;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(t1, fleet, x2);
            if ((t2 & 1) == 0) goto L_20D0C50;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderFleetToFightBack(this, fleet, attackerUnit);
            if ((t3 & 1) != 0) goto L_20D0C50;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateFleetHomeBase(this, fleet);
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t4;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_20D06C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t4;
            x26 = &slot(typeof(UnityEngine.Object));
            L_20D06C8:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_20D0710;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetReturnToBase(t5, fleet);
            if (t6 == 0) {
                x0 = t6;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_20D0C78;
            }
            MEM32(t6 + 0x24) = 0x3f66;
            MEM32(t6 + 0x4C) = 3;
            MEM8(t6 + 0x34) = 0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            goto L_20D0BF0;
            L_20D0710:
            if (this.faction == 0) goto L_20D0C78;
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20D0C78;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitIdsInSectorIgnoringTimeOfDiscovery(MEM64(this.faction + 0xA0), MEM64(fleet + 0x20));
            if (t7 == 0) goto L_20D0954;
            t8 = System.Collections.Generic.HashSet<int>.GetEnumerator(t7);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t8;
            x27 = 1;
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            L_20D0768:
            t9 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x40));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20D0948;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D078C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D078C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20D07A0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7FB) = x27;
            L_20D07A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D07B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D07B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D0C7C;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t10;
                goto L_20D07E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t10;
            L_20D07E0:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20D0768;
            }
            if (x22 == 0) {
                x0 = t11;
                goto L_20D0C80;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_UnitType(x22);
            if (t12 != 2) {
                x0 = t12;
                goto L_20D0768;
            }
            t13 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x22);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20D0768;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                goto L_20D0830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0xA8);
            L_20D0830:
            t14 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20D0768;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                x24 = this.faction;
                goto L_20D085C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0xA8);
            x24 = this.faction;
            L_20D085C:
            t15 = UnityEngine.Object.op_Equality(x23, x24);
            if ((t15 & 1) != 0) goto L_20D0888;
            if (MEM64(x22 + 0xA8) == 0) {
                x0 = MEM64(x22 + 0xA8);
                goto L_20D0C8C;
            }
            t16 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(x22 + 0xA8), x22, this.faction);
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_20D0768;
            }
            L_20D0888:
            t17 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t17 == 0) {
                x0 = t17;
                x1 = t17;
                goto L_20D0C9C;
            }
            MEM8(t17 + 0x34) = 0;
            MEM32(t17 + 0x4C) = 3;
            MEM32(t17 + 0x24) = 0x3f4c;
            MEM32(t17 + 0x30) = 0x44160000;
            Pixelfactor.IP.Engine.Fleet.SetOrder(fleet, t17);
            t18 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t18;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D08E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D08E8:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20D0904;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20D0904:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D0918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D0918:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D0CA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D0CA4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x70) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x70) + 1);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x40));
            goto L_20D0C50;
            L_20D0948:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x40));
            L_20D0954:
            if (MEM64(fleet + 0x20) == 0) {
                x0 = MEM64(fleet + 0x20);
                goto L_20D0C78;
            }
            t19 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(MEM64(fleet + 0x20), 8);
            if (t19 == 0) goto L_20D0AC8;
            t20 = System.Collections.Generic.HashSet<object>.GetEnumerator(t19);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t20;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_20D09A0:
            t21 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_20D0ABC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20D09C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20D09C4:
            t22 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_20D09A0;
            }
            if (this.faction == 0) {
                x0 = t22;
                goto L_20D0C84;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20D0C88;
            }
            t23 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(this.faction + 0xA0), x22, 0);
            if ((t23 & 1) == 0) {
                x0 = t23;
                goto L_20D09A0;
            }
            t24 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t24 == 0) {
                x0 = t24;
                x1 = t24;
                goto L_20D0C90;
            }
            MEM8(t24 + 0x34) = 0;
            MEM32(t24 + 0x4C) = 3;
            MEM32(t24 + 0x24) = 0x3f4c;
            MEM32(t24 + 0x30) = 0x44160000;
            Pixelfactor.IP.Engine.Fleet.SetOrder(fleet, t24);
            t25 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t25;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D0A5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D0A5C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20D0A78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20D0A78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D0A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D0A8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D0C94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D0C98;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x70) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x70) + 1);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20D0C50;
            L_20D0ABC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20D0AC8:
            t26 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t26 == 0) {
                x0 = t26;
                goto L_20D0C78;
            }
            MEM8(t26 + 0x34) = 0;
            MEM32(t26 + 0x4C) = 3;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = t26;
                x22 = MEM64(fleet + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D0B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = t26;
            x22 = MEM64(fleet + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D0B08:
            if (*(0x3B07B16) != 0) goto L_20D0B28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20D0B28:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20D0B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20D0B3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D0C78;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x22, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3, x4);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_20D0C78;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x30) = MEM64(fleet + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x30), MEM64(fleet + 0x20));
            MEM64(x0 + 0x14) = f0;
            MEM64(x0 + 0x1C) = f1;
            MEM32(x0 + 0x1C) = f2;
            MEM64(x21 + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((x21 + 0x70), x0);
            MEM32(x21 + 0x24) = 0x3f4c;
            MEM32(x21 + 0x30) = 0x44160000;
            Pixelfactor.IP.Engine.Fleet.SetOrder(fleet, x21);
            t27 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t27;
            L_20D0BF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D0C00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D0C00:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20D0C1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20D0C1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D0C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D0C30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D0C78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D0C78;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x70) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x70) + 1);
            L_20D0C50:
            return;
            L_20D0C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D0CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D0D80;
            L_20D0D80:
            if (x1 != 1) {
                x22 = x0;
                goto L_20D0DB4;
            }
            t28 = __cxa_begin_catch(x0);
            t29 = __cxa_end_catch(t28);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x40));
            if (MEM64(t28) == 0) goto L_20D0954;
            il2cpp_helper_0xAF5570(MEM64(t28));
            x22 = x0;
            L_20D0DB4:
            x23 = 0;
            goto L_20D0DC0;
            L_20D0DC0:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x40));
            if (x23 != 0) goto L_20D0DD8;
            _Unwind_Resume(x22);
            L_20D0DD8:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D17BC Offset: 0x20D17BC
        public virtual bool RequestStealCargo(Faction ownerFaction, CargoOwnership cargoOwnership)
        {
            if (cargoOwnership != 1) {
                x0 = this;
                x1 = ownerFaction;
                x2 = cargoOwnership;
                goto L_20D17D0;
            }
            x0 = 1;
            goto L_20D1810;
            L_20D17D0:
            if (MEM64(x0 + 0xA8) == 0) {
                x0 = MEM64(x0 + 0xA8);
                goto L_20D1818;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(x0 + 0xA8), ownerFaction);
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_20D17EC;
            }
            f0 = MEM32(t1 + 0x1C);
            x0 = t1;
            x19 = x0;
            goto L_20D17F0;
            L_20D17EC:
            f0 = 0;
            L_20D17F0:
            if (MEM64(x19 + 0xA8) == 0) goto L_20D1818;
            x0 = ((f0 + MEM32(MEM64(x19 + 0xA8) + 0x150)) < 0 ? 1 : 0);
            L_20D1810:
            return x0;
            L_20D1818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D181C Offset: 0x20D181C
        public bool IsFleetHomeBaseValid(Fleet fleet, Unit homeBaseUnit)
        {
            if ((*(0x3B0BACC) & 1) != 0) {
                x1 = fleet;
                x19 = homeBaseUnit;
                x2 = homeBaseUnit;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20D1858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BACC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20D1858:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20D1868;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20D1868:
            t1 = UnityEngine.Object.op_Inequality(homeBaseUnit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20D18BC;
            }
            if (homeBaseUnit == 0) {
                x0 = t1;
                goto L_20D18EC;
            }
            if (MEM8(homeBaseUnit + 0x30) == 0) {
                x0 = t1;
                x8 = MEM8(homeBaseUnit + 0x30);
                goto L_20D18D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(homeBaseUnit + 0xA8);
                x22 = this.faction;
                goto L_20D18A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(homeBaseUnit + 0xA8);
            x22 = this.faction;
            L_20D18A0:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_20D18C4;
            x0 = t2;
            x8 = 1;
            goto L_20D18D8;
            L_20D18BC:
            x8 = 0;
            goto L_20D18D8;
            L_20D18C4:
            t3 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(homeBaseUnit, this.faction);
            x0 = t3;
            x8 = (t3 ^ 1);
            L_20D18D8:
            return (x8 & 1);
            L_20D18EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D15DC Offset: 0x20D15DC
        private bool TryOrderFleetToFightBack(Fleet fleet, Unit attackerUnit)
        {
            if ((*(0x3B0BACD) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x2 = attackerUnit;
                x20 = attackerUnit;
                x21 = this;
                goto L_20D1620;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            *(0x3B0BACD) = 1;
            L_20D1620:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D175C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this.faction, attackerUnit);
            if ((t1 & 1) == 0) goto L_20D1748;
            t2 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetSimpleFleetProbabilityAgainstUnitOrUnitFleet(fleet, attackerUnit);
            if (this.faction == 0) goto L_20D175C;
            if ((t2 + (MEM32(this.faction + 0x14C) * *(0x2B421DC))) <= ?) goto L_20D1748;
            t3 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t3 == 0) {
                x0 = t3;
                goto L_20D175C;
            }
            MEM64(t3 + 0x60) = attackerUnit;
            MEM8((t3 + 0x60) - 0x2C) = 1;
            MEM32((t3 + 0x60) - 0x14) = 3;
            MEM32((t3 + 0x60) - 0x3C) = 0x3f19;
            MEM32((t3 + 0x60) - 0x30) = 0x43340000;
            IL2CPP_WRITE_BARRIER((t3 + 0x60), attackerUnit);
            if (fleet == 0) goto L_20D175C;
            Pixelfactor.IP.Engine.Fleet.SetOrder(fleet, t3);
            t4 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D16EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D16EC:
            if (*(0x3B067FB) != 0) goto L_20D170C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D170C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D1720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D1720:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D175C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D175C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x74) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x74) + 1);
            x0 = 1;
            goto L_20D174C;
            L_20D1748:
            x0 = 0;
            L_20D174C:
            return x0;
            L_20D175C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CE3AC Offset: 0x20CE3AC
        public bool CanOverrideFleetOrder(Fleet fleet, float priority)
        {
            if ((*(0x3B0BACE) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = priority;
                goto L_20CE3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BACE) = 1;
            f8 = f0;
            L_20CE3E0:
            if (fleet == 0) goto L_20CE44C;
            t1 = Pixelfactor.IP.Engine.Fleet.GetCurrentOrNextOrder(fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_20CE410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_20CE410:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_20CE438;
            if (x19 == 0) {
                x0 = t2;
                goto L_20CE44C;
            }
            x0 = (MEM32(x19 + 0x24) < 0 ? 1 : 0);
            goto L_20CE43C;
            L_20CE438:
            x0 = 1;
            L_20CE43C:
            return x0;
            L_20CE44C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D18F0 Offset: 0x20D18F0
        public virtual void OnNewUnitScanned(Unit scanner, Unit scanned, DiscoverUnitResult discoverUnitResult)
        {
            if ((*(0x3B0BACF) & 1) != 0) {
                x0 = this;
                x1 = scanner;
                x19 = scanned;
                x2 = scanned;
                x20 = this;
                x21 = scanner;
                x22 = discoverUnitResult;
                x3 = discoverUnitResult;
                x8 = *(0x3B0BACF);
                goto L_20D1970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BACF) = 1;
            x8 = 1;
            L_20D1970:
            local_8 = 0;
            if ((discoverUnitResult | 2) != 2) {
                x24 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20D1ABC;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.RandomlyRatOnBountyTarget(this, scanned);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20D19AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D19AC:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(scanner);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t1;
                goto L_20D19D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t1;
            L_20D19D0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D1ABC;
            }
            if (scanned == 0) {
                x0 = t2;
                goto L_20D1C54;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(scanned);
            if (t3 != 4) goto L_20D1AC0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(scanned + 0x80);
                goto L_20D1A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(scanned + 0x80);
            L_20D1A10:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_20D1AC0;
            if (MEM64(scanned + 0x80) == 0) {
                x0 = t4;
                goto L_20D1C54;
            }
            if (MEM32(MEM64(scanned + 0x80) + 0x38) < 1) goto L_20D1AC0;
            if (x22 == 0) {
                x0 = t4;
                goto L_20D1C54;
            }
            if (MEM32(x22 + 0x40) == 8) {
                x8 = MEM64(scanned + 0x80);
                goto L_20D1A64;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPriorityToCollectCargo(this, MEM64(scanned + 0x80));
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(x0, x22, x2);
            if ((t5 & 1) == 0) goto L_20D1AC0;
            x8 = MEM64(scanned + 0x80);
            L_20D1A64:
            t6 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.CalculateCargoOwnership(x8, this.faction);
            if ((t6 | 2) != 3) goto L_20D1A9C;
            t7 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x188))(this, MEM64(scanned + 0xA8), t6, MEM64(this.defendUnitCache + 0x190), x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_20D1C3C;
            L_20D1A9C:
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleetToCollectCargo(this, x22);
            if ((t8 & 1) == 0) goto L_20D1AC0;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToCollectCargo(t8, x22, scanned);
            goto L_20D1AC0;
            L_20D1ABC:
            if (scanned == 0) goto L_20D1C54;
            L_20D1AC0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(scanned + 0xA8);
                goto L_20D1AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(scanned + 0xA8);
            L_20D1AD4:
            t9 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t9 & 1) == 0) goto L_20D1C3C;
            t10 = UnityEngine.Random.get_value();
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetChanceOfSeeingAbandonedShip(this);
            if (t10 >= 0) goto L_20D1C3C;
            t12 = Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.CanClaimUnit(scanned);
            if ((t12 & 1) == 0) goto L_20D1C3C;
            t13 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x1A8))(this, scanned, MEM64(this.defendUnitCache + 0x1B0), x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_20D1C3C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D1B3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D1B3C:
            t14 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(scanner);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t14;
                goto L_20D1B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t14;
            L_20D1B60:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_20D1C3C;
            t16 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CalculateClaimPriority(this, scanned, x21);
            local_8 = t16;
            if ((t16 & 0xff) == 0) goto L_20D1C3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20D1BA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D1BA8:
            t17 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x21);
            if ((t17 & 1) == 0) goto L_20D1C3C;
            System.Nullable<float>.get_Value((sp + 8));
            t18 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(x0, x21, x2);
            if ((t18 & 1) == 0) goto L_20D1C3C;
            if (x21 == 0) {
                x0 = t18;
                goto L_20D1C54;
            }
            t19 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(x21);
            if ((t19 & 1) != 0) goto L_20D1C3C;
            if (MEM64(x21 + 0x110) == 0) {
                x0 = t19;
                x20 = &slot(methodof(System.Nullable<float>.get_Value()));
                goto L_20D1C24;
            }
            if (MEM8(MEM64(MEM64(x21 + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveClaimUnitOrder) + 0x12C)) {
                x0 = t19;
                x20 = &slot(methodof(System.Nullable<float>.get_Value()));
                goto L_20D1C24;
            }
            if (MEM64((MEM64(MEM64(MEM64(x21 + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveClaimUnitOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveClaimUnitOrder)) goto L_20D1C3C;
            x0 = t19;
            x20 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_20D1C24:
            System.Nullable<float>.get_Value((sp + 8));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToClaimUnit(x0, x21, scanned, x3);
            L_20D1C3C:
            return;
            L_20D1C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D2154 Offset: 0x20D2154
        private float GetChanceOfSeeingAbandonedShip()
        {
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D2194;
            }
            if (MEM32(this.faction + 0x1B4) != 2) {
                x0 = this.faction;
                goto L_20D2174;
            }
            x0 = this.faction;
            goto L_20D218C;
            L_20D2174:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x0);
            x0 = t1;
            L_20D218C:
            return x0;
            L_20D2194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D2198 Offset: 0x20D2198
        private Nullable<float> CalculateClaimPriority(Unit abandonedUnit, Fleet fleet)
        {
            if ((*(0x3B0BAD0) & 1) != 0) {
                x1 = abandonedUnit;
                x19 = abandonedUnit;
                x2 = fleet;
                x20 = this;
                x21 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D2234;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAD0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D2234:
            local_0 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20D2248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20D2248:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_20D2268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_20D2268:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20D227C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20D227C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D2694;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_20D2694;
            }
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaimChanceOfSuccessForFleet(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), abandonedUnit, this.faction, fleet, sp);
            if (t1 >= 0) {
                f8 = t1;
                goto L_20D22C0;
            }
            L_20D22B8:
            local_8 = 0;
            goto L_20D2658;
            L_20D22C0:
            if (abandonedUnit == 0) goto L_20D2694;
            t2 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(abandonedUnit, 1, 1);
            if (t2 < 1) {
                f9 = ?;
                x0 = this.faction;
                x19 = t2;
                x21 = 0x2add000;
                x23 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20D234C;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                x19 = t2;
                x23 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20D2694;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(this.faction);
            if (t3 == 0) {
                x0 = t3;
                x23 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20D240C;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                x19 = t2;
                x23 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_20D2694;
            }
            f0 = (f8 < 0 ? (((((float)(t2) / (float)(t3)) * ((MEM32(this.faction + 0x154) + MEM32(this.faction + 0x154)) + ?)) + *(0x2ADDC50)) - (? - f8)) : ((((float)(t2) / (float)(t3)) * ((MEM32(this.faction + 0x154) + MEM32(this.faction + 0x154)) + ?)) + *(0x2ADDC50)));
            f9 = ?;
            x0 = this.faction;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            goto L_20D2368;
            L_20D234C:
            if (x0 == 0) goto L_20D2694;
            f0 = (f8 < 0 ? ((f8 + ?) + MEM32(x21 + 0xC50)) : MEM32(x21 + 0xC50));
            L_20D2368:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = (MEM32(x0 + 0x1B4) == 2 ? (f0 + *(0x2B421D8)) : f0);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20D23A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = (MEM32(x0 + 0x1B4) == 2 ? (f0 + *(0x2B421D8)) : f0);
            x25 = &slot(typeof(UnityEngine.Object));
            L_20D23A0:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D2624;
            }
            if (0 == 0) {
                x0 = t4;
                goto L_20D2694;
            }
            if (*(0x18) == 0) {
                x0 = t4;
                x19 = *(0x18);
                goto L_20D2694;
            }
            if (MEM16(MEM64(*(0x18)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
                x19 = *(0x18);
                goto L_20D23FC;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
            x10 = (MEM64(MEM64(*(0x18)) + 0xB0) + 8);
            x19 = *(0x18);
            x8 = MEM64(*(0x18));
            x9 = MEM16(MEM64(*(0x18)) + 0x12A);
            L_20D23E4:
            if (MEM64(x10 - 0x8) == x1) goto L_20D2418;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D23E4;
            }
            L_20D23FC:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2424;
            L_20D240C:
            x1 = MEM64(x23);
            goto L_20D264C;
            L_20D2418:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2424:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x19 = t5;
                x24 = &slot(typeof(System.IDisposable));
                goto L_20D269C;
            }
            f10 = *(0x2ADDBE0);
            f11 = ?;
            x0 = t5;
            x19 = t5;
            x24 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            L_20D245C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_20D248C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D2474:
            if (MEM64(x10 - 0x8) == x1) goto L_20D249C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D2474;
            }
            L_20D248C:
            il2cpp_helper_0xB00148(x19);
            goto L_20D24A8;
            L_20D249C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D24A8:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20D25A8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20D24E8;
            }
            x0 = t6;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D24D0:
            if (MEM64(x10 - 0x8) == x1) goto L_20D24F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D24D0;
            }
            L_20D24E8:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2504;
            L_20D24F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2504:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_20D2690;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t7;
                x22 = MEM64(t7 + 0x18);
                goto L_20D252C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t7;
            x22 = MEM64(t7 + 0x18);
            L_20D252C:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20D245C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x18);
                goto L_20D2554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x18);
            L_20D2554:
            t9 = UnityEngine.Object.op_Inequality(x22, this);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20D245C;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D2698;
            }
            if (MEM32(this.faction + 0x14C) < 0) {
                x0 = this.faction;
                goto L_20D2680;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, MEM64(x21 + 0x18));
            if (t10 == 0) {
                x0 = t10;
                goto L_20D245C;
            }
            if (MEM32(t10 + 0x1C) <= 0) {
                x0 = t10;
                goto L_20D245C;
            }
            if (MEM32(t10 + 0x1C) > f9) {
                x0 = t10;
                goto L_20D2680;
            }
            f8 = (f8 + (MEM32(t10 + 0x1C) * f11));
            x0 = t10;
            goto L_20D245C;
            L_20D25A8:
            if (x19 == 0) {
                x20 = 0;
                x21 = 7;
                goto L_20D260C;
            }
            x20 = 0;
            x21 = 7;
            L_20D25B4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20D25E4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D25CC:
            if (MEM64(x10 - 0x8) == x1) goto L_20D25F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D25CC;
            }
            L_20D25E4:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2600;
            L_20D25F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2600:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t11;
            L_20D260C:
            if (x20 != 0) goto L_20D26A0;
            if (x21 == 0) goto L_20D2624;
            if (x21 == 11) goto L_20D22B8;
            if (x21 != 7) goto L_20D2658;
            L_20D2624:
            x1 = MEM64(x23);
            L_20D264C:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), x1);
            L_20D2658:
            return 0;
            L_20D2680:
            if (x19 != 0) {
                x20 = 0;
                x21 = 11;
                goto L_20D25B4;
            }
            x20 = 0;
            x21 = 11;
            goto L_20D260C;
            L_20D2690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D269C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D26A0:
            il2cpp_helper_0xAF5570(x20);
            goto L_20D26CC;
            L_20D26CC:
            if (x1 != 1) {
                x21 = x0;
                goto L_20D26F4;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            if (x19 != 0) {
                x0 = t13;
                x20 = MEM64(t12);
                x21 = 0;
                goto L_20D25B4;
            }
            x0 = t13;
            x20 = MEM64(t12);
            x21 = 0;
            goto L_20D260C;
            L_20D26F4:
            if (x19 == 0) {
                x20 = 0;
                goto L_20D2754;
            }
            x20 = 0;
            L_20D26FC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20D272C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D2714:
            if (MEM64(x10 - 0x8) == x1) goto L_20D273C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D2714;
            }
            L_20D272C:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2748;
            L_20D273C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2748:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20D2754:
            if (x20 != 0) goto L_20D2760;
            _Unwind_Resume(x21);
            L_20D2760:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_20D26FC;
            }
            x21 = x0;
            goto L_20D2754;
        }

        // RVA: 0x20D2830 Offset: 0x20D2830
        protected virtual bool CanClaimUnit(Unit scanned)
        {
            return 1;
        }

        // RVA: 0x20D2778 Offset: 0x20D2778
        private void OrderFleetToClaimUnit(Fleet fleet, Unit scanned, float priority)
        {
            if ((*(0x3B0BAD1) & 1) != 0) {
                f8 = f0;
                x1 = fleet;
                x19 = fleet;
                x2 = scanned;
                x20 = scanned;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
                x3 = priority;
                goto L_20D27BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
            *(0x3B0BAD1) = 1;
            f8 = f0;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
            L_20D27BC:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20D282C;
            }
            MEM64(t1 + 0x58) = scanned;
            MEM8((t1 + 0x58) - 0x24) = 1;
            MEM32((t1 + 0x58) - 0x10) = 0x63;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), scanned);
            MEM32((t1 + 0x58) - 0x20) = 1;
            MEM32((t1 + 0x58) - 0x34) = f8;
            if (fleet == 0) goto L_20D282C;
            Pixelfactor.IP.Engine.Fleet.InsertOrderAndRequeueActive(fleet, t1);
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return;
            L_20D282C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D1F84 Offset: 0x20D1F84
        private float GetPriorityToCollectCargo(Cargo cargoComponent)
        {
            if (cargoComponent == 0) {
                x0 = this;
                x1 = cargoComponent;
                goto L_20D2008;
            }
            t1 = Pixelfactor.IP.Engine.Cargo.get_CreditsValue(cargoComponent);
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D2008;
            }
            return t1;
            L_20D2008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D200C Offset: 0x20D200C
        private bool CanOrderFleetToCollectCargo(Fleet fleet)
        {
            if ((*(0x3B0BAD2) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20D2040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BAD2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D2040:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20D2050;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20D2050:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(fleet);
            if ((t1 & 1) == 0) goto L_20D2088;
            if (fleet == 0) {
                x0 = t1;
                goto L_20D20A8;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedFreeCargoSpace01(fleet);
            if (t2 <= *(0x2B421D8)) goto L_20D2088;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsFleetCollectingCargo(x0, fleet);
            if ((t3 & 1) == 0) goto L_20D2098;
            L_20D2088:
            x0 = 0;
            L_20D208C:
            return x0;
            L_20D2098:
            x0 = (MEM8(fleet + 0x160) == 0 ? 1 : 0);
            goto L_20D208C;
            L_20D20A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D2838 Offset: 0x20D2838
        private bool IsFleetCollectingCargo(Fleet fleet)
        {
            if ((*(0x3B0BAD3) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                goto L_20D2864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveCollectCargoOrder));
            *(0x3B0BAD3) = 1;
            L_20D2864:
            if (fleet == 0) goto L_20D28B8;
            if (MEM64(fleet + 0x110) == 0) goto L_20D2890;
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveCollectCargoOrder) + 0x12C)) {
                x10 = MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveCollectCargoOrder) + 0x12C);
                x8 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveCollectCargoOrder);
                x9 = MEM64(MEM64(fleet + 0x110));
                goto L_20D2898;
            }
            L_20D2890:
            x0 = 0;
            goto L_20D28AC;
            L_20D2898:
            x0 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? 1 : 0);
            L_20D28AC:
            return x0;
            L_20D28B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D1C58 Offset: 0x20D1C58
        private void RandomlyRatOnBountyTarget(Unit unit)
        {
            if ((*(0x3B0BAD4) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20D1CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAD4) = 1;
            L_20D1CD8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_20D1EE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20D1D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20D1D00:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20D1ED4;
            t2 = UnityEngine.Random.get_value();
            if (t2 >= 0) goto L_20D1ED4;
            if (MEM64(unit + 0x88) == 0) goto L_20D1EE8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_20D1D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_20D1D48:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20D1ED4;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_20D1EE8;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x140) == 0) {
                x0 = t3;
                goto L_20D1EE8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(unit + 0x88) + 0x140) + 0x88);
                x22 = this.faction;
                goto L_20D1D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(MEM64(unit + 0x88) + 0x140) + 0x88);
            x22 = this.faction;
            L_20D1D84:
            t4 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t4 & 1) == 0) goto L_20D1ED4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D1DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D1DB0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20D1DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20D1DD0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20D1DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20D1DE4:
            if (MEM64(unit + 0x88) == 0) goto L_20D1EE8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D1EE8;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(MEM64(unit + 0x88) + 0x140));
            if (t5 == 0) goto L_20D1ED4;
            if (MEM32(t5 + 0x18) < 1) goto L_20D1ED4;
            t6 = System.Collections.Generic.List<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            L_20D1E48:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D1EC8;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_20D1EEC;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(x21);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20D1E48;
            }
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t8;
                goto L_20D1EF4;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D1EF0;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, MEM64(MEM64(x21 + 0x18) + 0x88));
            if (t9 == 0) {
                x0 = t9;
                goto L_20D1E94;
            }
            f0 = MEM32(t9 + 0x1C);
            x0 = t9;
            goto L_20D1E98;
            L_20D1E94:
            f0 = 0;
            L_20D1E98:
            if (this.faction == 0) goto L_20D1EF8;
            if ((f0 - MEM32(this.faction + 0x150)) > 0) goto L_20D1E48;
            if (MEM64(unit + 0x88) == 0) goto L_20D1EFC;
            Pixelfactor.IP.Engine.BountyHelper.UpdateBountyLastKnownPositionAndTime(MEM64(MEM64(unit + 0x88) + 0x140));
            goto L_20D1E48;
            L_20D1EC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20D1ED4:
            return;
            L_20D1EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D1EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D1F20;
            L_20D1F20:
            if (x1 != 1) {
                x19 = x0;
                goto L_20D1F54;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_20D1ED4;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_20D1F54:
            x20 = 0;
            goto L_20D1F60;
            L_20D1F60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20D1F78;
            _Unwind_Resume(x19);
            L_20D1F78:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20CF5FC Offset: 0x20CF5FC
        public FactionAIPatrolSettings GetPatrolSettingsOrDefault()
        {
            if ((*(0x3B0BAD5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20CF634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAD5) = 1;
            L_20CF634:
            if (this.aISettings == 0) goto L_20CF6F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.aISettings + 0x28);
                goto L_20CF658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.aISettings + 0x28);
            L_20CF658:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20CF67C;
            if (this.aISettings == 0) {
                x0 = t1;
                goto L_20CF6F8;
            }
            x8 = (this.aISettings + 0x28);
            goto L_20CF6E8;
            L_20CF67C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20CF694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20CF694:
            if (*(0x3B07B16) != 0) goto L_20CF6B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20CF6B4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20CF6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20CF6C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20CF6F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20CF6F8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20CF6F8;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x48);
            L_20CF6E8:
            return MEM64(x8);
            L_20CF6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D28BC Offset: 0x20D28BC
        public bool WillTradeWith(Faction otherFaction)
        {
            if (this.faction == 0) {
                x0 = this.faction;
                x1 = otherFaction;
                goto L_20D2940;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.faction, otherFaction);
            if (t1 == 1) goto L_20D28FC;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D2940;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, otherFaction);
            if (t2 == 0) {
                x0 = t2;
                x19 = this;
                goto L_20D2904;
            }
            f0 = MEM32(t2 + 0x1C);
            x0 = t2;
            goto L_20D2908;
            L_20D28FC:
            x0 = 0;
            goto L_20D2934;
            L_20D2904:
            f0 = 0;
            L_20D2908:
            if (this.faction == 0) goto L_20D2940;
            x0 = (f0 > ((MEM32(this.faction + 0x158) * *(0x2B433BC)) + *(0x2B445D8)) ? 1 : 0);
            L_20D2934:
            return x0;
            L_20D2940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D2944 Offset: 0x20D2944
        public virtual bool WillSellIntelItemTo(Faction localFaction, Unit unit)
        {
            if ((*(0x3B0BAD6) & 1) != 0) {
                x0 = this;
                x1 = localFaction;
                x19 = localFaction;
                x2 = unit;
                x20 = this;
                x21 = unit;
                goto L_20D298C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAD6) = 1;
            L_20D298C:
            if (this.faction == 0) goto L_20D2A7C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(this.faction);
            if ((t1 & 1) != 0) goto L_20D2A5C;
            if (unit == 0) {
                x0 = t1;
                goto L_20D2A7C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x22 = this.faction;
                goto L_20D29C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            x22 = this.faction;
            L_20D29C0:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_20D2A5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_20D29F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = this.faction;
            L_20D29F0:
            t3 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(x21);
            if (this.faction == 0) {
                x0 = t3;
                goto L_20D2A7C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, localFaction);
            if (t4 == 0) {
                f8 = ((((t3 & 1) != 0 ? *(0x2ADE7A0) : ?) - (MEM32(this.faction + 0x150) * ?)) + (MEM32(this.faction + 0x158) * *(0x2B433BC)));
                goto L_20D2A50;
            }
            f0 = MEM32(t4 + 0x1C);
            f8 = ((((t3 & 1) != 0 ? *(0x2ADE7A0) : ?) - (MEM32(this.faction + 0x150) * ?)) + (MEM32(this.faction + 0x158) * *(0x2B433BC)));
            goto L_20D2A54;
            L_20D2A50:
            f0 = 0;
            L_20D2A54:
            if (f0 < 0) goto L_20D2A74;
            L_20D2A5C:
            x0 = 1;
            L_20D2A60:
            return x0;
            L_20D2A74:
            x0 = 0;
            goto L_20D2A60;
            L_20D2A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF408 Offset: 0x20CF408
        public virtual bool WillSellIntelTo(Faction otherFaction)
        {
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.WillTradeWith(this, otherFaction); // tail call
        }

        // RVA: 0x20D2A80 Offset: 0x20D2A80
        protected internal virtual void OnNewStationFullyConstructed(Unit newStation)
        {
            if ((*(0x3B0BAD7) & 1) != 0) {
                x1 = newStation;
                x19 = newStation;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20D2AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BAD7) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D2AD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20D2AE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20D2AE4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(newStation);
            if ((t1 & 1) != 0) goto L_20D2BF8;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D2C08;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20D2B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.faction + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20D2B18:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20D2BF8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase);
                goto L_20D2B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D2B44:
            if (newStation == 0) goto L_20D2C08;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(newStation);
            if ((t3 & 1) == 0) goto L_20D2BF8;
            if (this.faction == 0) {
                x0 = t3;
                goto L_20D2C08;
            }
            if (MEM64(this.faction + 0x88) == 0) {
                x0 = t3;
                goto L_20D2C08;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.faction + 0x88) + 0x68);
                goto L_20D2B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this.faction + 0x88) + 0x68);
            L_20D2B7C:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20D2BD0;
            }
            if (this.faction == 0) {
                x0 = t4;
                goto L_20D2C08;
            }
            if (MEM64(this.faction + 0x88) == 0) {
                x0 = t4;
                goto L_20D2C08;
            }
            if (MEM64(MEM64(this.faction + 0x88) + 0x68) == 0) {
                x0 = t4;
                goto L_20D2C08;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                x22 = MEM64(MEM64(MEM64(this.faction + 0x88) + 0x68) + 0xA8);
                goto L_20D2BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            x22 = MEM64(MEM64(MEM64(this.faction + 0x88) + 0x68) + 0xA8);
            L_20D2BBC:
            t5 = UnityEngine.Object.op_Inequality(x22, x21);
            if ((t5 & 1) == 0) goto L_20D2BF8;
            x0 = t5;
            L_20D2BD0:
            if (this.faction == 0) goto L_20D2C08;
            if (MEM64(this.faction + 0x88) == 0) {
                x0 = MEM64(this.faction + 0x88);
                goto L_20D2C08;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(this.faction + 0x88), newStation); // tail call
            return;
            L_20D2BF8:
            return;
            L_20D2C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D2C20 Offset: 0x20D2C20
        public void OnRequestFriendsToJoinWar(FactionWarDeclaration warDeclaration)
        {
            if ((*(0x3B0BAD8) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = warDeclaration;
                x21 = this;
                goto L_20D2C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAD8) = 1;
            x19 = 0x3b0b000;
            L_20D2C9C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionWarFriendRequestor.MakeRequests(this.faction, warDeclaration);
            if (warDeclaration == 0) {
                x0 = t1;
                goto L_20D2FE8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x22 = this.faction;
                x23 = MEM64(warDeclaration + 0x18);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D2CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x22 = this.faction;
            x23 = MEM64(warDeclaration + 0x18);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20D2CD4:
            t2 = UnityEngine.Object.op_Equality(x22, x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(warDeclaration[((t2 & 1) != 0 ? 0x48 : 0x40)]);
                x23 = this.faction;
                x24 = MEM64(warDeclaration + 0x18);
                goto L_20D2D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(warDeclaration[((t2 & 1) != 0 ? 0x48 : 0x40)]);
            x23 = this.faction;
            x24 = MEM64(warDeclaration + 0x18);
            L_20D2D10:
            t3 = UnityEngine.Object.op_Equality(x23, x24);
            if (x19 == 0) {
                x0 = t3;
                goto L_20D2FE8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x23 = MEM64(warDeclaration[((t3 & 1) != 0 ? 0x38 : 0x30)]);
                goto L_20D2D70;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x23 = MEM64(warDeclaration[((t3 & 1) != 0 ? 0x38 : 0x30)]);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D2D58:
            if (MEM64(x10 - 0x8) == x1) goto L_20D2D80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D2D58;
            }
            L_20D2D70:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2D8C;
            L_20D2D80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2D8C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x25 = &slot(typeof(System.IDisposable));
                goto L_20D2FEC;
            }
            x0 = t4;
            x19 = t4;
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x28 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_20D2DC0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_20D2DF0;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D2DD8:
            if (MEM64(x10 - 0x8) == x1) goto L_20D2E00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D2DD8;
            }
            L_20D2DF0:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2E0C;
            L_20D2E00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2E0C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D2F54;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20D2E4C;
            }
            x0 = t5;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D2E34:
            if (MEM64(x10 - 0x8) == x1) goto L_20D2E5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D2E34;
            }
            L_20D2E4C:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2E68;
            L_20D2E5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2E68:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) {
                x0 = t6;
                goto L_20D2FD4;
            }
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t6;
                goto L_20D2FD8;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x24 = t6;
                x9 = MEM64(x28);
                goto L_20D2EC0;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t6);
            x24 = t6;
            goto L_20D2ED8;
            L_20D2EC0:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_20D2ED8:
            if (x24 == 0) goto L_20D2FDC;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.RequestToJoinInWar(x24, this.faction, warDeclaration);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D2DC0;
            }
            if (x23 == 0) {
                x0 = t7;
                goto L_20D2FE0;
            }
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) {
                x0 = t7;
                goto L_20D2FE4;
            }
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_20D2F38;
            }
            MEM32(x23 + 0x18) = (MEM64(x23 + 0x18) + 1);
            MEM64((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20), x24);
            goto L_20D2DC0;
            L_20D2F38:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            goto L_20D2DC0;
            L_20D2F54:
            x20 = 0;
            L_20D2F58:
            if (x19 == 0) goto L_20D2FB4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20D2F8C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D2F74:
            if (MEM64(x10 - 0x8) == x1) goto L_20D2F9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D2F74;
            }
            L_20D2F8C:
            il2cpp_helper_0xB00148(x19);
            goto L_20D2FA8;
            L_20D2F9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D2FA8:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20D2FB4:
            if (x20 != 0) goto L_20D2FF0;
            return;
            L_20D2FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D2FF0:
            il2cpp_helper_0xAF5570(x20);
            goto L_20D3018;
            L_20D3018:
            if (x1 != 1) {
                x21 = x0;
                goto L_20D3038;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_20D2F58;
            L_20D3038:
            if (x19 == 0) {
                x20 = 0;
                goto L_20D3098;
            }
            x20 = 0;
            L_20D3040:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20D3070;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20D3058:
            if (MEM64(x10 - 0x8) == x1) goto L_20D3080;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20D3058;
            }
            L_20D3070:
            il2cpp_helper_0xB00148(x19);
            goto L_20D308C;
            L_20D3080:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20D308C:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20D3098:
            if (x20 != 0) goto L_20D30A4;
            _Unwind_Resume(x21);
            L_20D30A4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_20D3040;
            }
            x21 = x0;
            goto L_20D3098;
        }

        // RVA: 0x20D30BC Offset: 0x20D30BC
        public virtual float GetStationTypeBuildPriority(UnitClass unitClass)
        {
            return this;
        }

        // RVA: 0x20D30C4 Offset: 0x20D30C4
        public virtual float GetDamageMultiplierForIndirectFireFromNpcFaction(Faction sourceFaction)
        {
            if ((*(0x3B0BAD9) & 1) != 0) {
                x1 = sourceFaction;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D30F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BAD9) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D30F4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20D3104;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20D3104:
            if (*(0x3B07B16) != 0) goto L_20D3124;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20D3124:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20D3138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20D3138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D316C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D316C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20D316C;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x28) == 0) goto L_20D316C;
            return x0;
            L_20D316C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D3170 Offset: 0x20D3170
        protected internal virtual bool AllowNewStationBuild()
        {
            return 1;
        }

        // RVA: 0x20C0D5C Offset: 0x20C0D5C
        public bool RequestToJoinWar(Faction requestor, FactionWarDeclaration warDeclaration)
        {
            return Pixelfactor.IP.Engine.Factions.FactionWarRequestHandler.HandleRequest(requestor, this.faction, warDeclaration); // tail call
        }

        // RVA: 0x20D3178 Offset: 0x20D3178
        public virtual bool CanBuildShipsInSector(Sector sector)
        {
            return 1;
        }

        // RVA: 0x20D3180 Offset: 0x20D3180
        public virtual bool CanBuildStationInSector(Sector sector, UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = sector;
                x2 = unitClass;
                goto L_20D31D4;
            }
            if (MEM32(unitClass + 0x38) != 0x800) goto L_20D31C8;
            if (this.faction == 0) goto L_20D31D4;
            if (MEM32(this.faction + 0x1B4) == 0x40) {
                x0 = 1;
                goto L_20D31CC;
            }
            if (MEM32(this.faction + 0x1B4) == 0x800) {
                x0 = 1;
                goto L_20D31CC;
            }
            if (sector == 0) {
                x0 = 1;
                goto L_20D31D4;
            }
            x0 = (MEM8(sector + 0x118) == 0 ? 1 : 0);
            goto L_20D31CC;
            L_20D31C8:
            x0 = 1;
            L_20D31CC:
            return x0;
            L_20D31D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D31D8 Offset: 0x20D31D8
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x20D31E0 Offset: 0x20D31E0
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x20D31E8 Offset: 0x20D31E8
        public virtual FactionAIType get_AIType()
        {
            return 5;
        }

        // RVA: 0x20D31F0 Offset: 0x20D31F0
        public virtual bool CanTraverseIntoSector(Sector sector)
        {
            if ((*(0x3B0BADA) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_20D3220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BADA) = 1;
            L_20D3220:
            if (this.faction == 0) goto L_20D32AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x70);
                goto L_20D3244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.faction + 0x70);
            L_20D3244:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20D329C;
            if (this.aISettings == 0) {
                x0 = t1;
                goto L_20D32AC;
            }
            if (((MEM32(this.aISettings + 0x64) >> 31) & 1) != 0) goto L_20D329C;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D32AC;
            }
            if (MEM64(this.faction + 0x70) == 0) {
                x0 = MEM64(this.faction + 0x70);
                goto L_20D32AC;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(this.faction + 0x70), sector);
            if (this.aISettings == 0) {
                x0 = t2;
                goto L_20D32AC;
            }
            x0 = (t2 <= MEM32(this.aISettings + 0x64) ? 1 : 0);
            goto L_20D32A0;
            L_20D329C:
            x0 = 1;
            L_20D32A0:
            return x0;
            L_20D32AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2F44 Offset: 0x20C2F44
        internal bool ShouldBroadcastUnitPosition(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_20C2F88;
            }
            if (MEM64(unit + 0xE0) == 0) goto L_20C2F88;
            if (MEM8(MEM64(unit + 0xE0) + 0x30) != 0) goto L_20C2F70;
            if (this.faction == 0) goto L_20C2F88;
            if (MEM32(this.faction + 0x1B4) != 0x40) {
                x8 = MEM32(this.faction + 0x1B4);
                goto L_20C2F7C;
            }
            L_20C2F70:
            x0 = 0;
            L_20C2F74:
            return x0;
            L_20C2F7C:
            x0 = (x8 != 0x800 ? 1 : 0);
            goto L_20C2F74;
            L_20C2F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D32CC Offset: 0x20D32CC
        public virtual void Init()
        {
            if ((*(0x3B0BADB) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20D334C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIAttackModule));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIRearmer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIUnitsUnderAttackProcessor));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Faction is missing  the engine" /* string literal */);
            *(0x3B0BADB) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20D334C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xA0);
                x21 = this.engine;
                goto L_20D3364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xA0);
            x21 = this.engine;
            L_20D3364:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_20D35A8;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.FindFaction(this);
            if (this.faction == 0) goto L_20D35B8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x1A0);
                goto L_20D339C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.faction + 0x1A0);
            L_20D339C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20D33E0;
            if (this.faction == 0) {
                x0 = t2;
                goto L_20D35B8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x1A0);
                goto L_20D33CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.faction + 0x1A0);
            L_20D33CC:
            t3 = UnityEngine.Object.op_Inequality(x21, this);
            if ((t3 & 1) != 0) goto L_20D35BC;
            L_20D33E0:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D35B8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAISettingsIfNull(this.faction);
            if (this.faction == 0) goto L_20D35B8;
            this.aISettings = MEM64(this.faction + 0x110);
            IL2CPP_WRITE_BARRIER((this + 0xE0), MEM64(this.faction + 0x110));
            if (MEM64((this + 0xE0) - 0x38) == 0) {
                x0 = MEM64((this + 0xE0) - 0x38);
                goto L_20D35B8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_FactionAI(MEM64((this + 0xE0) - 0x38), this);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D35B8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAISettingsIfNull(this.faction);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.FindAIPatrolSettingsIfNull(this);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignStrategyIfNull(this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionAIUnitsUnderAttackProcessor));
            if (x0 == 0) goto L_20D35B8;
            Pixelfactor.IP.Engine.Factions.FactionAIUnitsUnderAttackProcessor.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            this.unitsUnderAttackProcessor = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD0), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionAIRearmer));
            if (x0 == 0) goto L_20D35B8;
            Pixelfactor.IP.Engine.Factions.FactionAIRearmer.ctor(x0, this);
            this.fleetRearmer = x0;
            IL2CPP_WRITE_BARRIER((this + 0xE8), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D34C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D34C0:
            if (*(0x3B067FB) != 0) goto L_20D34E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D34E0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20D34F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20D34F4:
            MEM64(x20) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x20, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_20D351C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x20);
            L_20D351C:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIAttackModule));
                goto L_20D3568;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Faction is missing  the engine" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIAttackModule));
                goto L_20D3558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Faction is missing  the engine" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIAttackModule));
            L_20D3558:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_20D3568:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20D35B8;
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.ctor(x0);
            MEM64(x0 + 0x30) = this.faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this.faction);
            this.attackModule = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0); // tail call
            return;
            L_20D35A8:
            return;
            L_20D35B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D35BC:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Multiple faction AIs not supported" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.Init()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20D379C Offset: 0x20D379C
        private bool FleetCanHaveEscort(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20D37D0;
            }
            if (MEM32(fleet + 0x40) == 4) goto L_20D37B8;
            if (MEM32(fleet + 0x40) != 0x10) {
                x8 = MEM32(fleet + 0x40);
                goto L_20D37C0;
            }
            L_20D37B8:
            x0 = 1;
            goto L_20D37C8;
            L_20D37C0:
            x0 = (x8 == 0x80 ? 1 : 0);
            L_20D37C8:
            return x0;
            L_20D37D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D3668 Offset: 0x20D3668
        private void FindAIPatrolSettingsIfNull()
        {
            if ((*(0x3B0BADC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D36A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<FactionAIPatrolSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BADC) = 1;
            L_20D36A0:
            if (this.aISettings == 0) goto L_20D3718;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.aISettings + 0x28);
                goto L_20D36C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.aISettings + 0x28);
            L_20D36C4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20D370C;
            if (this.aISettings == 0) {
                x0 = t1;
                goto L_20D3718;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.aISettings);
            MEM64(this.aISettings + 0x28) = t2;
            IL2CPP_WRITE_BARRIER((this.aISettings + 0x28), t2); // tail call
            return;
            L_20D370C:
            return;
            L_20D3718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D3608 Offset: 0x20D3608
        private void FindFaction()
        {
            if ((*(0x3B0BADD) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Faction>()));
                goto L_20D363C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Faction>()));
            *(0x3B0BADD) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Faction>()));
            L_20D363C:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.faction = t2;
            IL2CPP_WRITE_BARRIER((this + 0xA8), t2); // tail call
            return;
        }

        // RVA: 0x20D37D4 Offset: 0x20D37D4
        private void SetAllFleetStances()
        {
            if ((*(0x3B0BADE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D3838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0BADE) = 1;
            L_20D3838:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.faction == 0) goto L_20D38DC;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20D38DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D387C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D38BC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20D38A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20D38A0:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x20);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D387C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFleetStance(this, x20);
            goto L_20D387C;
            L_20D38BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20D38C8:
            return;
            L_20D38DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D38EC;
            L_20D38EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20D3920;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20D38C8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20D3920:
            x20 = 0;
            goto L_20D392C;
            L_20D392C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20D3944;
            _Unwind_Resume(x19);
            L_20D3944:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D3950 Offset: 0x20D3950
        private void SetFleetStance(Fleet fleet)
        {
            if ((*(0x3B0BADF) & 1) != 0) {
                x19 = fleet;
                x20 = this;
                goto L_20D3980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BADF) = 1;
            L_20D3980:
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x268))(this, fleet, MEM64(this.defendUnitCache + 0x270), x3, x4, x5, x6, x7);
            if (fleet == 0) {
                x0 = t1;
                goto L_20D39D0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(fleet + 0x110);
                goto L_20D39B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(fleet + 0x110);
            L_20D39B8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_20D39D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D39D4 Offset: 0x20D39D4
        private void SetFleetStanceForOrder(Fleet fleet, ActiveFleetOrder order)
        {
            return;
        }

        // RVA: 0x20D39D8 Offset: 0x20D39D8
        protected virtual void SetDefaultFleetStance(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20D3A28;
            }
            if (MEM64(fleet + 0xC8) == 0) goto L_20D3A28;
            MEM32(MEM64(fleet + 0xC8) + 0x30) = 1;
            MEM16(MEM64(fleet + 0xC8) + 0x1C) = 0x101;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetAggression(this, fleet);
            MEM32(MEM64(fleet + 0xC8) + 0x20) = t1;
            if (MEM64(fleet + 0xC8) == 0) goto L_20D3A28;
            MEM32(MEM64(fleet + 0xC8) + 0x40) = 7;
            return;
            L_20D3A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D3A2C Offset: 0x20D3A2C
        private float GetFleetAggression(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20D3B20;
            }
            if (MEM32(fleet + 0x40) == 0) goto L_20D3A60;
            if (MEM32(fleet + 0x40) <= 2) {
                x8 = MEM32(fleet + 0x40);
                goto L_20D3A6C;
            }
            if (MEM32(fleet + 0x40) == 0x10) goto L_20D3AE4;
            if (MEM32(fleet + 0x40) == 0x20) goto L_20D3A9C;
            if (MEM32(fleet + 0x40) == 0x200) goto L_20D3A9C;
            goto L_20D3ABC;
            L_20D3A60:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.GetDefaultFleetAggressionForFaction(this, MEM64(fleet + 0x148)); // tail call
            L_20D3A6C:
            if (x8 == 1) goto L_20D3A9C;
            if (x8 != 2) goto L_20D3ABC;
            if (MEM64(x1 + 0x148) == 0) goto L_20D3B20;
            f0 = MEM32(MEM64(x1 + 0x148) + 0x14C);
            f1 = *(0x2ADDF64);
            f2 = *(0x2ADDD88);
            goto L_20D3B00;
            L_20D3A9C:
            if (MEM64(x1 + 0x148) == 0) goto L_20D3B20;
            f0 = MEM32(MEM64(x1 + 0x148) + 0x14C);
            f1 = (min(MEM32(MEM64(x1 + 0x148) + 0x14C), ?) * ?);
            f2 = ?;
            goto L_20D3B0C;
            L_20D3ABC:
            if (MEM64(x1 + 0x148) == 0) goto L_20D3B20;
            f0 = MEM32(MEM64(x1 + 0x148) + 0x14C);
            f1 = (min(MEM32(MEM64(x1 + 0x148) + 0x14C), ?) * ?);
            f2 = *(0x2ADDD84);
            goto L_20D3B0C;
            L_20D3AE4:
            if (MEM64(x1 + 0x148) == 0) goto L_20D3B20;
            f0 = MEM32(MEM64(x1 + 0x148) + 0x14C);
            f1 = *(0x2B42320);
            f2 = *(0x2B421D8);
            L_20D3B00:
            f1 = (min(f0, ?) * f1);
            L_20D3B0C:
            return this;
            L_20D3B20:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20D3B24 Offset: 0x20D3B24
        public float GetDefaultFleetAggressionForFaction(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_20D3C20;
            }
            if (MEM32(faction + 0x1B4) <= 0x80) {
                x8 = MEM32(faction + 0x1B4);
                goto L_20D3B54;
            }
            if (MEM32(faction + 0x1B4) <= 0x400) {
                x8 = MEM32(faction + 0x1B4);
                goto L_20D3B70;
            }
            if (MEM32(faction + 0x1B4) == 0x800) goto L_20D3BAC;
            if (MEM32(faction + 0x1B4) == 2) goto L_20D3BF8;
            goto L_20D3BC4;
            L_20D3B54:
            if (x8 <= 0x20) goto L_20D3B9C;
            if (x8 == 0x40) goto L_20D3BAC;
            if (x8 == 0x80) goto L_20D3BEC;
            goto L_20D3BC4;
            L_20D3B70:
            if (x8 == 0x200) goto L_20D3BEC;
            if (x8 != 0x400) goto L_20D3BC4;
            if (this.faction == 0) goto L_20D3C20;
            f0 = (MEM32(this.faction + 0x14C) * ?);
            f1 = ?;
            goto L_20D3BE0;
            L_20D3B9C:
            if (x8 == 1) goto L_20D3BF8;
            if (x8 != 0x20) goto L_20D3BC4;
            L_20D3BAC:
            if (this.faction == 0) goto L_20D3C20;
            f0 = (MEM32(this.faction + 0x14C) * ?);
            f1 = ?;
            goto L_20D3BE0;
            L_20D3BC4:
            if (this.faction == 0) goto L_20D3C20;
            f0 = (MEM32(this.faction + 0x14C) * ?);
            f1 = *(0x2ADDD88);
            L_20D3BE0:
            L_20D3BE4:
            return this;
            L_20D3BEC:
            goto L_20D3BE4;
            L_20D3BF8:
            if (this.faction == 0) goto L_20D3C20;
            goto L_20D3BE4;
            L_20D3C20:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20D3C24 Offset: 0x20D3C24
        public void UpdateHeavy()
        {
            if ((*(0x3B0BAE0) & 1) != 0) {
                x19 = this;
                goto L_20D3C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>.get_Count()));
            *(0x3B0BAE0) = 1;
            L_20D3C80:
            t1 = UnityEngine.Behaviour.get_enabled(this);
            if ((t1 & 1) == 0) goto L_20D3DEC;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AutoSetHomeSectorPosition(this);
            if (this.aISettings == 0) goto L_20D3E04;
            if (MEM32(this.aISettings + 0x18) <= 0) goto L_20D3CB4;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateExpansion(this);
            L_20D3CB4:
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x2A8))(this, MEM64(this.defendUnitCache + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.recentlyLostUnits == 0) {
                x0 = this.recentlyLostUnits;
                goto L_20D3E04;
            }
            if (MEM32(this.recentlyLostUnits + 0x20) < 1) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20D3D08;
            }
            System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>.Dequeue(this.recentlyLostUnits);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PlaceRevengeBounty(this, local_8, local_10, local_18);
            x20 = &slot(typeof(UnityEngine.Object));
            L_20D3D08:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignStrategyIfNull(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.aISettings;
                goto L_20D3D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.aISettings;
            L_20D3D24:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20D3DEC;
            if (this.aISettings == 0) {
                x0 = t3;
                goto L_20D3E04;
            }
            if (MEM8(this.aISettings + 0x34) == 0) goto L_20D3DEC;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetUpgradeStationsAvailableCredits(this);
            if (t4 < 0x2711) goto L_20D3DEC;
            t5 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t5;
                x20 = t4;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D3D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t5;
            x20 = t4;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D3D84:
            if (*(0x3B07B16) != 0) goto L_20D3DA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20D3DA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20D3DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20D3DB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D3E04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D3E04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20D3E04;
            if (f8 >= 0) goto L_20D3DEC;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpgradeStations(this, x20);
            L_20D3DEC:
            return;
            L_20D3E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D4270 Offset: 0x20D4270
        private int GetUpgradeStationsAvailableCredits()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20D42E0;
            }
            if (MEM32(this.faction + 0x98) != 1) {
                x0 = MEM32(this.faction + 0x98);
                x20 = MEM32(this.faction + 0x160);
                goto L_20D429C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.RecalculateCreditsReserve(this.faction);
            MEM32(this.faction + 0x98) = t1;
            x0 = t1;
            x20 = MEM32(this.faction + 0x160);
            L_20D429C:
            return (((float)(((x20 - x0) + 0xfffe)) * *(0x2ADDD88)) == 0x7f800000 ? -0x80000000 : ((int)(((float)(((x20 - x0) + 0xfffe)) * *(0x2ADDD88)))));
            L_20D42E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D42E4 Offset: 0x20D42E4
        private void UpgradeStations(int availableCredits)
        {
            if ((*(0x3B0BAE1) & 1) != 0) {
                x1 = availableCredits;
                x19 = availableCredits;
                x20 = this;
                goto L_20D4354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BAE1) = 1;
            L_20D4354:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D44F0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 2);
            if (t1 == 0) goto L_20D44E0;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x21 = t2;
                goto L_20D4398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x21 = t2;
            L_20D4398:
            t3 = Pixelfactor.IP.Engine.WorldHelper.CanUpgradeStation(x21);
            if ((t3 & 1) == 0) goto L_20D44E0;
            if (x21 == 0) {
                x0 = t3;
                goto L_20D44F0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(x21, 0);
            if ((t4 & 1) != 0) goto L_20D44E0;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t4;
                goto L_20D44F0;
            }
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x21 + 0x88) + 0xB8));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t5;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20D43FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t5;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20D43FC:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_20D44E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_20D442C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x20 = this.faction;
            L_20D442C:
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnitBayForFaction(x21, x22, 0, x20, availableCredits);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t7;
                goto L_20D4460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t7;
            L_20D4460:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_20D44E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D448C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D448C:
            if (*(0x3B067FB) != 0) goto L_20D44AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D44AC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20D44C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20D44C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D44F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D44F0;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C4) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C4) + 1);
            L_20D44E0:
            return;
            L_20D44F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D3E08 Offset: 0x20D3E08
        public void AutoSetHomeSectorPosition()
        {
            if ((*(0x3B0BAE2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D3E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAE2) = 1;
            L_20D3E40:
            if (this.faction == 0) goto L_20D3EB0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x70);
                goto L_20D3E64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.faction + 0x70);
            L_20D3E64:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20D3EA4;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D3EB0;
            }
            if (MEM8(this.faction + 0x78) != 0) goto L_20D3EA4;
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x278))(this, MEM64(this.faction + 0x70), MEM64(this.defendUnitCache + 0x280), x3, x4, x5, x6, x7);
            MEM64(this.faction + 0x78) = t2;
            MEM64(this.faction + 0x80) = x1;
            L_20D3EA4:
            return;
            L_20D3EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D44F4 Offset: 0x20D44F4
        public Nullable<Vector3> GetBestHomeSectorPositionFromOwnedStations(Sector homeSector)
        {
            if ((*(0x3B0BAE3) & 1) != 0) {
                x1 = homeSector;
                x19 = 0x3b0b000;
                x20 = homeSector;
                x21 = this;
                goto L_20D45AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAE3) = 1;
            x19 = 0x3b0b000;
            L_20D45AC:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D47F4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 2);
            if (t1 == 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D4708;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D4708;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_0;
            local_30 = local_10;
            f8 = ?;
            f9 = 0;
            x0 = t2;
            x22 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_20D4624:
            x19 = x22;
            L_20D4628:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D4710;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D464C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D464C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D4628;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_20D47F0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x20);
                goto L_20D4678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x22 + 0x20);
            L_20D4678:
            t5 = UnityEngine.Object.op_Equality(x23, homeSector);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D4628;
            }
            t6 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x428))(this, x22, 0, MEM64(this.defendUnitCache + 0x430), x4, x5, x6, x7);
            local_18 = t6;
            if ((t6 & 0xff) == 0) {
                x0 = t6;
                goto L_20D4628;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D46C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D46C8:
            t7 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_20D46F4;
            }
            if (local_1c <= f9) {
                x0 = t7;
                goto L_20D4628;
            }
            if ((t6 & 0xff) == 0) {
                x0 = t7;
                goto L_20D4628;
            }
            x0 = t7;
            L_20D46F4:
            t8 = System.Nullable<float>.get_Value((sp + 0x18));
            f9 = t8;
            goto L_20D4624;
            L_20D4708:
            x19 = 0;
            goto L_20D471C;
            L_20D4710:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20D471C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D472C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D472C:
            t9 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t9 & 1) == 0) goto L_20D47C0;
            if (x19 == 0) {
                x0 = t9;
                goto L_20D47F4;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1B8))(x19, MEM64(MEM64(x19) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t11 = UnityEngine.Random.Range(0, x1);
            local_40 = 0;
            local_48 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x40), methodof(System.Nullable<Vector3>..ctor()));
            goto L_20D47C4;
            L_20D47C0:
            local_40 = 0;
            local_48 = 0;
            L_20D47C4:
            return 0;
            L_20D47F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D47F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D481C;
            L_20D481C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20D4850;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_20D471C;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_20D4850:
            x21 = 0;
            goto L_20D485C;
            L_20D485C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D4874;
            _Unwind_Resume(x20);
            L_20D4874:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D4880 Offset: 0x20D4880
        public bool CanUnitBeHomeBase(Unit unit)
        {
            if ((*(0x3B0BAE4) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20D48C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BAE4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D48C8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20D48D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20D48D8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(unit);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_20D4958;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_20D4970;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_20D4908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_20D4908:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D4958;
            }
            if (this.faction == 0) {
                x0 = t2;
                goto L_20D4970;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20D4970;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(this.faction + 0xA0), unit, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D4958;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileTo(unit, this.faction);
            x0 = t4;
            x8 = (t4 ^ 1);
            goto L_20D495C;
            L_20D4958:
            x8 = 0;
            L_20D495C:
            return (x8 & 1);
            L_20D4970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D4974 Offset: 0x20D4974
        public Unit GetBestHomeBaseFromFriendlyStations(Sector homeSector)
        {
            if ((*(0x3B0BAE5) & 1) != 0) {
                x0 = this;
                x1 = homeSector;
                x19 = this;
                x20 = homeSector;
                x21 = 0x3b0b000;
                goto L_20D4A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAE5) = 1;
            x21 = 0x3b0b000;
            L_20D4A08:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (homeSector == 0) goto L_20D4B50;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(homeSector, 2);
            if (t1 == 0) goto L_20D4B2C;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_0;
            local_30 = local_10;
            f8 = ?;
            f9 = 0;
            x0 = t2;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_20D4A78:
            x20 = x21;
            L_20D4A7C:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D4B1C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanUnitBeHomeBase(this, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D4A7C;
            }
            t5 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x428))(this, x21, 0, MEM64(this.defendUnitCache + 0x430), x4, x5, x6, x7);
            local_18 = t5;
            if ((t5 & 0xff) == 0) {
                x0 = t5;
                goto L_20D4A7C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D4ADC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D4ADC:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_20D4B08;
            }
            if (local_1c <= f9) {
                x0 = t6;
                goto L_20D4A7C;
            }
            if ((t5 & 0xff) == 0) {
                x0 = t6;
                goto L_20D4A7C;
            }
            x0 = t6;
            L_20D4B08:
            t7 = System.Nullable<float>.get_Value((sp + 0x18));
            f9 = t7;
            goto L_20D4A78;
            L_20D4B1C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20D4B30;
            L_20D4B2C:
            x20 = 0;
            L_20D4B30:
            return x20;
            L_20D4B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            x20 = x21;
            goto L_20D4B74;
            L_20D4B74:
            if (x1 != 1) goto L_20D4BA4;
            t8 = __cxa_begin_catch(x19);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20D4B30;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_20D4BA4:
            x21 = 0;
            goto L_20D4BB0;
            L_20D4BB0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D4BC8;
            _Unwind_Resume(x19);
            L_20D4BC8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D4BD4 Offset: 0x20D4BD4
        public Nullable<Vector3> GetBestHomeSectorPositionFromFriendlyStations(Sector homeSector)
        {
            if ((*(0x3B0BAE6) & 1) != 0) {
                x19 = homeSector;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20D4C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAE6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20D4C2C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestHomeBaseFromFriendlyStations(this, homeSector);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_20D4C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_20D4C50:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_20D4CE4;
            if (x19 == 0) {
                x0 = t2;
                goto L_20D4D0C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x1B8))(x19, MEM64(MEM64(x19) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t4 = UnityEngine.Random.Range(0, x1);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            goto L_20D4CE8;
            L_20D4CE4:
            local_0 = 0;
            local_8 = 0;
            L_20D4CE8:
            return 0;
            L_20D4D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D4D10 Offset: 0x20D4D10
        protected virtual Nullable<Vector3> GetBestHomeSectorPosition(Sector homeSector)
        {
            if ((*(0x3B0BAE7) & 1) != 0) {
                x19 = homeSector;
                x20 = this;
                goto L_20D4D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            *(0x3B0BAE7) = 1;
            L_20D4D50:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestHomeSectorPositionFromOwnedStations(this, homeSector);
            if ((t1 & 0xff) != 0) {
                x0 = t1;
                goto L_20D4D78;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestHomeSectorPositionFromFriendlyStations(this, homeSector);
            if ((t2 & 0xff) == 0) goto L_20D4D8C;
            x0 = t2;
            L_20D4D78:
            local_0 = x0;
            local_8 = x1;
            L_20D4D7C:
            return x0;
            L_20D4D8C:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinGateDistance(homeSector);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            x0 = 0;
            goto L_20D4D7C;
        }

        // RVA: 0x20D371C Offset: 0x20D371C
        public void AssignStrategyIfNull()
        {
            if ((*(0x3B0BAE8) & 1) != 0) {
                x19 = this;
                goto L_20D3748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            *(0x3B0BAE8) = 1;
            L_20D3748:
            if (this.strategy == 0) {
                x20 = (this + 0x48);
                goto L_20D3760;
            }
            return;
            L_20D3760:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule) + 0xE0) != 0) goto L_20D3778;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            L_20D3778:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.BuildStrategy(this);
            this.strategy = t1;
            IL2CPP_WRITE_BARRIER(x20, t1); // tail call
            return;
        }

        // RVA: 0x20D4DB8 Offset: 0x20D4DB8
        private void Update()
        {
            if ((*(0x3B0BAE9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20D4DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAE9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20D4DFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_20D4E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_20D4E10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20D4F48;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D4E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D4E3C:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_20D4E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_20D4E5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D4E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D4E70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D4F58;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D4F58;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_20D4F58;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1D) == 0) goto L_20D4F48;
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x288))(this, MEM64(this.defendUnitCache + 0x290), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Time.get_time();
            if (this.faction == 0) goto L_20D4F58;
            if (t3 <= MEM32(this.faction + 0x1CC)) goto L_20D4F48;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateHeavy(this);
            t4 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t4;
                x19 = this.faction;
                goto L_20D4EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t4;
            x19 = this.faction;
            L_20D4EEC:
            if (MEM8(x21 + 0xB16) != 0) goto L_20D4F08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_20D4F08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D4F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D4F1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D4F58;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D4F58;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_20D4F58;
            if (x19 == 0) goto L_20D4F58;
            MEM32(x19 + 0x1CC) = (f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x6C));
            L_20D4F48:
            return;
            L_20D4F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D4F5C Offset: 0x20D4F5C
        protected virtual void UpdateLight()
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.RepairFleets(this);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.RearmFleets(this);
            if (this.unitsUnderAttackProcessor == 0) {
                x19 = this;
                goto L_20D4F80;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIUnitsUnderAttackProcessor.Update(this.unitsUnderAttackProcessor);
            L_20D4F80:
            if (this.attackModule == 0) goto L_20D4F8C;
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.Update(this.attackModule);
            L_20D4F8C:
            if (this.expansionSearch == 0) goto L_20D4F9C;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateExpansionSearch(this);
            L_20D4F9C:
            if (this.stationBuildRequestProcessor == 0) goto L_20D4FB0;
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.Tick(this.stationBuildRequestProcessor); // tail call
            return;
            L_20D4FB0:
            return;
        }

        // RVA: 0x20CCCF4 Offset: 0x20CCCF4
        public void ProcessDistressCall(Broadcast broadcast)
        {
            if ((*(0x3B0BAEA) & 1) != 0) {
                x1 = broadcast;
                x19 = broadcast;
                x20 = this;
                goto L_20CCD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.Add()));
            *(0x3B0BAEA) = 1;
            L_20CCD24:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.NeedsToRespondToDistressCalls(this);
            if ((t1 & 1) == 0) goto L_20CCD8C;
            if (this.recentDistressCalls == 0) {
                x0 = this.recentDistressCalls;
                goto L_20CCDB4;
            }
            MEM32(this.recentDistressCalls + 0x1C) = (MEM32(this.recentDistressCalls + 0x1C) + 1);
            if (MEM64(this.recentDistressCalls + 0x10) == 0) {
                x0 = this.recentDistressCalls;
                goto L_20CCDB4;
            }
            if (MEM64(this.recentDistressCalls + 0x18) >= MEM32(MEM64(this.recentDistressCalls + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Broadcast>.Add());
                goto L_20CCD98;
            }
            MEM32(this.recentDistressCalls + 0x18) = (MEM64(this.recentDistressCalls + 0x18) + 1);
            MEM64((MEM64(this.recentDistressCalls + 0x10) + MEM64(this.recentDistressCalls + 0x18)) + 0x20) = broadcast;
            IL2CPP_WRITE_BARRIER(((MEM64(this.recentDistressCalls + 0x10) + MEM64(this.recentDistressCalls + 0x18)) + 0x20), broadcast); // tail call
            return;
            L_20CCD8C:
            return;
            L_20CCD98:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.recentDistressCalls + 0x10) + MEM64(this.recentDistressCalls + 0x18)) + 0x20), broadcast); // tail call
            return;
            L_20CCDB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D52F0 Offset: 0x20D52F0
        private bool NeedsToRespondToDistressCalls()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20D5384;
            }
            if (MEM32(this.faction + 0x1B4) <= 8) {
                x8 = this.faction;
                x9 = MEM32(this.faction + 0x1B4);
                goto L_20D5330;
            }
            if (MEM32(this.faction + 0x1B4) <= 0x100) {
                x9 = MEM32(this.faction + 0x1B4);
                goto L_20D5358;
            }
            if (MEM32(this.faction + 0x1B4) == 0x200) goto L_20D5374;
            if (MEM32(this.faction + 0x1B4) != 0x400) goto L_20D536C;
            x8 = (this.mercenaryHireInfo == 0 ? 1 : 0);
            goto L_20D5378;
            L_20D5330:
            if (this.mercenaryHireInfo > 0) goto L_20D536C;
            if (((1 << x9) & 0x112) == 0) goto L_20D536C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x8);
            x0 = t1;
            x8 = (t1 ^ 1);
            goto L_20D5378;
            L_20D5358:
            if (x9 == 0x80) {
                x8 = 0;
                goto L_20D5378;
            }
            if (x9 == 0x100) {
                x8 = 0;
                goto L_20D5378;
            }
            L_20D536C:
            x8 = 1;
            goto L_20D5378;
            L_20D5374:
            x8 = 0;
            L_20D5378:
            return (x8 & 1);
            L_20D5384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5388 Offset: 0x20D5388
        public void CacheMostPowerfulFleet()
        {
            if ((*(0x3B0BAEB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D53EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAEB) = 1;
            L_20D53EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.mostPowerfulFleetCombatRating = 0;
            if (this.faction == 0) goto L_20D54AC;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20D54AC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20D5434:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D5488;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20D5458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20D5458:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D5434;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20D54A8;
            }
            this.mostPowerfulFleetCombatRating = (this.mostPowerfulFleetCombatRating > MEM32(x20 + 0x178) ? this.mostPowerfulFleetCombatRating : MEM32(x20 + 0x178));
            x0 = t3;
            goto L_20D5434;
            L_20D5488:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20D5494:
            return;
            L_20D54A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D54AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D54BC;
            L_20D54BC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20D54F0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20D5494;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20D54F0:
            x20 = 0;
            goto L_20D54FC;
            L_20D54FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20D5514;
            _Unwind_Resume(x19);
            L_20D5514:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D3EB4 Offset: 0x20D3EB4
        private void UpdateExpansion()
        {
            if ((*(0x3B0BAEC) & 1) != 0) {
                x19 = this;
                goto L_20D3F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            *(0x3B0BAEC) = 1;
            L_20D3F00:
            if (this.mostPowerfulFleetCombatRating < 0) goto L_20D40B4;
            if (this.expansionSearch != 0) goto L_20D40B4;
            t1 = UnityEngine.Time.get_time();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t1;
                f9 = this.lastExpansionSearchTime;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D3F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t1;
            f9 = this.lastExpansionSearchTime;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D3F40:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_20D3F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_20D3F60:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D3F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D3F74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D40C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D40C8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20D40C8;
            if (f8 <= (f9 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x18))) goto L_20D40B4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D3FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D3FB8:
            if (*(0x3B067FB) != 0) goto L_20D3FD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D3FD8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20D3FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20D3FEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D40C8;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_20D400C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_20D400C:
            if (MEM8(x21 + 0xB16) != 0) goto L_20D4028;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_20D4028:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D403C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D403C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D40C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D40C8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20D40C8;
            if (f8 <= ((int)(MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x8C)))) goto L_20D40A8;
            t2 = UnityEngine.Random.get_value();
            if (this.aISettings == 0) goto L_20D40C8;
            if (t2 >= 0) goto L_20D40A8;
            if (this.faction == 0) goto L_20D40C8;
            if (MEM64(this.faction + 0x1A8) == 0) goto L_20D40C8;
            if (MEM32(MEM64(this.faction + 0x1A8) + 0x18) < 1) goto L_20D40A8;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.StartExpansionSearch(this);
            L_20D40A8:
            t3 = UnityEngine.Time.get_time();
            this.lastExpansionSearchTime = t3;
            L_20D40B4:
            return;
            L_20D40C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5230 Offset: 0x20D5230
        private void UpdateExpansionSearch()
        {
            if ((*(0x3B0BAED) & 1) != 0) {
                x19 = this;
                goto L_20D525C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAED) = 1;
            L_20D525C:
            if (this.expansionSearch == 0) {
                x0 = this.expansionSearch;
                goto L_20D52EC;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.get_HasFinished(this.expansionSearch);
            if (MEM64((this + 0x38)) == 0) {
                x0 = t1;
                goto L_20D52EC;
            }
            if ((t1 & 1) == 0) {
                x8 = MEM64((this + 0x38));
                goto L_20D52D8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x38);
                x21 = MEM64(MEM64((this + 0x38)) + 0x28);
                goto L_20D5298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x38);
            x21 = MEM64(MEM64((this + 0x38)) + 0x28);
            L_20D5298:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20D52C0;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_20D52EC;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnExpansionSearchFoundBestSector(this, MEM64(MEM64(x20) + 0x28));
            L_20D52C0:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0); // tail call
            return;
            L_20D52D8:
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.Process(x8); // tail call
            return;
            L_20D52EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5520 Offset: 0x20D5520
        private void StartExpansionSearch()
        {
            if ((*(0x3B0BAEE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch));
                goto L_20D5554;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch));
            *(0x3B0BAEE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch));
            L_20D5554:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20D55A4;
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ctor(x0);
            MEM8(x0 + 0x30) = 1;
            this.expansionSearch = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (MEM64((this + 0x38)) == 0) {
                x0 = MEM64((this + 0x38));
                goto L_20D55A4;
            }
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.Initialise(MEM64((this + 0x38)), this); // tail call
            return;
            L_20D55A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D55A8 Offset: 0x20D55A8
        private void OnExpansionSearchFoundBestSector(Sector sector)
        {
            if ((*(0x3B0BAEF) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_20D565C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            IL2CPP_RUNTIME_CLASS_INIT("Expansion search thinks we should expand into our own controlled sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("N/A" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Finished expansion search for {0}. Best sector found: {1} Controlled by: {2}" /* string literal */);
            *(0x3B0BAEF) = 1;
            L_20D565C:
            local_0 = 0;
            local_8 = 0;
            if (sector == 0) goto L_20D5A0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                x22 = this.faction;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D5684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(sector + 0x110);
            x22 = this.faction;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20D5684:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) == 0) goto L_20D56FC;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Expansion search thinks we should expand into our own controlled sector" /* string literal */);
                goto L_20D56B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Expansion search thinks we should expand into our own controlled sector" /* string literal */);
            L_20D56B8:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            this.expansionSearch = 0;
            IL2CPP_WRITE_BARRIER((this + 0x38), 0);
            L_20D56D8:
            return;
            L_20D56FC:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x23 = (x20 + 0x110);
                goto L_20D5718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x23 = (x20 + 0x110);
            L_20D5718:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_20D57AC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0xA8);
                x25 = &slot("N/A" /* string literal */);
                x26 = &slot("Finished expansion search for {0}. Best sector found: {1} Controlled by: {2}" /* string literal */);
                goto L_20D5748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x19 + 0xA8);
            x25 = &slot("N/A" /* string literal */);
            x26 = &slot("Finished expansion search for {0}. Best sector found: {1} Controlled by: {2}" /* string literal */);
            L_20D5748:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            t4 = System.String.Format(MEM64(x26), x21, x20, MEM64(((t3 & 1) != 0 ? x23 : x25)));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0xA8);
                x22 = t4;
                goto L_20D5798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x19 + 0xA8);
            x22 = t4;
            L_20D5798:
            Pixelfactor.IP.LogWrapper.Log(x22, x21, 1);
            L_20D57AC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x23);
                goto L_20D57C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x23);
            L_20D57C0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_20D5820;
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_20D5A0C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(MEM64(x19 + 0xA8), MEM64(x23));
            if (t6 == 1) goto L_20D56D8;
            if (MEM64(x19 + 0xE0) == 0) {
                x0 = t6;
                goto L_20D5A0C;
            }
            if (MEM32(MEM64(x19 + 0xE0) + 0x18) <= ?) goto L_20D56D8;
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_20D5A0C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(x19 + 0xA8), MEM64(x23));
            if (t7 == 0) goto L_20D5950;
            f8 = MEM32(t7 + 0x1C);
            goto L_20D5954;
            L_20D5820:
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanStartConstructionOfSectorControl(x19, x20);
            if ((t8 & 1) == 0) goto L_20D56D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D5848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D5848:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_20D5868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_20D5868:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20D587C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20D587C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D5A0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20D5A0C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0xA8);
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178);
                goto L_20D58B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x21 = MEM64(x19 + 0xA8);
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178);
            L_20D58B0:
            t9 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationSectorPosition(x22, x20, x21);
            local_0 = t9;
            local_8 = x1;
            if ((t9 & 0xff) == 0) goto L_20D56D8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20D58E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20D58E0:
            if (MEM8(x24 + 0xB16) != 0) goto L_20D58FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20D58FC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20D5910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20D5910:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D5A0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20D5A0C;
            System.Nullable<Vector3>.get_Value(sp);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestToBuildNewStation(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178), x20, x3);
            goto L_20D56D8;
            L_20D5950:
            f8 = 0;
            L_20D5954:
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_20D5A0C;
            }
            if ((f8 + MEM32(MEM64(x19 + 0xA8) + 0x158)) >= 0) {
                f1 = ?;
                x0 = MEM64(x19 + 0xA8);
                goto L_20D59E0;
            }
            t10 = UnityEngine.Random.get_value();
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_20D5A0C;
            }
            Pixelfactor.IP.Engine.Factions.FactionRecentDamageController.HandleDamageFromSource(MEM64(x19 + 0xA8), MEM64(x23), 0, 1, 0);
            goto L_20D56D8;
            L_20D59E0:
            if (f8 < 0) {
                f0 = MEM32(x0 + 0x154);
                goto L_20D59F4;
            }
            if (MEM32(x0 + 0x154) <= f1) goto L_20D56D8;
            f0 = MEM32(x0 + 0x154);
            L_20D59F4:
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(x0, MEM64(x23), x2);
            goto L_20D56D8;
            L_20D5A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5BD8 Offset: 0x20D5BD8
        public bool RequestToBuildNewStation(UnitClass unitClass, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0BAF0) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = unitClass;
                x19 = sector;
                x2 = sector;
                x20 = unitClass;
                x21 = this;
                x3 = sectorPosition;
                goto L_20D5C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor));
            *(0x3B0BAF0) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_20D5C24:
            if (this.stationBuildRequestProcessor != 0) goto L_20D5C6C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor));
            if (x0 == 0) goto L_20D5C9C;
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.ctor(x0, this);
            this.stationBuildRequestProcessor = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            if (this.stationBuildRequestProcessor == 0) {
                x0 = this.stationBuildRequestProcessor;
                goto L_20D5C9C;
            }
            L_20D5C6C:
            return Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.RequestToBuildNewStation(this.stationBuildRequestProcessor, unitClass, sector, 0); // tail call
            L_20D5C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5A10 Offset: 0x20D5A10
        private bool CanStartConstructionOfSectorControl(Sector sector)
        {
            if ((*(0x3B0BAF1) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_20D5A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BAF1) = 1;
            L_20D5A48:
            if (sector == 0) goto L_20D5BD4;
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, 0x400);
            if (t1 <= 0) goto L_20D5A7C;
            return 0;
            L_20D5A7C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D5A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.faction;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D5A98:
            if (*(0x3B07B16) != 0) goto L_20D5AB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20D5AB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D5ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D5ACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D5BD4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20D5BD4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178) == 0) goto L_20D5BD4;
            if (*(0x3B06C10) != 0) {
                f8 = (float)(MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178) + 0xC0));
                f9 = ?;
                goto L_20D5B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (float)(MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178) + 0xC0));
            f9 = ?;
            L_20D5B14:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_20D5B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_20D5B30:
            t2 = modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t2;
                goto L_20D5B60;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t2;
                goto L_20D5BB8;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t2;
            goto L_20D5B74;
            L_20D5B60:
            if (f0 != ?) {
                f1 = ?;
                goto L_20D5BC8;
            }
            f0 = local_8;
            f1 = ?;
            L_20D5B74:
            if (x19 == 0) goto L_20D5BD4;
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            L_20D5B88:
            return Pixelfactor.IP.Engine.Factions.Faction.IsAffordableConsideringReserve(x19, (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)))); // tail call
            L_20D5BB8:
            if (x19 != 0) {
                f0 = ((int)((f8 + f1)));
                goto L_20D5B88;
            }
            goto L_20D5BD4;
            L_20D5BC8:
            if (x19 != 0) {
                f0 = ((int)((f8 + f1)));
                goto L_20D5B88;
            }
            L_20D5BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5CA0 Offset: 0x20D5CA0
        public void OnNewGame()
        {
            if ((*(0x3B0BAF2) & 1) != 0) {
                x19 = this;
                goto L_20D5CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAF2) = 1;
            L_20D5CF8:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D5F78;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this.faction);
            if ((t1 & 1) == 0) goto L_20D5D78;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D5F78;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x88);
                goto L_20D5D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.faction + 0x88);
            L_20D5D2C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_20D5D78;
            if (this.faction == 0) {
                x0 = t2;
                goto L_20D5F78;
            }
            if (MEM64(this.faction + 0x208) == 0) {
                x0 = t2;
                goto L_20D5F78;
            }
            if (MEM32(MEM64(this.faction + 0x208) + 0x20) == 0) {
                x20 = this.faction;
                goto L_20D5D64;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PickLeaderFromExisingPilotsIfNone(this);
            goto L_20D5D78;
            L_20D5D64:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateLeaderPilot(this);
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(x20, t3);
            L_20D5D78:
            t4 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x298))(this, MEM64(this.defendUnitCache + 0x2A0), x2, x3, x4, x5, x6, x7);
            t5 = UnityEngine.Time.get_time();
            t6 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t5;
                f9 = t6;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20D5DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t5;
            f9 = t6;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20D5DBC:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_20D5DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_20D5DDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D5DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D5DF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D5F78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D5F78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20D5F78;
            this.lastExpansionSearchTime = (f8 - (f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x18)));
            if (this.shipBuilder == 0) goto L_20D5F44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D5E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D5E3C:
            if (*(0x3B067FB) != 0) goto L_20D5E5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D5E5C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20D5E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20D5E70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D5F78;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_20D5E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_20D5E90:
            if (MEM8(x21 + 0xB16) != 0) goto L_20D5EAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_20D5EAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D5EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D5EC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D5F78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D5F78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20D5F78;
            if (MEM8(x21 + 0xB16) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x98);
                goto L_20D5EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x98);
            x0 = MEM64(x20);
            L_20D5EFC:
            if (MEM32(x0 + 0xE0) != 0) goto L_20D5F0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_20D5F0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D5F78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D5F78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20D5F78;
            t7 = UnityEngine.Random.Range(0, x1);
            this.nextBuildUnitsTime = (f9 + ((int)(t7)));
            L_20D5F44:
            t8 = UnityEngine.Random.Range(0, x1);
            this.protectedFleetCached = ((int)(t8));
            return;
            L_20D5F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D6138 Offset: 0x20D6138
        public void ValidateSettings()
        {
            if ((*(0x3B0BAF3) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Sector>()));
                goto L_20D61A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("\"{0}\": Spawn mode set to specific scenes but no scenes listed" /* string literal */);
            *(0x3B0BAF3) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Sector>()));
            L_20D61A0:
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(this.ShipBuildSectors);
            if (this.ShipBuildSectorMode != 0) goto L_20D61C4;
            if (this.ShipBuildSectors == 0) goto L_20D625C;
            if (MEM32(this.ShipBuildSectors + 0x18) == 0) goto L_20D61D4;
            L_20D61C4:
            return;
            L_20D61D4:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_20D625C;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_20D6260;
            if (MEM32(x0 + 0x18) == 0) goto L_20D626C;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot("\"{0}\": Spawn mode set to specific scenes but no scenes listed" /* string literal */);
                goto L_20D623C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = x0;
            x21 = &slot("\"{0}\": Spawn mode set to specific scenes but no scenes listed" /* string literal */);
            L_20D623C:
            UnityEngine.Debug.LogWarningFormat(this, MEM64(x21), x20); // tail call
            return;
            L_20D625C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D6260:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_20D626C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20D6270 Offset: 0x20D6270
        public static Fleet SpawnFleet(Faction faction, Fleet fleetPrefab, Sector sector, Vector3 sectorPosition, Unit homeBase)
        {
            if ((*(0x3B0BAF4) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = fleetPrefab;
                x19 = fleetPrefab;
                x2 = sector;
                x20 = sectorPosition;
                x21 = sector;
                x22 = faction;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = sectorPosition;
                x4 = homeBase;
                goto L_20D632C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<NpcFleetFormationStylePreference>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot create fleet. Prefab is null" /* string literal */);
            *(0x3B0BAF4) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20D632C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D633C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D633C:
            t1 = UnityEngine.Object.op_Inequality(fleetPrefab, 0);
            if ((t1 & 1) == 0) goto L_20D647C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D6360;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D6360:
            t2 = UnityEngine.Object.op_Inequality(sectorPosition, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D637C;
            }
            if (sectorPosition == 0) {
                x0 = t2;
                goto L_20D67C4;
            }
            x0 = t2;
            x21 = MEM64(sectorPosition + 0x20);
            L_20D637C:
            if (x21 == 0) goto L_20D67C4;
            t3 = UnityEngine.Component.get_transform(x21);
            t4 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(fleetPrefab, t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_20D67C4;
            }
            Pixelfactor.IP.Engine.Fleet.Init(t4);
            Pixelfactor.IP.Engine.Fleet.set_Faction(t4, faction);
            if (faction == 0) goto L_20D67C4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t4;
                x23 = MEM64(faction + 0x38);
                goto L_20D63DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t4;
            x23 = MEM64(faction + 0x38);
            L_20D63DC:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) {
                x23 = 0x3b07000;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = 0x3b06000;
                goto L_20D64B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = 0x3b07000;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = 0x3b06000;
                goto L_20D6418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0x3b07000;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = 0x3b06000;
            L_20D6418:
            if (MEM8(x27 + 0x7FB) != 0) goto L_20D6434;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x27 + 0x7FB) = 1;
            L_20D6434:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20D6448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20D6448:
            if (MEM64(faction + 0x38) == 0) goto L_20D67C4;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D67C4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(faction + 0x38) + 0x18));
            MEM64(x19 + 0x30) = t6;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t6);
            goto L_20D65C0;
            L_20D647C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot create fleet. Prefab is null" /* string literal */);
                goto L_20D649C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot create fleet. Prefab is null" /* string literal */);
            L_20D649C:
            UnityEngine.Debug.LogError(MEM64(x19), faction);
            x19 = 0;
            goto L_20D6798;
            L_20D64B4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D64C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D64C4:
            if (MEM8(x23 + 0xB16) != 0) goto L_20D64E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_20D64E0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20D64F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20D64F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D67C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20D67C4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) == 0) goto L_20D67C4;
            t7 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x130) + 0x38), -1);
            if (t7 == 0) goto L_20D65A0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t7;
                goto L_20D6540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t7;
            L_20D6540:
            if (MEM8(x27 + 0x7FB) != 0) goto L_20D655C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x27 + 0x7FB) = 1;
            L_20D655C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20D6570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20D6570:
            if (MEM64(x22 + 0x18) == 0) goto L_20D67C4;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D67C4;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(x22 + 0x18) + 0x18));
            MEM64(x19 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t8);
            L_20D65A0:
            t9 = UnityEngine.Random.Range(0, x1);
            if (MEM64(x19 + 0xC8) == 0) goto L_20D67C4;
            MEM32(MEM64(x19 + 0xC8) + 0x3C) = t9;
            L_20D65C0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D65D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D65D0:
            t10 = UnityEngine.Object.op_Inequality(sectorPosition, 0);
            if ((t10 & 1) == 0) goto L_20D65F4;
            Pixelfactor.IP.Engine.Fleet.SetHomeBaseToUnit(x19, sectorPosition);
            L_20D65F4:
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x19, x21);
            if (MEM64(x19 + 0xC8) == 0) goto L_20D67C4;
            MEM8(MEM64(x19 + 0xC8) + 0x38) = 1;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D6624;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D6624:
            t11 = UnityEngine.Object.op_Inequality(sectorPosition, 0);
            if ((t11 & 1) == 0) goto L_20D6774;
            if (sectorPosition == 0) {
                x0 = t11;
                goto L_20D67C4;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(sectorPosition) + 0x1B8))(sectorPosition, MEM64(MEM64(sectorPosition) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.Maths.RandomXZDirection();
            if (MEM64(sectorPosition + 0xE0) == 0) {
                x0 = MEM64(sectorPosition + 0xE0);
                goto L_20D67C4;
            }
            t13 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(sectorPosition + 0xE0));
            if (MEM64(sectorPosition + 0xE0) == 0) {
                x0 = MEM64(sectorPosition + 0xE0);
                goto L_20D67C4;
            }
            t14 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(sectorPosition + 0xE0));
            t15 = UnityEngine.Random.Range(0, x1);
            t16 = UnityEngine.Component.get_transform(x19);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = t15;
                f8 = f0;
                f9 = f1;
                x20 = t16;
                x21 = MEM64(x19 + 0x20);
                goto L_20D66D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = t15;
            f8 = f0;
            f9 = f1;
            x20 = t16;
            x21 = MEM64(x19 + 0x20);
            L_20D66D0:
            if (MEM8(x23 + 0xB16) != 0) goto L_20D66EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_20D66EC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20D6700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20D6700:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D67C4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + (f13 * f14));
                f8 = (f8 + (f11 * f14));
                f9 = (f9 + (f12 * f14));
                x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_20D6740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + (f13 * f14));
            f8 = (f8 + (f11 * f14));
            f9 = (f9 + (f12 * f14));
            x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_20D6740:
            t17 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x21, x22, 4, 0, x4);
            if (x20 == 0) {
                x0 = t17;
                goto L_20D67C4;
            }
            x0 = x20;
            goto L_20D6790;
            L_20D6774:
            t18 = UnityEngine.Component.get_transform(x19);
            if (t18 == 0) {
                x0 = t18;
                goto L_20D67C4;
            }
            x0 = t18;
            L_20D6790:
            UnityEngine.Transform.set_localPosition(x0, 0);
            L_20D6798:
            return x19;
            L_20D67C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D67C8 Offset: 0x20D67C8
        public int GetAvailableRequisitionPoints()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetTotalRpProvision(this);
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetTotalRpUsage(this);
            return (t1 - t2);
        }

        // RVA: 0x20D67F4 Offset: 0x20D67F4
        public int GetTotalRpProvision()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_TotalRpProvision(this);
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D684C;
            }
            if (this.engine == 0) {
                x0 = t1;
                goto L_20D684C;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t1;
                goto L_20D684C;
            }
            return (((MEM32(this.faction + 0x1D8) * (float)(t1)) * MEM32(MEM64(this.engine + 0x678) + 0xA4)) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(this.faction + 0x1D8) * (float)(t1)) * MEM32(MEM64(this.engine + 0x678) + 0xA4)))));
            L_20D684C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D6850 Offset: 0x20D6850
        public int GetTotalRpUsage()
        {
            if ((*(0x3B0BAF5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D68B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAF5) = 1;
            L_20D68B4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20D698C;
            if (MEM64(this.faction + 0x1F8) == 0) {
                x0 = MEM64(this.faction + 0x1F8);
                goto L_20D698C;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(this.faction + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20D690C:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D6964;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20D6930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20D6930:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D690C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20D6988;
            }
            if (MEM8(x20 + 0x30) == 0) {
                x0 = t3;
                goto L_20D690C;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t3;
                goto L_20D6990;
            }
            x0 = t3;
            x19 = (MEM32(MEM64(x20 + 0xE0) + 0xBC) + x19);
            goto L_20D690C;
            L_20D6964:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20D6970:
            return x19;
            L_20D6988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D698C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D6990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D69A4;
            L_20D69A4:
            if (x1 != 1) {
                x20 = x0;
                goto L_20D69E0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_20D6970;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_20D69E0:
            x21 = 0;
            goto L_20D69EC;
            L_20D69EC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D6A0C;
            _Unwind_Resume(x20);
            L_20D6A0C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D6C9C Offset: 0x20D6C9C
        public void AutoNameGameObject()
        {
            if ((*(0x3B0BAF6) & 1) != 0) {
                x19 = this;
                x20 = &slot("FactionAI_{0}" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionAIType));
                goto L_20D6CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionAIType));
            IL2CPP_RUNTIME_CLASS_INIT("FactionAI_{0}" /* string literal */);
            *(0x3B0BAF6) = 1;
            x20 = &slot("FactionAI_{0}" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionAIType));
            L_20D6CE8:
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x238))(this, MEM64(this.defendUnitCache + 0x240), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t2 = System.String.Format(MEM64(x20), x0);
            UnityEngine.Object.set_name(this, t2);
            return;
        }

        // RVA: 0x20D6D44 Offset: 0x20D6D44
        protected virtual void onNewGame()
        {
            return;
        }

        // RVA: 0x20D6D48 Offset: 0x20D6D48
        protected virtual void UpdateHeavyInternal()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_20D6DC0;
            }
            if (MEM64(this.engine + 0x678) == 0) goto L_20D6DC0;
            if (MEM8(MEM64(this.engine + 0x678) + 0x6F) == 0) {
                x19 = this;
                goto L_20D6D7C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.RetireFactionWhenNeeded(this);
            if ((t1 & 1) == 0) goto L_20D6D7C;
            return;
            L_20D6D7C:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryCreateLeaderAtOwnedStationIfNone(this);
            if ((t2 & 1) != 0) goto L_20D6D90;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PickLeaderFromExisingPilotsIfNone(this);
            L_20D6D90:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateIdleNpcs(this);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateBuilding(this);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TrimInvalidDistressCalls(this);
            goto MEM64(this.defendUnitCache + 0x2B8); // indirect jump / switch
            L_20D6DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D72F0 Offset: 0x20D72F0
        protected virtual void updateHeavy()
        {
            return;
        }

        // RVA: 0x20D70EC Offset: 0x20D70EC
        private void UpdateBuilding()
        {
            if ((*(0x3B0BAF7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D7118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAF7) = 1;
            L_20D7118:
            if (this.engine == 0) goto L_20D7218;
            if (MEM64(this.engine + 0x600) <= this.nextBuildUnitsTime) goto L_20D720C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D7218;
            }
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(this.faction);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignStrategyIfNull(this);
            if (this.faction == 0) goto L_20D7218;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x70);
                goto L_20D7168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.faction + 0x70);
            L_20D7168:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20D71FC;
            if (this.strategy == 0) goto L_20D71FC;
            if (this.engine == 0) {
                x0 = t1;
                goto L_20D7218;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t1;
                goto L_20D7218;
            }
            if (MEM8(MEM64(this.engine + 0x678) + 0x6D) == 0) {
                x0 = t1;
                x8 = this.engine;
                goto L_20D71C8;
            }
            if (this.aISettings == 0) {
                x0 = t1;
                goto L_20D7218;
            }
            if (MEM8(this.aISettings + 0x36) == 0) {
                x0 = t1;
                x8 = this.engine;
                goto L_20D71C8;
            }
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x2D8))(this, MEM64(this.defendUnitCache + 0x2E0), x2, x3, x4, x5, x6, x7);
            if (this.engine == 0) {
                x0 = t2;
                goto L_20D7218;
            }
            x0 = t2;
            x8 = this.engine;
            L_20D71C8:
            if (MEM64(x8 + 0x678) == 0) goto L_20D7218;
            if (MEM8(MEM64(x8 + 0x678) + 0x6E) == 0) goto L_20D71FC;
            if (this.aISettings == 0) goto L_20D7218;
            if (MEM8(this.aISettings + 0x35) == 0) goto L_20D71FC;
            t3 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x2C8))(this, MEM64(this.defendUnitCache + 0x2D0), x2, x3, x4, x5, x6, x7);
            L_20D71FC:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetNextBuildUnitsTime(this); // tail call
            return;
            L_20D720C:
            return;
            L_20D7218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D736C Offset: 0x20D736C
        protected virtual void OnBuildShips()
        {
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D73F0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this.faction);
            if ((t1 & 1) != 0) {
                x19 = this;
                goto L_20D73B8;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D73F0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this.faction, 1);
            if (this.faction == 0) {
                x0 = t2;
                goto L_20D73F0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(this.faction, 2);
            if (t3 != t2) goto L_20D73C0;
            L_20D73B8:
            x20 = 0;
            goto L_20D73C4;
            L_20D73C0:
            x20 = 1;
            L_20D73C4:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_ShipBuilder(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20D73F0;
            }
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.BuildShips(t4, 4, x20, 1, 0); // tail call
            L_20D73F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D7484 Offset: 0x20D7484
        public void ForceBuildShips()
        {
            goto MEM64(this.defendUnitCache + 0x2C8); // indirect jump / switch
        }

        // RVA: 0x20D7494 Offset: 0x20D7494
        protected virtual void OnBuildStations()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_StationBuilder(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20D74AC;
            }
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.BuildStations(t1); // tail call
            return;
            L_20D74AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D7540 Offset: 0x20D7540
        public bool CanRequestToBuildNewStations()
        {
            if (this.stationBuildRequestProcessor == 0) goto L_20D7550;
            return Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.CanRequestToBuildNewStations(this.stationBuildRequestProcessor); // tail call
            L_20D7550:
            return 1;
        }

        // RVA: 0x20D6E20 Offset: 0x20D6E20
        private void UpdateIdleNpcs()
        {
            if ((*(0x3B0BAF8) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_20D6EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Fleet>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Fleet>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Fleet>.get_Count()));
            *(0x3B0BAF8) = 1;
            x20 = 0x3b0b000;
            L_20D6EB4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheckForIdles) goto L_20D7040;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D70A8;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this.faction);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreatePilotsAndHandleSurplusShips(this, ((-t2) & 1));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleets(this, 0);
            t3 = UnityEngine.Time.get_time();
            this.nextCheckForIdles = (t3 + ?);
            if (this.idleFleetQueueChecker == 0) {
                x0 = this.idleFleetQueueChecker;
                goto L_20D70A8;
            }
            if (MEM32(this.idleFleetQueueChecker + 0x20) == 0) {
                x0 = this.idleFleetQueueChecker;
                goto L_20D6FA8;
            }
            x0 = this.idleFleetQueueChecker;
            L_20D6F1C:
            t4 = System.Collections.Generic.Queue<object>.Dequeue(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t4;
                goto L_20D6F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t4;
            L_20D6F4C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_20D7040;
            if (x20 == 0) {
                x0 = t5;
                goto L_20D70A8;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(x20);
            if ((t6 & 1) == 0) goto L_20D7040;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20D6F8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D6F8C:
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x20);
            if ((t7 & 1) == 0) goto L_20D7040;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToIdleFleet(this, x20);
            goto L_20D7040;
            L_20D6FA8:
            if (this.faction == 0) goto L_20D70A8;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20D70A8;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Queue<Fleet>.Enqueue()));
            L_20D6FF4:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20D7034;
            }
            if (x20 == 0) {
                x0 = t9;
                goto L_20D7054;
            }
            t10 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(x20);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20D6FF4;
            }
            if (this.idleFleetQueueChecker == 0) {
                x0 = this.idleFleetQueueChecker;
                goto L_20D7058;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.idleFleetQueueChecker, x20);
            goto L_20D6FF4;
            L_20D7034:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20D7040:
            return;
            L_20D7054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D7058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D706C;
            L_20D706C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20D70AC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) != 0) {
                x21 = MEM64(t11);
                goto L_20D70B4;
            }
            if (this.idleFleetQueueChecker != 0) {
                x0 = this.idleFleetQueueChecker;
                goto L_20D6F1C;
            }
            x0 = this.idleFleetQueueChecker;
            x20 = x0;
            L_20D70A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D70AC:
            x21 = 0;
            goto L_20D70C0;
            L_20D70B4:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_20D70C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D70E0;
            _Unwind_Resume(x20);
            L_20D70E0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D7558 Offset: 0x20D7558
        public void CreatePilotsAndHandleSurplusShips(bool createPilots)
        {
            local_14 = createPilots;
            if ((*(0x3B0BAF9) & 1) != 0) {
                x1 = createPilots;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20D7670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BAF9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D7670:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D7688;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D7688:
            if (*(0x3B0B421) != 0) {
                x26 = 0x3b0b000;
                goto L_20D76A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0B421) = 1;
            x26 = 0x3b0b000;
            L_20D76A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D76BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D76BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20D7BC0;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D7BC0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 1);
            if (t1 == 0) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20D7874;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x24 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            x25 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x28 = 1;
            L_20D773C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D7868;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D7760;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D7760:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D773C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsShipIgnored(this, x22);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20D773C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20D7794;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20D7794:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(x22);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20D773C;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_20D7BC4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x22 + 0x88);
                goto L_20D77BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x22 + 0x88);
            L_20D77BC:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D773C;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_20D7BC8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x140);
                goto L_20D77E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x22 + 0x140);
            L_20D77E8:
            t8 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20D773C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D780C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D780C:
            if (MEM8(x26 + 0x421) != 0) goto L_20D7820;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x421) = x28;
            L_20D7820:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D7834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D7834:
            if (MEM64(x22 + 0x188) == 0) goto L_20D7BCC;
            Pixelfactor.IP.Engine.Unit.get_CombatRating(MEM64(x22 + 0x188));
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D7BD0;
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM64(x22 + 0x188), MEM64(x24));
            goto L_20D773C;
            L_20D7868:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_20D7874:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D7884;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D7884:
            if (MEM8(x26 + 0x421) != 0) goto L_20D78A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            MEM8(x26 + 0x421) = 1;
            L_20D78A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D78B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D78B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D7BC0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) == 0) goto L_20D7BA0;
            if (this.faction == 0) goto L_20D7BC0;
            if (MEM64(this.faction + 0x110) == 0) goto L_20D7BC0;
            t9 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(this);
            local_8 = t9;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = (MEM32(MEM64(this.faction + 0x110) + 0x6C) < 1 ? 0x7fffffff : MEM32(MEM64(this.faction + 0x110) + 0x6C));
                x8 = MEM64(x20);
                goto L_20D790C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = (MEM32(MEM64(this.faction + 0x110) + 0x6C) < 1 ? 0x7fffffff : MEM32(MEM64(this.faction + 0x110) + 0x6C));
            x8 = MEM64(x20);
            L_20D790C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20D7BC0;
            }
            System.Collections.Generic.Queue<object>.Clear(MEM64(MEM64(x8 + 0xB8) + 0x10));
            x21 = &slot(methodof(System.Collections.Generic.Queue<Unit>.Enqueue()));
            x27 = 0;
            x28 = 1;
            L_20D7940:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D7950;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D7950:
            if (MEM8(x26 + 0x421) != 0) goto L_20D7964;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x421) = x28;
            L_20D7964:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D7978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D7978:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D7BC0;
            if (x27 >= x22) goto L_20D7A88;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) <= 0) goto L_20D7A88;
            if (MEM32(x0 + 0xE0) != 0) goto L_20D79A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20D79A4:
            if (MEM8(x26 + 0x421) != 0) goto L_20D79B8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x421) = x28;
            L_20D79B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D79CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D79CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20D7BC0;
            }
            t10 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (t10 == 0) {
                x0 = t10;
                goto L_20D7BC0;
            }
            if (MEM64(t10 + 0xE0) == 0) {
                x0 = t10;
                goto L_20D7BC0;
            }
            if (MEM64(MEM64(t10 + 0xE0) + 0x20) == 0) {
                x0 = t10;
                goto L_20D7BC0;
            }
            if (MEM32(MEM64(MEM64(t10 + 0xE0) + 0x20) + 0x18) == 0) {
                x23 = t10;
                goto L_20D7A40;
            }
            if ((createPilots & 1) != 0) {
                x23 = t10;
                goto L_20D7A70;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindNpcPilotForUnit(this, x1, t10);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t10;
                x24 = t11;
                goto L_20D7A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t10;
            x24 = t11;
            L_20D7A2C:
            t12 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t12 & 1) != 0) goto L_20D7A80;
            L_20D7A40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D7A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D7A54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D7BC0;
            }
            System.Collections.Generic.Queue<object>.Enqueue(MEM64(MEM64(x0 + 0xB8) + 0x10), x23);
            goto L_20D7940;
            L_20D7A70:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.FindOrCreateNpcPilotForUnit(this, t9, x23);
            L_20D7A80:
            x27 = (x27 + 1);
            goto L_20D7940;
            L_20D7A88:
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x24 = &slot(methodof(System.Collections.Generic.Queue<Unit>.Dequeue()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D7AA0:
            if (MEM32(x0 + 0xE0) != 0) goto L_20D7AB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_20D7AB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D7BC0;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20) <= 0) goto L_20D7BA0;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20D7AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10) == 0) goto L_20D7BC0;
            x8 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            L_20D7AE4:
            t13 = System.Collections.Generic.Queue<object>.Dequeue(x8);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t13;
                x22 = this.faction;
                goto L_20D7B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t13;
            x22 = this.faction;
            L_20D7B0C:
            t14 = Pixelfactor.IP.Engine.UnitExtensions.CanDismantleNow(x21, x22);
            if ((t14 & 1) == 0) goto L_20D7B98;
            if (x21 == 0) {
                x0 = t14;
                goto L_20D7BC0;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_20D7BC0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.StartDismantle(MEM64(x21 + 0x88));
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D7B44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D7B44:
            if (*(0x3B067FB) != 0) goto L_20D7B64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D7B64:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20D7B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20D7B78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D7BC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20D7BC0;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x180) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x180) + 1);
            L_20D7B98:
            x0 = MEM64(x20);
            goto L_20D7AA0;
            L_20D7BA0:
            return;
            L_20D7BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D7BC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D7BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D7BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D7BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D7C14;
            L_20D7C14:
            if (x1 != 1) {
                x22 = x0;
                goto L_20D7C48;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t15) == 0) goto L_20D7874;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x22 = x0;
            L_20D7C48:
            x23 = 0;
            goto L_20D7C54;
            L_20D7C54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x23 != 0) goto L_20D7C6C;
            _Unwind_Resume(x22);
            L_20D7C6C:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D7C78 Offset: 0x20D7C78
        public void CreateFleets(bool slowHomeBaseSearch)
        {
            local_c = slowHomeBaseSearch;
            if ((*(0x3B0BAFA) & 1) != 0) {
                x1 = slowHomeBaseSearch;
                x20 = this;
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_20D7D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<JoinFleetOrder>()));
            *(0x3B0BAFA) = 1;
            x28 = &slot(typeof(UnityEngine.Object));
            L_20D7D0C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetPrefab(this);
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(this);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t1;
                x22 = t2;
                goto L_20D7D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t1;
            x22 = t2;
            L_20D7D38:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20D7F54;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PopulatePilottedUnitsWithoutAFleet(this);
            x19 = 0x3b0b000;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D7D68:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20D7D78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20D7D78:
            if (MEM8(x19 + 0x421) != 0) goto L_20D7D90;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x19 + 0x421) = 1;
            L_20D7D90:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20D7DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20D7DA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D7F74;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) <= 0) goto L_20D7F54;
            if (MEM32(x0 + 0xE0) != 0) goto L_20D7DC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20D7DC8:
            if (MEM8(x19 + 0x421) != 0) goto L_20D7DE0;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x19 + 0x421) = 1;
            L_20D7DE0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20D7DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20D7DF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20D7F74;
            }
            t4 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(MEM64(MEM64(x0 + 0xB8) + 0x8));
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestFleetForUnit(this, t4);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t4;
                x25 = t5;
                goto L_20D7E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t4;
            x25 = t5;
            L_20D7E30:
            t6 = UnityEngine.Object.op_Inequality(x25, 0);
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleetAndNpcForUnitAndAssignStrategy(this, x21, x22, x24);
            if ((t6 & 1) == 0) {
                x0 = t7;
                x24 = t7;
                goto L_20D7EE0;
            }
            if (x25 == 0) {
                x0 = t7;
                goto L_20D7F74;
            }
            if (MEM64(x25 + 0x158) == 0) {
                x24 = t7;
                goto L_20D7E88;
            }
            t8 = Pixelfactor.IP.Engine.SectorTarget.Copy(MEM64(x25 + 0x158));
            if (t7 == 0) {
                x0 = t8;
                goto L_20D7F74;
            }
            MEM64(t7 + 0x158) = t8;
            IL2CPP_WRITE_BARRIER((t7 + 0x158), t8);
            x24 = t7;
            L_20D7E88:
            t9 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t9 == 0) {
                x0 = t9;
                goto L_20D7F74;
            }
            MEM64(t9 + 0x58) = x25;
            IL2CPP_WRITE_BARRIER((t9 + 0x58), x25);
            MEM32((t9 + 0x58) - 0x10) = 0x7fffffff;
            MEM32((t9 + 0x58) - 0x28) = 0x44160000;
            if (x24 == 0) goto L_20D7F74;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x24, t9, 1);
            goto L_20D7D68;
            L_20D7EE0:
            if ((slowHomeBaseSearch & 1) == 0) goto L_20D7F2C;
            if (x24 == 0) goto L_20D7F74;
            if (MEM64(x24 + 0xC8) == 0) goto L_20D7F74;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder) + 0xE0) != 0) {
                x25 = MEM64(x24 + 0x20);
                x26 = MEM32(MEM64(x24 + 0xC8) + 0x34);
                goto L_20D7F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            x25 = MEM64(x24 + 0x20);
            x26 = MEM32(MEM64(x24 + 0xC8) + 0x34);
            L_20D7F14:
            t10 = Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder.FindBestHomeBaseForNpcFleetSlow(x24, x25, x26);
            x0 = t10;
            goto L_20D7F40;
            L_20D7F2C:
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindBestHomeBaseForFleet(this, x24, 0);
            if (x24 == 0) {
                x0 = t11;
                goto L_20D7F74;
            }
            x0 = t11;
            L_20D7F40:
            MEM64(x24 + 0x158) = x0;
            IL2CPP_WRITE_BARRIER((x24 + 0x158), x0);
            goto L_20D7D68;
            L_20D7F54:
            return;
            L_20D7F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D8858 Offset: 0x20D8858
        public Fleet GetBestFleetForUnit(Unit unit)
        {
            if ((*(0x3B0BAFB) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = 0x3b0b000;
                x20 = unit;
                x21 = this;
                goto L_20D88D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAFB) = 1;
            x19 = 0x3b0b000;
            L_20D88D4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_1c = 0;
            if (this.faction == 0) goto L_20D8A3C;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20D8A3C;
            }
            if (MEM32(MEM64(this.faction + 0x1A8) + 0x18) < 1) goto L_20D8A14;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_0;
            local_30 = local_10;
            f9 = 0;
            x0 = t1;
            x19 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20D8940:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D8A04;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20D8964;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D8964:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D8940;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_20D8A38;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1C8))(x22, MEM64(MEM64(x22) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D8940;
            }
            t5 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x2E8))(this, unit, x22, (sp + 0x1c), MEM64(this.defendUnitCache + 0x2F0), x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D8940;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetGroupUnitIntoFleetScore(t5, unit, x22, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t6;
                goto L_20D89D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t6;
            L_20D89D8:
            t7 = UnityEngine.Object.op_Equality(x19, 0);
            f9 = ((((f9 > f8 ? 1 : 0) | t7) & 1) != 0 ? f8 : f9);
            x0 = t7;
            x19 = ((((f9 > f8 ? 1 : 0) | t7) & 1) != 0 ? x22 : x19);
            goto L_20D8940;
            L_20D8A04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20D8A18;
            L_20D8A14:
            x19 = 0;
            L_20D8A18:
            return x19;
            L_20D8A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D8A3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D8A60;
            L_20D8A60:
            if (x1 != 1) {
                x20 = x0;
                goto L_20D8A94;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20D8A18;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_20D8A94:
            x21 = 0;
            goto L_20D8AA0;
            L_20D8AA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D8AB8;
            _Unwind_Resume(x20);
            L_20D8AB8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D9164 Offset: 0x20D9164
        public virtual bool CanGroupUnitIntoFleet(Unit unit, Fleet fleet, out int pilotCount)
        {
            if ((*(0x3B0BAFC) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = pilotCount;
                x2 = fleet;
                x20 = this;
                x22 = fleet;
                x23 = unit;
                x3 = pilotCount;
                goto L_20D9244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAFC) = 1;
            L_20D9244:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20D9634;
            t1 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(fleet);
            MEM32(pilotCount) = t1;
            if (MEM8(fleet + 0xB8) == 0) {
                x0 = t1;
                goto L_20D929C;
            }
            x0 = t1;
            L_20D9270:
            x8 = 0;
            L_20D9274:
            return (x8 & 1);
            L_20D929C:
            if (x0 < 1) goto L_20D92B4;
            t2 = Pixelfactor.IP.Engine.Core.FleetExtensions.HasOrderToJoinFleet(fleet);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_20D9270;
            }
            x0 = t2;
            L_20D92B4:
            if (unit == 0) goto L_20D9634;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_20D9634;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.GetEffectivenessAtStrategy(MEM64(unit + 0xE0), MEM32(fleet + 0x40));
            if (t3 == 0) goto L_20D9270;
            t4 = UnityEngine.Random.get_value();
            if ((t3 + (t4 * *(0x2B421D8))) < 0) goto L_20D9270;
            if (MEM32(pilotCount) == 0) goto L_20D95B4;
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPreferredFleetShipCount(x0, fleet);
            if (MEM32(pilotCount) > t5) {
                x0 = t5;
                goto L_20D9270;
            }
            t6 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x2F8))(this, MEM64(this.defendUnitCache + 0x300), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) != 0) {
                x0 = t6;
                x21 = t5;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_20D93A4;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t6;
                goto L_20D9634;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t5;
                x23 = MEM64(MEM64(unit + 0x88) + 0xD8);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_20D9354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t5;
            x23 = MEM64(MEM64(unit + 0x88) + 0xD8);
            x27 = &slot(typeof(UnityEngine.Object));
            L_20D9354:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if (MEM64(fleet + 0x128) == 0) {
                x0 = t7;
                goto L_20D9634;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(MEM64(fleet + 0x128), 0);
            if (t8 == 0) {
                x0 = t8;
                x23 = t7;
                goto L_20D9634;
            }
            t9 = UnityEngine.Object.op_Inequality(MEM64(t8 + 0xD8), 0);
            if (((t7 ^ t9) & 1) != 0) {
                x0 = t9;
                goto L_20D9270;
            }
            x0 = t9;
            x23 = t7;
            L_20D93A4:
            if (this.faction == 0) goto L_20D9634;
            local_6c = x21;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20D9634;
            }
            t10 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t10;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder));
            L_20D93FC:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20D95BC;
            }
            if (x21 == 0) {
                x0 = t11;
                goto L_20D9640;
            }
            if (MEM64(x21 + 0x180) == 0) {
                x0 = MEM64(x21 + 0x180);
                goto L_20D9644;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x180));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t12;
            L_20D9438:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20D94C0;
            }
            if (local_18 == 0) {
                x0 = t13;
                goto L_20D9438;
            }
            if (MEM8(MEM64(local_18) + 0x12C) < MEM8(MEM64(x26) + 0x12C)) {
                x0 = t13;
                goto L_20D9438;
            }
            if (MEM64((MEM64(MEM64(local_18) + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) != MEM64(x26)) {
                x0 = t13;
                goto L_20D9438;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(local_18 + 0x58);
                goto L_20D9490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(local_18 + 0x58);
            L_20D9490:
            t14 = UnityEngine.Object.op_Equality(x23, fleet);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20D9438;
            }
            if (MEM64(x21 + 0x128) == 0) {
                x0 = t14;
                goto L_20D9574;
            }
            MEM32(pilotCount) = (MEM32(MEM64(x21 + 0x128) + 0x18) + MEM32(pilotCount));
            x0 = t14;
            goto L_20D9438;
            L_20D94C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x23 = 0;
                goto L_20D9638;
            }
            if (13 == 13) {
                x23 = 0;
                goto L_20D94EC;
            }
            if (13 != 0) goto L_20D95F8;
            x23 = 0;
            L_20D94EC:
            if (MEM64(x21 + 0x110) == 0) goto L_20D93FC;
            if (MEM8(MEM64(MEM64(x21 + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder) + 0x12C)) goto L_20D93FC;
            if (MEM64((MEM64(MEM64(MEM64(x21 + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveJoinFleetOrder)) goto L_20D93FC;
            if (MEM64(MEM64(x21 + 0x110) + 0x50) == 0) goto L_20D9648;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x21 + 0x110) + 0x50) + 0x58);
                goto L_20D9544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(MEM64(MEM64(x21 + 0x110) + 0x50) + 0x58);
            L_20D9544:
            t15 = UnityEngine.Object.op_Equality(x23, fleet);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_20D93FC;
            }
            if (MEM64(x21 + 0x128) == 0) {
                x0 = t15;
                goto L_20D964C;
            }
            MEM32(pilotCount) = (MEM32(MEM64(x21 + 0x128) + 0x18) + MEM32(pilotCount));
            x0 = t15;
            goto L_20D93FC;
            L_20D9574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D9638;
            L_20D95B4:
            x8 = 1;
            goto L_20D9274;
            L_20D95BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_20D95D0:
            if (this.aISettings == 0) goto L_20D9634;
            x8 = (MEM32(pilotCount) < (x21 < MEM32(this.aISettings + 0x50) ? x21 : MEM32(this.aISettings + 0x50)) ? 1 : 0);
            goto L_20D9274;
            L_20D95F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            goto L_20D9274;
            L_20D9634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9638:
            il2cpp_helper_0xAF5570(x23);
            L_20D9640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D964C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D9680;
            L_20D9680:
            local_0 = x1;
            if (x1 != 1) {
                x28 = x0;
                goto L_20D96C4;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t16) == 0) goto L_20D95D0;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x28 = x0;
            L_20D96C4:
            x22 = 0;
            goto L_20D96D0;
            L_20D96D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_20D96F0;
            _Unwind_Resume(x28);
            L_20D96F0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D97AC Offset: 0x20D97AC
        protected virtual bool CanMergeFleetsWithDifferentCloakCapabilities()
        {
            return 0;
        }

        // RVA: 0x20D96FC Offset: 0x20D96FC
        private int GetPreferredFleetShipCount(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20D97A8;
            }
            if (MEM32(fleet + 0x40) <= 0x20) {
                x8 = MEM32(fleet + 0x40);
                goto L_20D9734;
            }
            if (MEM32(fleet + 0x40) <= 0x80) goto L_20D9790;
            if (MEM32(fleet + 0x40) == 0x100) goto L_20D977C;
            if (MEM32(fleet + 0x40) != 0x200) goto L_20D9790;
            goto L_20D9784;
            L_20D9734:
            if (x8 <= 8) goto L_20D9758;
            if (x8 == 0x10) goto L_20D977C;
            if (x8 != 0x20) goto L_20D9790;
            goto L_20D9784;
            L_20D9758:
            if ((x8 - 1) > 7) goto L_20D9790;
            goto (0x20d977c + MEM8(0x2b4462d[(x8 - 1)])); // indirect jump / switch
            L_20D977C:
            L_20D9784:
            return UnityEngine.Random.Range(1, 3); // tail call
            L_20D9790:
            return 1;
            L_20D97A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D90D0 Offset: 0x20D90D0
        private float GetGroupUnitIntoFleetScore(Unit unit, Fleet fleet, int pilotcount)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = fleet;
                x3 = pilotcount;
                goto L_20D9160;
            }
            if (fleet == 0) goto L_20D9160;
            if (MEM64(unit + 0x20) == 0) {
                x0 = MEM64(unit + 0x20);
                goto L_20D9160;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(unit + 0x20), MEM64(fleet + 0x20));
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedTotalCargoCapacity(fleet);
            return x0;
            L_20D9160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D6DFC Offset: 0x20D6DFC
        public void TryCreateOrPickLeaderIfNone()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryCreateLeaderAtOwnedStationIfNone(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_20D6E14;
            }
            return;
            L_20D6E14:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PickLeaderFromExisingPilotsIfNone(this); // tail call
            return;
        }

        // RVA: 0x20D6064 Offset: 0x20D6064
        private void PickLeaderFromExisingPilotsIfNone()
        {
            if ((*(0x3B0BAFD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D6090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAFD) = 1;
            L_20D6090:
            if (this.faction == 0) goto L_20D6134;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20D60B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.faction + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20D60B4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_20D6100;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D6134;
            }
            if (MEM64(this.faction + 0x88) == 0) {
                x0 = t1;
                goto L_20D6134;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                x21 = MEM64(MEM64(this.faction + 0x88) + 0x88);
                goto L_20D60EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            x21 = MEM64(MEM64(this.faction + 0x88) + 0x88);
            L_20D60EC:
            t2 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t2 & 1) == 0) goto L_20D6128;
            L_20D6100:
            t3 = Pixelfactor.IP.Engine.Factions.FactionLeaderPicker.PickBasedOnRank(this.faction);
            if (this.faction == 0) {
                x0 = t3;
                goto L_20D6134;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(this.faction, t3); // tail call
            return;
            L_20D6128:
            return;
            L_20D6134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D97B4 Offset: 0x20D97B4
        private bool TryCreateLeaderAtOwnedStationIfNone()
        {
            if ((*(0x3B0BAFE) & 1) != 0) {
                x19 = this;
                goto L_20D97E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAFE) = 1;
            L_20D97E0:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D98B0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(this.faction);
            if ((t1 & 1) != 0) goto L_20D98A0;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D98B0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20D9814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.faction + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20D9814:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_20D98A0;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestStationForLeader(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_20D9848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_20D9848:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20D98A0;
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateLeaderPilot(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_20D98B0;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(t5, this.faction);
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(t5, x20);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D98B0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(this.faction, t5);
            x0 = 1;
            goto L_20D98A4;
            L_20D98A0:
            x0 = 0;
            L_20D98A4:
            return x0;
            L_20D98B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D9B10 Offset: 0x20D9B10
        public void PlaceLeaderAtBestStation()
        {
            if ((*(0x3B0BAFF) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_20D9B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAFF) = 1;
            L_20D9B3C:
            if (this.faction == 0) goto L_20D9C0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.faction + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20D9B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.faction + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20D9B60:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_20D9C00;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestStationForLeader(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_20D9B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_20D9B94:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20D9C00;
            if (x19 == 0) {
                x0 = t3;
                goto L_20D9C0C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x58);
                goto L_20D9BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x19 + 0x58);
            L_20D9BC0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20D9BE8;
            if (MEM64(x19 + 0x58) == 0) {
                x0 = MEM64(x19 + 0x58);
                goto L_20D9C0C;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64(x19 + 0x58), 0);
            L_20D9BE8:
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(x19, x20); // tail call
            return;
            L_20D9C00:
            return;
            L_20D9C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5F7C Offset: 0x20D5F7C
        private Person CreateLeaderPilot()
        {
            if ((*(0x3B0BB00) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20D5FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB00) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20D5FBC:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_20D5FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_20D5FDC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x19 = 0;
                goto L_20D6050;
            }
            il2cpp_helper_0x20E2B14(MEM64(x21)); // tail call
            return x0;
            L_20D6050:
            return x19;
        }

        // RVA: 0x20D98B4 Offset: 0x20D98B4
        private Unit GetBestStationForLeader()
        {
            if ((*(0x3B0BB01) & 1) != 0) {
                x20 = this;
                goto L_20D992C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB01) = 1;
            L_20D992C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D9A7C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 2);
            if (t1 == 0) goto L_20D9A50;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t2;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D9994:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D9A40;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D99B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D99B8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D9994;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20D99DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20D99DC:
            if (x21 == 0) goto L_20D9A74;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D9994;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetStationScoreForLeader(this, x21);
            if (t6 > f8) goto L_20D9A28;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D9A14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D9A14:
            t7 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D9994;
            }
            x0 = t7;
            L_20D9A28:
            if (MEM64(x21 + 0xE0) == 0) goto L_20D9A78;
            f8 = (float)(MEM32(MEM64(x21 + 0xE0) + 0xC0));
            x19 = x21;
            goto L_20D9994;
            L_20D9A40:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20D9A54;
            L_20D9A50:
            x19 = 0;
            L_20D9A54:
            return x19;
            L_20D9A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x21;
            x20 = x0;
            goto L_20D9AB0;
            L_20D9AB0:
            if (x1 != 1) goto L_20D9AE0;
            t8 = __cxa_begin_catch(x20);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20D9A54;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_20D9AE0:
            x21 = 0;
            goto L_20D9AEC;
            L_20D9AEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D9B04;
            _Unwind_Resume(x20);
            L_20D9B04:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D9C10 Offset: 0x20D9C10
        public float GetStationScoreForLeader(Unit station)
        {
            if ((*(0x3B0BB02) & 1) != 0) {
                x0 = this;
                x1 = station;
                x19 = station;
                x20 = this;
                goto L_20D9C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB02) = 1;
            L_20D9C48:
            if (this.faction == 0) goto L_20D9D30;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x70);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20D9C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.faction + 0x70);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20D9C6C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                f8 = ?;
                x0 = t1;
                goto L_20D9CC8;
            }
            if (station == 0) {
                x0 = t1;
                goto L_20D9D30;
            }
            if (this.faction == 0) {
                x0 = t1;
                goto L_20D9D30;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = ?;
                x20 = MEM64(station + 0x20);
                x21 = MEM64(this.faction + 0x70);
                goto L_20D9CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = ?;
            x20 = MEM64(station + 0x20);
            x21 = MEM64(this.faction + 0x70);
            L_20D9CA8:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            f0 = ((t2 & 1) != 0 ? f8 : 0);
            x0 = t2;
            goto L_20D9CD0;
            L_20D9CC8:
            if (station == 0) goto L_20D9D30;
            f0 = 0;
            L_20D9CD0:
            if (MEM64(station + 0xE0) == 0) goto L_20D9D30;
            return x0;
            L_20D9D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D9D34 Offset: 0x20D9D34
        public float GetStationScoreForLeaderFromStationPurpose(StationPurpose stationPurpose)
        {
            return this;
        }

        // RVA: 0x20D2C0C Offset: 0x20D2C0C
        public static bool CanStationHostLeader(Unit station)
        {
            if (station == 0) {
                x0 = station;
                goto L_20D2C18;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDockable(station); // tail call
            L_20D2C18:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(station);
        }

        // RVA: 0x20D73F4 Offset: 0x20D73F4
        public FactionShipBuilder get_ShipBuilder()
        {
            if ((*(0x3B0BB03) & 1) != 0) {
                x19 = this;
                goto L_20D7420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            *(0x3B0BB03) = 1;
            L_20D7420:
            if (this.shipBuilder != 0) {
                x0 = this.shipBuilder;
                goto L_20D7474;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            if (x0 == 0) goto L_20D7480;
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.ctor(x0);
            MEM64((this + 0x80)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x80), x0);
            if (MEM64((this + 0x80)) == 0) {
                x0 = MEM64((this + 0x80));
                goto L_20D7480;
            }
            MEM64(MEM64((this + 0x80)) + 0x10) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x80)) + 0x10), this);
            x0 = this.shipBuilder;
            L_20D7474:
            return x0;
            L_20D7480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D74B0 Offset: 0x20D74B0
        public FactionStationBuilder get_StationBuilder()
        {
            if ((*(0x3B0BB04) & 1) != 0) {
                x19 = this;
                goto L_20D74DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder));
            *(0x3B0BB04) = 1;
            L_20D74DC:
            if (this.stationBuilder != 0) {
                x0 = this.stationBuilder;
                goto L_20D7530;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder));
            if (x0 == 0) goto L_20D753C;
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.ctor(x0);
            MEM64((this + 0x78)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            if (MEM64((this + 0x78)) == 0) {
                x0 = MEM64((this + 0x78));
                goto L_20D753C;
            }
            MEM64(MEM64((this + 0x78)) + 0x10) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x78)) + 0x10), this);
            x0 = this.stationBuilder;
            L_20D7530:
            return x0;
            L_20D753C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D72F4 Offset: 0x20D72F4
        public void SetNextBuildUnitsTime()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20D7368;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_20D7368;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_20D7368;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20D7368;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_20D7368;
            }
            if (MEM64(t2 + 0x2D0) == 0) {
                x0 = t2;
                goto L_20D7368;
            }
            t3 = UnityEngine.Random.Range(0, x1);
            this.nextBuildUnitsTime = (MEM64(this.engine + 0x600) + ((int)(t3)));
            return;
            L_20D7368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D6DC4 Offset: 0x20D6DC4
        private bool RetireFactionWhenNeeded()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionRetirer.ShouldRetireFaction(this.faction);
            if ((t1 & 1) == 0) goto L_20D6DF0;
            Pixelfactor.IP.Engine.Factions.FactionRetirer.RetireFaction(this.faction);
            x0 = 1;
            goto L_20D6DF4;
            L_20D6DF0:
            x0 = 0;
            L_20D6DF4:
            return x0;
        }

        // RVA: 0x20D9D78 Offset: 0x20D9D78
        public void SetLastBuiltUnitTimeToCurrent()
        {
            if ((*(0x3B0BB05) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D9DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB05) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D9DAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D9DBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D9DBC:
            if (*(0x3B067FB) != 0) goto L_20D9DDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D9DDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D9DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D9DF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D9E10;
            this.lastBuiltUnitTime = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            return;
            L_20D9E10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D9E14 Offset: 0x20D9E14
        public void RegisterUnitUnderAttack(Unit attackedUnit, Fleet fleet, Faction attackingFaction, Unit attackingUnit, RecentAttackType attackType)
        {
            if (this.unitsUnderAttackProcessor == 0) {
                x0 = this.unitsUnderAttackProcessor;
                x1 = attackedUnit;
                x2 = fleet;
                x3 = attackingFaction;
                x4 = attackingUnit;
                x5 = attackType;
                goto L_20D9E38;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIUnitsUnderAttackProcessor.RegisterUnitUnderAttack(this.unitsUnderAttackProcessor, attackedUnit, fleet, attackingUnit, attackingFaction, attackType); // tail call
            return;
            L_20D9E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D9E3C Offset: 0x20D9E3C
        private bool FactionTypeShouldSendDistressCalls()
        {
            return 1;
        }

        // RVA: 0x20D9E44 Offset: 0x20D9E44
        public void SendDistressCalls(Unit attackedUnit, Faction attackingFaction, Unit attackingUnit)
        {
            if ((*(0x3B0BB06) & 1) != 0) {
                x0 = this;
                x1 = attackedUnit;
                x19 = attackingUnit;
                x2 = attackingFaction;
                x20 = attackingFaction;
                x21 = attackedUnit;
                x22 = this;
                x3 = attackingUnit;
                goto L_20D9EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB06) = 1;
            L_20D9EB0:
            local_8 = 0;
            if (attackedUnit == 0) goto L_20DA0E4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(attackedUnit + 0x20);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D9ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(attackedUnit + 0x20);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20D9ED4:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_20DA0C8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D9EF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D9EF8:
            t2 = UnityEngine.Object.op_Inequality(attackingUnit, 0);
            if ((t2 & 1) == 0) goto L_20DA0C8;
            if (attackingUnit == 0) {
                x0 = t2;
                goto L_20DA0E4;
            }
            if (MEM8(attackingUnit + 0x30) == 0) goto L_20DA0C8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D9F28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D9F28:
            t3 = UnityEngine.Object.op_Inequality(attackedUnit, 0);
            if ((t3 & 1) == 0) goto L_20DA0C8;
            if (MEM8(attackedUnit + 0x30) == 0) goto L_20DA0C8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D9F54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D9F54:
            t4 = UnityEngine.Object.op_Inequality(attackingFaction, 0);
            if ((t4 & 1) == 0) goto L_20DA0C8;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DA0E4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.faction, attackingFaction);
            if (t5 != 1) goto L_20DA0C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20D9F98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D9F98:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(attackedUnit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t6;
                goto L_20D9FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t6;
            L_20D9FBC:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_20DA0C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20D9FE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D9FE8:
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x23);
            if ((t8 & 1) == 0) goto L_20DA0C8;
            local_8 = 0;
            if (x23 == 0) {
                x0 = t8;
                goto L_20DA0E4;
            }
            if (this.lastSentDistressCallTimes == 0) {
                x0 = this.lastSentDistressCallTimes;
                goto L_20DA0E4;
            }
            t9 = System.Collections.Generic.Dictionary<int, double>.TryGetValue(this.lastSentDistressCallTimes, MEM32(x23 + 0x198), (sp + 8));
            if ((t9 & 1) == 0) goto L_20DA044;
            if (this.engine == 0) {
                x0 = t9;
                goto L_20DA0E4;
            }
            if ((MEM64(this.engine + 0x600) - 0) <= 0x405e000000000000) goto L_20DA0C8;
            L_20DA044:
            t10 = UnityEngine.Random.get_value();
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20DA0E4;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t11 == 0) {
                x0 = t11;
                goto L_20DA0E4;
            }
            if (MEM64(t11 + 0x2D0) == 0) {
                x0 = t11;
                goto L_20DA0E4;
            }
            if (this.faction == 0) {
                x0 = t11;
                goto L_20DA0E4;
            }
            if (MEM64(this.faction + 0x68) == 0) {
                x0 = t11;
                goto L_20DA0E4;
            }
            if (t10 >= 0) goto L_20DA0C8;
            t12 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetSimpleFleetProbabilityAgainstUnitOrUnitFleet(x23, attackingUnit);
            if (t12 >= 0) goto L_20DA0C8;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SendDistressCallAndToPlayer(this, attackedUnit, attackingFaction, attackingUnit, x23);
            L_20DA0C8:
            return;
            L_20DA0E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DA130 Offset: 0x20DA130
        public void SendDistressCallAndToPlayer(Unit attackedUnit, Faction attackingFaction, Unit attackingUnit, Fleet attackedFleet)
        {
            if ((*(0x3B0BB07) & 1) != 0) {
                x19 = attackingFaction;
                x20 = attackingUnit;
                x21 = attackedUnit;
                x22 = this;
                x23 = attackedFleet;
                x3 = attackingUnit;
                goto L_20DA1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB07) = 1;
            L_20DA1A0:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SendDistressCall(this, attackedUnit, attackedFleet, x3, attackingFaction);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20DA460;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = t1;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20DA1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = t1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_20DA1E4:
            t2 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t2 & 1) == 0) goto L_20DA444;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20DA210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20DA210:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_20DA230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_20DA230:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DA244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DA244:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20DA460;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_20DA460;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x20) == 0) goto L_20DA444;
            if (MEM32(x0 + 0xE0) != 0) goto L_20DA26C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20DA26C:
            if (MEM8(x26 + 0xB16) != 0) goto L_20DA288;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_20DA288:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DA29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DA29C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20DA460;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20DA460;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20DA460;
            if (attackedUnit == 0) goto L_20DA460;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x54);
                x24 = MEM64(attackedUnit + 0xA8);
                goto L_20DA2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x54);
            x24 = MEM64(attackedUnit + 0xA8);
            L_20DA2D4:
            t3 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t3 & 1) == 0) goto L_20DA330;
            if (MEM64(attackedUnit + 0xA8) == 0) {
                x0 = t3;
                goto L_20DA460;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(MEM64(attackedUnit + 0xA8) + 0x68);
                goto L_20DA304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(MEM64(attackedUnit + 0xA8) + 0x68);
            L_20DA304:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) goto L_20DA330;
            if (MEM64(attackedUnit + 0xA8) == 0) {
                x0 = t4;
                goto L_20DA460;
            }
            if (MEM64(MEM64(attackedUnit + 0xA8) + 0x68) == 0) {
                x0 = t4;
                goto L_20DA460;
            }
            f8 = (f8 * MEM32(MEM64(MEM64(attackedUnit + 0xA8) + 0x68) + 0x84));
            L_20DA330:
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) goto L_20DA444;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20DA460;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(this.engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_20DA460;
            }
            if (MEM64(t6 + 0x20) == 0) {
                x0 = MEM64(t6 + 0x20);
                goto L_20DA460;
            }
            t7 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(t6 + 0x20), MEM64(attackedUnit + 0x20));
            if (t7 > 1) goto L_20DA444;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20DA388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DA388:
            if (*(0x3B067FB) != 0) goto L_20DA3A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DA3A8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DA3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DA3BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20DA460;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_20DA460;
            }
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = MEM64(t8 + 0xA0);
                goto L_20DA460;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t8 + 0xA0), attackedUnit, 1);
            if (attackedFleet == 0) {
                x0 = t9;
                goto L_20DA460;
            }
            if (this.engine == 0) {
                x0 = t9;
                goto L_20DA460;
            }
            if (this.lastSentDistressCallTimes == 0) {
                x0 = this.lastSentDistressCallTimes;
                goto L_20DA460;
            }
            System.Collections.Generic.Dictionary<int, double>.set_Item(this.lastSentDistressCallTimes, MEM32(attackedFleet + 0x198), methodof(System.Collections.Generic.Dictionary<int, double>.set_Item()));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SendDistressCallToLocalPlayer(this, attackedUnit, attackingUnit, attackingFaction); // tail call
            return;
            L_20DA444:
            return;
            L_20DA460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DA6A8 Offset: 0x20DA6A8
        public ICommsHandler GetCommsHandlerForPilot(Person pilot)
        {
            if (this.commsHandler == 0) {
                x0 = this.commsHandler;
                x1 = pilot;
                goto L_20DA6E0;
            }
            MEM64(this.commsHandler + 0x28) = pilot;
            IL2CPP_WRITE_BARRIER((this.commsHandler + 0x28), pilot);
            if (this.commsHandler == 0) {
                x0 = this.commsHandler;
                goto L_20DA6E0;
            }
            MEM64(this.commsHandler + 0x20) = this.faction;
            IL2CPP_WRITE_BARRIER((this.commsHandler + 0x20), this.faction);
            return this.commsHandler;
            L_20DA6E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DA104 Offset: 0x20DA104
        private bool FleetNeedsToSendDistressCall(Fleet attackedFleet, Unit attackingUnit)
        {
            t1 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetSimpleFleetProbabilityAgainstUnitOrUnitFleet(attackedFleet, attackingUnit);
            return (t1 < 0 ? 1 : 0);
        }

        // RVA: 0x20DA464 Offset: 0x20DA464
        private void SendDistressCall(Unit attackedUnit, Fleet attackedGroup, Unit attackingUnit, Faction attackingFaction)
        {
            if ((*(0x3B0BB08) & 1) != 0) {
                x1 = attackedUnit;
                x19 = attackedUnit;
                x2 = attackedGroup;
                x20 = attackingFaction;
                x21 = attackedGroup;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = attackingUnit;
                x4 = attackingFaction;
                goto L_20DA4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB08) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DA4B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20DA4C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20DA4C8:
            if (*(0x3B067FB) != 0) goto L_20DA4E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DA4E8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20DA4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20DA4FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DA5D8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            if (x0 == 0) goto L_20DA5D8;
            Pixelfactor.IP.Engine.Broadcasting.Broadcast.ctor(x0);
            t1 = UnityEngine.Time.get_time();
            MEM32(x0 + 0x40) = t1;
            MEM64(x0 + 0x28) = this.faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this.faction);
            MEM64(x0 + 0x38) = attackedGroup;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), attackedGroup);
            MEM64(x0 + 0x60) = attackingFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), attackingFaction);
            MEM64(x0 + 0x20) = attackedUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), attackedUnit);
            if (attackedUnit == 0) goto L_20DA5D8;
            MEM64(x0 + 0x48) = MEM64(attackedUnit + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(attackedUnit + 0x20));
            t2 = INDIRECT_CALL(MEM64(MEM64(attackedUnit) + 0x1B8))(attackedUnit, MEM64(MEM64(attackedUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64((x0 + 0x48) + 0x8) = f0;
            MEM64((x0 + 0x48) + 0x10) = f1;
            MEM32((x0 + 0x48) + 0x10) = f2;
            MEM32((x0 + 0x48) - 0x34) = 1;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20) == 0) {
                x0 = t2;
                goto L_20DA5D8;
            }
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastInternal(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20), x0, 0); // tail call
            return;
            L_20DA5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C86A4 Offset: 0x20C86A4
        public bool RequestEnforcePeace(FactionAttitude attitude)
        {
            if (attitude == 0) {
                x0 = this;
                x1 = attitude;
                goto L_20C8708;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C8708;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.IsAlwaysHostileToFaction(this.faction, MEM64(attitude + 0x28));
            if ((t1 & 1) != 0) goto L_20C86E0;
            if (MEM64(attitude + 0x28) == 0) {
                x0 = MEM64(attitude + 0x28);
                goto L_20C8708;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsAlwaysHostileToFaction(MEM64(attitude + 0x28), this.faction);
            if ((t2 & 1) == 0) {
                x19 = attitude;
                x20 = this;
                goto L_20C86E8;
            }
            L_20C86E0:
            x0 = 0;
            goto L_20C86FC;
            L_20C86E8:
            Pixelfactor.IP.Engine.Factions.FactionPeaceController.EnforcePeace(this, attitude);
            x0 = 1;
            L_20C86FC:
            return x0;
            L_20C8708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF7BC Offset: 0x20CF7BC
        public virtual bool CanBuildStation(UnitClass unitClass)
        {
            return 1;
        }

        // RVA: 0x20DA6E4 Offset: 0x20DA6E4
        public virtual int GetPreferredCountOfUnitClass(UnitClass unitClass)
        {
            if ((*(0x3B0BB09) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = this;
                x20 = unitClass;
                goto L_20DA728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            *(0x3B0BB09) = 1;
            L_20DA728:
            if (unitClass == 0) goto L_20DA990;
            if (MEM32(unitClass + 0x38) <= 0x20) {
                x8 = MEM32(unitClass + 0x38);
                goto L_20DA754;
            }
            if (MEM32(unitClass + 0x38) <= 0x100) {
                x8 = MEM32(unitClass + 0x38);
                goto L_20DA77C;
            }
            if (MEM32(unitClass + 0x38) == 0x800) goto L_20DA7F4;
            if (MEM32(unitClass + 0x38) == 1) goto L_20DA7F4;
            goto L_20DA810;
            L_20DA754:
            if (x8 <= 8) goto L_20DA7A8;
            if (x8 == 0x10) goto L_20DA7F4;
            if (x8 != 0x20) goto L_20DA810;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DA990;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_ControlledSectorCount(this.faction);
            x0 = t1;
            goto L_20DA94C;
            L_20DA77C:
            if (x8 == 0x40) goto L_20DA888;
            if (x8 != 0x100) goto L_20DA810;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DA990;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.get_ControlledSectorCount(this.faction); // tail call
            L_20DA7A8:
            if ((x8 - 1) > 7) goto L_20DA810;
            goto (0x20da7cc + MEM8(0x2b44635[(x8 - 1)])); // indirect jump / switch
            L_20DA7F4:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DA990;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_ControlledSectorCount(this.faction);
            x0 = t2;
            x8 = ((t2 < 0 ? (t2 + 1) : t2) >>s 1);
            goto L_20DA964;
            L_20DA810:
            if (this.engine == 0) goto L_20DA990;
            if (MEM64(this.engine + 0x5A8) == 0) goto L_20DA990;
            if (*(0x3B0729D) != 0) {
                f8 = (float)(MEM32(MEM64(this.engine + 0x5A8) + 0x18));
                f9 = ?;
                goto L_20DA84C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (float)(MEM32(MEM64(this.engine + 0x5A8) + 0x18));
            f9 = ?;
            L_20DA84C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_20DA868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_20DA868:
            x0 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            goto L_20DA968;
            L_20DA888:
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_20DA990;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetValidNonMinorStationCount(MEM64(x19 + 0xA8));
            x0 = (t3 << 1);
            goto L_20DA968;
            L_20DA94C:
            x8 = (((x0 * 0x5555) >> 32) + ((x0 * 0x5555) >> 63));
            L_20DA964:
            x0 = (x8 + 1);
            L_20DA968:
            return x0;
            L_20DA990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DA994 Offset: 0x20DA994
        public virtual Unit GetUnitToDefend(Fleet fleet, out float priority)
        {
            if ((*(0x3B0BB0A) & 1) != 0) {
                x1 = fleet;
                x2 = priority;
                x20 = fleet;
                x21 = this;
                x22 = priority;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20DAA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<FactionAIBase.WeightedUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.WeightedUnit));
            *(0x3B0BB0A) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20DAA68:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_4c = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20DAA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20DAA88:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20DAD84;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_20DAAB8;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_20DAAB8:
            MEM32(priority) = 0x3e4c;
            if (fleet == 0) goto L_20DAD84;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = MEM64(fleet + 0x148);
                goto L_20DAD84;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(MEM64(fleet + 0x148), 2);
            if (t1 == 0) goto L_20DACEC;
            local_0 = priority;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            f10 = ?;
            f11 = ?;
            f8 = ?;
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>.Add()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.WeightedUnit));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20DAB38:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DACD4;
            }
            if (priority == 0) {
                x0 = t3;
                goto L_20DAD7C;
            }
            if (MEM8(priority + 0x30) == 0) {
                x0 = t3;
                goto L_20DAB38;
            }
            if (MEM64(priority + 0xE0) == 0) {
                x0 = t3;
                goto L_20DAD80;
            }
            if (MEM32(MEM64(priority + 0xE0) + 0x38) == 0) {
                x0 = t3;
                goto L_20DAB38;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20DAB78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20DAB78:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(priority);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20DAB38;
            }
            if (this.defendTargetCooldownTime == 0) {
                x0 = this.defendTargetCooldownTime;
                goto L_20DAD88;
            }
            t5 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.defendTargetCooldownTime, MEM32(priority + 0xD8), (sp + 0x4c));
            if ((t5 & 1) == 0) goto L_20DABB8;
            t6 = UnityEngine.Time.get_time();
            if (t6 <= 0) goto L_20DAB38;
            L_20DABB8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20DABC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20DABC8:
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetUnitDefendOrderPriority(priority);
            t8 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(fleet);
            if (t8 == 0) {
                x0 = t8;
                goto L_20DAD90;
            }
            t9 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(t8, MEM64(priority + 0x20));
            t10 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(priority, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f12 = ((t10 & 1) != 0 ? ((t7 + ((float)(t9) * f10)) * f11) : (t7 + ((float)(t9) * f10)));
                f9 = t7;
                x0 = MEM64(x25);
                goto L_20DAC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f12 = ((t10 & 1) != 0 ? ((t7 + ((float)(t9) * f10)) * f11) : (t7 + ((float)(t9) * f10)));
            f9 = t7;
            x0 = MEM64(x25);
            L_20DAC34:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_20DAD94;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.WeightedUnit.ctor(x0);
            MEM64(x0 + 0x18) = priority;
            MEM32((x0 + 0x18) - 0x4) = f12;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), priority);
            MEM32(x0 + 0x10) = f9;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20DAD8C;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) goto L_20DAD98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x23 = MEM64(MEM64(x0 + 0xB8));
                x24 = x0;
                x9 = MEM64(x19);
                goto L_20DACB8;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x0);
            goto L_20DAB38;
            L_20DACB8:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            goto L_20DAB38;
            L_20DACD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20DACEC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x19 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<FactionAIBase.WeightedUnit>()));
                goto L_20DAD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x19 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<FactionAIBase.WeightedUnit>()));
            L_20DAD08:
            t11 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(MEM64(MEM64(x0 + 0xB8)), -1);
            if (t11 == 0) {
                x0 = t11;
                goto L_20DAD50;
            }
            if (MEM64(t11 + 0x18) == 0) {
                x0 = MEM64(t11 + 0x18);
                goto L_20DAD84;
            }
            t12 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(MEM64(t11 + 0x18), 0);
            MEM32(priority) = ((t12 & 1) != 0 ? (MEM32(t11 + 0x10) + MEM32(t11 + 0x10)) : MEM32(t11 + 0x10));
            x0 = MEM64(t11 + 0x18);
            L_20DAD50:
            return x0;
            L_20DAD7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DAD98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DADE8;
            L_20DADE8:
            if (x1 != 1) {
                x20 = x0;
                goto L_20DAE28;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_20DACEC;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_20DAE28:
            x21 = 0;
            goto L_20DAE34;
            L_20DAE34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20DAE54;
            _Unwind_Resume(x20);
            L_20DAE54:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DAE60 Offset: 0x20DAE60
        public virtual bool TryOrderFleetToDefend(Fleet fleet)
        {
            if ((*(0x3B0BB0B) & 1) != 0) {
                x19 = fleet;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20DAEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB0B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20DAEAC:
            local_c = 0;
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x328))(this, fleet, (sp + 12), MEM64(this.defendUnitCache + 0x330), x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_20DAEE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_20DAEE4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20DAF4C;
            if (x21 == 0) {
                x0 = t2;
                goto L_20DAF70;
            }
            t3 = UnityEngine.Time.get_time();
            if (this.defendTargetCooldownTime == 0) goto L_20DAF70;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.defendTargetCooldownTime, MEM32(x21 + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToProtectUnit(this, fleet, x21, x3);
            goto L_20DAF58;
            L_20DAF4C:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderDefensivePatrol(this, fleet);
            L_20DAF58:
            return 1;
            L_20DAF70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DAF74 Offset: 0x20DAF74
        private void OrderDefensivePatrol(Fleet fleet)
        {
            if ((*(0x3B0BB0C) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20DAFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB0C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DAFC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20DAFD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20DAFD0:
            if (*(0x3B067FB) != 0) goto L_20DAFF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DAFF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20DB004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20DB004:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DB15C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20DB15C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x7C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x7C) + 1);
            if (fleet == 0) goto L_20DB15C;
            if (MEM64(fleet + 0x148) == 0) goto L_20DB15C;
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
                goto L_20DB15C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPatrolSettingsOrDefault(MEM64(MEM64(fleet + 0x148) + 0x1A0));
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x148);
                x22 = t1;
                goto L_20DB06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x148);
            x22 = t1;
            L_20DB06C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20DB094;
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(fleet);
            x22 = t3;
            goto L_20DB098;
            L_20DB094:
            x22 = MEM64(fleet + 0x20);
            L_20DB098:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPatrolSettingsOrDefault(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20DB15C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPatrolSettingsOrDefault(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_20DB15C;
            }
            local_0 = 0;
            local_8 = 0;
            t6 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.CreatePatrolObjective(x21, x22, 1, 1, MEM32(t4 + 0x20), MEM32(t5 + 0x24), 0, 1);
            if (t6 == 0) {
                x0 = t6;
                goto L_20DB15C;
            }
            MEM32(t6 + 0x24) = 0x3e4c;
            t7 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x3F8))(this, t6, MEM64(this.defendUnitCache + 0x400), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t6, 1);
            if (MEM64(fleet + 0x148) == 0) goto L_20DB15C;
            if (MEM64(fleet + 0x138) == 0) goto L_20DB15C;
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) goto L_20DB15C;
            MEM64(MEM64(MEM64(fleet + 0x148) + 0x1A0) + 0x88) = MEM64(MEM64(fleet + 0x138) + 0x600);
            t8 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t8;
            return;
            L_20DB15C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D1228 Offset: 0x20D1228
        public ProtectOrder OrderFleetToProtectUnit(Fleet fleet, Unit unit, float priority)
        {
            if ((*(0x3B0BB0D) & 1) != 0) {
                f8 = f0;
                x19 = fleet;
                x2 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x21 = unit;
                x3 = priority;
                goto L_20D1274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB0D) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D1274:
            t1 = Pixelfactor.IP.Engine.SectorTarget.FromUnit(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_20D1298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_20D1298:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsStation(unit);
            if ((t2 & 1) == 0) goto L_20D12D0;
            t3 = UnityEngine.Random.Range(0, x1);
            f12 = (t3 + 0x42480000);
            goto L_20D12D8;
            L_20D12D0:
            f12 = 0x42480000;
            L_20D12D8:
            t4 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (unit == 0) {
                x0 = t4;
                goto L_20D1350;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_20D1350;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            if (x20 == 0) goto L_20D1350;
            MEM64(x20 + 0x20) = (f0 * (f12 + (t5 + t5)));
            MEM64(x20 + 0x28) = (f1 * (f12 + (t5 + t5)));
            MEM32(x20 + 0x28) = (f2 * (f12 + (t5 + t5)));
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToProtectSectorTarget(x0, fleet, x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_20D1350;
            }
            MEM32(t6 + 0x24) = f8;
            return t6;
            L_20D1350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DB160 Offset: 0x20DB160
        public ProtectOrder OrderFleetToProtectSectorTarget(Fleet fleet, SectorTarget sectorTarget)
        {
            if ((*(0x3B0BB0E) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = sectorTarget;
                x20 = sectorTarget;
                goto L_20DB190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
            *(0x3B0BB0E) = 1;
            L_20DB190:
            if (fleet == 0) goto L_20DB210;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(fleet);
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20DB210;
            }
            MEM64(t1 + 0x70) = sectorTarget;
            IL2CPP_WRITE_BARRIER((t1 + 0x70), sectorTarget);
            MEM32(t1 + 0x38) = 1;
            MEM32(t1 + 0x30) = 0x43b40000;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return t1;
            L_20DB210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DB214 Offset: 0x20DB214
        public void OrderFleetToProtectFleet(Fleet fleet, Fleet targetFleet)
        {
            if ((*(0x3B0BB0F) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = targetFleet;
                x21 = targetFleet;
                goto L_20DB258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
            *(0x3B0BB0F) = 1;
            L_20DB258:
            if (fleet == 0) goto L_20DB370;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(fleet);
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_20DB370;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x38) = targetFleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), targetFleet);
            if (t1 == 0) goto L_20DB370;
            MEM64(t1 + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((t1 + 0x70), x0);
            MEM32((t1 + 0x70) - 0x38) = 1;
            if (targetFleet == 0) goto L_20DB370;
            t2 = Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(targetFleet);
            t3 = Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(fleet);
            t4 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM64((t1 + 0x70)) == 0) {
                x0 = t4;
                goto L_20DB370;
            }
            MEM64(MEM64((t1 + 0x70)) + 0x20) = (((t2 + t3) * *(0x2B42328)) * f0);
            MEM64(MEM64((t1 + 0x70)) + 0x28) = (((t2 + t3) * *(0x2B42328)) * f1);
            MEM32(MEM64((t1 + 0x70)) + 0x28) = (((t2 + t3) * *(0x2B42328)) * f2);
            MEM32(t1 + 0x30) = 0x43b40000;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            t5 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t5;
            return;
            L_20DB370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C987C Offset: 0x20C987C
        internal void OnUnitScanned(Unit scannedUnit, Unit scanningShip)
        {
            if ((*(0x3B0BB10) & 1) != 0) {
                x0 = this;
                x1 = scannedUnit;
                x19 = scanningShip;
                x2 = scanningShip;
                x20 = this;
                x21 = scannedUnit;
                goto L_20C98C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB10) = 1;
            L_20C98C0:
            if (this.faction == 0) goto L_20C9A5C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C9A5C;
            }
            if (MEM8(t1 + 0x5C) == 0) goto L_20C9A4C;
            if (scanningShip == 0) {
                x0 = t1;
                goto L_20C9A5C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(scanningShip + 0xA8);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C98F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(scanningShip + 0xA8);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C98F8:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20C9A4C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(scanningShip + 0xA8);
                goto L_20C9920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(scanningShip + 0xA8);
            L_20C9920:
            t3 = UnityEngine.Object.op_Inequality(x22, this);
            if ((t3 & 1) == 0) goto L_20C9A4C;
            if (this.faction == 0) {
                x0 = t3;
                goto L_20C9A5C;
            }
            if (MEM32(this.faction + 0x1B4) == 0x800) goto L_20C9950;
            if (MEM32(this.faction + 0x1B4) != 0x40) goto L_20C9A4C;
            L_20C9950:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20C9968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C9968:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(scannedUnit);
            if (this.faction == 0) {
                x0 = t4;
                goto L_20C9A5C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_RecentDamageSettings(t4);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                x22 = t5;
                goto L_20C999C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            x22 = t5;
            L_20C999C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_20C9A4C;
            if (x21 == 0) {
                x0 = t6;
                goto L_20C9A5C;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_20C9A5C;
            }
            if (MEM32(x21 + 0x98) <= MEM32(x22 + 0x68)) goto L_20C9A4C;
            if (this.faction == 0) {
                x0 = t6;
                goto L_20C9A5C;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20C9A5C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredUsingDefaultDiscoveryAge(MEM64(this.faction + 0xA0), scanningShip);
            if ((t7 & 1) == 0) goto L_20C9A4C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C9A5C;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.faction, MEM64(scanningShip + 0xA8));
            if (t8 == 0) {
                x0 = t8;
                goto L_20C9A5C;
            }
            if (MEM32(t8 + 0x1C) >= 0) goto L_20C9A4C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C9A5C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(this.faction, MEM64(scanningShip + 0xA8), scanningShip, 0, x4); // tail call
            return;
            L_20C9A4C:
            return;
            L_20C9A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DB374 Offset: 0x20DB374
        private bool TryOrderNavalGroupToRespondToDistressCall(Fleet fleet)
        {
            if ((*(0x3B0BB11) & 1) != 0) {
                x19 = fleet;
                x20 = this;
                goto L_20DB3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0BB11) = 1;
            L_20DB3EC:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetRespondableDistressCallForRescue(this, fleet);
            local_8 = t1;
            if ((t1 & 0xff) == 0) goto L_20DB530;
            t2 = System.Nullable<int>.get_Value((sp + 8));
            if (this.recentDistressCalls == 0) {
                x0 = t2;
                goto L_20DB54C;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.recentDistressCalls, t2);
            t4 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_20DB54C;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            if (t3 == 0) goto L_20DB54C;
            MEM64(x0 + 0x14) = MEM64(t3 + 0x50);
            MEM32(x0 + 0x1C) = MEM32(t3 + 0x58);
            MEM64(x0 + 0x30) = MEM64(t3 + 0x48);
            IL2CPP_WRITE_BARRIER((x0 + 0x30), MEM64(t3 + 0x48));
            if (t4 == 0) goto L_20DB54C;
            MEM64(t4 + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((t4 + 0x70), x0);
            MEM32((t4 + 0x70) - 0x40) = 0x44160000;
            MEM8((t4 + 0x70) - 0x18) = 1;
            MEM32((t4 + 0x70) - 0x38) = 1;
            MEM32((t4 + 0x70) - 0x24) = 3;
            if (fleet == 0) goto L_20DB54C;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t4, 1);
            t5 = System.Nullable<int>.get_Value((sp + 8));
            if (this.recentDistressCalls == 0) {
                x0 = t5;
                goto L_20DB54C;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.recentDistressCalls, t5);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TrimInvalidDistressCalls(this);
            t6 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t6;
            x0 = 1;
            goto L_20DB534;
            L_20DB530:
            x0 = 0;
            L_20DB534:
            return x0;
            L_20DB54C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DB77C Offset: 0x20DB77C
        protected Nullable<int> GetRespondableDistressCallForScavenge(Fleet responderFleet)
        {
            if ((*(0x3B0BB12) & 1) != 0) {
                x0 = this;
                x1 = responderFleet;
                x19 = responderFleet;
                x20 = this;
                goto L_20DB7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB12) = 1;
            L_20DB7E0:
            if (responderFleet == 0) goto L_20DB900;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(responderFleet + 0x20);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20DB800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(responderFleet + 0x20);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20DB800:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_20DB904;
            if (this.recentDistressCalls == 0) {
                x0 = this.recentDistressCalls;
                goto L_20DB900;
            }
            x0 = this.recentDistressCalls;
            x21 = 0;
            x25 = &slot(methodof(System.Nullable<int>..ctor()));
            x26 = &slot(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            x27 = 0x43c80000;
            L_20DB834:
            if (x21 >= MEM32(x0 + 0x18)) goto L_20DB904;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_20DB900;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t2;
                x23 = MEM64(t2 + 0x48);
                goto L_20DB868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t2;
            x23 = MEM64(t2 + 0x48);
            L_20DB868:
            t3 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t3 & 1) != 0) goto L_20DB8F4;
            t4 = UnityEngine.Time.get_time();
            if ((t4 - MEM32(x22 + 0x40)) >= 0) goto L_20DB8A8;
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.AreDistressCallParticipantsHostileToUs(this, x22);
            if ((t5 & 1) != 0) goto L_20DB8F4;
            L_20DB8A8:
            if (MEM64(responderFleet + 0x20) == 0) {
                x0 = MEM64(responderFleet + 0x20);
                goto L_20DB900;
            }
            t6 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(responderFleet + 0x20), MEM64(x22 + 0x48));
            if (MEM64(responderFleet + 0xC8) == 0) {
                x0 = t6;
                goto L_20DB900;
            }
            if (t6 > MEM32(MEM64(responderFleet + 0xC8) + 0x34)) goto L_20DB8F4;
            if (MEM64(responderFleet + 0x148) == 0) {
                x0 = t6;
                goto L_20DB900;
            }
            if (MEM64(MEM64(responderFleet + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(responderFleet + 0x148) + 0xA0);
                goto L_20DB900;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasPathFromToSector(MEM64(MEM64(responderFleet + 0x148) + 0xA0), MEM64(responderFleet + 0x20), MEM64(x22 + 0x48));
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_20DB928;
            }
            L_20DB8F4:
            if (this.recentDistressCalls != 0) {
                x0 = this.recentDistressCalls;
                x21 = (x21 + 1);
                goto L_20DB834;
            }
            x0 = this.recentDistressCalls;
            L_20DB900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DB904:
            local_8 = 0;
            x0 = 0;
            L_20DB90C:
            return x0;
            L_20DB928:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), x21);
            x0 = 0;
            goto L_20DB90C;
        }

        // RVA: 0x20DB944 Offset: 0x20DB944
        protected bool AreDistressCallParticipantsHostileToUs(Broadcast distressCall)
        {
            if ((*(0x3B0BB13) & 1) != 0) {
                x0 = this;
                x1 = distressCall;
                x19 = this;
                x20 = distressCall;
                goto L_20DB978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB13) = 1;
            L_20DB978:
            if (distressCall == 0) goto L_20DBA24;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(distressCall + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20DB998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(distressCall + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20DB998:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20DB9C4;
            if (MEM64(distressCall + 0x28) == 0) {
                x0 = MEM64(distressCall + 0x28);
                goto L_20DBA24;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(MEM64(distressCall + 0x28), this.faction);
            if (t2 == 1) goto L_20DBA10;
            L_20DB9C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(distressCall + 0x60);
                goto L_20DB9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(distressCall + 0x60);
            L_20DB9D8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20DBA08;
            if (MEM64(distressCall + 0x60) == 0) {
                x0 = MEM64(distressCall + 0x60);
                goto L_20DBA24;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(MEM64(distressCall + 0x60), this.faction);
            x0 = (t4 == 1 ? 1 : 0);
            goto L_20DBA14;
            L_20DBA08:
            x0 = 0;
            goto L_20DBA14;
            L_20DBA10:
            x0 = 1;
            L_20DBA14:
            return x0;
            L_20DBA24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DB550 Offset: 0x20DB550
        private Nullable<int> GetRespondableDistressCallForRescue(Fleet responderGroup)
        {
            if ((*(0x3B0BB14) & 1) != 0) {
                x1 = responderGroup;
                x19 = responderGroup;
                x20 = this;
                goto L_20DB5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB14) = 1;
            L_20DB5B0:
            if (this.recentDistressCalls == 0) {
                x0 = this.recentDistressCalls;
                goto L_20DB73C;
            }
            x0 = this.recentDistressCalls;
            x21 = 0;
            x24 = &slot(methodof(System.Nullable<int>..ctor()));
            x25 = &slot(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20DB5D4:
            if (x21 >= MEM32(x0 + 0x18)) goto L_20DB740;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_20DB73C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t1;
                x23 = MEM64(t1 + 0x60);
                goto L_20DB608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t1;
            x23 = MEM64(t1 + 0x60);
            L_20DB608:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_20DB730;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x38);
                goto L_20DB630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0x38);
            L_20DB630:
            t3 = UnityEngine.Object.op_Inequality(x23, responderGroup);
            if ((t3 & 1) == 0) goto L_20DB730;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x28);
                goto L_20DB658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0x28);
            L_20DB658:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_20DB730;
            if (responderGroup == 0) {
                x0 = t4;
                goto L_20DB73C;
            }
            if (MEM64(responderGroup + 0x148) == 0) {
                x0 = MEM64(responderGroup + 0x148);
                goto L_20DB73C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(MEM64(responderGroup + 0x148), MEM64(x22 + 0x28));
            if (t5 == 1) goto L_20DB730;
            if (MEM64(responderGroup + 0x148) == 0) {
                x0 = MEM64(responderGroup + 0x148);
                goto L_20DB73C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(MEM64(responderGroup + 0x148), MEM64(x22 + 0x60));
            if (t6 != 1) goto L_20DB730;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(responderGroup + 0x20);
                goto L_20DB6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(responderGroup + 0x20);
            L_20DB6B4:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_20DB730;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x48);
                goto L_20DB6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0x48);
            L_20DB6DC:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) goto L_20DB730;
            if (MEM64(responderGroup + 0x20) == 0) {
                x0 = MEM64(responderGroup + 0x20);
                goto L_20DB73C;
            }
            t9 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(responderGroup + 0x20), MEM64(x22 + 0x48));
            if (t9 > 1) goto L_20DB730;
            if (MEM64(responderGroup + 0x148) == 0) {
                x0 = t9;
                goto L_20DB73C;
            }
            if (MEM64(MEM64(responderGroup + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(responderGroup + 0x148) + 0xA0);
                goto L_20DB73C;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasPathFromToSector(MEM64(MEM64(responderGroup + 0x148) + 0xA0), MEM64(responderGroup + 0x20), MEM64(x22 + 0x48));
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_20DB760;
            }
            L_20DB730:
            if (this.recentDistressCalls != 0) {
                x0 = this.recentDistressCalls;
                x21 = (x21 + 1);
                goto L_20DB5D4;
            }
            x0 = this.recentDistressCalls;
            L_20DB73C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DB740:
            local_8 = 0;
            x0 = 0;
            L_20DB748:
            return x0;
            L_20DB760:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), x21);
            x0 = 0;
            goto L_20DB748;
        }

        // RVA: 0x20DBA28 Offset: 0x20DBA28
        public virtual void NotifyScannedHostileTargetByFleet(Fleet scanner, Unit hostileUnit, float distance)
        {
            if (this.attackModule == 0) goto L_20DBA34;
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.NotifyScannedHostileTargetByFleet(this.attackModule, scanner, hostileUnit, distance); // tail call
            return;
            L_20DBA34:
            return;
        }

        // RVA: 0x20DBA38 Offset: 0x20DBA38
        public virtual void NotifyScannedHostileTargetByNpc(NpcPilot npcPilot, Unit hostileUnit, float distance)
        {
            if (this.attackModule == 0) goto L_20DBA44;
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.NotifyScannedHostileTargetByNpc(this.attackModule, npcPilot, hostileUnit, distance); // tail call
            return;
            L_20DBA44:
            return;
        }

        // RVA: 0x20D721C Offset: 0x20D721C
        public void TrimInvalidDistressCalls()
        {
            if ((*(0x3B0BB15) & 1) != 0) {
                x19 = this;
                goto L_20D7264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            *(0x3B0BB15) = 1;
            L_20D7264:
            if (this.recentDistressCalls == 0) {
                x0 = this.recentDistressCalls;
                goto L_20D72DC;
            }
            x0 = this.recentDistressCalls;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<Broadcast>.RemoveAt()));
            L_20D7280:
            if (x20 >= MEM32(x0 + 0x18)) goto L_20D72E0;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_20D72DC;
            }
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x368))(this, MEM64(this.defendUnitCache + 0x370), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20D72D0;
            if (this.recentDistressCalls == 0) {
                x0 = this.recentDistressCalls;
                goto L_20D72DC;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.recentDistressCalls, x20);
            x20 = (x20 - 1);
            L_20D72D0:
            if (this.recentDistressCalls != 0) {
                x0 = this.recentDistressCalls;
                x20 = (x20 + 1);
                goto L_20D7280;
            }
            x0 = this.recentDistressCalls;
            L_20D72DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D72E0:
            return;
        }

        // RVA: 0x20DBA48 Offset: 0x20DBA48
        protected virtual bool IsDistressCallStale(float timeOfCall)
        {
            t1 = UnityEngine.Time.get_time();
            return ((t1 - f0) > 0x43f00000 ? 1 : 0);
        }

        // RVA: 0x20DA5DC Offset: 0x20DA5DC
        private void SendDistressCallToLocalPlayer(Unit attackedUnit, Unit attackingUnit, Faction attackingFaction)
        {
            if ((*(0x3B0BB16) & 1) != 0) {
                x1 = attackedUnit;
                x19 = attackingFaction;
                x2 = attackingUnit;
                x20 = attackingUnit;
                x21 = attackedUnit;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = attackingFaction;
                goto L_20DA624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB16) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DA624:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20DA634;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20DA634:
            if (*(0x3B067FB) != 0) goto L_20DA654;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DA654:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20DA668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20DA668:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DA6A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160);
                goto L_20DA6A4;
            }
            Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.SendDistressCallToLocalPlayer(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160), attackedUnit, this.faction, attackingUnit, attackingFaction); // tail call
            return;
            L_20DA6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DBA7C Offset: 0x20DBA7C
        public void CalculateRpUsageAndProvision()
        {
        }

        // RVA: 0x20DBA84 Offset: 0x20DBA84
        public int CalculateAvailableRp(float percentage = 1)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetTotalRpProvision(this);
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetTotalRpUsage(this);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = (float)((t1 - t2));
                x19 = this;
                x20 = t1;
                x21 = t2;
                goto L_20DBAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = (float)((t1 - t2));
            x20 = t1;
            x21 = t2;
            L_20DBAD8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_20DBAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 * f8);
            L_20DBAF4:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_20DBB24;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_20DBB4C;
            }
            f0 = local_18;
            f1 = ?;
            goto L_20DBB38;
            L_20DBB24:
            if (f0 != ?) {
                f1 = ?;
                goto L_20DBB58;
            }
            f0 = local_18;
            f1 = ?;
            L_20DBB38:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_20DBB60;
            L_20DBB4C:
            f0 = ((int)((f8 + f1)));
            goto L_20DBB60;
            L_20DBB58:
            f0 = ((int)((f8 + f1)));
            L_20DBB60:
            this.lastRpProvision = x20;
            this.lastRpUsage = x21;
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
        }

        // RVA: 0x20DBB94 Offset: 0x20DBB94
        private void OnDestroy()
        {
            if ((*(0x3B0BB17) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20DBBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB17) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20DBBC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_20DBBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.faction;
            L_20DBBDC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20DBC08;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DBC14;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_FactionAI(this.faction, 0); // tail call
            return;
            L_20DBC08:
            return;
            L_20DBC14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DBC18 Offset: 0x20DBC18
        public double get_NextUnitSpawnTime()
        {
            return this;
        }

        // RVA: 0x20DBC20 Offset: 0x20DBC20
        public void set_NextUnitSpawnTime(double value)
        {
            this.nextBuildUnitsTime = f0;
            return;
        }

        // RVA: 0x20DBC28 Offset: 0x20DBC28
        public int get_NumUnitsSpawned()
        {
            return this.numUnitsSpawned;
        }

        // RVA: 0x20DBC30 Offset: 0x20DBC30
        public void set_NumUnitsSpawned(int value)
        {
            this.numUnitsSpawned = value;
            return;
        }

        // RVA: 0x20DBC38 Offset: 0x20DBC38
        public int get_NumGroupsSpawned()
        {
            return this.numFleetsSpawned;
        }

        // RVA: 0x20DBC40 Offset: 0x20DBC40
        public void set_NumGroupsSpawned(int value)
        {
            this.numFleetsSpawned = value;
            return;
        }

        // RVA: 0x20DBC48 Offset: 0x20DBC48
        public virtual bool RequestDock(Unit dockTarget, Faction requestorFaction)
        {
            if ((*(0x3B0BB18) & 1) != 0) {
                x1 = dockTarget;
                x19 = requestorFaction;
                x2 = requestorFaction;
                x20 = this;
                x21 = dockTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20DBC88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB18) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20DBC88:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.faction;
                goto L_20DBC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.faction;
            L_20DBC9C:
            t1 = UnityEngine.Object.op_Inequality(requestorFaction, x22);
            if ((t1 & 1) == 0) goto L_20DBD54;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20DBCC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20DBCC0:
            t2 = UnityEngine.Object.op_Inequality(dockTarget, 0);
            if ((t2 & 1) == 0) goto L_20DBD68;
            if (dockTarget == 0) {
                x0 = t2;
                goto L_20DBD8C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(dockTarget);
            if (t3 != 1) goto L_20DBD68;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DBD8C;
            }
            if (MEM32(this.faction + 0x1B4) == 0x200) goto L_20DBD70;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(this.faction, requestorFaction);
            if (t4 == 1) goto L_20DBD84;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DBD8C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, requestorFaction);
            if (t5 == 0) goto L_20DBD38;
            if (MEM32(t5 + 0x1C) > *(0x2B42320)) goto L_20DBD54;
            L_20DBD38:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DBD8C;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(this.faction, requestorFaction); // tail call
            L_20DBD54:
            x0 = 1;
            L_20DBD58:
            return x0;
            L_20DBD68:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DBD8C;
            }
            L_20DBD70:
            return Pixelfactor.IP.Engine.Factions.Faction.RequestDockByAttitude(this.faction, requestorFaction); // tail call
            L_20DBD84:
            x0 = 0;
            goto L_20DBD58;
            L_20DBD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DBD90 Offset: 0x20DBD90
        public FactionAISettings get_AISettings()
        {
            return this.aISettings;
        }

        // RVA: 0x20D84B0 Offset: 0x20D84B0
        public Fleet GetFleetPrefab()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20D84D0;
            }
            if (MEM64(this.faction + 0x198) == 0) goto L_20D84D0;
            return MEM64(MEM64(this.faction + 0x198) + 0x270);
            L_20D84D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DBD98 Offset: 0x20DBD98
        public Fleet CreateFleetAndNpcPilotsForUnits(Fleet fleetPrefab, Person pilotPrefab, IEnumerable<Unit> units)
        {
            if ((*(0x3B0BB19) & 1) != 0) {
                x19 = this;
                x2 = pilotPrefab;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = units;
                x22 = pilotPrefab;
                x23 = fleetPrefab;
                x25 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
                x3 = units;
                goto L_20DBE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB19) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            L_20DBE48:
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(units);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x24 = t1;
                goto L_20DBE6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x24 = t1;
            L_20DBE6C:
            t2 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t2 & 1) == 0) {
                x20 = 0;
                goto L_20DC100;
            }
            if (x24 == 0) {
                x0 = t2;
                x20 = 0;
                goto L_20DC128;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x1B8))(x24, MEM64(MEM64(x24) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(x24 + 0x20);
                x25 = this.faction;
                goto L_20DBEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(x24 + 0x20);
            x25 = this.faction;
            L_20DBEC4:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnFleet(x25, fleetPrefab, x20, 0, x4);
            t5 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x468))(this, t4, MEM64(this.defendUnitCache + 0x470), x3, x4, x5, x6, x7);
            if (units == 0) {
                x0 = t5;
                x20 = t4;
                goto L_20DC128;
            }
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x20 = t4;
                goto L_20DBF3C;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_20DBF24:
            if (MEM64(x10 - 0x8) == x1) goto L_20DBF4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DBF24;
            }
            L_20DBF3C:
            il2cpp_helper_0xB00148(units);
            goto L_20DBF58;
            L_20DBF4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DBF58:
            t6 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x21 = t6;
                x24 = &slot(typeof(System.IDisposable));
                goto L_20DC12C;
            }
            x0 = t6;
            x21 = t6;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            L_20DBF84:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20DBFB4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20DBF9C:
            if (MEM64(x10 - 0x8) == x1) goto L_20DBFC4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DBF9C;
            }
            L_20DBFB4:
            il2cpp_helper_0xB00148(x21);
            goto L_20DBFD0;
            L_20DBFC4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DBFD0:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20DC05C;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20DC010;
            }
            x0 = t7;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20DBFF8:
            if (MEM64(x10 - 0x8) == x1) goto L_20DC020;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DBFF8;
            }
            L_20DC010:
            il2cpp_helper_0xB00148(x21);
            goto L_20DC02C;
            L_20DC020:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DC02C:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t9 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindOrCreateNpcPilotForUnit(this, pilotPrefab, t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_20DC124;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t9, x20);
            goto L_20DBF84;
            L_20DC05C:
            if (x21 == 0) {
                x22 = 0;
                x23 = 5;
                goto L_20DC0C0;
            }
            x22 = 0;
            x23 = 5;
            L_20DC068:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20DC098;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20DC080:
            if (MEM64(x10 - 0x8) == x1) goto L_20DC0A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DC080;
            }
            L_20DC098:
            il2cpp_helper_0xB00148(x21);
            goto L_20DC0B4;
            L_20DC0A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DC0B4:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20DC0C0:
            if (x22 != 0) goto L_20DC130;
            if (x23 == 5) goto L_20DC0D0;
            if (x23 != 0) goto L_20DC100;
            L_20DC0D0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule) + 0xE0) != 0) goto L_20DC0E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            L_20DC0E8:
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.GetBestStrategyForFleet(x20, this);
            if (x20 == 0) {
                x0 = t11;
                goto L_20DC128;
            }
            MEM32(x20 + 0x40) = t11;
            L_20DC100:
            return x20;
            L_20DC124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC12C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC130:
            il2cpp_helper_0xAF5570(x22);
            goto L_20DC14C;
            L_20DC14C:
            if (x1 != 1) {
                x23 = x0;
                goto L_20DC174;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            if (x21 != 0) {
                x0 = t13;
                x22 = MEM64(t12);
                x23 = 0;
                goto L_20DC068;
            }
            x22 = MEM64(t12);
            x23 = 0;
            goto L_20DC0C0;
            L_20DC174:
            if (x21 == 0) {
                x22 = 0;
                goto L_20DC1D4;
            }
            x22 = 0;
            L_20DC17C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20DC1AC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20DC194:
            if (MEM64(x10 - 0x8) == x1) goto L_20DC1BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DC194;
            }
            L_20DC1AC:
            il2cpp_helper_0xB00148(x21);
            goto L_20DC1C8;
            L_20DC1BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DC1C8:
            t14 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20DC1D4:
            if (x22 != 0) goto L_20DC1E0;
            _Unwind_Resume(x23);
            L_20DC1E0:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_20DC17C;
            }
            x23 = x0;
            goto L_20DC1D4;
        }

        // RVA: 0x20DC1F8 Offset: 0x20DC1F8
        public Fleet CreateFleetAndNpcForUnit(Unit unit)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetPrefab(this);
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(this);
        }

        // RVA: 0x20DC234 Offset: 0x20DC234
        public Fleet CreateFleetAndNpcForUnit(Fleet fleetPrefab, Person pilotPrefab, Unit unit)
        {
            if ((*(0x3B0BB1A) & 1) != 0) {
                x0 = this;
                x1 = fleetPrefab;
                x19 = unit;
                x2 = pilotPrefab;
                x20 = pilotPrefab;
                x21 = this;
                x22 = fleetPrefab;
                x3 = unit;
                goto L_20DC27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB1A) = 1;
            L_20DC27C:
            if (unit == 0) goto L_20DC338;
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x23 = MEM64(unit + 0x20);
                x24 = this.faction;
                goto L_20DC2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x23 = MEM64(unit + 0x20);
            x24 = this.faction;
            L_20DC2BC:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnFleet(x24, fleetPrefab, x23, 0, x4);
            t3 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x468))(this, t2, MEM64(this.defendUnitCache + 0x470), x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindOrCreateNpcPilotForUnit(this, pilotPrefab, unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_20DC338;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t4, t2);
            return t2;
            L_20DC338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D8AC4 Offset: 0x20D8AC4
        public Fleet CreateFleetAndNpcForUnitAndAssignStrategy(Fleet fleetPrefab, Person pilotPrefab, Unit unit)
        {
            if ((*(0x3B0BB1B) & 1) != 0) {
                x19 = this;
                x20 = unit;
                x21 = pilotPrefab;
                x22 = fleetPrefab;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
                goto L_20D8B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            *(0x3B0BB1B) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            L_20D8B0C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleetAndNpcForUnit(this, fleetPrefab, pilotPrefab, unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                goto L_20D8B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            L_20D8B38:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.GetBestStrategyForFleet(x20, this);
            if (x20 == 0) {
                x0 = t2;
                goto L_20D8B68;
            }
            MEM32(x20 + 0x40) = t2;
            return x20;
            L_20D8B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DC33C Offset: 0x20DC33C
        protected virtual void OnNewFleetSpawned(Fleet fleet)
        {
            return;
        }

        // RVA: 0x20DC340 Offset: 0x20DC340
        private Fleet GetFleetWithFewestUnits()
        {
            if ((*(0x3B0BB1C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20DC3A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            *(0x3B0BB1C) = 1;
            L_20DC3A4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.faction == 0) goto L_20DC448;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20DC448;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x22 = 0x7fffffff;
            L_20DC3E8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20DC41C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_20DC440;
            }
            if (*(0x128) == 0) {
                x0 = t2;
                goto L_20DC444;
            }
            x0 = t2;
            x19 = (MEM32(*(0x128) + 0x18) < x22 ? 0 : x19);
            x22 = (MEM32(*(0x128) + 0x18) < x22 ? MEM32(*(0x128) + 0x18) : x22);
            goto L_20DC3E8;
            L_20DC41C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20DC428:
            return x19;
            L_20DC440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DC454;
            L_20DC454:
            if (x1 != 1) {
                x20 = x0;
                goto L_20DC490;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_20DC428;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_20DC490:
            x21 = 0;
            goto L_20DC49C;
            L_20DC49C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20DC4BC;
            _Unwind_Resume(x20);
            L_20DC4BC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D81AC Offset: 0x20D81AC
        public Person GetPilotPrefab()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20D81CC;
            }
            if (MEM64(this.faction + 0x198) == 0) goto L_20D81CC;
            return MEM64(MEM64(this.faction + 0x198) + 0x278);
            L_20D81CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D8350 Offset: 0x20D8350
        public NpcPilot FindNpcPilotForUnit(Person pilotPrefab, Unit unit)
        {
            if ((*(0x3B0BB1D) & 1) != 0) {
                x0 = this;
                x1 = pilotPrefab;
                x19 = unit;
                x2 = unit;
                x20 = this;
                goto L_20D8390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB1D) = 1;
            L_20D8390:
            if (unit == 0) goto L_20D84AC;
            if (MEM64(unit + 0x88) == 0) goto L_20D84AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x88) + 0x140);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20D83B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(unit + 0x88) + 0x140);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20D83B8:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x23 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
                goto L_20D840C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindPersonNotAttachedToFleet(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                x23 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
                goto L_20D83F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            x23 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            L_20D83F4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x20 = 0;
                goto L_20D8460;
            }
            x0 = t3;
            L_20D840C:
            if (x21 == 0) goto L_20D84AC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x58);
                goto L_20D8424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x21 + 0x58);
            L_20D8424:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_20D8460;
            t5 = UnityEngine.Component.get_gameObject(x21);
            if (t5 == 0) {
                x0 = t5;
                goto L_20D84AC;
            }
            t6 = UnityEngine.GameObject.AddComponent<object>(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_20D84AC;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(t6);
            x20 = t6;
            L_20D8460:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20D8470;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20D8470:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_20D8498;
            if (x20 == 0) {
                x0 = t7;
                goto L_20D84AC;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnitComponents(x20, MEM64(unit + 0x88));
            L_20D8498:
            return x20;
            L_20D84AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D81D0 Offset: 0x20D81D0
        public NpcPilot FindOrCreateNpcPilotForUnit(Person pilotPrefab, Unit unit)
        {
            if ((*(0x3B0BB1E) & 1) != 0) {
                x0 = this;
                x1 = pilotPrefab;
                x19 = unit;
                x2 = unit;
                x20 = pilotPrefab;
                x21 = this;
                goto L_20D8218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB1E) = 1;
            L_20D8218:
            if (unit == 0) goto L_20D834C;
            if (MEM64(unit + 0x88) == 0) goto L_20D834C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(MEM64(unit + 0x88) + 0x140);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D8240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(MEM64(unit + 0x88) + 0x140);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20D8240:
            t1 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x25 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
                goto L_20D8294;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindPersonNotAttachedToFleet(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t2;
                x25 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
                goto L_20D827C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t2;
            x25 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            L_20D827C:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x22 = 0;
                goto L_20D82E8;
            }
            x0 = t3;
            L_20D8294:
            if (x23 == 0) goto L_20D834C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x23 + 0x58);
                goto L_20D82AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x23 + 0x58);
            L_20D82AC:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) goto L_20D82E8;
            t5 = UnityEngine.Component.get_gameObject(x23);
            if (t5 == 0) {
                x0 = t5;
                goto L_20D834C;
            }
            t6 = UnityEngine.GameObject.AddComponent<object>(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_20D834C;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(t6);
            x22 = t6;
            L_20D82E8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D82F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D82F8:
            t7 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D8320;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnAndInitialiseNpcPilotWithRandomName(this, pilotPrefab, unit);
            x0 = t8;
            x22 = t8;
            L_20D8320:
            if (x22 == 0) goto L_20D834C;
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnitComponents(x22, MEM64(unit + 0x88));
            return x22;
            L_20D834C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DC6F0 Offset: 0x20DC6F0
        public NpcPilot SpawnAndInitialiseNpcPilotWithRandomName(Person pilotPrefab, Unit unit)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnAndInitialiseNpcPilot(this, pilotPrefab, unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_20DC71C;
            }
            if (MEM64(t1 + 0x58) == 0) {
                x0 = MEM64(t1 + 0x58);
                goto L_20DC71C;
            }
            Pixelfactor.IP.Engine.Person.AutoAssignName(MEM64(t1 + 0x58));
            return t1;
            L_20DC71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DC928 Offset: 0x20DC928
        public Person SpawnAndInitialisePerson(Person pilotPrefab)
        {
            if ((*(0x3B0BB1F) & 1) != 0) {
                x1 = pilotPrefab;
                x19 = pilotPrefab;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                goto L_20DC970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BB1F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_20DC970:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20DC980;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20DC980:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnPerson(pilotPrefab);
            if (t1 == 0) {
                x0 = t1;
                goto L_20DCA48;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(t1, this.faction);
            Pixelfactor.IP.Engine.Person.AutoAssignAvatarProfileFromFactionIfNone(t1);
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.aISettings;
                goto L_20DC9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.aISettings;
            L_20DC9D4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20DCA04;
            if (this.aISettings == 0) {
                x0 = t2;
                goto L_20DCA48;
            }
            if (MEM32(this.aISettings + 0x68) == 0) goto L_20DCA04;
            x8 = (MEM32(this.aISettings + 0x68) == 1 ? 1 : 0);
            goto L_20DCA18;
            L_20DCA04:
            t3 = UnityEngine.Random.get_value();
            x8 = (t3 <= ? ? 1 : 0);
            L_20DCA18:
            MEM8(x19 + 0x91) = x8;
            Pixelfactor.IP.Engine.Person.RandomizePersonality(x19);
            Pixelfactor.IP.Engine.Person.AutoAssignDialogProfileIfNone(x19);
            return x19;
            L_20DCA48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DC720 Offset: 0x20DC720
        public NpcPilot SpawnAndInitialiseNpcPilot(Person pilotPrefab, Unit unit)
        {
            if ((*(0x3B0BB20) & 1) != 0) {
                x19 = this;
                x2 = unit;
                x20 = unit;
                x21 = pilotPrefab;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20DC774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BB20) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20DC774:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnAndInitialisePerson(this, pilotPrefab);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t1;
                goto L_20DC798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t1;
            L_20DC798:
            t2 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t2 & 1) == 0) {
                x22 = 0;
                goto L_20DC7B8;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_20DC924;
            }
            x22 = MEM64(unit + 0x88);
            L_20DC7B8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) goto L_20DC7D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_20DC7D0:
            t3 = Pixelfactor.IP.Engine.WorldHelper.SpawnNpcFromForPerson(x21, x22);
            if (t3 == 0) {
                x0 = t3;
                goto L_20DC924;
            }
            Pixelfactor.IP.Engine.NpcPilot.SetCombatEfficiencyFromFactionRange(t3, this.faction);
            t4 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64(t3 + 0xE0) == 0) goto L_20DC924;
            MEM32(MEM64(t3 + 0xE0) + 0x1C) = t4;
            if (MEM64(t3 + 0x58) == 0) {
                x0 = MEM64(t3 + 0x58);
                goto L_20DC924;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(t3 + 0x58), this.faction);
            if (this.faction == 0) goto L_20DC924;
            t5 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64(t3 + 0x58) == 0) goto L_20DC924;
            MEM32(MEM64(t3 + 0x58) + 0x98) = t5;
            if (this.faction == 0) goto L_20DC924;
            t6 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64(t3 + 0x58) == 0) goto L_20DC924;
            MEM32(MEM64(t3 + 0x58) + 0x94) = t6;
            if (this.faction == 0) goto L_20DC924;
            t7 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64(t3 + 0x58) == 0) goto L_20DC924;
            MEM32(MEM64(t3 + 0x58) + 0x9C) = t7;
            return t3;
            L_20DC924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DC4C8 Offset: 0x20DC4C8
        private Person FindPersonNotAttachedToFleet()
        {
            if ((*(0x3B0BB21) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20DC530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB21) = 1;
            L_20DC530:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20DC65C;
            if (MEM64(this.faction + 0x208) == 0) {
                x0 = MEM64(this.faction + 0x208);
                goto L_20DC65C;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(this.faction + 0x208));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20DC584:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20DC61C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20DC5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0b000;
            L_20DC5A8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DC584;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20DC650;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_IsPilot(x20);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20DC584;
            }
            if (this.aISettings == 0) {
                x0 = this.aISettings;
                goto L_20DC658;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(this.aISettings);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20DC614;
            }
            if (this.faction == 0) {
                x0 = t5;
                goto L_20DC654;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x88);
                goto L_20DC600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(this.faction + 0x88);
            L_20DC600:
            t6 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20DC584;
            }
            x0 = t6;
            L_20DC614:
            x19 = 5;
            goto L_20DC624;
            L_20DC61C:
            x19 = 6;
            x20 = 0;
            L_20DC624:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20DC630:
            return (x19 == 5 ? x20 : 0);
            L_20DC650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DC65C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DC684;
            L_20DC684:
            if (x1 != 1) {
                x19 = x0;
                goto L_20DC6B8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_20DC6C0;
            }
            x19 = 0;
            x20 = MEM64(t7);
            goto L_20DC630;
            L_20DC6B8:
            x20 = 0;
            goto L_20DC6CC;
            L_20DC6C0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20DC6CC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20DC6E4;
            _Unwind_Resume(x19);
            L_20DC6E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DCA4C Offset: 0x20DCA4C
        public int CountPeopleNotAttachedToFleet()
        {
            if ((*(0x3B0BB22) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_20DCAB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB22) = 1;
            x19 = 0x3b0b000;
            L_20DCAB4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20DCBD8;
            if (MEM64(this.faction + 0x208) == 0) {
                x0 = MEM64(this.faction + 0x208);
                goto L_20DCBD8;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(this.faction + 0x208));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20DCB0C:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20DCBA4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20DCB30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20DCB30:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DCB0C;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_20DCBCC;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_IsPilot(x21);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20DCB0C;
            }
            if (this.aISettings == 0) {
                x0 = this.aISettings;
                goto L_20DCBD0;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(this.aISettings);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20DCB9C;
            }
            if (this.faction == 0) {
                x0 = t5;
                goto L_20DCBD4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(this.faction + 0x88);
                goto L_20DCB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(this.faction + 0x88);
            L_20DCB88:
            t6 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20DCB0C;
            }
            x0 = t6;
            L_20DCB9C:
            x19 = (x19 + 1);
            goto L_20DCB0C;
            L_20DCBA4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20DCBB0:
            return x19;
            L_20DCBCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DCBD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DCBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DCBD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DCC00;
            L_20DCC00:
            if (x1 != 1) {
                x20 = x0;
                goto L_20DCC34;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20DCBB0;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_20DCC34:
            x21 = 0;
            goto L_20DCC40;
            L_20DCC40:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20DCC58;
            _Unwind_Resume(x20);
            L_20DCC58:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DCC64 Offset: 0x20DCC64
        public static PriorityQueue<Unit, float> get_IdleUnitCache()
        {
            if ((*(0x3B0BB23) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20DCC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB23) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20DCC94:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20DCCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20DCCA8:
            return MEM64(MEM64(x0 + 0xB8) + 0x8);
        }

        // RVA: 0x20D84D4 Offset: 0x20D84D4
        public void PopulatePilottedUnitsWithoutAFleet()
        {
            if ((*(0x3B0BB24) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20D8570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            *(0x3B0BB24) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D8570:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D8588;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D8588:
            if (*(0x3B0B421) != 0) {
                x24 = 0x3b0b000;
                goto L_20D85A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0B421) = 1;
            x24 = 0x3b0b000;
            L_20D85A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D85BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D85BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20D87A8;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20D87A8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 1);
            if (t1 == 0) goto L_20D8780;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x25 = 1;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            L_20D8634:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20D8774;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_20D8658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = 0x3b0b000;
            L_20D8658:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20D8634;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanUseShip(this, x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D8634;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_20D87A0;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(x21 + 0x88);
                goto L_20D8694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(x21 + 0x88);
            L_20D8694:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20D8634;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_20D87A4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x140);
                goto L_20D86C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0x140);
            L_20D86C0:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D8634;
            }
            t8 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(MEM64(x21 + 0x140));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t8;
                goto L_20D86F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t8;
            L_20D86F4:
            t9 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20D8634;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D8718;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D8718:
            if (MEM8(x24 + 0x421) != 0) goto L_20D872C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x421) = x25;
            L_20D872C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D8740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D8740:
            if (MEM64(x21 + 0x188) == 0) goto L_20D87AC;
            Pixelfactor.IP.Engine.Unit.get_CombatRating(MEM64(x21 + 0x188));
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20D87B0;
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM64(x21 + 0x188), MEM64(x28));
            goto L_20D8634;
            L_20D8774:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20D8780:
            return;
            L_20D87A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D87A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D87A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D87AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D87B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20D87F4;
            L_20D87F4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20D8828;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_20D8780;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_20D8828:
            x20 = 0;
            goto L_20D8834;
            L_20D8834:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20D884C;
            _Unwind_Resume(x19);
            L_20D884C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D8148 Offset: 0x20D8148
        public bool IsShipIgnored(Unit unit)
        {
            if ((*(0x3B0BB25) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_20D8178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BB25) = 1;
            L_20D8178:
            if (this.aISettings == 0) goto L_20D81A8;
            if (unit == 0) goto L_20D81A8;
            if (MEM64(this.aISettings + 0x20) == 0) {
                x0 = MEM64(this.aISettings + 0x20);
                goto L_20D81A8;
            }
            return System.Collections.Generic.HashSet<int>.Contains(MEM64(this.aISettings + 0x20), MEM32(unit + 0xD8)); // tail call
            L_20D81A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D00F0 Offset: 0x20D00F0
        public bool CanUseShip(Unit unit)
        {
            if ((*(0x3B0BB26) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_20D012C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB26) = 1;
            L_20D012C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsShipIgnored(this, unit);
            if ((t1 & 1) != 0) goto L_20D0188;
            if (unit == 0) {
                x0 = t1;
                goto L_20D0198;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_20D0198;
            }
            if (MEM64(MEM64(unit + 0xE0) + 0x20) == 0) {
                x0 = t1;
                goto L_20D0198;
            }
            if (MEM32(MEM64(MEM64(unit + 0xE0) + 0x20) + 0x18) < 1) goto L_20D0188;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20D0174;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20D0174:
            return Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(unit); // tail call
            L_20D0188:
            return 0;
            L_20D0198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DCCBC Offset: 0x20DCCBC
        public Fleet GetFirstIdleUsableGroup()
        {
            if ((*(0x3B0BB27) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20DCD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0BB27) = 1;
            L_20DCD20:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.faction == 0) goto L_20DCDE4;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20DCDE4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20DCD64:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20DCDB0;
            }
            if (this == 0) {
                x0 = t2;
                goto L_20DCDE0;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DCD64;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20DCD9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20DCD9C:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(this);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20DCD64;
            }
            x0 = t4;
            x21 = 4;
            goto L_20DCDB8;
            L_20DCDB0:
            x19 = 0;
            x21 = 5;
            L_20DCDB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20DCDC4:
            return (x21 == 4 ? x19 : 0);
            L_20DCDE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DCDE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DCDF8;
            L_20DCDF8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20DCE38;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_20DCE40;
            }
            x19 = 0;
            x21 = 0;
            goto L_20DCDC4;
            L_20DCE38:
            x20 = 0;
            goto L_20DCE4C;
            L_20DCE40:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20DCE4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20DCE6C;
            _Unwind_Resume(x19);
            L_20DCE6C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D0434 Offset: 0x20D0434
        public static bool CanOrderFleet(Fleet fleet)
        {
            if ((*(0x3B0BB28) & 1) != 0) {
                x19 = fleet;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20D0480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB28) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20D0480:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D0490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D0490:
            if (fleet == 0) goto L_20D0544;
            if (MEM8(fleet + 0xB8) != 0) goto L_20D051C;
            t1 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1C8))(fleet, MEM64(MEM64(fleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_20D051C;
            t2 = Pixelfactor.IP.Engine.Fleet.get_IsMobile(fleet);
            if ((t2 & 1) == 0) goto L_20D051C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D04D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D04D0:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.HasFleetOrderCooldownTimeElapsed(fleet);
            if ((t3 & 1) == 0) goto L_20D051C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x168);
                goto L_20D04F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x168);
            L_20D04F8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20D051C;
            t5 = Pixelfactor.IP.Engine.Fleet.get_IsAboutToEnterGate(fleet);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D052C;
            }
            L_20D051C:
            x0 = 0;
            L_20D0520:
            return x0;
            L_20D052C:
            if (MEM64(fleet + 0x180) == 0) goto L_20D0544;
            x0 = (MEM32(MEM64(fleet + 0x180) + 0x18) < 8 ? 1 : 0);
            goto L_20D0520;
            L_20D0544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CE2B4 Offset: 0x20CE2B4
        public static bool CanOrderFleetIgnoreOrderCooldown(Fleet fleet)
        {
            if ((*(0x3B0BB29) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20CE300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB29) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20CE300:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20CE310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20CE310:
            if (fleet == 0) goto L_20CE3A8;
            if (MEM8(fleet + 0xB8) != 0) goto L_20CE380;
            t1 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1C8))(fleet, MEM64(MEM64(fleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_20CE380;
            t2 = Pixelfactor.IP.Engine.Fleet.get_IsMobile(fleet);
            if ((t2 & 1) == 0) goto L_20CE380;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x168);
                goto L_20CE35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x168);
            L_20CE35C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20CE380;
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsAboutToEnterGate(fleet);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20CE390;
            }
            L_20CE380:
            x0 = 0;
            L_20CE384:
            return x0;
            L_20CE390:
            if (MEM64(fleet + 0x180) == 0) goto L_20CE3A8;
            x0 = (MEM32(MEM64(fleet + 0x180) + 0x18) < 8 ? 1 : 0);
            goto L_20CE384;
            L_20CE3A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DCEA8 Offset: 0x20DCEA8
        public static bool HasFleetOrderCooldownTimeElapsed(Fleet fleet)
        {
            if ((*(0x3B0BB2A) & 1) != 0) {
                x19 = fleet;
                goto L_20DCED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB2A) = 1;
            L_20DCED8:
            t1 = UnityEngine.Time.get_time();
            if (fleet == 0) goto L_20DCF78;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t1;
                f9 = MEM32(fleet + 0xA8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20DCF04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t1;
            f9 = MEM32(fleet + 0xA8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DCF04:
            if (*(0x3B067FB) != 0) goto L_20DCF24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DCF24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20DCF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20DCF38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20DCF78;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20DCF78;
            }
            if (MEM64(t2 + 0x2D0) == 0) {
                x0 = t2;
                goto L_20DCF78;
            }
            return ((f8 - f9) > MEM32(MEM64(t2 + 0x2D0) + 0x94) ? 1 : 0);
            L_20DCF78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D4FB8 Offset: 0x20D4FB8
        private void RepairFleets()
        {
            if ((*(0x3B0BB2B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20D5000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB2B) = 1;
            L_20D5000:
            if (this.faction == 0) goto L_20D5164;
            if (MEM64(this.faction + 0x1A8) == 0) goto L_20D5164;
            if (MEM32(MEM64(this.faction + 0x1A8) + 0x18) == 0) goto L_20D5154;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheckForRepairsTime) goto L_20D5154;
            t2 = UnityEngine.Time.get_time();
            t3 = UnityEngine.Random.Range(0, x1);
            this.nextCheckForRepairsTime = (t2 + t3);
            this.repairFleetIndex = (this.repairFleetIndex + 1);
            if (this.faction == 0) {
                x1 = (this.repairFleetIndex + 1);
                goto L_20D5164;
            }
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                x1 = (this.repairFleetIndex + 1);
                goto L_20D5164;
            }
            if ((this.repairFleetIndex + 1) < MEM32(MEM64(this.faction + 0x1A8) + 0x18)) {
                x0 = MEM64(this.faction + 0x1A8);
                x1 = (this.repairFleetIndex + 1);
                x20 = &slot(typeof(UnityEngine.Object));
                x8 = &slot(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
                goto L_20D5098;
            }
            this.repairFleetIndex = 0;
            x0 = MEM64(this.faction + 0x1A8);
            x1 = 0;
            x20 = &slot(typeof(UnityEngine.Object));
            x8 = &slot(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            L_20D5098:
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t4;
                goto L_20D50B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t4;
            L_20D50B8:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) != 0) goto L_20D5154;
            if (x20 == 0) {
                x0 = t5;
                goto L_20D5164;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_20D5154;
            t7 = Pixelfactor.IP.Engine.Fleet.GetCachedHealth(x20);
            t8 = Pixelfactor.IP.Engine.Fleet.GetCachedMaxHealth(x20);
            if (t7 < 0) goto L_20D513C;
            t9 = Pixelfactor.IP.Engine.Fleet.GetCachedShieldHealth(x20);
            t10 = Pixelfactor.IP.Engine.Fleet.GetCachedMaxShieldHealth(x20);
            if (t9 >= 0) goto L_20D5154;
            L_20D513C:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.TryRepairFleet(this, x20); // tail call
            L_20D5154:
            return;
            L_20D5164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D5168 Offset: 0x20D5168
        private void RearmFleets()
        {
            if ((*(0x3B0BB2C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20D519C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB2C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20D519C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20D51AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20D51AC:
            if (*(0x3B067FB) != 0) goto L_20D51CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20D51CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20D51E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20D51E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20D522C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= this.protectedFleetCached) goto L_20D5220;
            UnityEngine.Time.get_deltaTime();
            if (this.fleetRearmer == 0) goto L_20D522C;
            Pixelfactor.IP.Engine.Factions.FactionAIRearmer.Update(this.fleetRearmer, 0); // tail call
            return;
            L_20D5220:
            return;
            L_20D522C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DCF7C Offset: 0x20DCF7C
        public bool TryRepairFleet(Fleet fleet)
        {
            if ((*(0x3B0BB2D) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20DCFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB2D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20DCFB8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20DCFC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20DCFC8:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(fleet);
            if ((t1 & 1) == 0) goto L_20DD028;
            if (this.mercenaryHireInfo != 0) goto L_20DD028;
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x398))(this, fleet, MEM64(this.defendUnitCache + 0x3A0), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20DD028;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIRepairer.EvaluateFleetNeedsRepair(this.faction, fleet);
            if ((t3 & 1) == 0) goto L_20DD028;
            Pixelfactor.IP.Engine.Factions.FactionAIRepairer.RepairFleet(fleet, this, 0);
            x0 = 1;
            goto L_20DD02C;
            L_20DD028:
            x0 = 0;
            L_20DD02C:
            return x0;
        }

        // RVA: 0x20CC4B0 Offset: 0x20CC4B0
        internal void ProcessRequestForHelpInControlledSector(FactionAIBase factionAIRequestor, Faction attackingFaction, Unit attackedUnit, Sector attackSector)
        {
            if ((*(0x3B0BB2E) & 1) != 0) {
                x0 = this;
                x1 = factionAIRequestor;
                x19 = attackSector;
                x2 = attackingFaction;
                x20 = factionAIRequestor;
                x21 = this;
                x22 = attackingFaction;
                x23 = attackedUnit;
                x3 = attackedUnit;
                x4 = attackSector;
                goto L_20CC520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB2E) = 1;
            L_20CC520:
            if (factionAIRequestor == 0) goto L_20CC7AC;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20CC7AC;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(this.faction, MEM64(factionAIRequestor + 0xA8));
            if ((t1 >> 32) < 0) goto L_20CC790;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = (t1 >> 32);
                f9 = ?;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20CC560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = (t1 >> 32);
            f9 = ?;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20CC560:
            t2 = UnityEngine.Object.op_Inequality(attackedUnit, 0);
            if ((t2 & 1) == 0) goto L_20CC5DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20CC58C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20CC58C:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(attackedUnit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t3;
                goto L_20CC5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t3;
            L_20CC5B0:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_20CC5DC;
            t5 = Pixelfactor.IP.Engine.PersonExtensions.HasBounty(x23);
            f8 = ((t5 & 1) != 0 ? (f8 + f9) : f8);
            L_20CC5DC:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20CC7AC;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, attackingFaction);
            if (t6 == 0) goto L_20CC660;
            if (MEM32(t6 + 0x18) == 1) goto L_20CC790;
            if (MEM32(t6 + 0x18) == 1) goto L_20CC790;
            if (attackingFaction == 0) {
                x0 = t6;
                goto L_20CC7AC;
            }
            if (MEM32(attackingFaction + 0x1B4) != 8) {
                f0 = MEM32(t6 + 0x1C);
                f8 = (f8 - MEM32(t6 + 0x1C));
                x23 = t6;
                goto L_20CC62C;
            }
            f8 = ((f8 - MEM32(t6 + 0x1C)) + ?);
            goto L_20CC660;
            L_20CC62C:
            t7 = UnityEngine.Random.get_value();
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(x23, this.faction, 0);
            L_20CC660:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20CC7AC;
            }
            if (f8 <= ((MEM32(this.faction + 0x14C) * *(0x2B433B0)) + 0)) goto L_20CC790;
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetRecentDamageItem(this.faction, attackingFaction);
            if (t8 == 0) {
                f10 = 0;
                f9 = ((MEM32(this.faction + 0x14C) * *(0x2B433B0)) + 0);
                goto L_20CC698;
            }
            f10 = MEM32(t8 + 0x14);
            f9 = ((MEM32(this.faction + 0x14C) * *(0x2B433B0)) + 0);
            L_20CC698:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20CC7AC;
            }
            if (f10 <= 0) {
                x0 = this.faction;
                goto L_20CC6DC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(this.faction, attackingFaction, 0, 1, x4); // tail call
            return;
            L_20CC6DC:
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(x0, attackingFaction, 0, 1, x4);
            if (attackingFaction == 0) goto L_20CC7AC;
            t9 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(attackingFaction);
            if ((t9 & 1) == 0) goto L_20CC790;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20CC71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20CC71C:
            if (*(0x3B067FB) != 0) goto L_20CC73C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20CC73C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20CC750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20CC750:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CC7AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160);
                goto L_20CC7AC;
            }
            Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.OnFactionPissedAtPlayerForAttackingCivilians(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160), this.faction, MEM64(factionAIRequestor + 0xA8), attackSector); // tail call
            return;
            L_20CC790:
            return;
            L_20CC7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD03C Offset: 0x20DD03C
        public bool IsGroupActiveMercenaryGroup(Fleet fleet)
        {
            return (this.mercenaryHireInfo != 0 ? 1 : 0);
        }

        // RVA: 0x20DD04C Offset: 0x20DD04C
        public virtual bool CanRepairFleet(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20DD05C;
            }
            return Pixelfactor.IP.Engine.Fleet.get_IsMobile(fleet); // tail call
            L_20DD05C:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD064 Offset: 0x20DD064
        public virtual bool CanRearmFleet(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20DD074;
            }
            return Pixelfactor.IP.Engine.Fleet.get_IsMobile(fleet); // tail call
            L_20DD074:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DCE78 Offset: 0x20DCE78
        public static bool CanUseFleet(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = fleet;
                goto L_20DCEA4;
            }
            if (MEM8(fleet + 0xB8) == 0) goto L_20DCE94;
            return 0;
            L_20DCE94:
            goto MEM64(MEM64(x0) + 0x1C8); // indirect jump / switch
            L_20DCEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD07C Offset: 0x20DD07C
        private void OnFailedToAssignStrategyToFleet(Fleet fleet)
        {
            if ((*(0x3B0BB2F) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20DD0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB2F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DD0B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20DD0C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20DD0C0:
            if (*(0x3B067FB) != 0) goto L_20DD0E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DD0E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20DD0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20DD0F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DD12C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20DD12C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1AC) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1AC) + 1);
            if (fleet == 0) goto L_20DD12C;
            Pixelfactor.IP.Engine.Fleet.SafeDestroy(fleet); // tail call
            return;
            L_20DD12C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D7F78 Offset: 0x20D7F78
        public void AssignOrdersToIdleFleet(Fleet fleet)
        {
            if ((*(0x3B0BB30) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20D7FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB30) = 1;
            L_20D7FD0:
            if (fleet == 0) goto L_20D8144;
            if (MEM32(fleet + 0x40) != 0) goto L_20D8020;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule) + 0xE0) != 0) goto L_20D7FF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            L_20D7FF4:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.GetBestStrategyForFleet(fleet, this);
            MEM32(fleet + 0x40) = t1;
            if (t1 != 0) goto L_20D8020;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = t1;
                goto L_20D8144;
            }
            if (MEM32(MEM64(fleet + 0x128) + 0x18) >= 2) goto L_20D8130;
            L_20D8020:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateFleetHomeBase(this, fleet);
            if (MEM64(fleet + 0x168) == 0) goto L_20D8144;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryRepairFleet(this, fleet);
            if ((t2 & 1) != 0) goto L_20D8104;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(MEM64(fleet + 0x168) + 0x18);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20D8068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(MEM64(fleet + 0x168) + 0x18);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20D8068:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t3;
                goto L_20D808C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t3;
            L_20D808C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_20D80D0;
            if (x22 == 0) {
                x0 = t4;
                goto L_20D8144;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t4;
                goto L_20D8144;
            }
            if (MEM32(MEM64(x22 + 0xE0) + 0x38) == 0) goto L_20D80D0;
            t5 = Pixelfactor.IP.Engine.Fleet.AllControllersDockCooldownElapsed(fleet);
            if ((t5 & 1) == 0) goto L_20D80D0;
            Pixelfactor.IP.Engine.Fleet.UndockAll(fleet);
            L_20D80D0:
            if (MEM32(fleet + 0x40) == 0) goto L_20D8104;
            t6 = Pixelfactor.IP.Engine.Fleet.get_RecentlyTimedOutObjective(fleet);
            if ((t6 & 1) == 0) goto L_20D8114;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToTimedOutFleetInternal(this, fleet, x21); // tail call
            return;
            L_20D8104:
            return;
            L_20D8114:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToIdleFleetInternal(this, fleet, x21); // tail call
            return;
            L_20D8130:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFailedToAssignStrategyToFleet(this, fleet); // tail call
            return;
            L_20D8144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD1C0 Offset: 0x20DD1C0
        private void ValidateNewFleetStrategy(Fleet fleet)
        {
            if ((*(0x3B0BB31) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20DD2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.get_Keys()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitComponentHolder, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionStrategy));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.String.Join<FactionStrategy>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c.<ValidateNewFleetStrategy>b__245_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Assigning strategy to fleet {0} with no ships" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction AI {0} could not assign a strategy to fleet {1}. The fleet may be disbanded. Actionable strategies: {2} Fleet units: {3}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} was assigned a strategy {1} which ship {2} cannot perform" /* string literal */);
            *(0x3B0BB31) = 1;
            L_20DD2DC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20DD6DC;
            if (MEM32(fleet + 0x40) == 0) {
                x21 = MEM64(fleet + 0x128);
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_20DD48C;
            }
            if (MEM64(fleet + 0x128) == 0) goto L_20DD6DC;
            if (MEM32(MEM64(fleet + 0x128) + 0x18) != 0) {
                x21 = MEM64(fleet + 0x128);
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_20DD350;
            }
            t1 = System.String.Format("Assigning strategy to fleet {0} with no ships" /* string literal */, fleet);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t1;
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_20DD338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t1;
            x25 = &slot(typeof(UnityEngine.Debug));
            L_20DD338:
            UnityEngine.Debug.LogWarning(x21, this);
            if (MEM64(fleet + 0x128) == 0) goto L_20DD6DC;
            x21 = MEM64(fleet + 0x128);
            L_20DD350:
            t2 = System.Collections.Generic.List<object>.GetEnumerator(x21);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionStrategy));
            x27 = &slot("Fleet {0} was assigned a strategy {1} which ship {2} cannot perform" /* string literal */);
            x28 = 0x3b06000;
            L_20DD3A8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DD47C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20DD3CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20DD3CC:
            if (MEM8(x28 + 0x7FB) != 0) goto L_20DD3E0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x7FB) = x29;
            L_20DD3E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20DD3F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20DD3F4:
            if (x21 == 0) goto L_20DD6D4;
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(x21);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                x1 = t4;
                goto L_20DD6D8;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), t4);
            if ((MEM32(fleet + 0x40) & t5) != 0) {
                x0 = t5;
                goto L_20DD3A8;
            }
            local_8 = MEM32(fleet + 0x40);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t6 = System.String.Format(MEM64(x27), fleet, x0, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t6;
                goto L_20DD468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t6;
            L_20DD468:
            UnityEngine.Debug.LogWarning(x21, fleet);
            goto L_20DD3A8;
            L_20DD47C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20DD6B4;
            L_20DD48C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c);
                x26 = &slot(", " /* string literal */);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c));
                goto L_20DD4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c);
            x26 = &slot(", " /* string literal */);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c));
            L_20DD4B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(x26);
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20DD51C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = MEM64(x26);
                x23 = &slot(typeof(System.Func<UnitComponentHolder, string>));
                goto L_20DD4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            x22 = MEM64(x26);
            x23 = &slot(typeof(System.Func<UnitComponentHolder, string>));
            L_20DD4D8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20DD6DC;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c.<ValidateNewFleetStrategy>b__245_0()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_20DD51C:
            t7 = System.Linq.Enumerable.Select<object, object>(x21, x23);
            t8 = System.String.Join(x22, t7);
            if (MEM64(x20 + 0x48) == 0) {
                x0 = t8;
                goto L_20DD6DC;
            }
            if (MEM64(MEM64(x20 + 0x48) + 0x18) == 0) {
                x0 = MEM64(MEM64(x20 + 0x48) + 0x18);
                goto L_20DD6DC;
            }
            t9 = System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.get_Keys(MEM64(MEM64(x20 + 0x48) + 0x18));
            t10 = System.String.Join<Int32Enum>(MEM64(x26), t9);
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) {
                x23 = t10;
                goto L_20DD6DC;
            }
            if (MEM64(x20 + 0xA8) == 0) {
                x20 = MEM64(x20 + 0xA8);
                x21 = t8;
                x22 = x0;
                x23 = t10;
                goto L_20DD5C4;
            }
            il2cpp_helper_0xB0EA84(MEM64(x20 + 0xA8));
            if (x0 == 0) {
                x23 = t10;
                goto L_20DD6E4;
            }
            x20 = MEM64(x20 + 0xA8);
            x21 = t8;
            x22 = x0;
            x23 = t10;
            L_20DD5C4:
            if (MEM32(x22 + 0x18) == 0) goto L_20DD6E0;
            MEM64(x22 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x20);
            il2cpp_helper_0xB0EA84(fleet);
            if (x0 == 0) goto L_20DD6E4;
            if (MEM32(x22 + 0x18) <= 1) goto L_20DD6E0;
            MEM64(x22 + 0x28) = fleet;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), fleet);
            if (x23 == 0) goto L_20DD624;
            il2cpp_helper_0xB0EA84(x23);
            if (x0 == 0) goto L_20DD6E4;
            L_20DD624:
            if (MEM32(x22 + 0x18) <= 2) goto L_20DD6E0;
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            if (x21 == 0) goto L_20DD658;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_20DD6E4;
            L_20DD658:
            if (MEM32(x22 + 0x18) <= 3) goto L_20DD6E0;
            MEM64(x22 + 0x38) = x21;
            IL2CPP_WRITE_BARRIER((x22 + 0x38), x21);
            t11 = System.String.Format("Faction AI {0} could not assign a strategy to fleet {1}. The fleet may be disbanded. Actionable strategies: {2} Fleet units: {3}" /* string literal */, x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t11;
                goto L_20DD6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t11;
            L_20DD6A4:
            UnityEngine.Debug.LogWarning(x20, fleet);
            L_20DD6B4:
            return;
            L_20DD6D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DD6D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DD6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DD6E0:
            il2cpp_helper_0xB0EBC8(x0);
            L_20DD6E4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_20DD714;
            L_20DD714:
            if (x1 != 1) {
                x19 = x0;
                goto L_20DD74C;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_20DD6B4;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_20DD74C:
            x20 = 0;
            goto L_20DD758;
            L_20DD758:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20DD770;
            _Unwind_Resume(x19);
            L_20DD770:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20D1760 Offset: 0x20D1760
        private void UpdateFleetHomeBase(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20D17B8;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(fleet);
            if ((t1 & 1) == 0) {
                x19 = fleet;
                x20 = this;
                goto L_20D1790;
            }
            return;
            L_20D1790:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindBestHomeBaseForFleet(this, fleet, 0);
            MEM64(fleet + 0x158) = t2;
            IL2CPP_WRITE_BARRIER((fleet + 0x158), t2); // tail call
            return;
            L_20D17B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD130 Offset: 0x20DD130
        private void AssignOrdersToIdleFleetInternal(Fleet fleet, Unit groupLeaderUnit)
        {
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x3B8))(this, fleet, groupLeaderUnit, MEM64(this.defendUnitCache + 0x3C0), x4, x5, x6, x7);
            if (fleet == 0) {
                x0 = t1;
                goto L_20DD174;
            }
            Pixelfactor.IP.Engine.Fleet.AssignNextOrderIfNoCurrentOrder(fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFleetStance(this, fleet); // tail call
            return;
            L_20DD174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD77C Offset: 0x20DD77C
        protected virtual void AssignOrdersToIdleFleet(Fleet fleet, Unit groupLeaderUnit)
        {
            if ((*(0x3B0BB32) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = groupLeaderUnit;
                x20 = this;
                goto L_20DD8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<SectorFinder.SectorResult>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.CanEquipmentDealerParkAtStation()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionStrategy));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorFinder.SectorResult, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass248_0.<AssignOrdersToIdleFleet>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass248_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousBountyHunterOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTradeOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTransportPassengersOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MineOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT("Don't know how to assign fleet with strategy: {0}" /* string literal */);
            *(0x3B0BB32) = 1;
            L_20DD8FC:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (fleet == 0) goto L_20DE0B0;
            t1 = Pixelfactor.IP.Engine.Fleet.GetCachedTradableCargoLoad(fleet);
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedTotalCargoCapacity(fleet);
            if ((t1 / t2) <= *(0x2ADDD84)) goto L_20DD950;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderSellCargo(x0, fleet, 0, x3);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DD97C;
            }
            goto L_20DE044;
            L_20DD950:
            t4 = Pixelfactor.IP.Engine.Fleet.GetCachedIncompatibleEquipmentValue(fleet);
            if (t4 <= 0) goto L_20DD97C;
            if (MEM32(fleet + 0x40) == 8) goto L_20DD97C;
            Pixelfactor.IP.Engine.Core.FleetExtensions.DumpAllIncompatibleAmmo(fleet);
            L_20DD97C:
            if (MEM32(fleet + 0x40) <= 0x20) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DDA5C;
            }
            if (MEM32(fleet + 0x40) <= 0x80) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DDAA8;
            }
            if (MEM32(fleet + 0x40) == 0x100) goto L_20DDC78;
            if (MEM32(fleet + 0x40) != 0x200) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DDB1C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetToEscort(this, fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t5;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_20DD9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t5;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_20DD9D8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20DE044;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToProtectFleet(t6, fleet, x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20DDA08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20DDA08:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20DDA24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20DDA24:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DDA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DDA38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DE0B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20DE0B0;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x78) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x78) + 1);
            goto L_20DE044;
            L_20DDA5C:
            if (x8 <= 8) goto L_20DDAE8;
            if (x8 == 0x10) goto L_20DDB80;
            if (x8 != 0x20) goto L_20DDB1C;
            t7 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t7 == 0) {
                x0 = t7;
                goto L_20DE0B0;
            }
            MEM32(t7 + 0x48) = 3;
            t8 = INDIRECT_CALL(MEM64(MEM64(t7) + 0x178))(t7, MEM64(MEM64(t7) + 0x180), x2, x3, x4, x5, x6, x7);
            MEM32(t7 + 0x30) = f0;
            x20 = t7;
            goto L_20DDDC8;
            L_20DDAA8:
            if (x8 == 0x40) goto L_20DDC84;
            if (x8 != 0x80) goto L_20DDB1C;
            t9 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = t9;
                goto L_20DE0B0;
            }
            MEM8(MEM64(fleet + 0xC8) + 0x1C) = 1;
            if (t9 == 0) {
                x0 = t9;
                x1 = t9;
                goto L_20DE0B0;
            }
            x1 = t9;
            x8 = 3;
            goto L_20DE020;
            L_20DDAE8:
            if ((x8 - 1) > 7) goto L_20DDB1C;
            goto (0x20ddb0c + MEM16(0x2b4463e[(x8 - 1)])); // indirect jump / switch
            L_20DDB1C:
            local_18 = x8;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.Factions.FactionStrategy));
            t10 = System.String.Format("Don't know how to assign fleet with strategy: {0}" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t10;
                goto L_20DDB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t10;
            L_20DDB70:
            UnityEngine.Debug.LogWarning(x19);
            goto L_20DE044;
            L_20DDB80:
            if (MEM64(x20 + 0xA8) == 0) goto L_20DE0B0;
            if (MEM64(MEM64(x20 + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
                goto L_20DE0B0;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetCountOfDiscoveredUnitsByType(MEM64(MEM64(x20 + 0xA8) + 0xA0), 0x10);
            if (t11 == 0) {
                x0 = t11;
                goto L_20DDC78;
            }
            t12 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t12 == 0) {
                x0 = t12;
                goto L_20DE0B0;
            }
            MEM32(t12 + 0x48) = 2;
            MEM32(t12 + 0x38) = 1;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t12;
                goto L_20DE0B0;
            }
            MEM32(t12 + 0x70) = (MEM32(MEM64(x20 + 0xA8) + 0x150) < 0 ? (MEM32(MEM64(x20 + 0xA8) + 0x150) < 0 ? 2 : 3) : 0);
            t13 = INDIRECT_CALL(MEM64(MEM64(t12) + 0x178))(t12, MEM64(MEM64(t12) + 0x180), x2, x3, x4, x5, x6, x7);
            MEM32(t12 + 0x30) = f0;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x19, t12, 1);
            t14 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t14 == 0) {
                x0 = t14;
                goto L_20DE0B0;
            }
            MEM32(t14 + 0x38) = 1;
            MEM8(t14 + 0x78) = 0;
            MEM32(t14 + 0x48) = 4;
            t15 = INDIRECT_CALL(MEM64(MEM64(t14) + 0x178))(t14, MEM64(MEM64(t14) + 0x180), x2, x3, x4, x5, x6, x7);
            MEM32(t14 + 0x30) = f0;
            MEM16(t14 + 0x54) = 0x100;
            MEM32(t14 + 0x68) = 0x3d4c;
            x20 = t14;
            goto L_20DDDC8;
            L_20DDC78:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignExploreOrder(x0, x19);
            goto L_20DE044;
            L_20DDC84:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_20DE0B0;
            System.Func<object, bool>.ctor(x0, 0, methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.CanEquipmentDealerParkAtStation()));
            local_0 = x0;
            local_8 = 0;
            t16 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.CreatePatrolObjective(MEM64(x19 + 0x148), MEM64(x19 + 0x20), 2, 2, 1, 1, 4, 1);
            if (t16 == 0) {
                x0 = t16;
                goto L_20DE0B0;
            }
            MEM32(t16 + 0x24) = 0x3e4c;
            t17 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x3F8))(x20, t16, MEM64(MEM64(x20) + 0x400), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x19, t16, 1);
            t18 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t18;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20DDD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t18;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20DDD54:
            if (*(0x3B07B16) != 0) goto L_20DDD74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20DDD74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20DDD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20DDD88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20DE0B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20DE0B0;
            if (x20 == 0) goto L_20DE0B0;
            MEM32(x20 + 0x38) = 1;
            MEM32(x20 + 0x54) = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D8);
            MEM32(x20 + 0x30) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D8) + MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D8));
            MEM32(x20 + 0x24) = 0x3e4c;
            L_20DDDC8:
            x0 = x19;
            x1 = x20;
            x2 = 1;
            goto L_20DE030;
            L_20DE020:
            MEM32(x1 + 0x48) = x8;
            MEM32(x1 + 0x30) = 0;
            x0 = x19;
            x2 = 1;
            L_20DE030:
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x0, x1, x2);
            t19 = UnityEngine.Time.get_time();
            MEM32(x19 + 0xA8) = t19;
            L_20DE044:
            return;
            L_20DE0B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DE0F0;
            L_20DE0F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_20DE12C;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x30));
            if (MEM64(t20) == 0) goto L_20DE044;
            il2cpp_helper_0xAF5570(MEM64(t20));
            x19 = x0;
            L_20DE12C:
            x20 = 0;
            goto L_20DE138;
            L_20DE138:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_20DE158;
            _Unwind_Resume(x19);
            L_20DE158:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DE328 Offset: 0x20DE328
        private void AssignExploreOrder(Fleet fleet)
        {
            if ((*(0x3B0BB33) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
                goto L_20DE35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            *(0x3B0BB33) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            L_20DE35C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20DE3A8;
            }
            MEM32(t1 + 0x48) = 3;
            MEM32(t1 + 0x30) = 0x44160000;
            if (fleet == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20DE3A8;
            }
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return;
            L_20DE3A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DE97C Offset: 0x20DE97C
        public virtual bool RequestCapture(Unit unit)
        {
            return 1;
        }

        // RVA: 0x20DE804 Offset: 0x20DE804
        private MoveToOrder OrderMoveToRandomSectorPosition(Fleet fleet, Sector randomSectorWithHostiles)
        {
            if ((*(0x3B0BB34) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x2 = randomSectorWithHostiles;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                x21 = randomSectorWithHostiles;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
                goto L_20DE864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0BB34) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            L_20DE864:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20DE978;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x30) = randomSectorWithHostiles;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), randomSectorWithHostiles);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t1;
                x22 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20DE8B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t1;
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20DE8B4:
            if (*(0x3B07B16) != 0) goto L_20DE8D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20DE8D4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20DE8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20DE8E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20DE978;
            t2 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(randomSectorWithHostiles, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3);
            MEM64(x22 + 0x14) = f0;
            MEM64(x22 + 0x1C) = f1;
            MEM32(x22 + 0x1C) = f2;
            if (x20 == 0) {
                x0 = t2;
                goto L_20DE978;
            }
            MEM64(x20 + 0x70) = x22;
            IL2CPP_WRITE_BARRIER((x20 + 0x70), x22);
            MEM32((x20 + 0x70) - 0x40) = 0x447a0000;
            if (fleet == 0) goto L_20DE978;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, x20, 1);
            t3 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t3;
            return x20;
            L_20DE978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DE3F0 Offset: 0x20DE3F0
        private Fleet GetFleetToEscort(Fleet fleet)
        {
            if ((*(0x3B0BB35) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20DE49C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB35) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20DE49C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_48 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DE4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DE4BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20DE6F0;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x18));
            if (this.faction == 0) goto L_20DE6F0;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20DE6F0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x28 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            L_20DE534:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20DE5DC;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_20DE6E8;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x3B0B000) + 0x1C8))(0x3b0b000, MEM64(*(0x3B0B000) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DE534;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_20DE570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = 0x3b0b000;
            L_20DE570:
            t4 = UnityEngine.Object.op_Inequality(x21, fleet);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20DE534;
            }
            if (MEM32(x21 + 0x40) != 0x200) {
                x0 = t4;
                goto L_20DE534;
            }
            t5 = Pixelfactor.IP.Engine.Core.FleetExtensions.IsEscortingFleet(x21, (sp + 0x48));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20DE534;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DE5B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DE5B8:
            if (0 == 0) goto L_20DE6F8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20DE6FC;
            }
            t6 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x0 + 0xB8) + 0x18), *(0x198));
            x0 = t6;
            goto L_20DE534;
            L_20DE5DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20DE5E8:
            if (this.faction == 0) goto L_20DE6F0;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20DE6F0;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            L_20DE614:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20DE6B4;
            }
            if (this == 0) {
                x0 = t8;
                goto L_20DE6EC;
            }
            t9 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x1C8))(this, MEM64(this.defendUnitCache + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20DE614;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20DE650;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20DE650:
            t10 = UnityEngine.Object.op_Inequality(fleet, this);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20DE614;
            }
            if (this.attackModule == 4) goto L_20DE680;
            if (this.attackModule == 0x80) goto L_20DE680;
            if (this.attackModule != 0x10) {
                x0 = t10;
                goto L_20DE614;
            }
            L_20DE680:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20DE694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20DE694:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20DE6F4;
            }
            t11 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x18), MEM32(this + 0x198));
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_20DE614;
            }
            x0 = t11;
            goto L_20DE6B8;
            L_20DE6B4:
            x20 = 0;
            L_20DE6B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            return x20;
            L_20DE6E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DE6EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DE6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DE6F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DE6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DE6FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DE7A0;
            L_20DE7A0:
            if (x1 != 1) {
                x21 = x0;
                goto L_20DE7D4;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_20DE5E8;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_20DE7D4:
            x22 = 0;
            goto L_20DE7E0;
            L_20DE7E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_20DE7F8;
            _Unwind_Resume(x21);
            L_20DE7F8:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DE984 Offset: 0x20DE984
        protected virtual void AssignOrdersToScavengeFleet(Fleet fleet)
        {
            if (this.faction == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20DEA14;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderSellCargo(this, fleet, 1, x3);
            if ((t1 & 1) != 0) goto L_20DE9F4;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderScavengerFleetToRespondToDistressCall(this, fleet);
            if ((t2 & 1) != 0) goto L_20DE9F4;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderScavengerToRecentlyDestroyedShip(this, fleet);
            if ((t3 & 1) == 0) {
                x19 = this;
                x20 = fleet;
                goto L_20DEA00;
            }
            L_20DE9F4:
            return;
            L_20DEA00:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignScavengerOrders(this, fleet); // tail call
            return;
            L_20DEA14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DEB60 Offset: 0x20DEB60
        private bool TryOrderScavengerToRecentlyDestroyedShip(Fleet fleet)
        {
            if ((*(0x3B0BB36) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                x21 = 0x3b0b000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass255_0));
                goto L_20DEC78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<DestroyedUnitInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<DestroyedUnitInfo, double>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<SectorFinder.SectorResult, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorFinder.SectorResult, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<DestroyedUnitInfo, double>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorFinder.SectorResult>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorFinder.SectorResult>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DestroyedUnitInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c.<TryOrderScavengerToRecentlyDestroyedShip>b__255_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass255_0.<TryOrderScavengerToRecentlyDestroyedShip>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass255_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c));
            *(0x3B0BB36) = 1;
            x21 = 0x3b0b000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass255_0));
            L_20DEC78:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20DF0D8;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass255_0.ctor(x0);
            MEM64(x0 + 0x10) = fleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), fleet);
            if (MEM64((x0 + 0x10)) == 0) {
                x21 = (x0 + 0x10);
                goto L_20DF0D8;
            }
            local_0 = 0;
            System.Nullable<int>.ctor(sp, 2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x19 = MEM64(MEM64((x0 + 0x10)) + 0x20);
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = this.faction;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_20DECE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x19 = MEM64(MEM64((x0 + 0x10)) + 0x20);
            x21 = (x0 + 0x10);
            x22 = x0;
            x23 = this.faction;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_20DECE8:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x19, 0, x23, 0);
            if (MEM64(x22 + 0x18) != 0) {
                x19 = MEM64(MEM64(MEM64(x24) + 0xB8));
                x23 = MEM64(x22 + 0x18);
                goto L_20DED58;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorFinder.SectorResult, int>));
            if (x0 == 0) {
                x19 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_20DF0D8;
            }
            System.Func<SectorFinder.SectorResult, int>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c__DisplayClass255_0.<TryOrderScavengerToRecentlyDestroyedShip>b__0()));
            MEM64(x22 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x0);
            x19 = MEM64(MEM64(MEM64(x24) + 0xB8));
            x23 = x0;
            L_20DED58:
            t1 = System.Linq.Enumerable.OrderBy<SectorFinder.SectorResult, int>(x19, x23);
            if (t1 == 0) {
                x0 = t1;
                goto L_20DF0D8;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorFinder.SectorResult>);
                x19 = t1;
                goto L_20DEDB0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorFinder.SectorResult>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_20DED98:
            if (MEM64(x10 - 0x8) == x1) goto L_20DEDC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DED98;
            }
            L_20DEDB0:
            il2cpp_helper_0xB00148(x19);
            goto L_20DEDCC;
            L_20DEDC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DEDCC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_20DF0DC;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorFinder.SectorResult>));
            x26 = 1;
            x27 = 0x3b06000;
            x28 = &slot(methodof(System.Linq.Enumerable.OrderByDescending<DestroyedUnitInfo, double>()));
            L_20DEE10:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20DEE40;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20DEE28:
            if (MEM64(x10 - 0x8) == x1) goto L_20DEE50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DEE28;
            }
            L_20DEE40:
            il2cpp_helper_0xB00148(x19);
            goto L_20DEE5C;
            L_20DEE50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DEE5C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20DF030;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20DEE9C;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20DEE84:
            if (MEM64(x10 - 0x8) == x1) goto L_20DEEAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DEE84;
            }
            L_20DEE9C:
            il2cpp_helper_0xB00148(x19);
            goto L_20DEEB8;
            L_20DEEAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DEEB8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = t4;
                goto L_20DEED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = t4;
            L_20DEED8:
            if (MEM8(x27 + 0x7FB) != 0) goto L_20DEEEC;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0x7FB) = x26;
            L_20DEEEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20DEF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20DEF00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DF0D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E0);
                goto L_20DF0D4;
            }
            t5 = Pixelfactor.IP.Engine.Core.DestroyedUnitInfoController.GetDestroyedInSector(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E0), x23);
            if (t5 == 0) {
                x0 = t5;
                goto L_20DEE10;
            }
            if (MEM32(t5 + 0x18) < 1) {
                x0 = t5;
                goto L_20DEE10;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = t5;
                x8 = local_b0;
                goto L_20DEF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = t5;
            x8 = local_b0;
            L_20DEF4C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20DEFBC;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_20DEF6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = local_b0;
            L_20DEF6C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DestroyedUnitInfo, double>));
            if (x0 == 0) goto L_20DF0EC;
            System.Func<object, double>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionAIBase.<>c.<TryOrderScavengerToRecentlyDestroyedShip>b__255_1()));
            MEM64(MEM64(local_b0 + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(local_b0 + 0xB8) + 0x10), x0);
            x22 = x0;
            L_20DEFBC:
            t6 = System.Linq.Enumerable.OrderByDescending<object, double>(x23, x22);
            t7 = System.Linq.Enumerable.First<object>(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_20DF0E8;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToScavengerInSector(this, MEM64(x21), MEM64(t7 + 0x30), 0);
            if (x19 != 0) {
                x20 = 1;
                x21 = 0;
                x22 = 6;
                goto L_20DF040;
            }
            x20 = 1;
            x21 = 0;
            x22 = 6;
            goto L_20DF0A0;
            L_20DF030:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x22 = 7;
                goto L_20DF0A0;
            }
            x20 = 0;
            x21 = 0;
            x22 = 7;
            L_20DF040:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20DF078;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20DF060:
            if (MEM64(x10 - 0x8) == x1) goto L_20DF088;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DF060;
            }
            L_20DF078:
            il2cpp_helper_0xB00148(x19);
            goto L_20DF094;
            L_20DF088:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DF094:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_20DF0A0:
            if (x21 != 0) goto L_20DF0E0;
            return ((x22 == 6 ? 1 : 0) & x20);
            L_20DF0D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DF0D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DF0D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DF0DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DF0E0:
            il2cpp_helper_0xAF5570(x21);
            L_20DF0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DF0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DF12C;
            L_20DF12C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20DF15C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            if (x19 != 0) {
                x0 = t10;
                x20 = 0;
                x21 = MEM64(t9);
                x22 = 0;
                goto L_20DF040;
            }
            x0 = t10;
            x20 = 0;
            x21 = MEM64(t9);
            x22 = 0;
            goto L_20DF0A0;
            L_20DF15C:
            if (x19 == 0) {
                x21 = 0;
                goto L_20DF1C4;
            }
            x21 = 0;
            L_20DF164:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20DF19C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20DF184:
            if (MEM64(x10 - 0x8) == x1) goto L_20DF1AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20DF184;
            }
            L_20DF19C:
            il2cpp_helper_0xB00148(x19);
            goto L_20DF1B8;
            L_20DF1AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20DF1B8:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20DF1C4:
            if (x21 != 0) goto L_20DF1D0;
            _Unwind_Resume(x20);
            L_20DF1D0:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_20DF164;
            }
            x20 = x0;
            goto L_20DF1C4;
        }

        // RVA: 0x20DEA18 Offset: 0x20DEA18
        private bool TryOrderScavengerFleetToRespondToDistressCall(Fleet fleet)
        {
            if ((*(0x3B0BB37) & 1) != 0) {
                x19 = this;
                x20 = fleet;
                goto L_20DEA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0BB37) = 1;
            L_20DEA80:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetRespondableDistressCallForScavenge(this, fleet);
            local_18 = t1;
            if ((t1 & 0xff) == 0) goto L_20DEB44;
            t2 = System.Nullable<int>.get_Value((sp + 0x18));
            if (this.recentDistressCalls == 0) {
                x0 = t2;
                goto L_20DEB5C;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.recentDistressCalls, t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_20DEB5C;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToScavengerInSector(this, fleet, MEM64(t3 + 0x48), 0);
            t4 = System.Nullable<int>.get_Value((sp + 0x18));
            if (this.recentDistressCalls == 0) {
                x0 = t4;
                goto L_20DEB5C;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.recentDistressCalls, t4);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TrimInvalidDistressCalls(this);
            x0 = 1;
            goto L_20DEB48;
            L_20DEB44:
            x0 = 0;
            L_20DEB48:
            return x0;
            L_20DEB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF1E8 Offset: 0x20DF1E8
        private void OrderFleetToScavengerInSector(Fleet fleet, Sector sector, Nullable<Vector3> customSectorPosition)
        {
            local_18 = x4;
            local_20 = x24;
            local_10 = customSectorPosition;
            if ((*(0x3B0BB38) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x2 = sector;
                x20 = customSectorPosition;
                x21 = this;
                x22 = sector;
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
                x3 = customSectorPosition;
                goto L_20DF268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            *(0x3B0BB38) = 1;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            L_20DF268:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20DF3AC;
            }
            MEM64(t1 + 0x60) = sector;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), sector);
            MEM32((t1 + 0x60) - 0x30) = 0x44160000;
            MEM32((t1 + 0x60) - 0x28) = 1;
            if (this.faction == 0) goto L_20DF3AC;
            MEM32(t1 + 0x54) = (MEM32(this.faction + 0x150) < 0 ? (MEM32(this.faction + 0x150) < 0 ? 2 : 3) : 0);
            MEM32(t1 + 0x24) = 0x3e4c;
            if (fleet == 0) goto L_20DF3AC;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(fleet);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            if ((customSectorPosition & 0xff) == 0) goto L_20DF388;
            System.Nullable<Vector3>.get_Value((sp + 0x10));
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            if (MEM64(fleet + 0x110) == 0) {
                x20 = MEM64(fleet + 0x110);
                goto L_20DF3AC;
            }
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder);
                x20 = MEM64(fleet + 0x110);
                goto L_20DF3B0;
            }
            if (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder);
                x20 = MEM64(fleet + 0x110);
                goto L_20DF3B0;
            }
            MEM64(MEM64(fleet + 0x110) + 0x50) = 0;
            x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder);
            L_20DF388:
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return;
            L_20DF3AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DF3B0:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x20DF3B8 Offset: 0x20DF3B8
        protected virtual void AssignOrdersToWarFleet(Fleet fleet)
        {
            if ((*(0x3B0BB39) & 1) != 0) {
                x19 = fleet;
                x20 = this;
                goto L_20DF3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BB39) = 1;
            L_20DF3FC:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderNavalGroupToRespondToDistressCall(this, fleet);
            if ((t1 & 1) == 0) goto L_20DF48C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20DF424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20DF424:
            if (*(0x3B067FB) != 0) goto L_20DF444;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20DF444:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20DF458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20DF458:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20DF58C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20DF58C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x20) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x20) + 1);
            L_20DF478:
            return;
            L_20DF48C:
            t2 = UnityEngine.Random.get_value();
            if (MEM64(x20 + 0xE0) == 0) goto L_20DF58C;
            if (t2 <= MEM32(MEM64(x20 + 0xE0) + 0x58)) goto L_20DF4C4;
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x338))(x20, x19, MEM64(MEM64(x20) + 0x340), x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) goto L_20DF478;
            L_20DF4C4:
            t4 = UnityEngine.Random.get_value();
            if (MEM64(x20 + 0xE0) == 0) goto L_20DF58C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t4;
                f9 = MEM32(MEM64(x20 + 0xE0) + 0x58);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20DF4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t4;
            f9 = MEM32(MEM64(x20 + 0xE0) + 0x58);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20DF4F4:
            if (*(0x3B07B16) != 0) goto L_20DF514;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20DF514:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20DF528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20DF528:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20DF58C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20DF58C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20DF58C;
            if (f8 >= 0) goto L_20DF564;
            if (MEM64(x20 + 0x40) == 0) {
                x0 = MEM64(x20 + 0x40);
                goto L_20DF58C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.QueueAttackSearch(MEM64(x20 + 0x40), x19);
            L_20DF564:
            goto MEM64(MEM64(x20) + 0x408); // indirect jump / switch
            L_20DF58C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CE450 Offset: 0x20CE450
        public bool TryOrderFleetToAttackTarget(Fleet fleet, Unit targetUnit)
        {
            if ((*(0x3B0BB3A) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = targetUnit;
                x21 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20CE494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB3A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20CE494:
            local_c = 0;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderFleetToAttackInternal(x0, fleet, targetUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CE4B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CE4B4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_20CE4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_20CE4D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20CE4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20CE4E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CE71C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= ?) goto L_20CE5C0;
            if (fleet == 0) goto L_20CE71C;
            if (MEM8(fleet + 0x160) != 0) goto L_20CE5C0;
            if (MEM32(fleet + 0x178) <= ?) goto L_20CE5C0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.AttackTargetRequiresBroadcast(x0, targetUnit, (sp + 12));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20CE5C0;
            }
            if (this.faction == 0) {
                x0 = t1;
                goto L_20CE71C;
            }
            t2 = UnityEngine.Random.get_value();
            if (t2 >= 0) goto L_20CE5C0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CE564;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CE564:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20CE580;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20CE580:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20CE594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20CE594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CE71C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20);
                goto L_20CE71C;
            }
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastAttack(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20), this.faction, fleet, targetUnit, 0);
            L_20CE5C0:
            if (this.faction == 0) goto L_20CE71C;
            if (MEM32(this.faction + 0x1B4) == 0x40) goto L_20CE640;
            if (MEM32(this.faction + 0x1B4) != 0x20) goto L_20CE6A4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CE5EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CE5EC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20CE608;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20CE608:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20CE61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20CE61C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CE71C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20CE71C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x34) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x34) + 1);
            goto L_20CE704;
            L_20CE640:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CE650;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CE650:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20CE66C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20CE66C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20CE680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20CE680:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CE71C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20CE71C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x38) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x38) + 1);
            goto L_20CE704;
            L_20CE6A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CE6B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CE6B4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20CE6D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20CE6D0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20CE6E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20CE6E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CE71C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20CE71C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x3C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x3C) + 1);
            L_20CE704:
            return 1;
            L_20CE71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF5DC Offset: 0x20CF5DC
        public bool RequestFleetToSearchForAttackTargets(Fleet fleet)
        {
            if (this.attackModule == 0) {
                x0 = this.attackModule;
                x1 = fleet;
                goto L_20CF5F8;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.QueueAttackSearch(this.attackModule, fleet);
            return 1;
            L_20CF5F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF644 Offset: 0x20DF644
        private bool AttackTargetRequiresBroadcast(Unit targetUnit, out float probabilityOfSendMultiplier)
        {
            if ((*(0x3B0BB3B) & 1) != 0) {
                x0 = this;
                x1 = targetUnit;
                x19 = probabilityOfSendMultiplier;
                x2 = probabilityOfSendMultiplier;
                x20 = targetUnit;
                goto L_20DF674;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB3B) = 1;
            L_20DF674:
            MEM32(probabilityOfSendMultiplier) = 0x3f800000;
            if (targetUnit == 0) goto L_20DF704;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(targetUnit);
            if (t1 == 2) goto L_20DF6BC;
            if (t1 != 1) goto L_20DF6F4;
            if (MEM64(targetUnit + 0xE0) == 0) {
                x0 = t1;
                goto L_20DF704;
            }
            x0 = (MEM32(MEM64(targetUnit + 0xE0) + 0x64) > 0x7 ? 1 : 0);
            goto L_20DF6F8;
            L_20DF6BC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20DF6D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20DF6D4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(targetUnit);
            if ((t2 & 1) == 0) goto L_20DF6EC;
            MEM32(probabilityOfSendMultiplier) = 0x3f000000;
            L_20DF6EC:
            x0 = 1;
            goto L_20DF6F8;
            L_20DF6F4:
            x0 = 0;
            L_20DF6F8:
            return x0;
            L_20DF704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF708 Offset: 0x20DF708
        protected virtual void AssignDefaultOrderMaxDuration(FleetOrder fleetOrder)
        {
            if (fleetOrder == 0) {
                x0 = this;
                x1 = fleetOrder;
                goto L_20DF75C;
            }
            if (MEM32(fleetOrder + 0x30) != 0) goto L_20DF750;
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x178))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x180), x2, x3, x4, x5, x6, x7);
            t2 = UnityEngine.Random.Range(0, x1);
            MEM32(fleetOrder + 0x30) = (f0 * t2);
            L_20DF750:
            return;
            L_20DF75C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF760 Offset: 0x20DF760
        protected virtual void OrderPatrol(Fleet fleet)
        {
            if ((*(0x3B0BB3C) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20DF798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB3C) = 1;
            L_20DF798:
            if (fleet == 0) goto L_20DF91C;
            if (MEM64(fleet + 0x148) == 0) goto L_20DF91C;
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
                goto L_20DF91C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPatrolSettingsOrDefault(MEM64(MEM64(fleet + 0x148) + 0x1A0));
            if (this.faction == 0) {
                x0 = t1;
                goto L_20DF91C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_ControlledSectorCount(this.faction);
            if (t2 == 0) {
                x21 = t1;
                goto L_20DF7E0;
            }
            t3 = UnityEngine.Random.get_value();
            if (t3 >= 0) {
                x21 = t1;
                goto L_20DF82C;
            }
            x21 = t1;
            L_20DF7E0:
            t4 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(fleet);
            if (x21 == 0) {
                x0 = t4;
                goto L_20DF91C;
            }
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = t4;
                goto L_20DF91C;
            }
            local_0 = 0;
            local_8 = 0;
            t5 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.CreatePatrolObjective(MEM64(fleet + 0x148), t4, MEM32(x21 + 0x1C), MEM32(x21 + 0x18), MEM32(x21 + 0x20), MEM32(x21 + 0x24), (MEM32(MEM64(fleet + 0xC8) + 0x34) >= 0 ? MEM32(MEM64(fleet + 0xC8) + 0x34) : 3), 1);
            x0 = t5;
            goto L_20DF874;
            L_20DF82C:
            t6 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(fleet);
            if (x21 == 0) {
                x0 = t6;
                goto L_20DF91C;
            }
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = t6;
                goto L_20DF91C;
            }
            local_0 = 0;
            local_8 = 0;
            t7 = Pixelfactor.IP.Engine.Factions.Npc.BorderPatrolRouteCreator.TryCreate(MEM64(fleet + 0x148), t6, MEM32(x21 + 0x1C), MEM32(x21 + 0x18), MEM32(x21 + 0x20), MEM32(x21 + 0x24), (MEM32(MEM64(fleet + 0xC8) + 0x34) >= 0 ? MEM32(MEM64(fleet + 0xC8) + 0x34) : 3), 1);
            x0 = t7;
            L_20DF874:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                goto L_20DF890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            L_20DF890:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_20DF908;
            if (x21 == 0) {
                x0 = t8;
                goto L_20DF91C;
            }
            MEM32(x21 + 0x24) = 0x3e4c;
            t9 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x3F8))(this, x21, MEM64(this.defendUnitCache + 0x400), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x238))(x21, MEM64(MEM64(x21) + 0x240), x2, x3, x4, x5, x6, x7);
            if (t10 < 2) goto L_20DF908;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, x21, 1);
            t11 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t11;
            L_20DF908:
            return;
            L_20DF91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF590 Offset: 0x20DF590
        public bool TryOrderFleetToAttackInternal(Fleet fleet, Unit targetUnit)
        {
            if ((*(0x3B0BB3D) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x2 = targetUnit;
                x20 = targetUnit;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
                goto L_20DF5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            *(0x3B0BB3D) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            L_20DF5CC:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20DF640;
            }
            MEM64(t1 + 0x60) = targetUnit;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), targetUnit);
            MEM32((t1 + 0x60) - 0x28) = 1;
            MEM32((t1 + 0x60) - 0xC) = 0x41200000;
            MEM32((t1 + 0x60) - 0x30) = 0x44160000;
            if (fleet == 0) goto L_20DF640;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return 1;
            L_20DF640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF920 Offset: 0x20DF920
        private static bool CanEquipmentDealerParkAtStation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_20DF944;
            }
            if (MEM64(unit + 0xA8) == 0) goto L_20DF944;
            return (MEM32(MEM64(unit + 0xA8) + 0x1B4) != 0x40 ? 1 : 0);
            L_20DF944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DD178 Offset: 0x20DD178
        private void AssignOrdersToTimedOutFleetInternal(Fleet fleet, Unit groupLeaderUnit)
        {
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x418))(this, fleet, groupLeaderUnit, MEM64(this.defendUnitCache + 0x420), x4, x5, x6, x7);
            if (fleet == 0) {
                x0 = t1;
                goto L_20DD1BC;
            }
            Pixelfactor.IP.Engine.Fleet.AssignNextOrderIfNoCurrentOrder(fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFleetStance(this, fleet); // tail call
            return;
            L_20DD1BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DF948 Offset: 0x20DF948
        protected virtual void AssignOrdersToTimedOutFleet(Fleet fleet, Unit groupLeaderUnit)
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToIdleFleetInternal(this, fleet, groupLeaderUnit); // tail call
            return;
        }

        // RVA: 0x20DF94C Offset: 0x20DF94C
        protected void OrderExplore(Fleet fleet)
        {
            if ((*(0x3B0BB3E) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
                goto L_20DF980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            *(0x3B0BB3E) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            L_20DF980:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20DF9E4;
            }
            MEM32(t1 + 0x48) = 3;
            t2 = UnityEngine.Random.Range(0, x1);
            MEM32(t1 + 0x30) = t2;
            if (fleet == 0) goto L_20DF9E4;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            t3 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t3;
            return;
            L_20DF9E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D8B6C Offset: 0x20D8B6C
        public SectorTarget FindBestHomeBaseForFleet(Fleet fleet, bool ensureReachable = False)
        {
            if ((*(0x3B0BB3F) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x2 = ensureReachable;
                x20 = fleet;
                x21 = ensureReachable;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20D8C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet is required" /* string literal */);
            *(0x3B0BB3F) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20D8C54:
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_20 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D8C70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D8C70:
            t1 = UnityEngine.Object.op_Equality(fleet, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20D8CBC;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Fleet is required" /* string literal */);
                goto L_20D8CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Fleet is required" /* string literal */);
            L_20D8CA4:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_20D8CB4:
            x0 = 0;
            goto L_20D8FF8;
            L_20D8CBC:
            if (x20 == 0) goto L_20D9028;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0x20);
                goto L_20D8CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x20 + 0x20);
            L_20D8CD4:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if (this.faction == 0) {
                x0 = t2;
                goto L_20D9028;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 2);
            if (t3 == 0) {
                x25 = ((t2 ^ 1) & ensureReachable);
                goto L_20D8E4C;
            }
            if (MEM32(t3 + 0x18) < 1) {
                x25 = ((t2 ^ 1) & ensureReachable);
                goto L_20D8E4C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t3);
            local_40 = local_8;
            local_50 = local_18;
            f8 = ?;
            f9 = 0;
            x0 = t4;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x25 = ((t2 ^ 1) & ensureReachable);
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_20D8D58:
            x21 = x22;
            L_20D8D5C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20D8E54;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D8D80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D8D80:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20D8D5C;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_20D9020;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x22);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20D8D5C;
            }
            t8 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x428))(this, x22, x20, MEM64(this.defendUnitCache + 0x430), x4, x5, x6, x7);
            local_38 = t8;
            if ((t8 & 0xff) == 0) {
                x0 = t8;
                goto L_20D8D5C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D8DE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D8DE4:
            t9 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_20D8E10;
            }
            if (local_3c <= f9) {
                x0 = t9;
                goto L_20D8D5C;
            }
            if ((t8 & 0xff) == 0) {
                x0 = t9;
                goto L_20D8D5C;
            }
            x0 = t9;
            L_20D8E10:
            if ((x25 & 1) == 0) goto L_20D8E38;
            if (this.faction == 0) goto L_20D902C;
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20D9034;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.AreSectorsConnected(MEM64(this.faction + 0xA0), MEM64(x20 + 0x20), MEM64(x22 + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20D8D5C;
            }
            x0 = t10;
            L_20D8E38:
            t11 = System.Nullable<float>.get_Value((sp + 0x38));
            f9 = t11;
            goto L_20D8D58;
            L_20D8E4C:
            x21 = 0;
            goto L_20D8E60;
            L_20D8E54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_20D8E60:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20D8E70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20D8E70:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_20D8E94;
            }
            x0 = x21;
            L_20D8E88:
            t13 = Pixelfactor.IP.Engine.SectorTarget.FromUnit(x0);
            x0 = t13;
            goto L_20D8FF8;
            L_20D8E94:
            if (this.faction == 0) goto L_20D9028;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x70);
                goto L_20D8EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(this.faction + 0x70);
            L_20D8EB0:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) {
                x0 = 0;
                goto L_20D8FF8;
            }
            if ((x25 & 1) == 0) {
                x0 = 0;
                goto L_20D8EFC;
            }
            if (this.faction == 0) {
                x0 = 0;
                goto L_20D9028;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20D9028;
            }
            t15 = Pixelfactor.IP.Engine.Factions.FactionIntel.AreSectorsConnected(MEM64(this.faction + 0xA0), MEM64(x20 + 0x20), MEM64(this.faction + 0x70));
            if ((t15 & 1) == 0) {
                x0 = 0;
                goto L_20D8FF8;
            }
            x0 = 0;
            L_20D8EFC:
            if (this.faction == 0) goto L_20D9028;
            t16 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestHomeBaseFromFriendlyStations(this, MEM64(this.faction + 0x70));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t16;
                goto L_20D8F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t16;
            L_20D8F28:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_20D8F44;
            }
            x0 = x20;
            goto L_20D8E88;
            L_20D8F44:
            if (this.faction == 0) goto L_20D9028;
            local_20 = MEM64(this.faction + 0x78);
            if ((MEM64(this.faction + 0x78) & 0xff) != 0) {
                x8 = this.faction;
                goto L_20D8F70;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AutoSetHomeSectorPosition(this);
            if (this.faction == 0) goto L_20D9028;
            x8 = this.faction;
            L_20D8F70:
            local_20 = MEM64(x8 + 0x78);
            local_28 = MEM64(x8 + 0x80);
            if ((MEM64(x8 + 0x78) & 0xff) == 0) goto L_20D8CB4;
            local_20 = MEM64(x8 + 0x78);
            local_28 = MEM64(x8 + 0x80);
            System.Nullable<Vector3>.get_Value((sp + 0x20));
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t18 = UnityEngine.Random.Range(0, x1);
            t19 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(MEM64(x8 + 0x70), 0);
            x0 = t19;
            L_20D8FF8:
            return x0;
            L_20D9020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D902C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D9034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x26 = x23;
            goto L_20D906C;
            L_20D906C:
            if (x1 != 1) {
                x22 = x0;
                goto L_20D90A0;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t20) == 0) {
                x23 = MEM64(t20);
                goto L_20D8E60;
            }
            il2cpp_helper_0xAF5570(MEM64(t20));
            x22 = x0;
            L_20D90A0:
            x23 = 0;
            goto L_20D90AC;
            L_20D90AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x23 != 0) goto L_20D90C4;
            _Unwind_Resume(x22);
            L_20D90C4:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DF9E8 Offset: 0x20DF9E8
        public virtual Nullable<float> GetStationScoreAsFleetHomeBase(Unit unit, Fleet fleet, float maxRandomness = 1)
        {
            if ((*(0x3B0BB40) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = unit;
                x19 = fleet;
                x2 = fleet;
                x20 = unit;
                x21 = this;
                x22 = 0x3b0b000;
                x3 = maxRandomness;
                goto L_20DFA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB40) = 1;
            f8 = f0;
            x22 = 0x3b0b000;
            L_20DFA74:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_20DFDAC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x23 = this.faction;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20DFAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0xA8);
            x23 = this.faction;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20DFAA0:
            t1 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t1 & 1) == 0) {
                f10 = ?;
                x0 = t1;
                goto L_20DFAEC;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20DFDAC;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.faction, MEM64(unit + 0xA8));
            if (t2 == 0) {
                f0 = 0;
                f1 = 0;
                f10 = ?;
                x0 = t2;
                goto L_20DFAF8;
            }
            if (MEM32(t2 + 0x1C) >= 0) {
                f0 = 0;
                f1 = MEM32(t2 + 0x1C);
                f10 = ?;
                x0 = t2;
                goto L_20DFAF8;
            }
            local_38 = 0;
            goto L_20DFD84;
            L_20DFAEC:
            f9 = *(0x2B445EC);
            goto L_20DFB00;
            L_20DFAF8:
            f9 = ((f1 * f10) + f0);
            L_20DFB00:
            if (this.faction == 0) goto L_20DFDAC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x20);
                x23 = MEM64(this.faction + 0x70);
                goto L_20DFB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(unit + 0x20);
            x23 = MEM64(this.faction + 0x70);
            L_20DFB20:
            t3 = UnityEngine.Object.op_Equality(x22, x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = *(0x2ADDD84);
                f9 = ((t3 & 1) != 0 ? (f9 + *(0x2ADDD84)) : f9);
                goto L_20DFB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = *(0x2ADDD84);
            f9 = ((t3 & 1) != 0 ? (f9 + *(0x2ADDD84)) : f9);
            L_20DFB58:
            t4 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t4 & 1) == 0) goto L_20DFD5C;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t4;
                goto L_20DFDAC;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0xE0) != 2) {
                x0 = t4;
                goto L_20DFC4C;
            }
            if (fleet == 0) {
                x0 = t4;
                goto L_20DFDAC;
            }
            if (MEM32(fleet + 0x40) <= 8) {
                x0 = t4;
                x10 = MEM32(fleet + 0x40);
                x8 = MEM64(unit + 0xE0);
                x9 = 0x2b42000;
                goto L_20DFBC8;
            }
            if (MEM32(fleet + 0x40) == 0x200) {
                x0 = t4;
                x8 = MEM64(unit + 0xE0);
                goto L_20DFC1C;
            }
            if (MEM32(fleet + 0x40) == 0x80) {
                x0 = t4;
                x8 = MEM64(unit + 0xE0);
                x9 = 0x2b42000;
                goto L_20DFC00;
            }
            if (MEM32(fleet + 0x40) != 0x10) {
                x0 = t4;
                goto L_20DFC4C;
            }
            f9 = (MEM32(MEM64(unit + 0xE0) + 0x38) == 1 ? (f9 + *(0x2B421DC)) : f9);
            x0 = t4;
            goto L_20DFC4C;
            L_20DFBC8:
            if (x10 == 1) goto L_20DFC1C;
            if (x10 == 4) goto L_20DFC00;
            if (x10 != 8) goto L_20DFC4C;
            if (MEM32(x8 + 0x38) == 1) goto L_20DFC14;
            if (MEM32(x8 + 0x38) == 2) goto L_20DFC40;
            if (MEM32(x8 + 0x38) == 1) goto L_20DFC38;
            goto L_20DFC4C;
            L_20DFC00:
            if (MEM32(x8 + 0x38) == 4) goto L_20DFC38;
            if (MEM32(x8 + 0x38) != 2) goto L_20DFC4C;
            L_20DFC14:
            f9 = (f9 + f11);
            goto L_20DFC4C;
            L_20DFC1C:
            if (MEM32(x8 + 0x38) == 0x20) {
                f0 = ?;
                goto L_20DFC48;
            }
            if (MEM32(x8 + 0x38) == 0x10) {
                f0 = ?;
                goto L_20DFC48;
            }
            goto L_20DFC4C;
            L_20DFC38:
            f0 = MEM32(x9 + 0x1D8);
            goto L_20DFC48;
            L_20DFC40:
            f0 = *(0x2B445F0);
            L_20DFC48:
            f9 = (f9 + f0);
            L_20DFC4C:
            if (this.faction == 0) goto L_20DFDAC;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20DFDAC;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            f11 = ?;
            f12 = 0;
            x0 = t5;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_20DFC98:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20DFD50;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20DFCBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20DFCBC:
            t7 = UnityEngine.Object.op_Inequality(this, fleet);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20DFC98;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.NeedsToSpaceOutFleets(t7, fleet, this);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20DFC98;
            }
            if (this == 0) {
                x0 = t8;
                goto L_20DFDB0;
            }
            t9 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t9;
                goto L_20DFD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t9;
            L_20DFD04:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20DFC98;
            }
            if (x21 == 0) {
                x0 = t10;
                goto L_20DFDB4;
            }
            t11 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(x21, MEM64(unit + 0x20));
            if (((t11 >> 31) & 1) != 0) {
                x0 = t11;
                goto L_20DFC98;
            }
            f9 = (f9 + ((((float)(t11) * f11) * f10) >= 0 ? min((((float)(t11) * f11) * f10), f10) : f12));
            x0 = t11;
            goto L_20DFC98;
            L_20DFD50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20DFD5C:
            t12 = UnityEngine.Random.get_value();
            local_38 = 0;
            System.Nullable<float>.ctor((sp + 0x38), methodof(System.Nullable<float>..ctor()));
            L_20DFD84:
            return 0;
            L_20DFDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DFDB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20DFDB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20DFDDC;
            L_20DFDDC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20DFE10;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_20DFD5C;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_20DFE10:
            x20 = 0;
            goto L_20DFE1C;
            L_20DFE1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20DFE34;
            _Unwind_Resume(x19);
            L_20DFE34:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DFE40 Offset: 0x20DFE40
        private bool NeedsToSpaceOutFleets(Fleet fleet, Fleet otherFleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                x2 = otherFleet;
                goto L_20DFEAC;
            }
            if (MEM32(fleet + 0x40) <= 4) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DFE70;
            }
            if (MEM32(fleet + 0x40) == 0x80) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DFE88;
            }
            if (MEM32(fleet + 0x40) == 0x200) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DFE88;
            }
            if (MEM32(fleet + 0x40) == 0x100) {
                x8 = MEM32(fleet + 0x40);
                goto L_20DFE88;
            }
            goto L_20DFEA0;
            L_20DFE70:
            if (MEM32(fleet + 0x40) > 0x100) goto L_20DFEA0;
            if (((1 << x8) & 0x16) == 0) goto L_20DFEA0;
            L_20DFE88:
            if (otherFleet == 0) goto L_20DFEAC;
            if (MEM32(otherFleet + 0x40) != x8) goto L_20DFEA0;
            x0 = 1;
            goto L_20DFEA4;
            L_20DFEA0:
            x0 = 0;
            L_20DFEA4:
            return x0;
            L_20DFEAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C9308 Offset: 0x20C9308
        public void HandleCargoStolen(Faction thievingFaction, Unit theivingUnit, int cargoValue)
        {
            if ((*(0x3B0BB41) & 1) != 0) {
                x1 = thievingFaction;
                x19 = this;
                x2 = theivingUnit;
                x20 = theivingUnit;
                x21 = thievingFaction;
                x22 = cargoValue;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = cargoValue;
                goto L_20C936C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB41) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C936C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C937C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C937C:
            t1 = UnityEngine.Object.op_Inequality(thievingFaction, 0);
            if ((t1 & 1) == 0) {
                f8 = (float)(cargoValue);
                x0 = t1;
                goto L_20C9444;
            }
            t2 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x438))(this, thievingFaction, MEM64(this.defendUnitCache + 0x440), x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                f8 = (float)(cargoValue);
                x0 = t2;
                goto L_20C9444;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = (float)(cargoValue);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C93C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = (float)(cargoValue);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C93C8:
            if (*(0x3B07B16) != 0) goto L_20C93E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C93E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20C93FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20C93FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C9564;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C9564;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20C9564;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x28) == 0) goto L_20C9564;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C9564;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(this.faction, thievingFaction, theivingUnit, MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x28) + 0x58), x4);
            L_20C9444:
            if (this.faction == 0) goto L_20C9564;
            if (MEM64(this.faction + 0x110) == 0) goto L_20C9564;
            if (MEM32(MEM64(this.faction + 0x110) + 0x3C) < 0) goto L_20C954C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20C9470;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20C9470:
            t3 = UnityEngine.Object.op_Inequality(thievingFaction, 0);
            if ((t3 & 1) == 0) goto L_20C954C;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldPlaceBounty(this);
            if ((t4 & 1) == 0) goto L_20C954C;
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldPlaceBountyOnUnit(this, thievingFaction, theivingUnit);
            if ((t5 & 1) == 0) goto L_20C954C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20C94BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C94BC:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(theivingUnit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t6;
                goto L_20C94E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t6;
            L_20C94E0:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_20C954C;
            t8 = UnityEngine.Random.get_value();
            if (this.faction == 0) goto L_20C9564;
            if (MEM64(this.faction + 0x110) == 0) goto L_20C9564;
            if (t8 >= 0) goto L_20C954C;
            t9 = Pixelfactor.IP.Engine.BountyHelper.RoundBountyToNearest(0);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryPlaceBounty(this, t9, x20); // tail call
            return;
            L_20C954C:
            return;
            L_20C9564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E006C Offset: 0x20E006C
        protected virtual bool ShouldApplyCargoStolenDamage(Faction thievingFaction)
        {
            return 1;
        }

        // RVA: 0x20E0074 Offset: 0x20E0074
        private Person GetActualControllerOfUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_20E00D0;
            }
            if (MEM64(unit + 0x88) == 0) goto L_20E00D0;
            if (MEM64(MEM64(unit + 0x88) + 0x140) == 0) goto L_20E00D0;
            if (MEM64(MEM64(MEM64(unit + 0x88) + 0x140) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(unit + 0x88) + 0x140) + 0x88);
                goto L_20E00D0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(MEM64(MEM64(unit + 0x88) + 0x140) + 0x88));
            if ((t1 & 1) == 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_20E00C0;
            }
            if (this.faction == 0) {
                x0 = t1;
                goto L_20E00D0;
            }
            if (MEM64(this.faction + 0x198) == 0) {
                x0 = t1;
                goto L_20E00D0;
            }
            if (MEM64(MEM64(this.faction + 0x198) + 0x4B0) == 0) {
                x0 = t1;
                goto L_20E00D0;
            }
            x20 = MEM64(MEM64(MEM64(this.faction + 0x198) + 0x4B0) + 0x48);
            L_20E00C0:
            return x20;
            L_20E00D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E00D4 Offset: 0x20E00D4
        public virtual void OnNewStationConstructionStarted(Unit newStation)
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetLastBuiltUnitTimeToCurrent(this); // tail call
            return;
        }

        // RVA: 0x20E00D8 Offset: 0x20E00D8
        public bool RequestTruce(Faction requestor, out int creditsCost)
        {
            MEM32(creditsCost) = 0;
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x488))(this, requestor, MEM64(this.defendUnitCache + 0x490), x3, x4, x5, x6, x7);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_20E0150;
            }
            if (this.faction == 0) {
                x0 = 0;
                goto L_20E015C;
            }
            if (MEM32(this.faction + 0x1B4) != 8) {
                x19 = creditsCost;
                x20 = this;
                x21 = requestor;
                goto L_20E0138;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.HasBountyObjectivesTargettingFaction(this, requestor);
            if ((t2 & 1) == 0) goto L_20E0138;
            x0 = 0;
            goto L_20E0150;
            L_20E0138:
            t3 = Pixelfactor.IP.Engine.TruceHelper.CalculateTruceCost(requestor, this);
            MEM32(creditsCost) = t3;
            x0 = 1;
            L_20E0150:
            return x0;
            L_20E015C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E0160 Offset: 0x20E0160
        private bool HasBountyObjectivesTargettingFaction(Faction faction)
        {
            if ((*(0x3B0BB42) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_20E01D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB42) = 1;
            L_20E01D8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20E03A0;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20E03A0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder));
            L_20E0234:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E0360;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20E0258;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20E0258:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E0234;
            }
            if (this == 0) {
                x0 = t3;
                goto L_20E0398;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.lastRpUsage;
                goto L_20E0284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.lastRpUsage;
            L_20E0284:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E0234;
            }
            if (this.lastRpUsage == 0) goto L_20E02B8;
            if (MEM8(MEM64(this.lastRpUsage) + 0x12C) >= MEM8(MEM64(x25) + 0x12C)) {
                x10 = MEM64(this.lastRpUsage);
                x11 = MEM8(MEM64(x25) + 0x12C);
                x8 = this.lastRpUsage;
                x9 = MEM64(x25);
                goto L_20E02C0;
            }
            L_20E02B8:
            x20 = 0;
            goto L_20E02D4;
            L_20E02C0:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_20E02D4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20E02E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20E02E4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20E0234;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_20E039C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x50);
                goto L_20E0310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x50);
            L_20E0310:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20E0234;
            }
            if (MEM64(x20 + 0x50) == 0) {
                x0 = t6;
                goto L_20E03A4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20 + 0x50) + 0x88);
                goto L_20E0340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(MEM64(x20 + 0x50) + 0x88);
            L_20E0340:
            t7 = UnityEngine.Object.op_Equality(x20, faction);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20E0234;
            }
            x0 = t7;
            x19 = 1;
            x20 = 4;
            goto L_20E0368;
            L_20E0360:
            x19 = 0;
            x20 = 5;
            L_20E0368:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E0374:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_20E0398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E039C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E03A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E03A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E03DC;
            L_20E03DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E0410;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_20E0418;
            }
            x19 = 0;
            x20 = MEM64(t8);
            goto L_20E0374;
            L_20E0410:
            x20 = 0;
            goto L_20E0424;
            L_20E0418:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E0424:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E043C;
            _Unwind_Resume(x19);
            L_20E043C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DFEB0 Offset: 0x20DFEB0
        private bool ShouldPlaceBounty()
        {
            if ((*(0x3B0BB43) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20DFEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            *(0x3B0BB43) = 1;
            L_20DFEDC:
            if (this.faction == 0) goto L_20DFF2C;
            if (MEM64(this.faction + 0x208) == 0) goto L_20DFF2C;
            if (MEM32(MEM64(this.faction + 0x208) + 0x20) < 1) goto L_20DFF1C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.EstimateCountOfNonMinorShip(this.faction);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.EstimateCountOfNonMinorStation(this.faction);
            x0 = ((t2 + t1) > 0 ? 1 : 0);
            goto L_20DFF20;
            L_20DFF1C:
            x0 = 0;
            L_20DFF20:
            return x0;
            L_20DFF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DFF30 Offset: 0x20DFF30
        private bool ShouldPlaceBountyOnUnit(Faction faction, Unit unit)
        {
            if ((*(0x3B0BB44) & 1) != 0) {
                x1 = faction;
                x19 = unit;
                x2 = unit;
                x20 = faction;
                x21 = this;
                goto L_20DFF68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB44) = 1;
            L_20DFF68:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E0038;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.faction, faction);
            if (t1 != 1) goto L_20E0024;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20DFF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.Object));
            L_20DFF98:
            t2 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t2 & 1) == 0) goto L_20E0024;
            if (unit == 0) {
                x0 = t2;
                goto L_20E0038;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_20E0038;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.get_IsTurret(MEM64(unit + 0xE0));
            if ((t3 & 1) != 0) goto L_20E0024;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_20DFFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0x88);
            L_20DFFD8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20E0024;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t4;
                goto L_20E0038;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_20E0008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_20E0008:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_20E0024:
            return 0;
            L_20E0038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E0448 Offset: 0x20E0448
        internal void HandleBountyHunterTargetDestroyedByOtherFaction(Fleet bountyHunterFleet, Faction attackingFaction)
        {
            if ((*(0x3B0BB45) & 1) != 0) {
                x1 = bountyHunterFleet;
                x19 = this;
                x2 = attackingFaction;
                x20 = bountyHunterFleet;
                x21 = attackingFaction;
                goto L_20E0498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("I don't like someone stealing my bounty. I suggest you stay out of my way in future" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("You just killed my target. You've cost me time and credits. Now you will pay..." /* string literal */);
            *(0x3B0BB45) = 1;
            L_20E0498:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E064C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.faction, attackingFaction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20E064C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t1, 0, 0);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E064C;
            }
            if ((MEM32(t1 + 0x1C) + MEM32(this.faction + 0x150)) >= 0) {
                x0 = this.faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_20E056C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.faction, attackingFaction);
            if (t2 == 1) goto L_20E063C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E064C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(this.faction, attackingFaction, 0, 0);
            if (attackingFaction == 0) {
                x0 = t3;
                goto L_20E064C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(attackingFaction);
            if ((t4 & 1) == 0) goto L_20E063C;
            t5 = UnityEngine.Random.get_value();
            if (t5 <= ?) goto L_20E063C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_20E064C;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E064C;
            }
            x0 = this.faction;
            x22 = x0;
            x23 = &slot("You just killed my target. You've cost me time and credits. Now you will pay..." /* string literal */);
            goto L_20E05A4;
            L_20E056C:
            if (attackingFaction == 0) goto L_20E064C;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(attackingFaction);
            if ((t6 & 1) == 0) goto L_20E063C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20E064C;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E064C;
            }
            x0 = this.faction;
            x22 = x0;
            x23 = &slot("I don't like someone stealing my bounty. I suggest you stay out of my way in future" /* string literal */);
            L_20E05A4:
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x0);
            MEM64(x22 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), t7);
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(attackingFaction);
            MEM64(x22 + 0x90) = t8;
            IL2CPP_WRITE_BARRIER((x22 + 0x90), t8);
            MEM64(x22 + 0x30) = MEM64(x23);
            IL2CPP_WRITE_BARRIER((x22 + 0x30), MEM64(x23));
            if (bountyHunterFleet == 0) goto L_20E064C;
            t9 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(bountyHunterFleet);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x22, t9);
            if (this.faction == 0) goto L_20E064C;
            if (MEM64(this.faction + 0x198) == 0) goto L_20E064C;
            if (MEM64(MEM64(this.faction + 0x198) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this.faction + 0x198) + 0x4B0);
                goto L_20E064C;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessageDelayed(MEM64(MEM64(this.faction + 0x198) + 0x4B0), x22, 1, 0, 0); // tail call
            return;
            L_20E063C:
            return;
            L_20E064C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E0650 Offset: 0x20E0650
        private bool HostilesNearSectorPosition(Sector sector, Vector3 sectorPosition, float maxDistance = 1500)
        {
            if ((*(0x3B0BB46) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                x20 = this;
                x3 = maxDistance;
                goto L_20E06C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB46) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_20E06C8:
            if (sector == 0) goto L_20E08C0;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E0714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E0714:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_20E0730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x0 + 0xB8));
            L_20E0730:
            if (*(0x3B07B16) != 0) goto L_20E0750;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E0750:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E0764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E0764:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E08C0;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2BC));
            t2 = UnityEngine.Physics.OverlapSphereNonAlloc(x21, t1, 2, 0, x4);
            if (t2 < 1) goto L_20E0894;
            x21 = t2;
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_20E07C0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20E07D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20E07D4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20E08C0;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20E08C4;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_20E08C0;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t3;
                goto L_20E0818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t3;
            L_20E0818:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_20E0888;
            if (x22 == 0) {
                x0 = t4;
                goto L_20E08C0;
            }
            if (MEM8(x22 + 0x30) == 0) goto L_20E0888;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x20);
                goto L_20E084C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x22 + 0x20);
            L_20E084C:
            t5 = UnityEngine.Object.op_Equality(x23, sector);
            if ((t5 & 1) == 0) goto L_20E0888;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E08C0;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this.faction, x22);
            if ((t6 & 1) != 0) goto L_20E08B8;
            t7 = Pixelfactor.IP.Engine.Unit.IsHostileTo(x22, this.faction);
            if ((t7 & 1) != 0) goto L_20E08B8;
            L_20E0888:
            if (x21 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_20E07C0;
            }
            L_20E0894:
            x0 = 0;
            L_20E0898:
            return x0;
            L_20E08B8:
            x0 = 1;
            goto L_20E0898;
            L_20E08C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E08C4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20C3AF8 Offset: 0x20C3AF8
        public void HandleOwnedUnitKilled(Unit lostUnit, Unit attacker, Faction attackerFaction)
        {
            if ((*(0x3B0BB47) & 1) != 0) {
                x1 = lostUnit;
                x19 = attackerFaction;
                x2 = attacker;
                x20 = attacker;
                x21 = lostUnit;
                x22 = this;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = attackerFaction;
                goto L_20C3B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB47) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20C3B5C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20C3B6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20C3B6C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(lostUnit);
            if ((t1 & 1) == 0) goto L_20C3C24;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20C3B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20C3B94:
            t2 = UnityEngine.Object.op_Inequality(attackerFaction, 0);
            if ((t2 & 1) == 0) goto L_20C3C24;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = this.faction;
                goto L_20C3BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = this.faction;
            L_20C3BBC:
            t3 = UnityEngine.Object.op_Inequality(attackerFaction, x23);
            if ((t3 & 1) == 0) goto L_20C3C24;
            if (lostUnit == 0) {
                x0 = t3;
                goto L_20C3C3C;
            }
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.RecentlyLostUnit.ctor((sp + 8), MEM64(lostUnit + 0xE0), attacker, attackerFaction);
            if (this.recentlyLostUnits == 0) goto L_20C3C3C;
            local_20 = 0;
            local_30 = 0;
            System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>.Enqueue(this.recentlyLostUnits, (sp + 0x20));
            L_20C3C24:
            return;
            L_20C3C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D40CC Offset: 0x20D40CC
        private void PlaceRevengeBounty(UnitClass lostUnitClass, Unit attacker, Faction attackerFaction)
        {
            if ((*(0x3B0BB48) & 1) != 0) {
                x1 = lostUnitClass;
                x19 = this;
                x2 = attacker;
                x20 = attacker;
                x21 = lostUnitClass;
                x22 = attackerFaction;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = attackerFaction;
                goto L_20D4120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB48) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20D4120:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20D4130;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20D4130:
            t1 = UnityEngine.Object.op_Equality(attacker, 0);
            if ((t1 & 1) != 0) goto L_20D4258;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20D4154;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20D4154:
            t2 = UnityEngine.Object.op_Equality(attackerFaction, 0);
            if ((t2 & 1) != 0) goto L_20D4258;
            if (this.faction == 0) {
                x0 = t2;
                goto L_20D426C;
            }
            if (MEM64(this.faction + 0x110) == 0) {
                x0 = t2;
                goto L_20D426C;
            }
            if (MEM32(MEM64(this.faction + 0x110) + 0x3C) < 0) goto L_20D4258;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldPlaceBounty(this);
            if ((t3 & 1) == 0) goto L_20D4258;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldPlaceBountyOnUnit(this, attackerFaction, attacker);
            if ((t4 & 1) == 0) goto L_20D4258;
            if (lostUnitClass == 0) {
                x0 = t4;
                goto L_20D426C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM32(lostUnitClass + 0xC0);
                goto L_20D41C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM32(lostUnitClass + 0xC0);
            L_20D41C4:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(attacker);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                goto L_20D41E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            L_20D41E8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20D4258;
            t7 = UnityEngine.Random.get_value();
            if (this.faction == 0) goto L_20D426C;
            if (MEM64(this.faction + 0x110) == 0) goto L_20D426C;
            if (t7 >= 0) goto L_20D4258;
            t8 = Pixelfactor.IP.Engine.BountyHelper.RoundBountyToNearest(0);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryPlaceBounty(this, t8, x20); // tail call
            return;
            L_20D4258:
            return;
            L_20D426C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E003C Offset: 0x20E003C
        private void TryPlaceBountyWithRounding(float bounty, Person pilot)
        {
            t1 = Pixelfactor.IP.Engine.BountyHelper.RoundBountyToNearest(0);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryPlaceBounty(this, t1, bounty); // tail call
            return;
        }

        // RVA: 0x20E08C8 Offset: 0x20E08C8
        private void TryPlaceBounty(int bounty, Person pilot)
        {
            if ((*(0x3B0BB49) & 1) != 0) {
                x1 = bounty;
                x19 = pilot;
                x2 = pilot;
                x20 = this;
                x22 = bounty;
                goto L_20E0904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB49) = 1;
            L_20E0904:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E09F8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNearestBountyBoardToHomeSector(this.faction);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_20E0930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_20E0930:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_20E09E4;
            if (this.faction == 0) {
                x0 = t2;
                goto L_20E09F8;
            }
            if (MEM64(this.faction + 0x198) == 0) {
                x0 = MEM64(this.faction + 0x198);
                goto L_20E09F8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this.faction + 0x198));
            if (t3 == 0) {
                x0 = t3;
                goto L_20E09F8;
            }
            if (this.faction == 0) {
                x0 = t3;
                goto L_20E09F8;
            }
            if (MEM32(this.faction + 0x98) != 1) {
                x0 = MEM32(this.faction + 0x98);
                x22 = (MEM32(t3 + 0x268) > bounty ? MEM32(t3 + 0x268) : (bounty < 0x61a8 ? bounty : 0x61a8));
                x24 = MEM32(this.faction + 0x160);
                x8 = MEM32(t3 + 0x268);
                goto L_20E099C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.RecalculateCreditsReserve(this.faction);
            MEM32(this.faction + 0x98) = t4;
            x0 = t4;
            x22 = (MEM32(t3 + 0x268) > bounty ? MEM32(t3 + 0x268) : (bounty < 0x61a8 ? bounty : 0x61a8));
            x24 = MEM32(this.faction + 0x160);
            L_20E099C:
            if ((x24 - x0) <= x22) goto L_20E09E4;
            t5 = Pixelfactor.IP.Engine.BountyHelper.CanFactionPlaceBounty(this.faction, x22);
            if ((t5 & 1) == 0) goto L_20E09E4;
            Pixelfactor.IP.Engine.BountyHelper.PlaceBountyWithNotifications(this.faction, x21, pilot, x22); // tail call
            return;
            L_20E09E4:
            return;
            L_20E09F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CA8D4 Offset: 0x20CA8D4
        public void OnGroupObjectiveTimeout(Fleet group, ActiveFleetOrder objective)
        {
            if ((*(0x3B0BB4A) & 1) != 0) {
                x0 = this;
                x1 = group;
                x19 = group;
                x2 = objective;
                x20 = this;
                x21 = objective;
                goto L_20CA918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB4A) = 1;
            L_20CA918:
            if (objective == 0) goto L_20CA9E4;
            if (MEM8(MEM64(objective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder) + 0x12C)) goto L_20CA9E4;
            if (MEM64((MEM64(MEM64(objective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder)) goto L_20CA9E4;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIRepairer.RepairFleet(group, this, 1);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20CA9E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20CA980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20CA980:
            if (*(0x3B067FB) != 0) goto L_20CA9A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20CA9A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20CA9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20CA9B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20CAA00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20CAA00;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x98) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x98) + 1);
            return;
            L_20CA9E4:
            if (x19 == 0) goto L_20CAA00;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(x19); // tail call
            return;
            L_20CAA00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E09FC Offset: 0x20E09FC
        private void SetPermanentWarWithFactionAndWorstOpinion(Faction otherFaction, bool twoWay)
        {
            if (this.faction == 0) {
                x0 = this.faction;
                x1 = otherFaction;
                x2 = twoWay;
                goto L_20E0A78;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.faction, otherFaction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20E0A78;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t1, 0, 0);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E0A78;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(this.faction, otherFaction, 1, 0);
            if ((twoWay & 1) == 0) goto L_20E0A6C;
            if (otherFaction == 0) {
                x0 = t2;
                goto L_20E0A78;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(otherFaction, this.faction, 1, 0); // tail call
            L_20E0A6C:
            return;
            L_20E0A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C2300 Offset: 0x20C2300
        public void OnNewGameFaction(Faction otherFaction)
        {
            return;
        }

        // RVA: 0x20E0A7C Offset: 0x20E0A7C
        private bool ShouldDisbandFleet(Fleet fleet)
        {
            if ((*(0x3B0BB4B) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                goto L_20E0AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB4B) = 1;
            L_20E0AF4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20E0C5C;
            if (MEM32(fleet + 0x40) == 0) goto L_20E0C34;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_20E0C5C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b06000;
            x27 = 1;
            L_20E0B5C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E0C10;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20E0B80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20E0B80:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E0B5C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20E0BA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20E0BA4:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20E0BB8;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x27;
            L_20E0BB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20E0BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20E0BCC:
            if (x21 == 0) goto L_20E0C54;
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(x21);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                x1 = t4;
                goto L_20E0C58;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), t4);
            if ((MEM32(fleet + 0x40) & t5) != 0) {
                x0 = t5;
                goto L_20E0B5C;
            }
            x0 = t5;
            x19 = 1;
            x20 = 5;
            goto L_20E0C18;
            L_20E0C10:
            x19 = 0;
            x20 = 2;
            L_20E0C18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E0C24:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            goto L_20E0C38;
            L_20E0C34:
            x0 = 0;
            L_20E0C38:
            return x0;
            L_20E0C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E0C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E0C5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E0C80;
            L_20E0C80:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E0CB4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_20E0CBC;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_20E0C24;
            L_20E0CB4:
            x20 = 0;
            goto L_20E0CC8;
            L_20E0CBC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E0CC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E0CE0;
            _Unwind_Resume(x19);
            L_20E0CE0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E0CEC Offset: 0x20E0CEC
        public void OnWorldInit()
        {
            if ((*(0x3B0BB4C) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_20E0D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Fleet>));
            *(0x3B0BB4C) = 1;
            x20 = 0x3b0b000;
            L_20E0D94:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20E0FD8;
            if (MEM64(this.faction + 0x1A8) == 0) goto L_20E0FD8;
            if (MEM32(MEM64(this.faction + 0x1A8) + 0x18) < 1) goto L_20E0F84;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Fleet>));
            if (x0 == 0) goto L_20E0FD8;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.faction == 0) {
                x20 = x0;
                goto L_20E0FD8;
            }
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                x20 = x0;
                goto L_20E0FD8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            x27 = &slot(methodof(System.Collections.Generic.List<Fleet>.Add()));
            L_20E0E34:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E0F30;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_20E0FD0;
            }
            if (MEM8(x21 + 0xB8) != 0) {
                x0 = t2;
                goto L_20E0E34;
            }
            if (MEM64(x21 + 0x128) == 0) {
                x0 = t2;
                goto L_20E0FD4;
            }
            if (MEM32(MEM64(x21 + 0x128) + 0x18) < 1) goto L_20E0F20;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20E0E78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20E0E78:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.GetBestStrategyForFleet(x21, this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20E0E9C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldDisbandFleet(t3, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x22 = t3;
                goto L_20E0EFC;
            }
            x0 = t4;
            L_20E0E9C:
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_20E0FDC;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x27);
                goto L_20E0EE0;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x21);
            goto L_20E0F20;
            L_20E0EE0:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_20E0F20;
            L_20E0EFC:
            if (x22 == MEM32(x21 + 0x40)) goto L_20E0F20;
            if (this.strategy == 0) goto L_20E0FE0;
            if ((MEM32(this.strategy + 0x28) & MEM32(x21 + 0x40)) != 0) goto L_20E0F20;
            MEM32(x21 + 0x40) = x22;
            L_20E0F20:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.InitFLeetOnWorldInit(this, x21);
            goto L_20E0E34;
            L_20E0F30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E0F3C:
            t5 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_20E0F5C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20E0F78;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFailedToAssignStrategyToFleet(t6, local_18);
            goto L_20E0F5C;
            L_20E0F78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E0F84:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CacheMostPowerfulFleet(this);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E0FD8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAISettingsIfNull(this.faction);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ReapplyFactionSettingsFromPrefab(this);
            t7 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x458))(this, MEM64(this.defendUnitCache + 0x460), x2, x3, x4, x5, x6, x7);
            return;
            L_20E0FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E0FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E0FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E0FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E0FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E100C;
            L_20E100C:
            if (x1 != 1) {
                x21 = x0;
                goto L_20E1040;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20E0F3C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_20E1040:
            x22 = 0;
            goto L_20E104C;
            L_20E104C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 == 0) goto L_20E10B4;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_20E1098;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) {
                x20 = MEM64(t10);
                goto L_20E0F84;
            }
            il2cpp_helper_0xAF5570(MEM64(t10));
            x21 = x0;
            L_20E1098:
            x20 = 0;
            goto L_20E10A4;
            L_20E10A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E10BC;
            L_20E10B4:
            _Unwind_Resume(x21);
            L_20E10BC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E1384 Offset: 0x20E1384
        protected virtual void onWorldInit()
        {
            return;
        }

        // RVA: 0x20E10C8 Offset: 0x20E10C8
        private void InitFLeetOnWorldInit(Fleet fleet)
        {
            if ((*(0x3B0BB4D) & 1) != 0) {
                x19 = fleet;
                x20 = this;
                goto L_20E112C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB4D) = 1;
            L_20E112C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x468))(this, fleet, MEM64(this.defendUnitCache + 0x470), x3, x4, x5, x6, x7);
            if (fleet == 0) {
                x0 = t1;
                goto L_20E1208;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                goto L_20E116C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            L_20E116C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20E1198;
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t2;
                goto L_20E1208;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) {
                x0 = t2;
                goto L_20E1208;
            }
            MEM32(MEM64(MEM64(fleet + 0x110) + 0x40) + 0x38) = 1;
            L_20E1198:
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_20E1208;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            x0 = t3;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            x21 = 1;
            L_20E11C8:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E11E8;
            }
            if (0 == 0) {
                x0 = t4;
                goto L_20E1204;
            }
            *(0x38) = x21;
            x0 = t4;
            goto L_20E11C8;
            L_20E11E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20E11F4:
            return;
            L_20E1204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E1208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E1210:
            if (x1 != 1) {
                x20 = x0;
                goto L_20E124C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_20E11F4;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_20E124C:
            x19 = 0;
            goto L_20E1258;
            L_20E1258:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20E1278;
            _Unwind_Resume(x20);
            L_20E1278:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E1388 Offset: 0x20E1388
        private int GetTotalNumberOfAlliances()
        {
            if ((*(0x3B0BB4E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E13DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            *(0x3B0BB4E) = 1;
            L_20E13DC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.faction == 0) goto L_20E1464;
            if (MEM64(this.faction + 0x170) == 0) {
                x0 = MEM64(this.faction + 0x170);
                goto L_20E1464;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x170));
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            L_20E141C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E1444;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_20E141C;
            }
            x0 = t2;
            x19 = (*(0x18) == 1 ? (x19 + 1) : x19);
            goto L_20E141C;
            L_20E1444:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20E1450:
            return x19;
            L_20E1464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x21 = x0;
                goto L_20E14A4;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_20E1450;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x21 = x0;
            L_20E14A4:
            x20 = 0;
            goto L_20E14B0;
            L_20E14B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20E14D0;
            _Unwind_Resume(x21);
            L_20E14D0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E14DC Offset: 0x20E14DC
        public void BreakAllAlliances()
        {
            if ((*(0x3B0BB4F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E151C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB4F) = 1;
            L_20E151C:
            if (this.faction == 0) goto L_20E15DC;
            if (MEM64(this.faction + 0x170) == 0) {
                x0 = MEM64(this.faction + 0x170);
                goto L_20E15DC;
            }
            t1 = System.Collections.Generic.List<object>.ToArray(MEM64(this.faction + 0x170));
            if (t1 == 0) {
                x0 = t1;
                goto L_20E15DC;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_20E15C4;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_20E1564:
            if (x23 >= x8) goto L_20E15D8;
            if (MEM64(x25[x23]) == 0) goto L_20E15B4;
            if (MEM32(MEM64(x25[x23]) + 0x18) != 1) goto L_20E15B4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x25[x23]);
                x22 = MEM64(MEM64(x25[x23]) + 0x28);
                goto L_20E1594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x25[x23]);
            x22 = MEM64(MEM64(x25[x23]) + 0x28);
            L_20E1594:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E15B4;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.BreakAllianceTwoWay(this, x21);
            L_20E15B4:
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_20E1564;
            }
            L_20E15C4:
            return;
            L_20E15D8:
            il2cpp_helper_0xB0EBC8(x0);
            L_20E15DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E15E0 Offset: 0x20E15E0
        private void BreakAllianceTwoWay(FactionAttitude attitude)
        {
            if (attitude == 0) {
                x0 = this;
                x1 = attitude;
                goto L_20E161C;
            }
            MEM32(attitude + 0x18) = 0;
            if (MEM64(attitude + 0x28) == 0) goto L_20E161C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(attitude + 0x28), this.faction);
            if (t1 == 0) goto L_20E1614;
            if (MEM32(t1 + 0x18) != 1) goto L_20E1614;
            MEM32(t1 + 0x18) = 0;
            L_20E1614:
            return;
            L_20E161C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF74C Offset: 0x20CF74C
        public virtual void SetFleetSettings(Fleet fleet)
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFleetStance(this, fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFLeetInterceptionDistance(this, fleet);
            if (fleet == 0) goto L_20CF7B0;
            if (MEM64(fleet + 0xC8) == 0) goto L_20CF7B0;
            MEM8(MEM64(fleet + 0xC8) + 0x38) = 1;
            if (this.faction == 0) goto L_20CF7B0;
            MEM8(MEM64(fleet + 0xC8) + 0x2C) = 1;
            MEM32(MEM64(fleet + 0xC8) + 0x34) = (MEM32(this.faction + 0x1B4) == 8 ? 10 : 5);
            return;
            L_20CF7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E1620 Offset: 0x20E1620
        private void SetFLeetInterceptionDistance(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = this;
                x1 = fleet;
                goto L_20E1684;
            }
            if (MEM64(fleet + 0xC8) == 0) goto L_20E1684;
            t1 = powf(MEM32(MEM64(fleet + 0xC8) + 0x20), ?);
            MEM64(MEM64(fleet + 0xC8) + 0x24) = (this.MinInterceptionDistance + ((this.MaxInterceptionDistance - this.MinInterceptionDistance) * (t1 >= 0 ? min(t1, ?) : 0)));
            MEM64(MEM64(fleet + 0xC8) + 0x2C) = ((this.MinInterceptionDistance + ((this.MaxInterceptionDistance - this.MinInterceptionDistance) * (t1 >= 0 ? min(t1, ?) : 0))) + *(0x2B4232C));
            return;
            L_20E1684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C8CC4 Offset: 0x20C8CC4
        public bool RequestPermissionToDeclareWarOn(Faction sourceFaction, bool isBeingAttacked)
        {
            return 1;
        }

        // RVA: 0x20E1284 Offset: 0x20E1284
        private void ReapplyFactionSettingsFromPrefab()
        {
            if ((*(0x3B0BB50) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E12B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB50) = 1;
            L_20E12B0:
            if (this.faction == 0) goto L_20E1380;
            if (MEM64(this.faction + 0x198) == 0) {
                x0 = MEM64(this.faction + 0x198);
                goto L_20E1380;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionPrefabById(MEM64(this.faction + 0x198), MEM32(this.faction + 0x1F4));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20E12EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20E12EC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20E1374;
            if (x20 == 0) {
                x0 = t2;
                goto L_20E1380;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x110);
                goto L_20E1318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x110);
            L_20E1318:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x8 = this.faction;
                goto L_20E1358;
            }
            if (this.faction == 0) {
                x0 = t3;
                goto L_20E1380;
            }
            if (MEM64(x20 + 0x110) == 0) {
                x0 = t3;
                goto L_20E1380;
            }
            if (MEM64(this.faction + 0x110) == 0) {
                x0 = t3;
                goto L_20E1380;
            }
            MEM32(MEM64(this.faction + 0x110) + 0x48) = MEM32(MEM64(x20 + 0x110) + 0x48);
            MEM8(MEM64(this.faction + 0x110) + 0x4C) = MEM8(MEM64(x20 + 0x110) + 0x4C);
            x8 = this.faction;
            goto L_20E135C;
            L_20E1358:
            if (x8 == 0) goto L_20E1380;
            L_20E135C:
            MEM64(x8 + 0x148) = MEM64(x20 + 0x148);
            MEM32(x8 + 0x150) = MEM32(x20 + 0x150);
            MEM32(x8 + 0x1B4) = MEM32(x20 + 0x1B4);
            L_20E1374:
            return;
            L_20E1380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C8B78 Offset: 0x20C8B78
        public void OnNewAttitudeWithFaction(Faction otherFaction, FactionAttitude attitude)
        {
            if ((*(0x3B0BB51) & 1) != 0) {
                x19 = otherFaction;
                x20 = this;
                goto L_20C8BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0BB51) = 1;
            L_20C8BB8:
            local_8 = 0;
            t1 = INDIRECT_CALL(MEM64(this.defendUnitCache + 0x488))(this, otherFaction, MEM64(this.defendUnitCache + 0x490), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_20C8C20;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C8C60;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileToTwoWay(this.faction, otherFaction, 0);
            UnityEngine.Random.Range(0, x1);
            if (this.faction == 0) goto L_20C8C60;
            x20 = this.faction;
            L_20C8C04:
            Pixelfactor.IP.Engine.Factions.Faction.SetOpinionWith(x20, otherFaction, x2);
            L_20C8C10:
            return;
            L_20C8C20:
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x478))(x20, otherFaction, MEM64(MEM64(x20) + 0x480), x3, x4, x5, x6, x7);
            local_8 = t2;
            if ((t2 & 0xff) == 0) goto L_20C8C10;
            System.Nullable<float>.get_Value((sp + 8));
            if (MEM64(x20 + 0xA8) != 0) {
                x20 = MEM64(x20 + 0xA8);
                goto L_20C8C04;
            }
            L_20C8C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E1688 Offset: 0x20E1688
        public virtual Nullable<float> GetInitialOpinionWithDiscoveredFaction(Faction otherFaction)
        {
            if ((*(0x3B0BB52) & 1) != 0) {
                x19 = otherFaction;
                x20 = this;
                goto L_20E16BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BB52) = 1;
            L_20E16BC:
            local_4 = 0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.ShouldIgnoreNewlyDiscoveredFaction(this, otherFaction);
            if ((t1 & 1) == 0) goto L_20E16DC;
            local_8 = 0;
            x0 = 0;
            goto L_20E1708;
            L_20E16DC:
            Pixelfactor.IP.Engine.FactionOpinionNeutralizer.FactionOpinionNeutralizerComponent.GetBaselineOpinion(this.faction, otherFaction, (sp + 4));
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            L_20E1708:
            return x0;
        }

        // RVA: 0x20E1718 Offset: 0x20E1718
        private bool ShouldIgnoreNewlyDiscoveredFaction(Faction otherFaction)
        {
            if (this.faction == 0) {
                x0 = this;
                x1 = otherFaction;
                goto L_20E1784;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(this.faction);
            if ((t1 & 1) == 0) {
                x19 = otherFaction;
                x20 = this.faction;
                goto L_20E1750;
            }
            if (otherFaction == 0) {
                x0 = t1;
                goto L_20E1784;
            }
            if (MEM32(otherFaction + 0x150) < 0) goto L_20E1774;
            x20 = this.faction;
            L_20E1750:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(x20);
            if ((t2 & 1) != 0) goto L_20E1774;
            if (otherFaction == 0) {
                x0 = t2;
                goto L_20E1784;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(otherFaction);
            if ((t3 & 1) == 0) goto L_20E1774;
            x0 = 1;
            goto L_20E1778;
            L_20E1774:
            x0 = 0;
            L_20E1778:
            return x0;
            L_20E1784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E1788 Offset: 0x20E1788
        private bool AllyWithOtherFactionRandomly(FactionAttitude attitude)
        {
            if ((*(0x3B0BB53) & 1) != 0) {
                x0 = this;
                x1 = attitude;
                x19 = this;
                x20 = attitude;
                goto L_20E17BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB53) = 1;
            L_20E17BC:
            if (this.faction == 0) goto L_20E19B0;
            if (MEM32(this.faction + 0x1B4) == 0x400) goto L_20E1998;
            if (attitude == 0) goto L_20E19B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(attitude + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20E17F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(attitude + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20E17F0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20E1998;
            if (MEM64(attitude + 0x28) == 0) {
                x0 = MEM64(attitude + 0x28);
                goto L_20E19B0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(attitude + 0x28));
            if ((t2 & 1) != 0) goto L_20E1998;
            if (this.aISettings == 0) {
                x0 = this.aISettings;
                goto L_20E19B0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(this.aISettings);
            if ((t3 & 1) != 0) goto L_20E1998;
            if (MEM64(attitude + 0x28) == 0) {
                x0 = t3;
                goto L_20E19B0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(attitude + 0x28) + 0x1A0);
                goto L_20E1844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(attitude + 0x28) + 0x1A0);
            L_20E1844:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20E1998;
            if (MEM64(attitude + 0x28) == 0) {
                x0 = t4;
                goto L_20E19B0;
            }
            if (MEM64(MEM64(attitude + 0x28) + 0x1A0) == 0) {
                x0 = t4;
                goto L_20E19B0;
            }
            if (MEM64(MEM64(MEM64(attitude + 0x28) + 0x1A0) + 0xA8) == 0) {
                x0 = t4;
                goto L_20E19B0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(attitude + 0x28) + 0x1A0) + 0xA8) + 0x70);
                goto L_20E1884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(MEM64(MEM64(attitude + 0x28) + 0x1A0) + 0xA8) + 0x70);
            L_20E1884:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_20E1998;
            if (MEM64(attitude + 0x28) == 0) {
                x0 = t5;
                goto L_20E19B0;
            }
            if (MEM64(MEM64(attitude + 0x28) + 0x110) == 0) {
                x0 = MEM64(MEM64(attitude + 0x28) + 0x110);
                goto L_20E19B0;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(MEM64(attitude + 0x28) + 0x110));
            if ((t6 & 1) != 0) goto L_20E1998;
            if (this.faction == 0) {
                x0 = t6;
                goto L_20E19B0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x70);
                goto L_20E18D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.faction + 0x70);
            L_20E18D0:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_20E1998;
            if (this.faction == 0) {
                x0 = t7;
                goto L_20E19B0;
            }
            if (MEM64(attitude + 0x28) == 0) {
                x0 = t7;
                goto L_20E19B0;
            }
            if (MEM64(MEM64(attitude + 0x28) + 0x1A0) == 0) {
                x0 = t7;
                goto L_20E19B0;
            }
            if (MEM64(MEM64(MEM64(attitude + 0x28) + 0x1A0) + 0xA8) == 0) {
                x0 = t7;
                goto L_20E19B0;
            }
            if (MEM64(this.faction + 0x70) == 0) {
                x0 = MEM64(this.faction + 0x70);
                goto L_20E19B0;
            }
            t8 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(this.faction + 0x70), MEM64(MEM64(MEM64(MEM64(attitude + 0x28) + 0x1A0) + 0xA8) + 0x70));
            if (t8 > 2) goto L_20E1998;
            if (MEM32(attitude + 0x18) != 0) goto L_20E1998;
            if (MEM32(attitude + 0x1C) <= ?) goto L_20E1998;
            t9 = UnityEngine.Random.get_value();
            if (t9 >= 0) goto L_20E1998;
            t10 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetTotalNumberOfAlliances(this);
            if (t10 > 5) goto L_20E1998;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E19B0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(this.faction, MEM64(attitude + 0x28), 1);
            if (MEM64(attitude + 0x28) == 0) {
                x0 = MEM64(attitude + 0x28);
                goto L_20E19B0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(MEM64(attitude + 0x28), this.faction, 1);
            x19 = 1;
            goto L_20E199C;
            L_20E1998:
            x19 = 0;
            L_20E199C:
            return x19;
            L_20E19B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF2D0 Offset: 0x20CF2D0
        public virtual bool IsAlwaysAtWarWithFaction(Faction otherFaction)
        {
            if ((*(0x3B0BB54) & 1) != 0) {
                x0 = this;
                x1 = otherFaction;
                x19 = otherFaction;
                x20 = this;
                goto L_20CF300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB54) = 1;
            L_20CF300:
            if (this.faction == 0) goto L_20CF388;
            if (MEM64(this.faction + 0x110) == 0) goto L_20CF388;
            if (MEM8(MEM64(this.faction + 0x110) + 0x4C) == 0) goto L_20CF320;
            L_20CF318:
            x0 = 1;
            goto L_20CF37C;
            L_20CF320:
            if (this.mercenaryHireInfo == 0) goto L_20CF378;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.mercenaryHireInfo + 0x10);
                goto L_20CF344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.mercenaryHireInfo + 0x10);
            L_20CF344:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20CF378;
            if (this.mercenaryHireInfo == 0) {
                x0 = t1;
                goto L_20CF388;
            }
            if (MEM64(this.mercenaryHireInfo + 0x10) == 0) {
                x0 = MEM64(this.mercenaryHireInfo + 0x10);
                goto L_20CF388;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(MEM64(this.mercenaryHireInfo + 0x10), otherFaction);
            if (t2 == 1) goto L_20CF318;
            L_20CF378:
            x0 = 0;
            L_20CF37C:
            return x0;
            L_20CF388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E19B4 Offset: 0x20E19B4
        public virtual bool get_BuildStealthShips()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20E19D4;
            }
            if (MEM64(this.faction + 0x68) == 0) goto L_20E19D4;
            return MEM8(MEM64(this.faction + 0x68) + 0x70);
            L_20E19D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E19D8 Offset: 0x20E19D8
        public virtual float get_PreferenceToBuildCloakedShips()
        {
            if (this.aISettings == 0) {
                x0 = this;
                goto L_20E19F0;
            }
            return this;
            L_20E19F0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20E19F4 Offset: 0x20E19F4
        public virtual bool get_GroupStealthShipsTogether()
        {
            return 1;
        }

        // RVA: 0x20E19FC Offset: 0x20E19FC
        public Unit GetFirstUsableShip()
        {
            if ((*(0x3B0BB55) & 1) != 0) {
                x19 = this;
                goto L_20E1A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            *(0x3B0BB55) = 1;
            L_20E1A50:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20E1AF4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_20E1ADC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_20E1A90:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E1AC0;
            }
            if (0x3b0b000 == 0) {
                x0 = t3;
                goto L_20E1AEC;
            }
            if (*(0x3B0B0E0) == 0) {
                x0 = t3;
                goto L_20E1AF0;
            }
            if (MEM32(*(0x3B0B0E0) + 0xA0) != 0) {
                x0 = t3;
                goto L_20E1A90;
            }
            x0 = t3;
            x20 = 0x3b0b000;
            x21 = 5;
            goto L_20E1AC8;
            L_20E1AC0:
            x20 = 0;
            x21 = 2;
            L_20E1AC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20E1AD4:
            x0 = (x21 == 5 ? x20 : 0);
            L_20E1ADC:
            return x0;
            L_20E1AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E1AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E1AF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E1B00;
            L_20E1B00:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E1B3C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_20E1B44;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_20E1AD4;
            L_20E1B3C:
            x20 = 0;
            goto L_20E1B50;
            L_20E1B44:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E1B50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20E1B70;
            _Unwind_Resume(x19);
            L_20E1B70:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E1B7C Offset: 0x20E1B7C
        public double get_LastOrderedPatrolTime()
        {
            return this;
        }

        // RVA: 0x20E1B84 Offset: 0x20E1B84
        public void set_LastOrderedPatrolTime(double value)
        {
            this.lastOrderedPatrolTime = f0;
            return;
        }

        // RVA: 0x20E1B8C Offset: 0x20E1B8C
        public double get_LastBuiltUnitTime()
        {
            return this;
        }

        // RVA: 0x20E1B94 Offset: 0x20E1B94
        public void set_LastBuiltUnitTime(double value)
        {
            this.lastBuiltUnitTime = f0;
            return;
        }

        // RVA: 0x20E1B9C Offset: 0x20E1B9C
        public int get_LastRpProvision()
        {
            return this.lastRpProvision;
        }

        // RVA: 0x20E1BA4 Offset: 0x20E1BA4
        public int get_LastRpUsage()
        {
            return this.lastRpUsage;
        }

        // RVA: 0x20D6A18 Offset: 0x20D6A18
        public int get_TotalRpProvision()
        {
            if ((*(0x3B0BB56) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_20D6AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Could not find engine faction type to apply rp provision: " /* string literal */);
            *(0x3B0BB56) = 1;
            x19 = 0x3b0b000;
            L_20D6AA8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20D6C20;
            if (MEM64(this.faction + 0x1F8) == 0) {
                x0 = MEM64(this.faction + 0x1F8);
                goto L_20D6C20;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(this.faction + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = MEM32(this.faction + 0xE0);
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot("Could not find engine faction type to apply rp provision: " /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20D6B18:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20D6B3C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_20D6C1C;
            }
            x0 = t2;
            x19 = (MEM32(local_18 + 0xC8) + x19);
            goto L_20D6B18;
            L_20D6B3C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20D6B48:
            if (this.faction == 0) goto L_20D6C20;
            if ((MEM32(this.faction + 0x1B4) & 0xffffbfff) == 0) goto L_20D6BFC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x68);
                goto L_20D6B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(this.faction + 0x68);
            L_20D6B70:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x8 = this.faction;
                goto L_20D6BA0;
            }
            if (this.faction == 0) {
                x0 = t3;
                goto L_20D6C20;
            }
            if (MEM64(this.faction + 0x68) == 0) {
                x0 = t3;
                goto L_20D6C20;
            }
            x19 = (MEM32(MEM64(this.faction + 0x68) + 0x30) + x19);
            goto L_20D6BFC;
            L_20D6BA0:
            if (x8 == 0) goto L_20D6C20;
            local_8 = MEM64(x25);
            local_10 = -1;
            local_18 = MEM32(x8 + 0x1B4);
            t4 = System.Enum.ToString((sp + 8));
            t5 = System.String.Concat(MEM64(x24), t4);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                goto L_20D6BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            L_20D6BF0:
            UnityEngine.Debug.LogError(x20);
            L_20D6BFC:
            return x19;
            L_20D6C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D6C20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20D6C28:
            if (x1 != 1) {
                x22 = x0;
                goto L_20D6C64;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20D6B48;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x22 = x0;
            L_20D6C64:
            x21 = 0;
            goto L_20D6C70;
            L_20D6C70:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20D6C90;
            _Unwind_Resume(x22);
            L_20D6C90:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20DA0E8 Offset: 0x20DA0E8
        public FactionTypeInfo get_FactionTypeInfo()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20DA100;
            }
            return MEM64(this.faction + 0x68);
            L_20DA100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E1BAC Offset: 0x20E1BAC
        public MercenaryHireInfo get_MercenaryHireInfo()
        {
            return this.mercenaryHireInfo;
        }

        // RVA: 0x20E1BB4 Offset: 0x20E1BB4
        public void set_MercenaryHireInfo(MercenaryHireInfo value)
        {
            if (this.mercenaryHireInfo == value) goto L_20E1BC8;
            MEM64((this + 0x60)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
            L_20E1BC8:
            return;
        }

        // RVA: 0x20D32B0 Offset: 0x20D32B0
        public Sector get_HomeSector()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20D32C8;
            }
            return MEM64(this.faction + 0x70);
            L_20D32C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DE3AC Offset: 0x20DE3AC
        public CollectCargoOwnerMode GetCollectCargoOwnerMode()
        {
            if (this.faction == 0) {
                x0 = this;
                goto L_20DE3EC;
            }
            return (MEM32(this.faction + 0x150) < 0 ? (MEM32(this.faction + 0x150) < 0 ? 2 : 3) : 0);
            L_20DE3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E1BCC Offset: 0x20E1BCC
        public CollectCargoOwnerMode GetCollectCargoOwnerMode(float virtue, float opinion)
        {
            if (f0 >= 0) goto L_20E1BF8;
            return (f0 < 0 ? 2 : 3);
            L_20E1BF8:
            return 0;
        }

        // RVA: 0x20DE164 Offset: 0x20DE164
        public bool TryOrderSellCargo(Fleet fleet, bool sellEquipment, float lowSpaceThreshold = 0.25)
        {
            if ((*(0x3B0BB57) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = sellEquipment;
                x20 = sellEquipment;
                x3 = lowSpaceThreshold;
                goto L_20DE19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            *(0x3B0BB57) = 1;
            f8 = f0;
            L_20DE19C:
            if (fleet == 0) goto L_20DE22C;
            t1 = Pixelfactor.IP.Engine.Fleet.GetCachedFreeCargoSpace01(fleet);
            if (t1 >= 0) goto L_20DE214;
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t2 == 0) {
                x0 = t2;
                goto L_20DE22C;
            }
            MEM32(t2 + 0x48) = -1;
            MEM8(t2 + 0x78) = (sellEquipment & 1);
            MEM16(t2 + 0x54) = 0x100;
            MEM32(t2 + 0x38) = 1;
            MEM32(t2 + 0x30) = 0x44480000;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t2, 1);
            t3 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t3;
            x20 = 1;
            goto L_20DE218;
            L_20DE214:
            x20 = 0;
            L_20DE218:
            return x20;
            L_20DE22C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20DE230 Offset: 0x20DE230
        protected void AssignScavengerOrders(Fleet fleet)
        {
            if ((*(0x3B0BB58) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x21 = this;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
                goto L_20DE26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            *(0x3B0BB58) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            L_20DE26C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20DE324;
            }
            MEM8(t1 + 0x34) = 1;
            MEM32(t1 + 0x48) = -1;
            if (this.faction == 0) {
                x0 = t1;
                goto L_20DE324;
            }
            MEM32(t1 + 0x54) = (MEM32(this.faction + 0x150) < 0 ? (MEM32(this.faction + 0x150) < 0 ? 2 : 3) : 0);
            MEM32(t1 + 0x38) = 1;
            t2 = UnityEngine.Random.Range(0, x1);
            MEM32(t1 + 0x30) = t2;
            MEM32(t1 + 0x24) = 0x3e99;
            if (fleet == 0) goto L_20DE324;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            t3 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t3;
            return;
            L_20DE324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20D20AC Offset: 0x20D20AC
        private void OrderFleetToCollectCargo(Fleet fleet, Unit cargo)
        {
            if ((*(0x3B0BB59) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x2 = cargo;
                x20 = cargo;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
                goto L_20D20E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
            *(0x3B0BB59) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
            L_20D20E8:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20D2150;
            }
            MEM64(t1 + 0x58) = cargo;
            MEM8((t1 + 0x58) - 0x24) = 1;
            MEM32((t1 + 0x58) - 0x10) = 0x63;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), cargo);
            MEM32((t1 + 0x58) - 0x20) = 1;
            if (fleet == 0) goto L_20D2150;
            Pixelfactor.IP.Engine.Fleet.InsertOrderAndRequeueActive(fleet, t1);
            t2 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t2;
            return;
            L_20D2150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C409C Offset: 0x20C409C
        public static FactionAIBase CreateFactionAIType(Transform parent, FactionAIType aiType)
        {
            if ((*(0x3B0BB5A) & 1) != 0) {
                x19 = parent;
                x20 = aiType;
                x8 = *(0x3B0BB5A);
                goto L_20C4174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIBandit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIBountyHunter>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIEmpire>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIEquipmentDealer>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIExplorer>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIMercenary>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIMiner>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIOutlaw>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIPassengerTransport>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIPatroller>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIScavenger>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIStationBuilder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAIStationOwner>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<FactionAITrader>()));
            *(0x3B0BB5A) = 1;
            x8 = 1;
            L_20C4174:
            if ((aiType - 1) > 14) goto L_20C41A0;
            return Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(parent); // tail call
            L_20C41A0:
            return 0;
        }

        // RVA: 0x20E1C00 Offset: 0x20E1C00
        public void CacheBuildableShipUnitClasses()
        {
            if ((*(0x3B0BB5B) & 1) != 0) {
                x19 = this;
                goto L_20E1C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT("No buildable ships will be cached as the faction {0} does not have a strategy" /* string literal */);
            *(0x3B0BB5B) = 1;
            L_20E1C94:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.cachedBuildableUnitClasses == 0) {
                x0 = this.cachedBuildableUnitClasses;
                goto L_20E1E0C;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.cachedBuildableUnitClasses);
            if (this.faction == 0) {
                x1 = this.faction;
                goto L_20E1E0C;
            }
            if (MEM64(this.faction + 0x1A0) == 0) {
                x1 = this.faction;
                goto L_20E1E0C;
            }
            if (MEM64(MEM64(this.faction + 0x1A0) + 0x48) == 0) {
                x1 = this.faction;
                goto L_20E1DA8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x1 = this.faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E1CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E1CE4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20E1D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20E1D04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20E1D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20E1D18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E1E0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x620) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x620);
                goto L_20E1E0C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x620));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitClass>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_20E1D58:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E1D98;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsShipUnitClassValidForBuilding(this, x20);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E1D58;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20E1E04;
            }
            if (this.cachedBuildableUnitClasses == 0) {
                x0 = this.cachedBuildableUnitClasses;
                goto L_20E1E08;
            }
            t4 = System.Collections.Generic.HashSet<int>.Add(this.cachedBuildableUnitClasses, MEM32(x20 + 0xC4));
            x0 = t4;
            goto L_20E1D58;
            L_20E1D98:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            goto L_20E1DF0;
            L_20E1DA8:
            t5 = System.String.Format("No buildable ships will be cached as the faction {0} does not have a strategy" /* string literal */, x1);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = this.faction;
                x20 = t5;
                goto L_20E1DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = this.faction;
            x20 = t5;
            L_20E1DE0:
            UnityEngine.Debug.LogError(x20, x19);
            L_20E1DF0:
            return;
            L_20E1E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E1E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E1E0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E1E20;
            L_20E1E20:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E1E54;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_20E1DF0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_20E1E54:
            x20 = 0;
            goto L_20E1E60;
            L_20E1E60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20E1E78;
            _Unwind_Resume(x19);
            L_20E1E78:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E1E84 Offset: 0x20E1E84
        public bool IsShipUnitClassValidForBuilding(UnitClass unitClass)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsUnitClassValidPurposeForBuilding(this, unitClass);
            if ((t1 & 1) == 0) goto L_20E1ED4;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsUnitClassValidCombatRatingForBuilding(this, unitClass);
            if ((t2 & 1) == 0) goto L_20E1ED4;
            if (unitClass == 0) {
                x0 = t2;
                goto L_20E1EEC;
            }
            if (MEM8(unitClass + 0x4C) == 0) goto L_20E1EE4;
            goto MEM64(this.defendUnitCache + 0x498); // indirect jump / switch
            L_20E1ED4:
            x0 = 0;
            L_20E1ED8:
            return x0;
            L_20E1EE4:
            x0 = 1;
            goto L_20E1ED8;
            L_20E1EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E204C Offset: 0x20E204C
        public bool IsUnitClassValidStealthPurposeForBuilding(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20E207C;
            }
            if (MEM8(unitClass + 0x4C) == 0) goto L_20E2070;
            goto MEM64(this.defendUnitCache + 0x498); // indirect jump / switch
            L_20E2070:
            return 1;
            L_20E207C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E1EF0 Offset: 0x20E1EF0
        public bool IsUnitClassValidPurposeForBuilding(UnitClass unitClass)
        {
            if ((*(0x3B0BB5C) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_20E1F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Faction requires a strategy" /* string literal */);
            *(0x3B0BB5C) = 1;
            L_20E1F3C:
            if (this.strategy == 0) goto L_20E1FB8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(this.strategy + 0x24);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E1F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(this.strategy + 0x24);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E1F60:
            if (*(0x3B067FB) != 0) goto L_20E1F80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E1F80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E1F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E1F94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20E2000;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), unitClass);
            x0 = ((t1 & x20) != 0 ? 1 : 0);
            goto L_20E1FF0;
            L_20E1FB8:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0xA8);
                x20 = &slot("Faction requires a strategy" /* string literal */);
                goto L_20E1FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = MEM64(x20 + 0xA8);
            x20 = &slot("Faction requires a strategy" /* string literal */);
            L_20E1FDC:
            UnityEngine.Debug.LogError(MEM64(x20), x19);
            x0 = 0;
            L_20E1FF0:
            return x0;
            L_20E2000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E2004 Offset: 0x20E2004
        public bool IsUnitClassValidCombatRatingForBuilding(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20E2048;
            }
            if (this.faction == 0) goto L_20E2048;
            if (MEM64(this.faction + 0x68) == 0) goto L_20E2048;
            if (MEM32(unitClass + 0x54) >= MEM32(MEM64(this.faction + 0x68) + 0x68)) {
                f0 = MEM32(unitClass + 0x54);
                x8 = MEM64(this.faction + 0x68);
                goto L_20E2034;
            }
            x0 = 0;
            goto L_20E2040;
            L_20E2034:
            x0 = (f0 <= MEM32(x8 + 0x6C) ? 1 : 0);
            L_20E2040:
            return x0;
            L_20E2048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF6FC Offset: 0x20CF6FC
        public void OnFleetOrdered(Fleet fleet)
        {
            t1 = UnityEngine.Time.get_time();
            if (fleet == 0) goto L_20CF71C;
            MEM32(fleet + 0xA8) = t1;
            return;
            L_20CF71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E2080 Offset: 0x20E2080
        public bool DoesFleetHaveRepairOrder(Fleet fleet)
        {
            if ((*(0x3B0BB5D) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                goto L_20E20EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder));
            *(0x3B0BB5D) = 1;
            L_20E20EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (fleet == 0) goto L_20E2220;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                goto L_20E2114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            L_20E2114:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder));
                goto L_20E216C;
            }
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t1;
                goto L_20E2220;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder));
                goto L_20E216C;
            }
            if (MEM8(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder) + 0x12C)) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder));
                goto L_20E216C;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder)) goto L_20E2218;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairFleetOrder));
            L_20E216C:
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_20E2220;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            L_20E2198:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E21E8;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_20E2198;
            }
            if (MEM8(*(0x0) + 0x12C) < MEM8(MEM64(x21) + 0x12C)) {
                x0 = t3;
                goto L_20E2198;
            }
            if (MEM64((MEM64(*(0x0) + 0xC8) + MEM8(MEM64(x21) + 0x12C)) - 0x8) != MEM64(x21)) {
                x0 = t3;
                goto L_20E2198;
            }
            x0 = t3;
            x20 = 1;
            x21 = 5;
            goto L_20E21F0;
            L_20E21E8:
            x20 = 0;
            x21 = 6;
            L_20E21F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20E21FC:
            x0 = ((x21 == 5 ? 1 : 0) & x20);
            L_20E2208:
            return x0;
            L_20E2218:
            x0 = 1;
            goto L_20E2208;
            L_20E2220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x20 = x0;
                x21 = x19;
                goto L_20E2260;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x19 = MEM64(t4);
                x21 = x19;
                goto L_20E2268;
            }
            x20 = 0;
            x21 = 0;
            goto L_20E21FC;
            L_20E2260:
            x19 = 0;
            goto L_20E2274;
            L_20E2268:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_20E2274:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20E228C;
            _Unwind_Resume(x20);
            L_20E228C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E2298 Offset: 0x20E2298
        public bool DoesFleetHaveRearmOrder(Fleet fleet)
        {
            if ((*(0x3B0BB5E) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                goto L_20E2304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder));
            *(0x3B0BB5E) = 1;
            L_20E2304:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (fleet == 0) goto L_20E2438;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                goto L_20E232C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            L_20E232C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder));
                goto L_20E2384;
            }
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t1;
                goto L_20E2438;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder));
                goto L_20E2384;
            }
            if (MEM8(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder) + 0x12C)) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder));
                goto L_20E2384;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder)) goto L_20E2430;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmOrder));
            L_20E2384:
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_20E2438;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            L_20E23B0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E2400;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_20E23B0;
            }
            if (MEM8(*(0x0) + 0x12C) < MEM8(MEM64(x21) + 0x12C)) {
                x0 = t3;
                goto L_20E23B0;
            }
            if (MEM64((MEM64(*(0x0) + 0xC8) + MEM8(MEM64(x21) + 0x12C)) - 0x8) != MEM64(x21)) {
                x0 = t3;
                goto L_20E23B0;
            }
            x0 = t3;
            x20 = 1;
            x21 = 5;
            goto L_20E2408;
            L_20E2400:
            x20 = 0;
            x21 = 6;
            L_20E2408:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20E2414:
            x0 = ((x21 == 5 ? 1 : 0) & x20);
            L_20E2420:
            return x0;
            L_20E2430:
            x0 = 1;
            goto L_20E2420;
            L_20E2438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x20 = x0;
                x21 = x19;
                goto L_20E2478;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x19 = MEM64(t4);
                x21 = x19;
                goto L_20E2480;
            }
            x20 = 0;
            x21 = 0;
            goto L_20E2414;
            L_20E2478:
            x19 = 0;
            goto L_20E248C;
            L_20E2480:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_20E248C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20E24A4;
            _Unwind_Resume(x20);
            L_20E24A4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E24B0 Offset: 0x20E24B0
        public Fleet GetStrongestFleet(Func<Fleet, bool> predicate, out float bestCombatRating)
        {
            if ((*(0x3B0BB5F) & 1) != 0) {
                x0 = this;
                x1 = predicate;
                x19 = this;
                x2 = bestCombatRating;
                x20 = bestCombatRating;
                x21 = predicate;
                goto L_20E2524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB5F) = 1;
            L_20E2524:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM32(bestCombatRating) = 0;
            if (this.faction == 0) goto L_20E2638;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20E2638;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_20E2580:
            x19 = x22;
            L_20E2584:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E2608;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_20E2634;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1C8))(x22, MEM64(MEM64(x22) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E2584;
            }
            if (predicate == 0) goto L_20E25CC;
            t4 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), x22, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E2584;
            }
            L_20E25CC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = MEM32(x22 + 0x178);
                goto L_20E25E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = MEM32(x22 + 0x178);
            L_20E25E0:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20E2600;
            }
            if (f8 <= MEM32(bestCombatRating)) {
                x0 = t5;
                goto L_20E2584;
            }
            x0 = t5;
            L_20E2600:
            MEM32(bestCombatRating) = f8;
            goto L_20E2580;
            L_20E2608:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E2614:
            return x19;
            L_20E2634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E2638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E2650;
            L_20E2650:
            if (x1 != 1) {
                x20 = x0;
                goto L_20E2684;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_20E2614;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_20E2684:
            x21 = 0;
            goto L_20E2690;
            L_20E2690:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20E26A8;
            _Unwind_Resume(x20);
            L_20E26A8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E26B4 Offset: 0x20E26B4
        public void AssignAllPilotRanks(bool updateDebugInfo)
        {
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.AssignRanksForFaction(this.faction, (updateDebugInfo & 1)); // tail call
            return;
        }

        // RVA: 0x20E26C4 Offset: 0x20E26C4
        public bool AnyFleetBuildingStations()
        {
            if ((*(0x3B0BB60) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E275C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB60) = 1;
            L_20E275C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.faction == 0) goto L_20E28E0;
            if (MEM64(this.faction + 0x1A8) == 0) {
                x0 = MEM64(this.faction + 0x1A8);
                goto L_20E28E0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder));
            x24 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder));
            L_20E27C8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E2898;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20E27EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20E27EC:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E27C8;
            }
            if (this == 0) {
                x0 = t3;
                goto L_20E28D0;
            }
            if (this.lastRpUsage == 0) {
                x0 = t3;
                goto L_20E2838;
            }
            if (MEM8(MEM64(this.lastRpUsage) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x0 = t3;
                goto L_20E2838;
            }
            if (MEM64((MEM64(MEM64(this.lastRpUsage) + 0xC8) + MEM8(MEM64(x23) + 0x12C)) - 0x8) == MEM64(x23)) {
                x0 = t3;
                goto L_20E288C;
            }
            x0 = t3;
            L_20E2838:
            if (MEM64(this + 0x180) == 0) goto L_20E28D8;
            if (MEM32(MEM64(this + 0x180) + 0x18) < 1) goto L_20E27C8;
            t4 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x180), 0);
            if (t4 == 0) {
                x0 = t4;
                goto L_20E27C8;
            }
            if (MEM8(MEM64(t4) + 0x12C) < MEM8(MEM64(x25) + 0x12C)) {
                x0 = t4;
                goto L_20E27C8;
            }
            if (MEM64((MEM64(MEM64(t4) + 0xC8) + MEM8(MEM64(x25) + 0x12C)) - 0x8) != MEM64(x25)) {
                x0 = t4;
                goto L_20E27C8;
            }
            x0 = t4;
            L_20E288C:
            x19 = 1;
            x21 = 5;
            goto L_20E28A0;
            L_20E2898:
            x19 = 0;
            x21 = 6;
            L_20E28A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E28AC:
            return ((x21 == 5 ? 1 : 0) & x19);
            L_20E28D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E28D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_20E28E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E28FC;
            L_20E28FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E2934;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_20E293C;
            }
            x19 = 0;
            x21 = 0;
            goto L_20E28AC;
            L_20E2934:
            x20 = 0;
            goto L_20E2948;
            L_20E293C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E2948:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E2960;
            _Unwind_Resume(x19);
            L_20E2960:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20C04D4 Offset: 0x20C04D4
        public void OnFactionStartedClaimingSameUnit(Unit unitBeingClaimed, ClaimingFaction ourClaim, Faction otherFaction, Unit otherFactionUnit)
        {
            if ((*(0x3B0BB61) & 1) != 0) {
                x0 = this;
                x1 = unitBeingClaimed;
                x19 = otherFactionUnit;
                x2 = ourClaim;
                x20 = otherFaction;
                x21 = this;
                x22 = ourClaim;
                x3 = otherFaction;
                x4 = otherFactionUnit;
                goto L_20C0514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BB61) = 1;
            L_20C0514:
            if (ourClaim == 0) goto L_20C06B0;
            if (MEM32(ourClaim + 0x10) <= *(0x2ADDC5C)) goto L_20C069C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C06B0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.faction, otherFaction);
            if (t1 == 0) {
                x0 = t1;
                goto L_20C06B0;
            }
            if (MEM32(t1 + 0x1C) >= 0) {
                f0 = MEM32(t1 + 0x1C);
                f8 = ?;
                x0 = t1;
                goto L_20C05AC;
            }
            if (this.faction == 0) {
                x0 = t1;
                goto L_20C06B0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAttitude.GetAge(t1);
            Pixelfactor.IP.Engine.Factions.FactionAttitude.set_Opinion(t1, 0);
            f0 = MEM32(t1 + 0x1C);
            f8 = ?;
            L_20C05AC:
            if (f0 >= 0) goto L_20C069C;
            if (this.faction == 0) goto L_20C06B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = (((abs(f0) + MEM32(this.faction + 0x154)) * f8) >= 0 ? ((min(((abs(f0) + MEM32(this.faction + 0x154)) * f8), ?) * *(0x2B42320)) + *(0x2B421D8)) : *(0x2B421D8));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20C060C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = (((abs(f0) + MEM32(this.faction + 0x154)) * f8) >= 0 ? ((min(((abs(f0) + MEM32(this.faction + 0x154)) * f8), ?) * *(0x2B42320)) + *(0x2B421D8)) : *(0x2B421D8));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20C060C:
            if (*(0x3B07B16) != 0) goto L_20C062C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20C062C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20C0640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20C0640:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20C06B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20C06B0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20C06B0;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x28) == 0) goto L_20C06B0;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20C06B0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleDamageFromSource(this.faction, otherFaction, otherFactionUnit, 0, x4); // tail call
            return;
            L_20C069C:
            return;
            L_20C06B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CFA30 Offset: 0x20CFA30
        public void .ctor()
        {
            if ((*(0x3B0BB62) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>));
                goto L_20CFB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, double>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Broadcast>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Fleet>));
            *(0x3B0BB62) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>));
            L_20CFB10:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.Queue<FactionAIBase.RecentlyLostUnit>.ctor(x0);
            this.recentlyLostUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.cachedBuildableUnitClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Broadcast>));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.List<object>.ctor(x0);
            this.recentDistressCalls = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            if (x0 == 0) goto L_20CFD14;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler.ctor(x0);
            this.commsHandler = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            MEM64((this + 0x70) + 0x18) = -0x10000000000001;
            MEM32((this + 0x70) + 0x2C) = 0x40000000;
            MEM32((this + 0x70) + 0x50) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Sector>));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ShipBuildSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<Fleet>));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.Queue<object>.ctor(x0, 4);
            this.idleFleetQueueChecker = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, double>));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.Dictionary<int, double>.ctor(x0);
            this.lastSentDistressCallTimes = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF0), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, float>));
            if (x0 == 0) goto L_20CFD14;
            System.Collections.Generic.Dictionary<int, float>.ctor(x0, 0x14);
            this.defendTargetCooldownTime = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF8), x0);
            this.repairFleetIndex = -1;
            MEM64((this + 0x104)) = *(0x2B44618);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20CFD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E296C Offset: 0x20E296C
        private static void .cctor()
        {
            if ((*(0x3B0BB63) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>));
                goto L_20E29FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Unit>));
            *(0x3B0BB63) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<FactionAIBase.WeightedUnit>));
            L_20E29FC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20E2B0C;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            if (x0 == 0) goto L_20E2B0C;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x32);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<Unit>));
            if (x0 == 0) goto L_20E2B0C;
            System.Collections.Generic.Queue<object>.ctor(x0, 10);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8) + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20E2B0C;
            System.Collections.Generic.HashSet<int>.ctor(x0, 4);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xB8) + 0x18), x0); // tail call
            return;
            L_20E2B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.WeightedUnit.get_DefendPriority(x0); // tail call
        }
    }
}
