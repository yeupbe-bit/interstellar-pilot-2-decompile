// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1897
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveProtectOrder : ActiveMoveToOrder
    {
        // ---- Fields ----
        public ProtectOrder ProtectObjective; // 0x58

        // ---- Methods ----

        // RVA: 0x209A954 Offset: 0x209A954
        protected override void onInit()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder.onInit(this); // tail call
            return;
        }

        // RVA: 0x209A958 Offset: 0x209A958
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot npc, Unit dock, UnableToDockReason unableToDockReason)
        {
            return;
        }

        // RVA: 0x209A95C Offset: 0x209A95C
        protected override void onFleetReachedTarget()
        {
            return;
        }

        // RVA: 0x209A960 Offset: 0x209A960
        public override float GetAdditionalCombatTargetPriority(Unit combatTarget)
        {
            if ((*(0x3B0B8BB) & 1) != 0) {
                x0 = this;
                x1 = combatTarget;
                x19 = combatTarget;
                x20 = this;
                goto L_209A9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8BB) = 1;
            L_209A9C0:
            local_8 = 0;
            if (this.ProtectObjective == 0) goto L_209AB94;
            if (MEM64(this.ProtectObjective + 0x70) == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_209AB10;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_209A9F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40);
            x22 = &slot(typeof(UnityEngine.Object));
            L_209A9F0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_209AB10;
            }
            if (this.ProtectObjective == 0) {
                x0 = t1;
                goto L_209AB94;
            }
            if (MEM64(this.ProtectObjective + 0x70) == 0) {
                x0 = t1;
                goto L_209AB94;
            }
            if (combatTarget == 0) {
                x0 = t1;
                goto L_209AB94;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsAttackingUnit(combatTarget, MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209AB10;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_209AA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_209AA44:
            if (*(0x3B067FB) != 0) goto L_209AA64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_209AA64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_209AA78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_209AA78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_209AB94;
            if (this.ProtectObjective == 0) goto L_209AB94;
            if (MEM64(this.ProtectObjective + 0x70) == 0) goto L_209AB94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590);
                goto L_209AB94;
            }
            t3 = Pixelfactor.IP.Engine.UnitRecentAttacksLog.GetLastTimeOfAttackByInflictor(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590), combatTarget, MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40));
            local_8 = t3;
            if ((t3 & 0xff) == 0) {
                x0 = t3;
                goto L_209AB78;
            }
            t4 = UnityEngine.Time.get_time();
            t5 = System.Nullable<float>.get_Value((sp + 8));
            goto L_209AB7C;
            L_209AB10:
            if (this.ProtectObjective == 0) goto L_209AB94;
            if (MEM64(this.ProtectObjective + 0x70) == 0) goto L_209AB78;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.ProtectObjective + 0x70) + 0x38);
                goto L_209AB34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this.ProtectObjective + 0x70) + 0x38);
            L_209AB34:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_209AB78;
            }
            if (this.ProtectObjective == 0) {
                x0 = t6;
                goto L_209AB94;
            }
            if (MEM64(this.ProtectObjective + 0x70) == 0) {
                x0 = t6;
                goto L_209AB94;
            }
            if (x19 == 0) {
                x0 = t6;
                goto L_209AB94;
            }
            t7 = Pixelfactor.IP.Engine.Unit.IsAttackingFleet(x19, MEM64(MEM64(this.ProtectObjective + 0x70) + 0x38));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_209AB78;
            }
            x0 = t7;
            goto L_209AB7C;
            L_209AB78:
            L_209AB7C:
            return x0;
            L_209AB94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209AB98 Offset: 0x209AB98
        public override bool RequestInterception(NpcPilot requestor, Unit target, float distance, float requestorsTargetScore, bool priorityTarget)
        {
            if ((*(0x3B0B8BC) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = this;
                x1 = requestor;
                x19 = target;
                x2 = target;
                x20 = requestor;
                x21 = this;
                x22 = distance;
                x3 = distance;
                x4 = requestorsTargetScore;
                x5 = priorityTarget;
                goto L_209ABE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8BC) = 1;
            f8 = f1;
            f9 = f0;
            L_209ABE4:
            if (this.ProtectObjective == 0) goto L_209ACF0;
            if (MEM64(this.ProtectObjective + 0x70) == 0) {
                x0 = MEM64(this.ProtectObjective + 0x70);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209AC50;
            }
            t1 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(this.ProtectObjective + 0x70));
            if (target == 0) {
                x0 = t1;
                goto L_209ACF0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t1;
                x24 = MEM64(target + 0x20);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209AC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t1;
            x24 = MEM64(target + 0x20);
            x25 = &slot(typeof(UnityEngine.Object));
            L_209AC20:
            t2 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209AC50;
            }
            return 0;
            L_209AC50:
            if ((distance & 1) == 0) goto L_209AC5C;
            x0 = 1;
            goto L_209ACC0;
            L_209AC5C:
            if (this.ProtectObjective == 0) goto L_209ACF0;
            if (MEM64(this.ProtectObjective + 0x70) == 0) goto L_209ACF0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40);
                goto L_209AC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40);
            L_209AC80:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_209ACBC;
            if (this.ProtectObjective == 0) {
                x0 = t3;
                goto L_209ACF0;
            }
            if (MEM64(this.ProtectObjective + 0x70) == 0) {
                x0 = t3;
                goto L_209ACF0;
            }
            if (target == 0) {
                x0 = t3;
                goto L_209ACF0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsAttackingUnit(target, MEM64(MEM64(this.ProtectObjective + 0x70) + 0x40));
            x0 = t4;
            goto L_209ACC0;
            L_209ACBC:
            x0 = 0;
            L_209ACC0:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.RequestInterception(this, requestor, target, (x0 & 1), x4, x5); // tail call
            L_209ACF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209ACF4 Offset: 0x209ACF4
        private bool TryResetTargetToDock()
        {
            if ((*(0x3B0B8BD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209AD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8BD) = 1;
            L_209AD20:
            if (MEM64(this + 0x38) == 0) goto L_209ADA8;
            if (MEM64(MEM64(this + 0x38) + 0xC8) == 0) goto L_209ADA8;
            if (MEM32(MEM64(MEM64(this + 0x38) + 0xC8) + 0x30) != 2) goto L_209AD98;
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder.GetDockableTargetUnit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_209AD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_209AD64:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_209AD98;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209ADA8;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, x20);
            x0 = 1;
            goto L_209AD9C;
            L_209AD98:
            x0 = 0;
            L_209AD9C:
            return x0;
            L_209ADA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209ADAC Offset: 0x209ADAC
        private Unit GetDockableTargetUnit()
        {
            if ((*(0x3B0B8BE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209ADD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0B8BE) = 1;
            L_209ADD8:
            if (MEM64(this + 0x50) == 0) goto L_209AE98;
            if (MEM64(MEM64(this + 0x50) + 0x70) == 0) goto L_209AE84;
            t1 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(MEM64(MEM64(this + 0x50) + 0x70));
            if (t1 == 0) goto L_209AE84;
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) goto L_209AE84;
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Unit)) goto L_209AE84;
            if (MEM64(this + 0x50) == 0) {
                x0 = t1;
                goto L_209AE98;
            }
            if (MEM64(MEM64(this + 0x50) + 0x70) == 0) {
                x0 = MEM64(MEM64(this + 0x50) + 0x70);
                goto L_209AE98;
            }
            t2 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(MEM64(MEM64(this + 0x50) + 0x70));
            if (t2 == 0) {
                x0 = t2;
                goto L_209AE98;
            }
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Unit);
                x19 = t2;
                goto L_209AE9C;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Unit)) {
                x1 = typeof(Pixelfactor.IP.Engine.Unit);
                x19 = t2;
                goto L_209AE9C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(t2);
            if ((t3 & 1) != 0) {
                x19 = t2;
                goto L_209AE88;
            }
            L_209AE84:
            x19 = 0;
            L_209AE88:
            return x19;
            L_209AE98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209AE9C:
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x209AEA4 Offset: 0x209AEA4
        protected override void resetTargetPosition()
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder.TryResetTargetToDock(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_209AEBC;
            }
            return;
            L_209AEBC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder.resetTargetPosition(this); // tail call
            return;
        }

        // RVA: 0x209AEC8 Offset: 0x209AEC8
        public override bool CanFleetAttack()
        {
            return 1;
        }

        // RVA: 0x209AED0 Offset: 0x209AED0
        public override bool CanFleetIntercept()
        {
            return 1;
        }

        // RVA: 0x209AED8 Offset: 0x209AED8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
