// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1888
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveFleetOrder : MonoBehaviour, ICreditsSource
    {
        // ---- Fields ----
        private double startTime; // 0x18
        private double timeoutTime; // 0x20
        private bool isIdle; // 0x28
        public EngineASX Engine; // 0x30
        protected Fleet fleet; // 0x38
        protected FleetOrder fleetOrder; // 0x40
        private float updateCooldownTime; // 0x48

        // ---- Methods ----

        // RVA: 0x2095F24 Offset: 0x2095F24
        public Fleet get_Fleet()
        {
            return this.fleet;
        }

        // RVA: 0x2095F2C Offset: 0x2095F2C
        public void set_Fleet(Fleet value)
        {
            if ((*(0x3B0B886) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2095F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B886) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2095F68:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.fleet;
                x21 = (this + 0x38);
                goto L_2095F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.fleet;
            x21 = (this + 0x38);
            L_2095F80:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_2096084;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                x22 = MEM64(x21);
                goto L_2095FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            x22 = MEM64(x21);
            L_2095FBC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2096018;
            if (MEM64(x21) == 0) {
                x0 = t2;
                goto L_2096094;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21) + 0x138);
                goto L_2095FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x21) + 0x138);
            L_2095FEC:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2096018;
            if (MEM64(x21) == 0) {
                x0 = t3;
                goto L_2096094;
            }
            this.Engine = MEM64(MEM64(x21) + 0x138);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(MEM64(x21) + 0x138));
            L_2096018:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2096028;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2096028:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2096084;
            if (x20 == 0) {
                x0 = t4;
                goto L_2096094;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x110);
                goto L_2096054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0x110);
            L_2096054:
            t5 = UnityEngine.Object.op_Equality(x21, this);
            if ((t5 & 1) == 0) goto L_2096084;
            Pixelfactor.IP.Engine.Fleet.set_ActiveOrder(x20, 0); // tail call
            return;
            L_2096084:
            return;
            L_2096094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094B94 Offset: 0x2094B94
        public virtual bool get_IsValid()
        {
            if ((*(0x3B0B887) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2094BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B887) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2094BC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.fleet;
                goto L_2094BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.fleet;
            L_2094BDC:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x2096098 Offset: 0x2096098
        public FleetOrder get_FleetOrder()
        {
            return this.fleetOrder;
        }

        // RVA: 0x20960A0 Offset: 0x20960A0
        public void set_FleetOrder(FleetOrder value)
        {
            if ((*(0x3B0B888) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20960DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B888) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20960DC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x21 = this.fleetOrder;
                goto L_20960F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x40);
            x21 = this.fleetOrder;
            L_20960F0:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_2096120;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_2096120:
            return;
        }

        // RVA: 0x2091900 Offset: 0x2091900
        public virtual float GetAdditionalCombatTargetPriority(Unit combatTarget)
        {
            return this;
        }

        // RVA: 0x2096130 Offset: 0x2096130
        public virtual void AddSpecificTargets(List<AISpecificTarget> targets)
        {
            return;
        }

        // RVA: 0x2096134 Offset: 0x2096134
        public virtual void OnReturningFromCombatState()
        {
            if (this.isIdle == 0) goto L_2096140;
            this.isIdle = 0;
            L_2096140:
            return;
        }

        // RVA: 0x2096164 Offset: 0x2096164
        public void OnGroupReachedTarget()
        {
            goto MEM64(MEM64(this) + 0x278); // indirect jump / switch
        }

        // RVA: 0x2096174 Offset: 0x2096174
        public virtual void OnFleetFailedToFindPathToTarget()
        {
            if ((*(0x3B0B889) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20961C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0}: Invalidating order {1} because there's no path to the target" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("There is no path to the target" /* string literal */);
            *(0x3B0B889) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20961C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20961D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20961D4:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot("There is no path to the target" /* string literal */);
                goto L_2096234;
            }
            t2 = System.String.Format("Fleet {0}: Invalidating order {1} because there's no path to the target" /* string literal */, this.fleet, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleet;
                x21 = t2;
                x22 = &slot("There is no path to the target" /* string literal */);
                goto L_2096220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleet;
            x21 = t2;
            x22 = &slot("There is no path to the target" /* string literal */);
            L_2096220:
            Pixelfactor.IP.LogWrapper.Log(x21, x20, 1);
            L_2096234:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x22)); // tail call
            return;
        }

        // RVA: 0x20940D0 Offset: 0x20940D0
        public void OnInvalid(string message)
        {
            if ((*(0x3B0B88A) & 1) != 0) {
                x1 = message;
                x19 = this;
                x20 = message;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2094118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Objective is no longer valid - finalizing" /* string literal */);
            *(0x3B0B88A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2094118:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2094128;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2094128:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_209417C;
            t2 = System.String.Format("{0}: Objective is no longer valid - finalizing" /* string literal */, this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.fleet;
                x22 = t2;
                goto L_2094168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.fleet;
            x22 = t2;
            L_2094168:
            Pixelfactor.IP.LogWrapper.Log(x22, x21, 2);
            L_209417C:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_20941A8;
            }
            Pixelfactor.IP.Engine.Fleet.OnInvalidFleetOrder(this.fleet, this, message);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.SafeDestroy(this); // tail call
            return;
            L_20941A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096388 Offset: 0x2096388
        public void Tick(float elapsedTime)
        {
            if ((*(0x3B0B88B) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2096418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet: {0}. Max duration has passed on {1}({2})" /* string literal */);
            *(0x3B0B88B) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2096418:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_209642C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_209642C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2096500;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_2096774;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x168);
                goto L_209645C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.fleet + 0x168);
            L_209645C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2096500;
            if (this.fleet == 0) {
                x0 = t2;
                goto L_2096774;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x148);
                goto L_209648C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.fleet + 0x148);
            L_209648C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2096500;
            if (this.fleet == 0) {
                x0 = t3;
                goto L_2096774;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = MEM64(this.fleet + 0x148);
                goto L_2096774;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(this.fleet + 0x148));
            if ((t4 & 1) == 0) goto L_2096500;
            if (this.fleet == 0) {
                x0 = t4;
                goto L_2096774;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x110);
                goto L_20964D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.fleet + 0x110);
            L_20964D8:
            t5 = UnityEngine.Object.op_Equality(x20, this);
            if ((t5 & 1) == 0) goto L_2096500;
            t6 = UnityEngine.Time.get_time();
            if (t6 >= 0) goto L_209651C;
            L_2096500:
            return;
            L_209651C:
            t7 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2C8))(this, MEM64(MEM64(this) + 0x2D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_2096564;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_2096564:
            t8 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.HasTimedOut(this);
            if ((t8 & 1) == 0) goto L_2096598;
            goto MEM64(MEM64(this) + 0x1F8); // indirect jump / switch
            L_2096598:
            t9 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.HasMaxDurationExpired(this);
            if ((t9 & 1) == 0) goto L_209670C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20965BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20965BC:
            t10 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t10 & 1) == 0) goto L_20966DC;
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = this.fleet;
                x21 = typevar(Pixelfactor.IP.Common.FleetOrders.FleetOrderType);
                goto L_20965F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = this.fleet;
            x21 = typevar(Pixelfactor.IP.Common.FleetOrders.FleetOrderType);
            L_20965F0:
            t11 = System.Type.GetTypeFromHandle(x21);
            if (this.fleetOrder == 0) {
                x0 = t11;
                goto L_2096774;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.fleetOrder) + 0x198))(this.fleetOrder, MEM64(MEM64(this.fleetOrder) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_c = t12;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
                x21 = t11;
                x22 = x0;
                goto L_2096654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
            x21 = t11;
            x22 = x0;
            L_2096654:
            t13 = System.Enum.GetName(x21, x22);
            if (this.fleet == 0) {
                x0 = t13;
                goto L_2096774;
            }
            if (this.fleetOrder == 0) {
                x0 = this.fleetOrder;
                goto L_2096774;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(this.fleetOrder) + 0x1B8))(this.fleetOrder, MEM64(this.fleet + 0x148), 0, MEM64(MEM64(this.fleetOrder) + 0x1C0), x4, x5, x6, x7);
            t15 = System.String.Format("Fleet: {0}. Max duration has passed on {1}({2})" /* string literal */, x20, t13, t14);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t15;
                goto L_20966C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t15;
            L_20966C8:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_20966DC:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2096774;
            }
            Pixelfactor.IP.Engine.Fleet.OnFleetOrderMaxDurationReached(this.fleet, this);
            t16 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            goto L_2096500;
            L_209670C:
            t17 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t17 & 1) == 0) goto L_2096750;
            goto MEM64(MEM64(this) + 0x288); // indirect jump / switch
            L_2096750:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0); // tail call
            return;
            L_2096774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209680C Offset: 0x209680C
        protected virtual void OnTimeout()
        {
            if ((*(0x3B0B88C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20968A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Time out" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" Credits: {0} Credits Reserve: {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet: {0}. Timing out trying on {1}({2})." /* string literal */);
            *(0x3B0B88C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20968A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20968B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20968B0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_20969F4;
            if (this.fleetOrder == 0) {
                x0 = this.fleetOrder;
                goto L_2096A64;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.fleetOrder) + 0x198))(this.fleetOrder, MEM64(MEM64(this.fleetOrder) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_1c = t2;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            if (this.fleet == 0) goto L_2096A64;
            if (this.fleetOrder == 0) {
                x0 = this.fleetOrder;
                goto L_2096A64;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.fleetOrder) + 0x1B8))(this.fleetOrder, MEM64(this.fleet + 0x148), MEM64(this.fleet + 0x20), MEM64(MEM64(this.fleetOrder) + 0x1C0), x4, x5, x6, x7);
            t4 = System.String.Format("Fleet: {0}. Timing out trying on {1}({2})." /* string literal */, this.fleet, x0, t3);
            t5 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_Credits(this);
            local_18 = t5;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.fleet == 0) goto L_2096A64;
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = MEM64(this.fleet + 0x148);
                goto L_2096A64;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(MEM64(this.fleet + 0x148));
            local_c = t6;
            il2cpp_helper_0xB0EA88(typeof(int));
            t7 = System.String.Format(" Credits: {0} Credits Reserve: {1}" /* string literal */, x0, x0);
            t8 = System.String.Concat(t4, t7);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t8;
                goto L_20969E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t8;
            L_20969E4:
            UnityEngine.Debug.LogWarning(x20, this);
            L_20969F4:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2096A64;
            }
            Pixelfactor.IP.Engine.Fleet.OnGroupObjectiveIimeout(this.fleet, this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_2096A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.fleet;
            L_2096A24:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_2096A4C;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, "Time out" /* string literal */);
            L_2096A4C:
            return;
            L_2096A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20967C0 Offset: 0x20967C0
        private bool HasMaxDurationExpired()
        {
            if (this.fleetOrder == 0) {
                x0 = this;
                goto L_2096808;
            }
            if (MEM32(this.fleetOrder + 0x30) <= 0) goto L_20967FC;
            if (this.Engine == 0) goto L_2096808;
            x0 = ((MEM64(this.Engine + 0x600) - this.startTime) > ((int)(MEM32(this.fleetOrder + 0x30))) ? 1 : 0);
            goto L_2096800;
            L_20967FC:
            x0 = 0;
            L_2096800:
            return x0;
            L_2096808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20922C0 Offset: 0x20922C0
        public virtual float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            return this;
        }

        // RVA: 0x2096B34 Offset: 0x2096B34
        protected static float ScoreCargoToCollectBasedOnValue(CargoClass cargoClass, int availableQuantity)
        {
            if (cargoClass == 0) {
                x0 = cargoClass;
                x1 = availableQuantity;
                goto L_2096B50;
            }
            return cargoClass;
            L_2096B50:
            IL2CPP_THROW_NULL_REFERENCE(cargoClass);
        }

        // RVA: 0x2096B54 Offset: 0x2096B54
        public void Init()
        {
            if ((*(0x3B0B88D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2096B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B88D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2096B88:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x298))(this, MEM64(MEM64(this) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_2096BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleet;
            L_2096BB0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2096BCC;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this);
            L_2096BCC:
            if (this.isIdle == 0) goto L_2096BD8;
            this.isIdle = 0;
            L_2096BD8:
            t3 = UnityEngine.Time.get_time();
            this.updateCooldownTime = (t3 + ?);
            return;
        }

        // RVA: 0x2096778 Offset: 0x2096778
        public bool HasTimedOut()
        {
            if (this.isIdle == 0) goto L_20967B0;
            if (this.fleetOrder == 0) {
                x0 = this;
                goto L_20967BC;
            }
            if (MEM8(this.fleetOrder + 0x28) == 0) goto L_20967B0;
            if (this.Engine == 0) goto L_20967BC;
            x0 = (MEM64(this.Engine + 0x600) > this.timeoutTime ? 1 : 0);
            goto L_20967B4;
            L_20967B0:
            x0 = 0;
            L_20967B4:
            return x0;
            L_20967BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095614 Offset: 0x2095614
        public virtual void OnFleetSectorChanged(Sector oldSector)
        {
            return;
        }

        // RVA: 0x20924BC Offset: 0x20924BC
        public virtual bool RequestInterception(NpcPilot requestor, Unit target, float distance, float requestorsTargetScore, bool priorityTarget)
        {
            if (this.fleetOrder == 0) {
                x0 = this;
                x1 = requestor;
                x2 = target;
                x3 = distance;
                x4 = requestorsTargetScore;
                x5 = priorityTarget;
                goto L_20924F4;
            }
            if (MEM8(this.fleetOrder + 0x34) == 0) goto L_20924E8;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_20924F4;
            }
            return Pixelfactor.IP.Engine.Fleet.RequestInterceptionInternal(this.fleet, requestor, target, (distance & 1), 0, priorityTarget); // tail call
            L_20924E8:
            return 0;
            L_20924F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096BF8 Offset: 0x2096BF8
        public virtual float get_BaseTargetInterceptionScoreMultiplier()
        {
            return this;
        }

        // RVA: 0x209129C Offset: 0x209129C
        public void ResetTargetPosition()
        {
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_20912CC;
            }
            Pixelfactor.IP.Engine.Fleet.ClearTarget(this.fleet);
            goto MEM64(MEM64(this) + 0x2A8); // indirect jump / switch
            L_20912CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2093EE0 Offset: 0x2093EE0
        protected virtual string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B88E) & 1) != 0) {
                x1 = localFaction;
                x19 = this;
                goto L_2093F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Moving" /* string literal */);
            *(0x3B0B88E) = 1;
            L_2093F0C:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.IsFleetMovingToNavTarget(this);
            if ((t1 & 1) == 0) goto L_2093F40;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2093F50;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_IsMovingSignificantly(this.fleet);
            x0 = ((t2 & 1) != 0 ? "Moving" /* string literal */ : 0);
            goto L_2093F44;
            L_2093F40:
            x0 = 0;
            L_2093F44:
            return x0;
            L_2093F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096C00 Offset: 0x2096C00
        protected bool IsFleetMovingToNavTarget()
        {
            if (this.fleet == 0) {
                x0 = this;
                goto L_2096C38;
            }
            if (MEM64(this.fleet + 0x190) == 0) goto L_2096C38;
            if (MEM8(MEM64(this.fleet + 0x190) + 0x28) == 0) goto L_2096C2C;
            x0 = (MEM8(MEM64(this.fleet + 0x190) + 0x1D) != 0 ? 1 : 0);
            goto L_2096C30;
            L_2096C2C:
            x0 = 0;
            L_2096C30:
            return x0;
            L_2096C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096C3C Offset: 0x2096C3C
        public string GetStatusText(Faction localFaction)
        {
            if ((*(0x3B0B88F) & 1) != 0) {
                x19 = localFaction;
                x20 = this;
                goto L_2096C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            *(0x3B0B88F) = 1;
            L_2096C6C:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x248))(this, localFaction, MEM64(MEM64(this) + 0x250), x3, x4, x5, x6, x7);
            t2 = System.String.IsNullOrWhiteSpace(t1);
            if ((t2 & 1) == 0) {
                x19 = t1;
                goto L_2096CA0;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetFleetStatusText(this);
            x0 = t3;
            goto L_2096CD4;
            L_2096CA0:
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetFleetStatusText(this);
            t5 = System.String.IsNullOrWhiteSpace(t4);
            if ((t5 & 1) != 0) goto L_2096CD8;
            t6 = System.String.Concat(x19, " - " /* string literal */, t4);
            x0 = t6;
            L_2096CD4:
            x19 = x0;
            L_2096CD8:
            return x19;
        }

        // RVA: 0x2096D7C Offset: 0x2096D7C
        public string GetFleetStatusText()
        {
            if ((*(0x3B0B890) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2096DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            *(0x3B0B890) = 1;
            L_2096DA8:
            if (this.fleet == 0) goto L_2096DE0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Fleet) + 0xE0) != 0) {
                x19 = MEM32(this.fleet + 0x130);
                goto L_2096DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Fleet));
            x19 = MEM32(this.fleet + 0x130);
            L_2096DCC:
            return Pixelfactor.IP.Engine.Fleet.GetFleetStatusText(x19); // tail call
            L_2096DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20956E8 Offset: 0x20956E8
        public int GetActualMaxJumpDist()
        {
            if (this.fleetOrder == 0) {
                x0 = this;
                goto L_2095754;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2095754;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_HasHomeBase(this.fleet);
            if ((t1 & 1) == 0) {
                x19 = (MEM32(this.fleetOrder + 0x48) < 0 ? 0x3e7 : (MEM32(this.fleetOrder + 0x48) < 0x3e7 ? MEM32(this.fleetOrder + 0x48) : 0x3e7));
                goto L_2095744;
            }
            if (this.fleet == 0) {
                x0 = t1;
                goto L_2095754;
            }
            if (MEM64(this.fleet + 0xC8) == 0) {
                x0 = t1;
                goto L_2095754;
            }
            x19 = ((MEM32(this.fleetOrder + 0x48) < 0 ? 0x3e7 : (MEM32(this.fleetOrder + 0x48) < 0x3e7 ? MEM32(this.fleetOrder + 0x48) : 0x3e7)) < MEM32(MEM64(this.fleet + 0xC8) + 0x34) ? (MEM32(this.fleetOrder + 0x48) < 0 ? 0x3e7 : (MEM32(this.fleetOrder + 0x48) < 0x3e7 ? MEM32(this.fleetOrder + 0x48) : 0x3e7)) : MEM32(MEM64(this.fleet + 0xC8) + 0x34));
            L_2095744:
            return x19;
            L_2095754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096DE4 Offset: 0x2096DE4
        public virtual void OnComplete(bool silent = False)
        {
            if ((*(0x3B0B891) & 1) != 0) {
                x1 = silent;
                x19 = this;
                x20 = silent;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2096E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Objective has been completed - finalizing" /* string literal */);
            *(0x3B0B891) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2096E44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2096E54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2096E54:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2096EB0;
            }
            t2 = System.String.Format("{0}: Objective has been completed - finalizing" /* string literal */, this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.fleet;
                x22 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2096E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.fleet;
            x22 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2096E9C:
            Pixelfactor.IP.LogWrapper.Log(x22, x21, 2);
            L_2096EB0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_2096EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.fleet;
            L_2096EC4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2096EF0;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2096F70;
            }
            Pixelfactor.IP.Engine.Fleet.OnOrderCompleted(this.fleet, this, (silent & 1));
            L_2096EF0:
            if (this.fleetOrder == 0) {
                x1 = this.fleetOrder;
                goto L_2096F70;
            }
            if (MEM32(this.fleetOrder + 0x38) == 2) {
                x1 = this.fleetOrder;
                x20 = (this + 0x40);
                goto L_2096F24;
            }
            if (MEM32(this.fleetOrder + 0x38) != 0) goto L_2096F5C;
            if (this.fleet == 0) {
                x0 = this.fleet;
                x1 = this.fleetOrder;
                goto L_2096F70;
            }
            Pixelfactor.IP.Engine.Fleet.InsertOrderInQueue(this.fleet, this.fleetOrder, 0);
            x20 = (this + 0x40);
            goto L_2096F4C;
            L_2096F24:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2096F70;
            }
            if (MEM64(this.fleet + 0x180) == 0) {
                x0 = this.fleet;
                goto L_2096F70;
            }
            if (MEM32(MEM64(this.fleet + 0x180) + 0x18) < 1) goto L_2096F5C;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(this.fleet, x1, 1);
            L_2096F4C:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_2096F5C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.SafeDestroy(this); // tail call
            return;
            L_2096F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096F74 Offset: 0x2096F74
        protected virtual void onFinalizeObjective()
        {
            return;
        }

        // RVA: 0x2091CEC Offset: 0x2091CEC
        protected virtual void onFleetReachedTarget()
        {
            return;
        }

        // RVA: 0x20946C4 Offset: 0x20946C4
        protected virtual void tick(float elapsedTime)
        {
            return;
        }

        // RVA: 0x2091574 Offset: 0x2091574
        protected virtual void onInit()
        {
            return;
        }

        // RVA: 0x2094264 Offset: 0x2094264
        protected virtual void resetTargetPosition()
        {
            return;
        }

        // RVA: 0x209624C Offset: 0x209624C
        public void SafeDestroy()
        {
            if ((*(0x3B0B892) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2096280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B892) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2096280:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_2096294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_2096294:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2096378;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_2096384;
            }
            if (MEM64(this.fleet + 0x190) == 0) {
                x0 = t1;
                goto L_2096384;
            }
            if (MEM8(MEM64(this.fleet + 0x190) + 0x28) == 0) goto L_20962F8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.fleet + 0x190) + 0x58);
                goto L_20962D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.fleet + 0x190) + 0x58);
            L_20962D4:
            t2 = UnityEngine.Object.op_Equality(x20, this);
            if ((t2 & 1) == 0) goto L_20962F8;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2096384;
            }
            Pixelfactor.IP.Engine.Fleet.ClearTarget(this.fleet);
            L_20962F8:
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x268))(this, MEM64(MEM64(this) + 0x270), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleetOrder;
                goto L_2096320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleetOrder;
            L_2096320:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2096348;
            if (this.fleetOrder == 0) {
                x0 = this.fleetOrder;
                goto L_2096384;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SafeDestroy(this.fleetOrder, this.fleet);
            L_2096348:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_Fleet(this, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2096364;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2096364:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_2096378:
            return;
            L_2096384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096F78 Offset: 0x2096F78
        public void AutoNameGameObject()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2B8))(this, MEM64(MEM64(this) + 0x2C0), x2, x3, x4, x5, x6, x7);
            UnityEngine.Object.set_name(this, t1); // tail call
            return;
        }

        // RVA: 0x2096FA4 Offset: 0x2096FA4
        protected virtual string GetGameObjectAutoName()
        {
            t1 = System.Object.GetType(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2096FC4;
            }
            goto MEM64(MEM64(t1) + 0x1B8); // indirect jump / switch
            L_2096FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096FC8 Offset: 0x2096FC8
        public bool IsJumpDistanceToSceneValid(Sector scene)
        {
            if (this.fleet == 0) {
                x0 = this.fleet;
                x1 = scene;
                goto L_2097018;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(this.fleet);
            if (t1 == 0) {
                x0 = t1;
                goto L_2097018;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(t1, scene);
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            return (t2 <= t3 ? 1 : 0);
            L_2097018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209701C Offset: 0x209701C
        public bool IsJumpDistanceValid(int jumpDistance)
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            return (t1 >= jumpDistance ? 1 : 0);
        }

        // RVA: 0x2097038 Offset: 0x2097038
        public void ResetTimeoutTime()
        {
            if ((*(0x3B0B893) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2097078;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B893) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2097078:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleetOrder;
                goto L_209708C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleetOrder;
            L_209708C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2097114;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20970B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20970B8:
            if (*(0x3B067FB) != 0) goto L_20970D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20970D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20970EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20970EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2097120;
            if (this.fleetOrder == 0) goto L_2097120;
            this.timeoutTime = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) + ((int)(MEM32(this.fleetOrder + 0x2C))));
            L_2097114:
            return;
            L_2097120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097124 Offset: 0x2097124
        public double get_TimeoutTime()
        {
            return this;
        }

        // RVA: 0x209712C Offset: 0x209712C
        public void set_TimeoutTime(double value)
        {
            this.timeoutTime = f0;
            return;
        }

        // RVA: 0x2097134 Offset: 0x2097134
        public void OnIdle()
        {
            if (this.isIdle == 0) {
                x0 = this;
                goto L_2097140;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
            L_2097140:
            this.isIdle = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
        }

        // RVA: 0x209714C Offset: 0x209714C
        public bool get_IsIdle()
        {
            return this.isIdle;
        }

        // RVA: 0x2096144 Offset: 0x2096144
        public void set_IsIdle(bool value)
        {
            if (this.isIdle == (value & 1)) goto L_2096160;
            this.isIdle = (value & 1);
            if ((value & 1) == 0) goto L_2096160;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
            L_2096160:
            return;
        }

        // RVA: 0x2097154 Offset: 0x2097154
        public double get_StartTime()
        {
            return this;
        }

        // RVA: 0x209715C Offset: 0x209715C
        public void set_StartTime(double value)
        {
            this.startTime = f0;
            return;
        }

        // RVA: 0x2096B10 Offset: 0x2096B10
        public double get_TimeElapsed()
        {
            if (this.Engine == 0) {
                x0 = this;
                goto L_2096B30;
            }
            return this;
            L_2096B30:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2097164 Offset: 0x2097164
        public double get_TimeIdle()
        {
            if (this.isIdle == 0) {
                x0 = this;
                goto L_209719C;
            }
            if (this.Engine == 0) goto L_20971A8;
            if (this.fleetOrder == 0) goto L_20971A8;
            goto L_20971A0;
            L_209719C:
            L_20971A0:
            return this;
            L_20971A8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20971AC Offset: 0x20971AC
        public virtual bool get_IsComplete()
        {
            return 0;
        }

        // RVA: 0x20948BC Offset: 0x20948BC
        public virtual void OnNpcUnableToDockAtNavpoint(NpcPilot npc, Unit dock, UnableToDockReason unableToDockReason)
        {
            if (this.isIdle != 1) {
                x0 = this;
                goto L_20948CC;
            }
            return;
            L_20948CC:
            this.isIdle = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
        }

        // RVA: 0x2094C74 Offset: 0x2094C74
        public virtual void OnFleetEnteredWormhole(Wormhole wormholeBeingEntered)
        {
            return;
        }

        // RVA: 0x20971B4 Offset: 0x20971B4
        public virtual DockedPreference GetPreferToDockWhenIdle()
        {
            return 2;
        }

        // RVA: 0x2094338 Offset: 0x2094338
        public virtual void OnCargoCollectedByShip(Unit collectingUnit, Cargo cargo)
        {
            return;
        }

        // RVA: 0x20971BC Offset: 0x20971BC
        public virtual FleetOrderCloakPreference GetCloakPreference()
        {
            if (this.fleetOrder == 0) {
                x0 = this;
                goto L_20971D4;
            }
            return MEM32(this.fleetOrder + 0x4C);
            L_20971D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20971D8 Offset: 0x20971D8
        public virtual float GetFormationScale()
        {
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_20971F0;
            }
            return Pixelfactor.IP.Engine.Fleet.GetDefaultFormationScale(this.fleet); // tail call
            L_20971F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20971F4 Offset: 0x20971F4
        public virtual bool RequestFleetRegroup()
        {
            return 1;
        }

        // RVA: 0x20971FC Offset: 0x20971FC
        public bool IsAffordableConsideringReserve(int cost)
        {
            if ((*(0x3B0B894) & 1) != 0) {
                x0 = this;
                x1 = cost;
                x19 = cost;
                x20 = this;
                goto L_209722C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B894) = 1;
            L_209722C:
            if (this.fleetOrder == 0) goto L_20972BC;
            if (MEM8(this.fleetOrder + 0x20) == 0) goto L_2097298;
            if (this.fleet == 0) goto L_20972BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.fleet + 0x148);
                goto L_2097260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.fleet + 0x148);
            L_2097260:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20972AC;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_20972BC;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = MEM64(this.fleet + 0x148);
                goto L_20972BC;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsAffordableConsideringReserve(MEM64(this.fleet + 0x148), cost); // tail call
            L_2097298:
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_Credits(this);
            x0 = (t2 >= cost ? 1 : 0);
            goto L_20972B0;
            L_20972AC:
            x0 = 0;
            L_20972B0:
            return x0;
            L_20972BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2096A68 Offset: 0x2096A68
        public int get_Credits()
        {
            if ((*(0x3B0B895) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2096A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B895) = 1;
            L_2096A94:
            if (this.fleetOrder == 0) goto L_2096B0C;
            if (MEM8(this.fleetOrder + 0x20) == 0) {
                x8 = this.fleetOrder;
                goto L_2096AF4;
            }
            if (this.fleet == 0) goto L_2096B0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x148);
                goto L_2096AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.fleet + 0x148);
            L_2096AC8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2096AFC;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_2096B0C;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = t1;
                goto L_2096B0C;
            }
            x0 = MEM32(MEM64(this.fleet + 0x148) + 0x160);
            goto L_2096B00;
            L_2096AF4:
            x0 = MEM32(x8 + 0x1C);
            goto L_2096B00;
            L_2096AFC:
            x0 = 0;
            L_2096B00:
            return x0;
            L_2096B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20972C0 Offset: 0x20972C0
        public void set_Credits(int value)
        {
            if (this.fleetOrder == 0) {
                x0 = this;
                x1 = value;
                goto L_2097300;
            }
            if (MEM8(this.fleetOrder + 0x20) == 0) {
                x8 = this.fleetOrder;
                goto L_20972F0;
            }
            if (this.fleet == 0) goto L_2097300;
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = MEM64(this.fleet + 0x148);
                goto L_2097300;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(MEM64(this.fleet + 0x148), value); // tail call
            return;
            L_20972F0:
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Credits(x8, value); // tail call
            return;
            L_2097300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097304 Offset: 0x2097304
        public void InvalidateFromInsufficientCredits()
        {
            if ((*(0x3B0B896) & 1) != 0) {
                x19 = this;
                x21 = &slot("Insufficient Credits" /* string literal */);
                goto L_2097338;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient Credits" /* string literal */);
            *(0x3B0B896) = 1;
            x21 = &slot("Insufficient Credits" /* string literal */);
            L_2097338:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x21)); // tail call
            return;
        }

        // RVA: 0x209734C Offset: 0x209734C
        public ICreditsSource get_CreditsSource()
        {
            if (this.fleetOrder == 0) {
                x0 = this;
                goto L_2097374;
            }
            if (MEM8(this.fleetOrder + 0x20) == 0) goto L_209736C;
            if (this.fleet == 0) goto L_2097374;
            x0 = MEM64(this.fleet + 0x148);
            L_209736C:
            return x0;
            L_2097374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097378 Offset: 0x2097378
        public virtual bool RequestUndock(NpcPilot npcPilot)
        {
            return 1;
        }

        // RVA: 0x2097380 Offset: 0x2097380
        public virtual bool CanFleetAttack()
        {
            if (this.fleet == 0) {
                x0 = this;
                goto L_20973A0;
            }
            if (MEM64(this.fleet + 0xC8) == 0) goto L_20973A0;
            return MEM8(MEM64(this.fleet + 0xC8) + 0x1D);
            L_20973A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20973A4 Offset: 0x20973A4
        public virtual bool CanFleetIntercept()
        {
            if (this.fleet == 0) {
                x0 = this;
                goto L_20973C4;
            }
            if (MEM64(this.fleet + 0xC8) == 0) goto L_20973C4;
            return MEM8(MEM64(this.fleet + 0xC8) + 0x1C);
            L_20973C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20973C8 Offset: 0x20973C8
        public virtual Vector3 GetLocalFormationPositionForPilot(NpcPilot pilot)
        {
            if (pilot == 0) {
                x0 = this;
                x1 = pilot;
                goto L_2097410;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x328))(this, MEM64(MEM64(this) + 0x330), x2, x3, x4, x5, x6, x7);
            return t1;
            L_2097410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20916F0 Offset: 0x20916F0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
