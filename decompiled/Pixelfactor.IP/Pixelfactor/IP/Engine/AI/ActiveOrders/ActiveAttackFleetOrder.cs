// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1878
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveAttackFleetOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public AttackFleetOrder AttackGroupObjective; // 0x50
        private Fleet target; // 0x58

        // ---- Methods ----

        // RVA: 0x209116C Offset: 0x209116C
        public override bool get_IsValid()
        {
            if ((*(0x3B0B84B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20911A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B84B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20911A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.target;
                goto L_20911B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.target;
            L_20911B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20911E4;
            if (this.target == 0) {
                x0 = this.target;
                goto L_20911F4;
            }
            goto MEM64(MEM64(this.target) + 0x1C8); // indirect jump / switch
            L_20911E4:
            return 0;
            L_20911F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20911F8 Offset: 0x20911F8
        public Fleet get_Target()
        {
            return this.target;
        }

        // RVA: 0x2091200 Offset: 0x2091200
        public void set_Target(Fleet value)
        {
            if ((*(0x3B0B84C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_209123C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B84C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_209123C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x58);
                x22 = this.target;
                goto L_2091254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x58);
            x22 = this.target;
            L_2091254:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_209128C;
            this.target = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_209128C:
            return;
        }

        // RVA: 0x20912D0 Offset: 0x20912D0
        public override void AddSpecificTargets(List<AISpecificTarget> targets)
        {
            if ((*(0x3B0B84D) & 1) != 0) {
                x1 = targets;
                x19 = targets;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2091354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AISpecificTarget>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B84D) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2091354:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.target;
                goto L_2091374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.target;
            L_2091374:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20914A8;
            if (this.target == 0) {
                x0 = t1;
                goto L_20914D4;
            }
            if (MEM64(this.target + 0x120) == 0) {
                x0 = MEM64(this.target + 0x120);
                goto L_20914D4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.target + 0x120));
            local_30 = local_8;
            local_40 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<AISpecificTarget>.Add()));
            L_20913D4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_209149C;
            }
            if (x26 == 0) {
                x0 = t3;
                goto L_20914C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x26 + 0x18);
                goto L_2091400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x26 + 0x18);
            L_2091400:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20913D4;
            }
            local_20 = MEM64(x26 + 0x18);
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), MEM64(x26 + 0x18));
            if (this.AttackGroupObjective == 0) goto L_20914CC;
            local_28 = MEM32(this.AttackGroupObjective + 0x54);
            if (targets == 0) goto L_20914C8;
            MEM32(targets + 0x1C) = (MEM32(targets + 0x1C) + 1);
            if (MEM64(targets + 0x10) == 0) {
                x1 = MEM64(x26 + 0x18);
                x2 = MEM32(this.AttackGroupObjective + 0x54);
                goto L_20914D0;
            }
            if (MEM64(targets + 0x18) >= MEM32(MEM64(targets + 0x10) + 0x18)) {
                x1 = MEM64(x26 + 0x18);
                x2 = MEM32(this.AttackGroupObjective + 0x54);
                x9 = MEM64(x25);
                goto L_2091484;
            }
            MEM32(targets + 0x18) = (MEM64(targets + 0x18) + 1);
            MEM64((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20) = MEM64(x26 + 0x18);
            MEM64(((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20) + 0x8) = MEM32(this.AttackGroupObjective + 0x54);
            IL2CPP_WRITE_BARRIER(((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20), 0);
            goto L_20913D4;
            L_2091484:
            System.Collections.Generic.List<AISpecificTarget>.AddWithResize(targets, x1);
            goto L_20913D4;
            L_209149C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_20914A8:
            return;
            L_20914C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20914C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20914CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20914D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20914D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20914F4;
            L_20914F4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2091528;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t5) == 0) goto L_20914A8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2091528:
            x20 = 0;
            goto L_2091534;
            L_2091534:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_209154C;
            _Unwind_Resume(x19);
            L_209154C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2091558 Offset: 0x2091558
        protected override void onInit()
        {
            if (this.AttackGroupObjective == 0) {
                x0 = this;
                goto L_2091570;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder.set_Target(this, MEM64(this.AttackGroupObjective + 0x58)); // tail call
            return;
            L_2091570:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2091578 Offset: 0x2091578
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B84E) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                goto L_20915A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B84E) = 1;
            L_20915A4:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2091604;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsIdle(MEM64(this + 0x38));
            if ((t1 & 1) == 0) goto L_20915F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.target;
                goto L_20915D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.target;
            L_20915D4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20915F8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_20915F8:
            return;
            L_2091604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091608 Offset: 0x2091608
        protected override void resetTargetPosition()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_209163C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2091644;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToFleet(MEM64(this + 0x38), this, this.target); // tail call
            return;
            L_209163C:
            return;
            L_2091644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2091648 Offset: 0x2091648
        public override bool get_IsComplete()
        {
            if ((*(0x3B0B84F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_209167C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B84F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_209167C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.target;
                goto L_2091690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.target;
            L_2091690:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20916AC;
            x0 = t1;
            x8 = 1;
            goto L_20916C4;
            L_20916AC:
            if (this.target == 0) {
                x0 = this.target;
                goto L_20916D4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.target) + 0x1C8))(this.target, MEM64(MEM64(this.target) + 0x1D0), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x8 = (t2 ^ 1);
            L_20916C4:
            return (x8 & 1);
            L_20916D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20916D8 Offset: 0x20916D8
        public override bool CanFleetAttack()
        {
            return 1;
        }

        // RVA: 0x20916E0 Offset: 0x20916E0
        public override bool CanFleetIntercept()
        {
            return 1;
        }

        // RVA: 0x20916E8 Offset: 0x20916E8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
