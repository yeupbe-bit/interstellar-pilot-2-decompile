// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1879
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveAttackTargetOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public AttackTargetOrder AttackTargetObjective; // 0x50
        private Unit targetUnit; // 0x58
        private Nullable<Vector3> currentDockSectorPosition; // 0x60
        private Faction originalTargetFaction; // 0x70

        // ---- Methods ----

        // RVA: 0x20916F8 Offset: 0x20916F8
        public override bool get_IsValid()
        {
            if ((*(0x3B0B850) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_209172C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B850) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_209172C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.targetUnit;
                goto L_2091740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.targetUnit;
            L_2091740:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x2091758 Offset: 0x2091758
        public Unit get_Target()
        {
            return this.targetUnit;
        }

        // RVA: 0x2091760 Offset: 0x2091760
        public void set_Target(Unit value)
        {
            if ((*(0x3B0B851) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_209179C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B851) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_209179C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x58);
                x22 = this.targetUnit;
                goto L_20917B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x58);
            x22 = this.targetUnit;
            L_20917B4:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_20917EC;
            this.targetUnit = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_20917EC:
            return;
        }

        // RVA: 0x20917FC Offset: 0x20917FC
        public override float GetAdditionalCombatTargetPriority(Unit combatTarget)
        {
            if ((*(0x3B0B852) & 1) != 0) {
                x1 = combatTarget;
                x19 = this;
                x20 = combatTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2091838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B852) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2091838:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.targetUnit;
                goto L_209184C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.targetUnit;
            L_209184C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20918E8;
            }
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_20918FC;
            }
            if (MEM8(this.targetUnit + 0x30) == 0) {
                x0 = this.targetUnit;
                goto L_20918E8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.targetUnit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20918E8;
            }
            if (this.targetUnit == 0) {
                x0 = t2;
                goto L_20918FC;
            }
            if (MEM64(this.targetUnit + 0x88) == 0) {
                x0 = MEM64(this.targetUnit + 0x88);
                goto L_20918FC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(this.targetUnit + 0x88));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_20918AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_20918AC:
            t4 = UnityEngine.Object.op_Equality(combatTarget, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20918E8;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t4;
                goto L_20918FC;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_20918FC;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(MEM64(this + 0x38) + 0x148), x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20918E8;
            }
            x0 = t5;
            goto L_20918EC;
            L_20918E8:
            L_20918EC:
            return x0;
            L_20918FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091908 Offset: 0x2091908
        public override void AddSpecificTargets(List<AISpecificTarget> targets)
        {
            if ((*(0x3B0B853) & 1) != 0) {
                x1 = targets;
                x19 = targets;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2091954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AISpecificTarget>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B853) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2091954:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.targetUnit;
                goto L_209196C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.targetUnit;
            L_209196C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2091A20;
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_2091A34;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.targetUnit);
            if ((t2 & 1) != 0) goto L_2091A20;
            local_0 = this.targetUnit;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, this.targetUnit);
            if (this.AttackTargetObjective == 0) goto L_2091A34;
            local_8 = MEM32(this.AttackTargetObjective + 0x54);
            if (targets == 0) goto L_2091A34;
            MEM32(targets + 0x1C) = (MEM32(targets + 0x1C) + 1);
            if (MEM64(targets + 0x10) == 0) {
                x1 = this.targetUnit;
                x2 = MEM32(this.AttackTargetObjective + 0x54);
                goto L_2091A34;
            }
            if (MEM64(targets + 0x18) >= MEM32(MEM64(targets + 0x10) + 0x18)) {
                x1 = this.targetUnit;
                x2 = MEM32(this.AttackTargetObjective + 0x54);
                x9 = methodof(System.Collections.Generic.List<AISpecificTarget>.Add());
                goto L_2091A0C;
            }
            MEM32(targets + 0x18) = (MEM64(targets + 0x18) + 1);
            MEM64((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20) = this.targetUnit;
            MEM64(((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20) + 0x8) = MEM32(this.AttackTargetObjective + 0x54);
            IL2CPP_WRITE_BARRIER(((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20), 0);
            goto L_2091A20;
            L_2091A0C:
            System.Collections.Generic.List<AISpecificTarget>.AddWithResize(targets, x1);
            L_2091A20:
            return;
            L_2091A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091A38 Offset: 0x2091A38
        protected override void onInit()
        {
            if ((*(0x3B0B854) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2091A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B854) = 1;
            L_2091A64:
            if (this.AttackTargetObjective == 0) goto L_2091AD4;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder.set_Target(this, MEM64(this.AttackTargetObjective + 0x60));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_2091A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.targetUnit;
            L_2091A94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2091AC8;
            if (this.targetUnit == 0) {
                x0 = t1;
                goto L_2091AD4;
            }
            this.originalTargetFaction = MEM64(this.targetUnit + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0x70), MEM64(this.targetUnit + 0xA8)); // tail call
            return;
            L_2091AC8:
            return;
            L_2091AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091AD8 Offset: 0x2091AD8
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B855) & 1) != 0) {
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_2091B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B855) = 1;
            L_2091B08:
            if (this.AttackTargetObjective == 0) goto L_2091C38;
            if (MEM8(this.AttackTargetObjective + 0x58) == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                x8 = this.AttackTargetObjective;
                goto L_2091B78;
            }
            if (MEM64(this + 0x38) == 0) goto L_2091C38;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2091B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2091B3C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_2091BB4;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2091C38;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2091C38;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(MEM64(this + 0x38) + 0x148), this.targetUnit);
            if ((t2 & 1) == 0) goto L_2091BB4;
            if (this.AttackTargetObjective == 0) {
                x0 = t2;
                goto L_2091C38;
            }
            x0 = t2;
            x8 = this.AttackTargetObjective;
            L_2091B78:
            if (MEM8(x8 + 0x59) == 0) goto L_2091BD8;
            if (this.targetUnit == 0) goto L_2091C38;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.targetUnit + 0xA8);
                x21 = this.originalTargetFaction;
                goto L_2091BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.targetUnit + 0xA8);
            x21 = this.originalTargetFaction;
            L_2091BA0:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_2091BD8;
            L_2091BB4:
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_2091BD8:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2091C38;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsIdle(MEM64(this + 0x38));
            if ((t4 & 1) == 0) goto L_2091C28;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_2091C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.targetUnit;
            L_2091C00:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2091C28;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_2091C28:
            return;
            L_2091C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091C3C Offset: 0x2091C3C
        protected override void onFleetReachedTarget()
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder.get_IsTargetDocked(this);
            if ((t1 & 1) == 0) goto L_2091CE0;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2091CE8;
            }
            if (this.targetUnit == 0) {
                x0 = t1;
                goto L_2091CE8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2091CE8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.targetUnit + 0xA8), -1);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2091CE8;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(this + 0x38));
            if (t2 == 0) {
                x0 = t2;
                goto L_2091CE8;
            }
            if (MEM8(t2 + 0x18) == 0) {
                x19 = this;
                goto L_2091CD4;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2091CE8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) {
                x0 = t2;
                goto L_2091CE8;
            }
            if (MEM64(this + 0x30) == 0) {
                x0 = t2;
                goto L_2091CE8;
            }
            if (MEM64(MEM64(this + 0x30) + 0x2B8) == 0) {
                x0 = t2;
                goto L_2091CE8;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58);
                goto L_2091CE8;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58), MEM64(MEM64(MEM64(this + 0x30) + 0x2B8) + 0x20), 0, 0, 0);
            L_2091CD4:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder.AssignRandomPositionNearDockedTarget(this); // tail call
            return;
            L_2091CE0:
            return;
            L_2091CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091DDC Offset: 0x2091DDC
        private void AssignRandomPositionNearDockedTarget()
        {
            if ((*(0x3B0B856) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_2091E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0B856) = 1;
            x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            L_2091E14:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder.GetRandomSectorPositionNearTargetDock(this);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x20));
            this.currentDockSectorPosition = 0;
            return;
        }

        // RVA: 0x2091CF0 Offset: 0x2091CF0
        public bool get_IsTargetDocked()
        {
            if ((*(0x3B0B857) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2091D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B857) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2091D24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_2091D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetUnit;
            L_2091D38:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2091DC8;
            if (this.targetUnit == 0) {
                x0 = t1;
                goto L_2091DD8;
            }
            if (MEM8(this.targetUnit + 0x30) == 0) goto L_2091DC8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.targetUnit + 0x88);
                goto L_2091D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.targetUnit + 0x88);
            L_2091D70:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2091DC8;
            if (this.targetUnit == 0) {
                x0 = t2;
                goto L_2091DD8;
            }
            if (MEM64(this.targetUnit + 0x88) == 0) {
                x0 = MEM64(this.targetUnit + 0x88);
                goto L_2091DD8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(this.targetUnit + 0x88));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_2091DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_2091DB4:
            return UnityEngine.Object.op_Implicit(x19); // tail call
            L_2091DC8:
            return 0;
            L_2091DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091E44 Offset: 0x2091E44
        private Vector3 GetRandomSectorPositionNearTargetDock()
        {
            if ((*(0x3B0B858) & 1) != 0) {
                x19 = this;
                goto L_2091E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B858) = 1;
            L_2091E8C:
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_2091FC8;
            }
            t1 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.targetUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_2091FC8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1B8))(t1, MEM64(MEM64(t1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM64(t1 + 0xE0) == 0) {
                x0 = MEM64(t1 + 0xE0);
                goto L_2091FC8;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t1 + 0xE0));
            if (this.targetUnit == 0) goto L_2091FC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = t3;
                f8 = f0;
                f9 = f1;
                x19 = MEM64(this.targetUnit + 0x20);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2091F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = t3;
            f8 = f0;
            f9 = f1;
            x19 = MEM64(this.targetUnit + 0x20);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2091F08:
            if (*(0x3B07B16) != 0) goto L_2091F28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2091F28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2091F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2091F3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2091FC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 + (f13 * max((f14 + f14), 0x43480000)));
                f8 = (f8 + (f11 * max((f14 + f14), 0x43480000)));
                f9 = (f9 + (f12 * max((f14 + f14), 0x43480000)));
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_2091F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 + (f13 * max((f14 + f14), 0x43480000)));
            f8 = (f8 + (f11 * max((f14 + f14), 0x43480000)));
            f9 = (f9 + (f12 * max((f14 + f14), 0x43480000)));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_2091F8C:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x19, x20, 4, 0, x4); // tail call
            L_2091FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091FCC Offset: 0x2091FCC
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B859) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2092034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B859) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2092034:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_2092048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetUnit;
            L_2092048:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20921E8;
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_2092234;
            }
            if (MEM8(this.targetUnit + 0x30) == 0) goto L_20921E8;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.targetUnit);
            if ((t2 & 1) == 0) goto L_2092204;
            if (this.targetUnit == 0) {
                x0 = t2;
                goto L_2092234;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2092234;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.targetUnit + 0x20);
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_20920A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.targetUnit + 0x20);
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            L_20920A0:
            t3 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t3 & 1) == 0) goto L_2092204;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2092234;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_2092234;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.targetUnit) + 0x1B8))(this.targetUnit, MEM64(MEM64(this.targetUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2092114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_2092114:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x0 = typeof(System.Math);
                goto L_2092138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_2092138:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_2092204;
            if (this.currentDockSectorPosition != 0) {
                x20 = (this + 0x60);
                goto L_2092174;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder.AssignRandomPositionNearDockedTarget(this);
            x20 = (this + 0x60);
            L_2092174:
            if (this.targetUnit == 0) goto L_2092234;
            t6 = System.Nullable<Vector3>.get_Value(x20);
            if (MEM64(this + 0x38) == 0) {
                x0 = t6;
                goto L_2092234;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, MEM64(this.targetUnit + 0x20), 0);
            if (MEM64(this + 0x38) == 0) goto L_2092234;
            local_38 = 0;
            System.Nullable<float>.ctor((sp + 0x38), methodof(System.Nullable<float>..ctor()));
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_2092234;
            MEM64(MEM64(MEM64(this + 0x38) + 0x190) + 0x8C) = 0;
            L_20921E8:
            return;
            L_2092204:
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_2092234;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToUnit(MEM64(x19 + 0x38), x19, MEM64(x19 + 0x58)); // tail call
            return;
            L_2092234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092238 Offset: 0x2092238
        public override float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if ((*(0x3B0B85A) & 1) != 0) {
                x0 = this;
                x1 = aIUnitController;
                x19 = cargoUnit;
                x2 = cargoUnit;
                x20 = this;
                x3 = cargoClass;
                x4 = availableQuantity;
                x5 = cargoOwnership;
                goto L_2092268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B85A) = 1;
            L_2092268:
            if (this.AttackTargetObjective == 0) goto L_20922BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.AttackTargetObjective + 0x60);
                goto L_209228C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.AttackTargetObjective + 0x60);
            L_209228C:
            t1 = UnityEngine.Object.op_Equality(cargoUnit, x20);
            return t1;
            L_20922BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20922C8 Offset: 0x20922C8
        public override bool get_IsComplete()
        {
            if ((*(0x3B0B85B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20922FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B85B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20922FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_2092310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetUnit;
            L_2092310:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2092334;
            return 1;
            L_2092334:
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_209234C;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.targetUnit); // tail call
            L_209234C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2092350 Offset: 0x2092350
        public Faction get_OriginalTargetFaction()
        {
            return this.originalTargetFaction;
        }

        // RVA: 0x2092358 Offset: 0x2092358
        public void set_OriginalTargetFaction(Faction value)
        {
            this.originalTargetFaction = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x2092360 Offset: 0x2092360
        public override bool RequestInterception(NpcPilot requestor, Unit target, float distance, float requestorsTargetScore, bool priorityTarget)
        {
            if ((*(0x3B0B85C) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = requestor;
                x19 = target;
                x2 = target;
                x20 = distance;
                x21 = requestor;
                x22 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = distance;
                x4 = requestorsTargetScore;
                x5 = priorityTarget;
                goto L_20923B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B85C) = 1;
            f8 = f1;
            f9 = f0;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20923B4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = this.targetUnit;
                goto L_20923C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = this.targetUnit;
            L_20923C8:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_2092488;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = this.targetUnit;
                goto L_20923F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = this.targetUnit;
            L_20923F0:
            t2 = UnityEngine.Object.op_Equality(target, x23);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2092420;
            }
            x0 = 1;
            L_2092408:
            return x0;
            L_2092420:
            if (this.AttackTargetObjective == 0) goto L_20924B8;
            if (MEM32(this.AttackTargetObjective + 0x54) <= ?) goto L_2092488;
            if (this.targetUnit == 0) goto L_20924B8;
            if (target == 0) goto L_20924B8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(this.targetUnit + 0x20);
                x24 = MEM64(target + 0x20);
                goto L_209245C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(this.targetUnit + 0x20);
            x24 = MEM64(target + 0x20);
            L_209245C:
            t3 = UnityEngine.Object.op_Inequality(x23, x24);
            if (f8 > 0x447a0000) {
                x0 = 0;
                goto L_2092408;
            }
            if ((t3 & 1) != 0) {
                x0 = 0;
                goto L_2092408;
            }
            L_2092488:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.RequestInterception(this, requestor, target, (distance & 1), x4, x5); // tail call
            L_20924B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20924F8 Offset: 0x20924F8
        public override bool CanFleetAttack()
        {
            return 1;
        }

        // RVA: 0x2092500 Offset: 0x2092500
        public override bool CanFleetIntercept()
        {
            return 1;
        }

        // RVA: 0x2092508 Offset: 0x2092508
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
