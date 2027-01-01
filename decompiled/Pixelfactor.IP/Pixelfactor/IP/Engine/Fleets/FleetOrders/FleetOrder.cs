// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1815
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class FleetOrder : MonoBehaviour
    {
        // ---- Fields ----
        public bool Notifications; // 0x18
        private int credits; // 0x1C
        public bool HasUnlimitedSpend; // 0x20
        public float Priority; // 0x24
        public bool AllowTimeout; // 0x28
        public float TimeoutTime; // 0x2C
        public float MaxDuration; // 0x30
        public bool AllowCombatInterception; // 0x34
        private FleetOrderCompletionMode completionMode; // 0x38
        private EngineASX engine; // 0x40
        public int MaxJumpDistance; // 0x48
        public FleetOrderCloakPreference PreferCloak; // 0x4C
        public int UniqueId; // 0x50

        // ---- Methods ----

        // RVA: 0x2082D6C Offset: 0x2082D6C
        public virtual float get_AIDefaultMaxDuration()
        {
            return this;
        }

        // RVA: 0x2082D78 Offset: 0x2082D78
        public bool CanBeStackedOn()
        {
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x2082D84 Offset: 0x2082D84
        protected virtual bool CanBeStackedOnInternal()
        {
            return 1;
        }

        // RVA: 0x2082D8C Offset: 0x2082D8C
        public virtual FleetOrderType get_OrderType()
        {
            return 0;
        }

        // RVA: 0x2082D94 Offset: 0x2082D94
        public FleetOrderCompletionMode get_CompletionMode()
        {
            return this.completionMode;
        }

        // RVA: 0x2082D9C Offset: 0x2082D9C
        public void set_CompletionMode(FleetOrderCompletionMode value)
        {
            this.completionMode = value;
            return;
        }

        // RVA: 0x2082DA4 Offset: 0x2082DA4
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x2082DAC Offset: 0x2082DAC
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0B7AD) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2082DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7AD) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2082DE8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x22 = this.engine;
                goto L_2082E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x40);
            x22 = this.engine;
            L_2082E00:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2082EC4;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_2082E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_2082E38:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2082E60;
            if (x22 == 0) {
                x0 = t2;
                goto L_2082ED4;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterFleetOrder(x22, this);
            L_2082E60:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2082E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_2082E74:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2082EC4;
            if (((this.UniqueId >> 31) & 1) == 0) goto L_2082EA4;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2082ED4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueFleetOrderId(MEM64(x20));
            this.UniqueId = t4;
            L_2082EA4:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2082ED4;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterFleetOrder(MEM64(x20), this); // tail call
            return;
            L_2082EC4:
            return;
            L_2082ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082ED8 Offset: 0x2082ED8
        public void SafeDestroy(Fleet fleet)
        {
            if ((*(0x3B0B7AE) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                goto L_2082F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7AE) = 1;
            L_2082F10:
            if (this.HasUnlimitedSpend == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2082FA8;
            }
            x23 = &slot(typeof(UnityEngine.Object));
            L_2082F20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_2082F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.engine;
            L_2082F34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2082F94;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Engine(this, 0);
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t2;
                goto L_2082F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t2;
            L_2082F78:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_2082F94:
            return;
            L_2082FA8:
            if (MEM32(x19 + 0x1C) < 1) goto L_2082F20;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2082FC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2082FC4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2082F20;
            if (x20 == 0) {
                x0 = t3;
                goto L_2083050;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x148);
                goto L_2082FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0x148);
            L_2082FF0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2082F20;
            t5 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(x20);
            if (MEM64(x20 + 0x148) == 0) {
                x0 = t5;
                goto L_2083050;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(x20 + 0x148), MEM32(x19 + 0x1C), 0x11, 0, t5, 0, 0, 0);
            MEM32(x19 + 0x1C) = 0;
            goto L_2082F20;
            L_2083050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2083054 Offset: 0x2083054
        public void Init()
        {
            if ((*(0x3B0B7AF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2083088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B7AF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2083088:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2083098;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2083098:
            if (*(0x3B067FB) != 0) goto L_20830B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20830B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20830CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20830CC:
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x20830E4 Offset: 0x20830E4
        public ActiveFleetOrder CreateActiveFleetOrder()
        {
            if ((*(0x3B0B7B0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2083130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Objective {0} did not return an active objective" /* string literal */);
            *(0x3B0B7B0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2083130:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_2083158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_2083158:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2083184;
            if (x20 == 0) {
                x0 = t2;
                goto L_20831DC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_FleetOrder(x20, this);
            goto L_20831CC;
            L_2083184:
            t3 = System.String.Format("Objective {0} did not return an active objective" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t3;
                goto L_20831BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t3;
            L_20831BC:
            UnityEngine.Debug.LogError(x21, this);
            L_20831CC:
            return x20;
            L_20831DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20831E0 Offset: 0x20831E0
        public void AutoNameGameObject()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            UnityEngine.Object.set_name(this, t1); // tail call
            return;
        }

        // RVA: 0x2083208 Offset: 0x2083208
        public virtual string GetDescription()
        {
            return 0;
        }

        // RVA: 0x2083210 Offset: 0x2083210
        public virtual string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            goto MEM64(MEM64(this) + 0x1A8); // indirect jump / switch
        }

        // RVA: 0x208321C Offset: 0x208321C
        protected virtual ActiveFleetOrder createActiveFleetOrder()
        {
            return 0;
        }

        // RVA: 0x2083224 Offset: 0x2083224
        protected virtual string GetGameObjectAutoName()
        {
            if ((*(0x3B0B7B1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typevar(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
                x21 = &slot(typeof(System.Type));
                goto L_2083288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B0B7B1) = 1;
            x20 = &slot(typevar(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            x21 = &slot(typeof(System.Type));
            L_2083288:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x20);
                x21 = &slot(typeof(System.Enum));
                x22 = &slot(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
                goto L_20832AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x20);
            x21 = &slot(typeof(System.Enum));
            x22 = &slot(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            L_20832AC:
            t1 = System.Type.GetTypeFromHandle(x20);
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_c = t2;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = x0;
                x20 = t1;
                goto L_20832F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = x0;
            x20 = t1;
            L_20832F8:
            t3 = System.Enum.GetName(x20, x19);
            return t3;
        }

        // RVA: 0x2083318 Offset: 0x2083318
        public virtual bool get_IsOffensive()
        {
            return 0;
        }

        // RVA: 0x2083320 Offset: 0x2083320
        public bool get_IsValid()
        {
            if ((*(0x3B0B7B2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2083354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7B2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2083354:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.engine;
                goto L_2083368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.engine;
            L_2083368:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x2083380 Offset: 0x2083380
        public virtual bool IsRepeatable()
        {
            return 0;
        }

        // RVA: 0x2083388 Offset: 0x2083388
        public virtual bool get_CanSpendCredits()
        {
            return 0;
        }

        // RVA: 0x2083390 Offset: 0x2083390
        public int get_Credits()
        {
            return this.credits;
        }

        // RVA: 0x2083398 Offset: 0x2083398
        public void set_Credits(int value)
        {
            this.credits = (value & ~ value);
            return;
        }

        // RVA: 0x20833A4 Offset: 0x20833A4
        public void SetAsRestrictedCreditsSpend(Fleet fleet)
        {
            if ((*(0x3B0B7B3) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20833D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7B3) = 1;
            L_20833D4:
            this.HasUnlimitedSpend = 0;
            if (fleet == 0) goto L_2083428;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x148);
                goto L_20833F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x148);
            L_20833F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_208341C;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t1;
                goto L_2083428;
            }
            MEM8(MEM64(fleet + 0x148) + 0x20) = 1;
            L_208341C:
            return;
            L_2083428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208342C Offset: 0x208342C
        public void SetCreditsAndSetAsRestrictedSpend(Fleet fleet, int credits)
        {
            if ((*(0x3B0B7B4) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = credits;
                x20 = credits;
                x21 = this;
                x8 = *(0x3B0B7B4);
                goto L_2083464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B7B4) = 1;
            x8 = 1;
            L_2083464:
            this.credits = (credits & ~ credits);
            this.HasUnlimitedSpend = 0;
            if (fleet == 0) goto L_20834C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x148);
                goto L_2083490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x148);
            L_2083490:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20834B4;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t1;
                goto L_20834C4;
            }
            MEM8(MEM64(fleet + 0x148) + 0x20) = 1;
            L_20834B4:
            return;
            L_20834C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20834C8 Offset: 0x20834C8
        public virtual string Validate(Fleet fleet)
        {
            return 0;
        }

        // RVA: 0x2081688 Offset: 0x2081688
        public void .ctor()
        {
            this.Priority = 0x3f000000;
            this.TimeoutTime = 0x43340000;
            this.Notifications = 1;
            this.HasUnlimitedSpend = 1;
            this.AllowTimeout = 1;
            this.AllowCombatInterception = 1;
            this.completionMode = 1;
            this.MaxJumpDistance = -1;
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
