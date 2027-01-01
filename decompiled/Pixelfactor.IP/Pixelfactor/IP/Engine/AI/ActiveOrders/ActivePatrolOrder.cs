// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1896
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActivePatrolOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public int NodeIndex; // 0x4C
        public int StartNodeIndex; // 0x50
        public int PathDirection; // 0x54
        public PatrolOrderBase PatrolObjective; // 0x58

        // ---- Methods ----

        // RVA: 0x209A248 Offset: 0x209A248
        public override bool get_IsValid()
        {
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A274;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x238))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x240), x2, x3, x4, x5, x6, x7);
            return (t1 > 0 ? 1 : 0);
            L_209A274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A278 Offset: 0x209A278
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8B7) & 1) != 0) {
                x1 = localFaction;
                x19 = this;
                goto L_209A2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Move to waypoint" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Move to waypoint {0} in {1}: {{{2}}}" /* string literal */);
            *(0x3B0B8B7) = 1;
            L_209A2E0:
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A4D4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x238))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x240), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_209A3C8;
            if (((this.NodeIndex >> 31) & 1) != 0) goto L_209A3B8;
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A4D4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x238))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x240), x2, x3, x4, x5, x6, x7);
            if (this.NodeIndex >= t2) goto L_209A3B8;
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A4D4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x248))(this.PatrolObjective, this.NodeIndex, MEM64(MEM64(this.PatrolObjective) + 0x250), x3, x4, x5, x6, x7);
            local_c = (this.NodeIndex + 1);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (t3 == 0) goto L_209A4D4;
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.IPatrolPathNode);
                x19 = x0;
                x20 = t3;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
                goto L_209A3A8;
            }
            x1 = typeof(Pixelfactor.IP.Engine.IPatrolPathNode);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x19 = x0;
            x20 = t3;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_209A390:
            if (MEM64(x10 - 0x8) == x1) goto L_209A3E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209A390;
            }
            L_209A3A8:
            il2cpp_helper_0xB00148(x20);
            goto L_209A3F4;
            L_209A3B8:
            x0 = "Move to waypoint" /* string literal */;
            goto L_209A4BC;
            L_209A3C8:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x19, x1); // tail call
            L_209A3E4:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_209A3F4:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_209A4D4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x21 = MEM64(t4 + 0xB0);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_209A440;
            }
            x0 = t4;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x21 = MEM64(t4 + 0xB0);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_209A428:
            if (MEM64(x10 - 0x8) == x1) goto L_209A450;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209A428;
            }
            L_209A440:
            il2cpp_helper_0xB00148(x20);
            goto L_209A45C;
            L_209A450:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209A45C:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x23 = &slot("Move to waypoint {0} in {1}: {{{2}}}" /* string literal */);
                goto L_209A48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x23 = &slot("Move to waypoint {0} in {1}: {{{2}}}" /* string literal */);
            L_209A48C:
            t6 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0);
            t7 = System.String.Format(MEM64(x23), x19, x21, t6);
            x0 = t7;
            L_209A4BC:
            return x0;
            L_209A4D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A4D8 Offset: 0x209A4D8
        protected override void onInit()
        {
            if ((*(0x3B0B8B8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209A504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8B8) = 1;
            L_209A504:
            if (MEM64(this + 0x38) == 0) goto L_209A5D8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_209A528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            L_209A528:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209A5CC;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209A5D8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.PatrolObjective == 0) {
                x0 = t2;
                goto L_209A5D8;
            }
            t3 = Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrderBase.FindNearestNodeIndex(this.PatrolObjective, MEM64(MEM64(this + 0x38) + 0x20), 0);
            this.NodeIndex = t3;
            this.StartNodeIndex = t3;
            if (((t3 >> 31) & 1) != 0) goto L_209A5CC;
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A5D8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x228))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x230), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) != 0) goto L_209A5CC;
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A5D8;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x238))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x240), x2, x3, x4, x5, x6, x7);
            if (this.NodeIndex >= (t5 < 0 ? (t5 + 1) : t5)) goto L_209A5C4;
            x8 = 1;
            goto L_209A5C8;
            L_209A5C4:
            x8 = -1;
            L_209A5C8:
            this.PathDirection = x8;
            L_209A5CC:
            return;
            L_209A5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A5DC Offset: 0x209A5DC
        protected override void onFleetReachedTarget()
        {
            this.NodeIndex = (this.PathDirection + this.NodeIndex);
            if (cond_MI) {
                x19 = this;
                goto L_209A61C;
            }
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A708;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x238))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x240), x2, x3, x4, x5, x6, x7);
            if ((this.PathDirection + this.NodeIndex) < t1) goto L_209A6F8;
            L_209A61C:
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A708;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x238))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x240), x2, x3, x4, x5, x6, x7);
            if (this.PatrolObjective == 0) {
                x0 = t2;
                goto L_209A708;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x228))(this.PatrolObjective, MEM64(MEM64(this.PatrolObjective) + 0x230), x2, x3, x4, x5, x6, x7);
            if (this.NodeIndex >= t2) {
                x0 = t3;
                goto L_209A670;
            }
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_209A67C;
            }
            if (this.PatrolObjective != 0) {
                x0 = this.PatrolObjective;
                goto L_209A6A4;
            }
            x0 = this.PatrolObjective;
            goto L_209A708;
            L_209A670:
            if ((x0 & 1) == 0) goto L_209A690;
            x8 = 0;
            goto L_209A6B8;
            L_209A67C:
            this.PathDirection = (-this.PathDirection);
            x8 = 0;
            goto L_209A6B8;
            L_209A690:
            this.PathDirection = (-this.PathDirection);
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A708;
            }
            x0 = this.PatrolObjective;
            L_209A6A4:
            t4 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x238))(x0, MEM64(MEM64(x0) + 0x240), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            x8 = (t4 - 1);
            L_209A6B8:
            this.NodeIndex = x8;
            if (this.PatrolObjective == 0) goto L_209A708;
            if (MEM8(this.PatrolObjective + 0x54) != 0) goto L_209A6F8;
            if (x8 != this.StartNodeIndex) goto L_209A6F8;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_209A6F8:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_209A708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A70C Offset: 0x209A70C
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8B9) & 1) != 0) {
                x19 = this;
                goto L_209A73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            *(0x3B0B8B9) = 1;
            L_209A73C:
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A870;
            }
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrderBase.IsValidIndex(this.PatrolObjective, this.NodeIndex);
            if ((t1 & 1) == 0) goto L_209A7C4;
            if (this.PatrolObjective == 0) {
                x0 = this.PatrolObjective;
                goto L_209A870;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.PatrolObjective) + 0x248))(this.PatrolObjective, this.NodeIndex, MEM64(MEM64(this.PatrolObjective) + 0x250), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_209A870;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.IPatrolPathNode);
                x20 = MEM64(this + 0x38);
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
                goto L_209A7B4;
            }
            x0 = t2;
            x1 = typeof(Pixelfactor.IP.Engine.IPatrolPathNode);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = MEM64(this + 0x38);
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_209A79C:
            if (MEM64(x10 - 0x8) == x1) goto L_209A7D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209A79C;
            }
            L_209A7B4:
            il2cpp_helper_0xB00148(x21);
            goto L_209A7E4;
            L_209A7C4:
            return;
            L_209A7D4:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_209A7E4:
            t3 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x22 = t3;
                goto L_209A824;
            }
            x0 = t3;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x22 = t3;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_209A80C:
            if (MEM64(x10 - 0x8) == x1) goto L_209A834;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209A80C;
            }
            L_209A824:
            il2cpp_helper_0xB00148(x21);
            goto L_209A840;
            L_209A834:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209A840:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t4;
                goto L_209A870;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(x20, this, x22, 0); // tail call
            return;
            L_209A870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A874 Offset: 0x209A874
        private void OnNodeChanged()
        {
            if ((*(0x3B0B8BA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                x21 = &slot("Change aipath node index to {0}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_209A8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Change aipath node index to {0}" /* string literal */);
            *(0x3B0B8BA) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            x21 = &slot("Change aipath node index to {0}" /* string literal */);
            x22 = &slot(typeof(int));
            L_209A8D8:
            local_c = this.NodeIndex;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_209A918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_209A918:
            UnityEngine.Debug.Log(x20, this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this);
            return;
        }

        // RVA: 0x209A944 Offset: 0x209A944
        public void .ctor()
        {
            this.PathDirection = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
