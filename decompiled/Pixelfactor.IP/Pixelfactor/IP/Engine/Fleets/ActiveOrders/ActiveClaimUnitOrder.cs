// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1853
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveClaimUnitOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public ClaimUnitOrder ClaimUnitOrder; // 0x50
        private float nextDetermineChanceOfClaimSuccess; // 0x58

        // ---- Methods ----

        // RVA: 0x2088534 Offset: 0x2088534
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B804) & 1) != 0) {
                x19 = this;
                goto L_208856C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B804) = 1;
            L_208856C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.resetTargetPosition(this);
            if (this.ClaimUnitOrder == 0) goto L_20886AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ClaimUnitOrder + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208859C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ClaimUnitOrder + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_208859C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20886A0;
            if (this.ClaimUnitOrder == 0) {
                x0 = t1;
                goto L_20886AC;
            }
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) {
                x0 = t1;
                goto L_20886AC;
            }
            if (MEM8(MEM64(this.ClaimUnitOrder + 0x58) + 0x30) == 0) goto L_20886A0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
                goto L_20885DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
            L_20885DC:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_20886A0;
            if (this.ClaimUnitOrder == 0) {
                x0 = t2;
                goto L_20886AC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(this.ClaimUnitOrder + 0x58);
                goto L_2088614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(this.ClaimUnitOrder + 0x58);
            L_2088614:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_2088638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_2088638:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) goto L_20886A0;
            if (this.ClaimUnitOrder == 0) {
                x0 = t4;
                goto L_20886AC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20886AC;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToUnit(MEM64(this + 0x38), this, MEM64(this.ClaimUnitOrder + 0x58));
            if (MEM64(this + 0x38) == 0) goto L_20886AC;
            if (this.ClaimUnitOrder == 0) goto L_20886AC;
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) goto L_20886AC;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_20886AC;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = (MEM32(MEM64(this.ClaimUnitOrder + 0x58) + 0x60) + 0x42480000);
            L_20886A0:
            return;
            L_20886AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20886B0 Offset: 0x20886B0
        public override bool get_IsComplete()
        {
            if ((*(0x3B0B805) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20886DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B805) = 1;
            L_20886DC:
            if (this.ClaimUnitOrder == 0) goto L_20887A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ClaimUnitOrder + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2088700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ClaimUnitOrder + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2088700:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2088794;
            if (this.ClaimUnitOrder == 0) {
                x0 = t1;
                goto L_20887A4;
            }
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) {
                x0 = t1;
                goto L_20887A4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
                goto L_2088738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
            L_2088738:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2088794;
            if (this.ClaimUnitOrder == 0) {
                x0 = t2;
                goto L_20887A4;
            }
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) {
                x0 = t2;
                goto L_20887A4;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_20887A4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_208877C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            L_208877C:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_2088794:
            return 0;
            L_20887A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20887A8 Offset: 0x20887A8
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B806) & 1) != 0) {
                f8 = f0;
                x19 = this;
                goto L_20887E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B806) = 1;
            f8 = f0;
            L_20887E8:
            local_8 = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.tick(this, 0);
            if (this.ClaimUnitOrder == 0) goto L_20889E4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ClaimUnitOrder + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2088820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ClaimUnitOrder + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2088820:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20889D4;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_20889E4;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t1;
                goto L_20889E4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
                goto L_2088858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
            L_2088858:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20889D4;
            t3 = UnityEngine.Time.get_time();
            if (this.nextDetermineChanceOfClaimSuccess <= 0) {
                f8 = t3;
                goto L_20889B4;
            }
            if (t3 <= this.nextDetermineChanceOfClaimSuccess) goto L_20889D4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20888A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20888A8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20888C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20888C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20888DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20888DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20889E4;
            if (this.ClaimUnitOrder == 0) goto L_20889E4;
            if (MEM64(this + 0x38) == 0) goto L_20889E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_20889E4;
            }
            t4 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaimByFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), MEM64(this.ClaimUnitOrder + 0x58), MEM64(MEM64(this + 0x38) + 0x148));
            if (t4 == 0) goto L_20889A8;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2088924;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2088924:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2088940;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2088940:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2088954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2088954:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20889E4;
            if (this.ClaimUnitOrder == 0) goto L_20889E4;
            if (MEM64(this + 0x38) == 0) {
                x3 = MEM64(this + 0x38);
                goto L_20889E4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                x3 = MEM64(this + 0x38);
                goto L_20889E4;
            }
            t5 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaimChanceOfSuccessForFleet(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), MEM64(this.ClaimUnitOrder + 0x58), MEM64(MEM64(this + 0x38) + 0x148), MEM64(this + 0x38), (sp + 8));
            if (t5 >= 0) goto L_20889A8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0);
            L_20889A8:
            t6 = UnityEngine.Time.get_time();
            f8 = t6;
            L_20889B4:
            t7 = UnityEngine.Random.get_value();
            this.nextDetermineChanceOfClaimSuccess = ((f8 + ?) + (t7 * ?));
            L_20889D4:
            return;
            L_20889E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20889E8 Offset: 0x20889E8
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B807) & 1) != 0) {
                x19 = this;
                goto L_2088A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B807) = 1;
            L_2088A20:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onFleetReachedTarget(this);
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2088B24;
            if (this.ClaimUnitOrder == 0) {
                x0 = t1;
                goto L_2088B30;
            }
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) {
                x0 = t1;
                goto L_2088B30;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
                goto L_2088A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
            L_2088A6C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_2088B24;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2088A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2088A98:
            if (*(0x3B067FB) != 0) goto L_2088AB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2088AB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2088ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2088ACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2088B30;
            if (this.ClaimUnitOrder == 0) goto L_2088B30;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2088B30;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_2088B30;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = t3;
                goto L_2088B30;
            }
            return Pixelfactor.IP.Engine.Claiming.ClaimController.GetOrStartClaim(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), MEM64(this.ClaimUnitOrder + 0x58), t3, MEM64(MEM64(this + 0x38) + 0x148)); // tail call
            L_2088B24:
            return;
            L_2088B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2088B34 Offset: 0x2088B34
        public override bool get_IsValid()
        {
            if ((*(0x3B0B808) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2088B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B808) = 1;
            L_2088B60:
            if (this.ClaimUnitOrder == 0) goto L_2088C18;
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.IsClaimableUnitType(MEM64(this.ClaimUnitOrder + 0x58));
            if ((t1 & 1) == 0) goto L_2088BC0;
            if (this.ClaimUnitOrder == 0) {
                x0 = t1;
                goto L_2088C18;
            }
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) {
                x0 = t1;
                goto L_2088C18;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2088BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2088BA4:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2088BD0;
            }
            x0 = 1;
            goto L_2088BC4;
            L_2088BC0:
            x0 = 0;
            L_2088BC4:
            return x0;
            L_2088BD0:
            if (this.ClaimUnitOrder == 0) goto L_2088C18;
            if (MEM64(this.ClaimUnitOrder + 0x58) == 0) goto L_2088C18;
            if (MEM64(this + 0x38) == 0) goto L_2088C18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2088C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(this.ClaimUnitOrder + 0x58) + 0xA8);
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            L_2088C00:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_2088C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2088C1C Offset: 0x2088C1C
        public void .ctor()
        {
            this.nextDetermineChanceOfClaimSuccess = -0x40800000;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
