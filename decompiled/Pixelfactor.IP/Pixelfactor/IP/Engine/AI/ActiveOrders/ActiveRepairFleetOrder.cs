// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1899
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveRepairFleetOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private bool repairHasInsufficientCredits; // 0x4C
        private Unit currentRepairLocation; // 0x50
        public RepairFleetOrder RepairGroupObjective; // 0x58
        private ActiveRepairFleetOrderState state; // 0x60
        private const float attemptRepairsInterval = 3;
        private float nextAttemptRepairsTime; // 0x64

        // ---- Methods ----

        // RVA: 0x209B078 Offset: 0x209B078
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8C4) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                goto L_209B0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient Credits" /* string literal */);
            *(0x3B0B8C4) = 1;
            L_209B0D4:
            if (this.state == 2) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_209B1C4;
            }
            if (this.state == 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_209B150;
            }
            if (this.state != 0) goto L_209B35C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.currentRepairLocation;
                goto L_209B108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.currentRepairLocation;
            L_209B108:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209B304;
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.IsRepairLocationValid(this, this.currentRepairLocation);
            if ((t2 & 1) == 0) goto L_209B304;
            if (this.state == 1) goto L_209B35C;
            this.state = 1;
            if (MEM8(this + 0x28) == 0) goto L_209B1BC;
            MEM8(this + 0x28) = 0;
            goto L_209B1BC;
            L_209B150:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.currentRepairLocation;
                goto L_209B164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.currentRepairLocation;
            L_209B164:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_209B304;
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.IsRepairLocationValid(this, this.currentRepairLocation);
            if ((t4 & 1) == 0) goto L_209B304;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209B300;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), this.currentRepairLocation);
            if ((t5 & 1) == 0) goto L_209B35C;
            if (this.state == 2) goto L_209B35C;
            this.state = 2;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            L_209B1BC:
            this.repairHasInsufficientCredits = 0;
            goto L_209B35C;
            L_209B1C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.currentRepairLocation;
                goto L_209B1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.currentRepairLocation;
            L_209B1D8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_209B304;
            t7 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.IsRepairLocationValid(this, this.currentRepairLocation);
            if ((t7 & 1) == 0) goto L_209B304;
            t8 = UnityEngine.Time.get_time();
            if (t8 <= this.nextAttemptRepairsTime) goto L_209B35C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209B300;
            }
            t9 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), this.currentRepairLocation);
            if ((t9 & 1) == 0) goto L_209B348;
            if (MEM64(this + 0x38) == 0) {
                x0 = t9;
                goto L_209B300;
            }
            x20 = 0;
            x24 = 0;
            x25 = &slot("Insufficient Credits" /* string literal */);
            x26 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            x27 = 1;
            x8 = MEM64(this + 0x38);
            L_209B24C:
            if (MEM64(x8 + 0x120) == 0) {
                x0 = MEM64(x8 + 0x120);
                goto L_209B300;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x120) + 0x18)) goto L_209B32C;
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x120), x20);
            if (t10 == 0) {
                x0 = t10;
                goto L_209B300;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t10;
                x22 = MEM64(t10 + 0x18);
                goto L_209B288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t10;
            x22 = MEM64(t10 + 0x18);
            L_209B288:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_209B2F4;
            }
            t12 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.UnitRequiresRepair(t11, MEM64(x21 + 0x18));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_209B2F4;
            }
            t13 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.GetCostToRepairUnit(this, MEM64(x21 + 0x18), this.currentRepairLocation);
            t14 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.IsAffordableConsideringReserve(this, t13);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_209B2D8;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.PerformRepairs(this, MEM64(x21 + 0x18));
            goto L_209B2F4;
            L_209B2D8:
            this.repairHasInsufficientCredits = x27;
            if (this.RepairGroupObjective == 0) goto L_209B300;
            if (MEM32(this.RepairGroupObjective + 0x54) == 1) goto L_209B374;
            x24 = (x24 + 1);
            L_209B2F4:
            if (MEM64(this + 0x38) != 0) {
                x20 = (x20 + 1);
                x8 = MEM64(this + 0x38);
                goto L_209B24C;
            }
            L_209B300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209B304:
            goto MEM64(MEM64(this) + 0x388); // indirect jump / switch
            L_209B32C:
            if (x24 != 0) goto L_209B348;
            t15 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            L_209B348:
            t16 = UnityEngine.Time.get_time();
            this.nextAttemptRepairsTime = (t16 + ?);
            L_209B35C:
            return;
            L_209B374:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x25)); // tail call
            return;
        }

        // RVA: 0x209BB4C Offset: 0x209BB4C
        private bool UnitRequiresRepair(Unit unit)
        {
            if ((*(0x3B0B8C5) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_209BB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B8C5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_209BB80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_209BB90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_209BB90:
            return Pixelfactor.IP.Engine.UnitExtensions.RequiresRepair(unit, 1, 1, 0); // tail call
        }

        // RVA: 0x209BBCC Offset: 0x209BBCC
        private void PerformRepairs(Unit unit)
        {
            if (this.currentRepairLocation == 0) {
                x0 = this;
                x1 = unit;
                x3 = this.currentRepairLocation;
                goto L_209BBF8;
            }
            if (MEM64(this + 0x38) == 0) {
                x3 = this.currentRepairLocation;
                goto L_209BBF8;
            }
            Pixelfactor.IP.Engine.RepairHelper.RepairAll(MEM64(this.currentRepairLocation + 0xA8), MEM64(MEM64(this + 0x38) + 0x148), unit, this.currentRepairLocation); // tail call
            return;
            L_209BBF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20979F4 Offset: 0x20979F4
        protected virtual void OnRepairLocationNullOrInvalid()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.set_CurrentRepairLocation(this, 0);
            if (this.state == 0) goto L_2097A1C;
            this.state = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            this.repairHasInsufficientCredits = 0;
            L_2097A1C:
            return;
        }

        // RVA: 0x209BBFC Offset: 0x209BBFC
        private int GetCostToRepairUnit(Unit unit, Unit repairingUnit)
        {
            if (this.currentRepairLocation == 0) {
                x0 = this;
                x1 = unit;
                x2 = repairingUnit;
                goto L_209BC28;
            }
            if (MEM64(this + 0x38) == 0) goto L_209BC28;
            return Pixelfactor.IP.Engine.RepairHelper.GetCostToRepairAllDamage(MEM64(this.currentRepairLocation + 0xA8), MEM64(MEM64(this + 0x38) + 0x148), repairingUnit, unit); // tail call
            L_209BC28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209BBB0 Offset: 0x209BBB0
        private bool HasEnoughCreditsToRepairUnit(Unit unit, Unit repairingUnit)
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.GetCostToRepairUnit(this, unit, repairingUnit);
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.IsAffordableConsideringReserve(this, t1); // tail call
        }

        // RVA: 0x209BC2C Offset: 0x209BC2C
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8C6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_209BC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8C6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_209BC60:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentRepairLocation;
                goto L_209BC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentRepairLocation;
            L_209BC74:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209BCB8;
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.IsRepairLocationValid(this, this.currentRepairLocation);
            if ((t2 & 1) == 0) goto L_209BCB8;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209BCC4;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, this.currentRepairLocation); // tail call
            return;
            L_209BCB8:
            return;
            L_209BCC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209B990 Offset: 0x209B990
        public bool IsRepairLocationValid(Unit unit)
        {
            if ((*(0x3B0B8C7) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_209B9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8C7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_209B9CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_209B9DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_209B9DC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_209BA2C;
            if (unit == 0) {
                x0 = t1;
                goto L_209BA40;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockableAndNotDocked(unit);
            if ((t2 & 1) == 0) goto L_209BA2C;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t2;
                goto L_209BA40;
            }
            if (MEM8(MEM64(unit + 0xE0) + 0x96) == 0) goto L_209BA2C;
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.HasGoodRelationsWithRepairLocation(this, unit);
            if ((t3 & 1) == 0) goto L_209BA2C;
            x0 = 1;
            goto L_209BA30;
            L_209BA2C:
            x0 = 0;
            L_209BA30:
            return x0;
            L_209BA40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209BCC8 Offset: 0x209BCC8
        private bool HasGoodRelationsWithRepairLocation(Unit unit)
        {
            if ((*(0x3B0B8C8) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_209BCFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8C8) = 1;
            L_209BCFC:
            if (unit == 0) goto L_209BDA0;
            if (MEM64(this + 0x38) == 0) goto L_209BDA0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x22 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209BD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            x22 = MEM64(MEM64(this + 0x38) + 0x148);
            L_209BD28:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_209BD44;
            }
            x0 = 1;
            goto L_209BD90;
            L_209BD44:
            if (MEM64(this + 0x38) == 0) goto L_209BDA0;
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(unit, MEM64(MEM64(this + 0x38) + 0x148));
            if ((t2 & 1) == 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209BD6C;
            }
            x0 = 0;
            goto L_209BD90;
            L_209BD6C:
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_209BDA0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(unit + 0xA8), x20);
            x0 = (t3 > *(0x2B433BC) ? 1 : 0);
            L_209BD90:
            return x0;
            L_209BDA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209BDA4 Offset: 0x209BDA4
        public Unit get_CurrentRepairLocation()
        {
            return this.currentRepairLocation;
        }

        // RVA: 0x20978D8 Offset: 0x20978D8
        public void set_CurrentRepairLocation(Unit value)
        {
            if ((*(0x3B0B8C9) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2097914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8C9) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2097914:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x50);
                x22 = this.currentRepairLocation;
                goto L_209792C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x50);
            x22 = this.currentRepairLocation;
            L_209792C:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2097994;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_2097964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_2097964:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2097980;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            L_2097980:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_2097994:
            return;
        }

        // RVA: 0x209BDAC Offset: 0x209BDAC
        public ActiveRepairFleetOrderState get_RepairState()
        {
            return this.state;
        }

        // RVA: 0x209BA74 Offset: 0x209BA74
        public void set_RepairState(ActiveRepairFleetOrderState value)
        {
            if (this.state == value) goto L_209BABC;
            this.state = value;
            if (value == 0) {
                x1 = value;
                x19 = this;
                goto L_209BAB0;
            }
            if (value == 2) goto L_209BAB0;
            if (value != 1) goto L_209BAB8;
            if (MEM8(this + 0x28) == 0) goto L_209BAB8;
            MEM8(this + 0x28) = 0;
            goto L_209BAB8;
            L_209BAB0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            L_209BAB8:
            this.repairHasInsufficientCredits = 0;
            L_209BABC:
            return;
        }

        // RVA: 0x209BDB4 Offset: 0x209BDB4
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8CA) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                goto L_209BE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Repair In progress" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Moving to {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Looking for repair station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient credits" /* string literal */);
            *(0x3B0B8CA) = 1;
            L_209BE24:
            if (this.state == 2) goto L_209BEF8;
            if (this.state == 1) goto L_209BE48;
            if (this.state != 0) goto L_209BEE4;
            x8 = &slot("Looking for repair station" /* string literal */);
            goto L_209BF14;
            L_209BE48:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.currentRepairLocation;
                goto L_209BE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.currentRepairLocation;
            L_209BE64:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_209BEE4;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209BF28;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = this.currentRepairLocation;
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = &slot("Moving to {0}" /* string literal */);
                goto L_209BEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = this.currentRepairLocation;
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = &slot("Moving to {0}" /* string literal */);
            L_209BEA8:
            t2 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(localFaction, x21, x20, 1, 0);
            return System.String.Format(MEM64(x22), t2); // tail call
            L_209BEE4:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x20, t2); // tail call
            L_209BEF8:
            if (MEM8(x20 + 0x4C) == 0) goto L_209BF0C;
            x8 = &slot("Insufficient credits" /* string literal */);
            goto L_209BF14;
            L_209BF0C:
            x8 = &slot("Repair In progress" /* string literal */);
            L_209BF14:
            return MEM64(x8);
            L_209BF28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209BF2C Offset: 0x209BF2C
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            return 2;
        }

        // RVA: 0x209BF34 Offset: 0x209BF34
        public override bool RequestUndock(NpcPilot npcPilot)
        {
            return (this.state != 2 ? 1 : 0);
        }

        // RVA: 0x2097A2C Offset: 0x2097A2C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
