// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1885
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveEnterWormholeOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public const float NearbyWormholeThresholdDistance = 500;
        public EnterWormholeOrder EnterWormholeObjective; // 0x50
        public EnterWormholeState State; // 0x58

        // ---- Methods ----

        // RVA: 0x20948E0 Offset: 0x20948E0
        protected override void onFleetReachedTarget()
        {
            if (this.State == 0) {
                x0 = this;
                goto L_20948EC;
            }
            return;
            L_20948EC:
            this.State = 1;
            return;
        }

        // RVA: 0x20948F8 Offset: 0x20948F8
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B875) & 1) != 0) {
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_209492C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B875) = 1;
            L_209492C:
            if (this.State != 0) goto L_2094A38;
            if (MEM64(this + 0x38) == 0) goto L_2094A4C;
            if (this.EnterWormholeObjective == 0) goto L_2094A4C;
            if (MEM64(this.EnterWormholeObjective + 0x58) == 0) {
                x0 = MEM64(this.EnterWormholeObjective + 0x58);
                goto L_2094A4C;
            }
            t1 = Pixelfactor.IP.Engine.Wormhole.get_Sector(MEM64(this.EnterWormholeObjective + 0x58));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                x21 = t1;
                goto L_2094978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            x21 = t1;
            L_2094978:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t2 & 1) == 0) goto L_2094A38;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2094A4C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.EnterWormholeObjective == 0) {
                x0 = t3;
                goto L_2094A4C;
            }
            if (MEM64(this.EnterWormholeObjective + 0x58) == 0) {
                x0 = t3;
                goto L_2094A4C;
            }
            if (MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68) == 0) {
                x0 = MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68);
                goto L_2094A4C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68)) + 0x1B8))(MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68), MEM64(MEM64(MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            if (t5 >= 0) goto L_2094A38;
            this.State = 1;
            if (this.EnterWormholeObjective == 0) goto L_2094A4C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2094A4C;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToWormhole(MEM64(this + 0x38), this, MEM64(this.EnterWormholeObjective + 0x58)); // tail call
            return;
            L_2094A38:
            return;
            L_2094A4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094A50 Offset: 0x2094A50
        protected override void resetTargetPosition()
        {
            if (this.State == 1) {
                x0 = this;
                x19 = this;
                goto L_2094A94;
            }
            if (this.State != 0) goto L_2094AD4;
            if (this.EnterWormholeObjective == 0) goto L_2094ADC;
            if (MEM64(this.EnterWormholeObjective + 0x58) == 0) goto L_2094ADC;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2094ADC;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorObject(MEM64(this + 0x38), this, MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68)); // tail call
            return;
            L_2094A94:
            if (this.EnterWormholeObjective == 0) goto L_2094ADC;
            if (MEM64(this.EnterWormholeObjective + 0x58) == 0) goto L_2094AD4;
            t1 = Pixelfactor.IP.Engine.Wormhole.IsEnterable(MEM64(this.EnterWormholeObjective + 0x58));
            if ((t1 & 1) == 0) goto L_2094AD4;
            if (this.EnterWormholeObjective == 0) {
                x0 = t1;
                goto L_2094ADC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2094ADC;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToWormhole(MEM64(this + 0x38), this, MEM64(this.EnterWormholeObjective + 0x58)); // tail call
            return;
            L_2094AD4:
            return;
            L_2094ADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094AE0 Offset: 0x2094AE0
        public override bool get_IsValid()
        {
            if ((*(0x3B0B876) & 1) != 0) {
                x19 = this;
                goto L_2094B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B876) = 1;
            L_2094B0C:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_IsValid(this);
            if ((t1 & 1) == 0) goto L_2094B80;
            if (this.EnterWormholeObjective == 0) {
                x0 = t1;
                goto L_2094B90;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.EnterWormholeObjective + 0x58);
                goto L_2094B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.EnterWormholeObjective + 0x58);
            L_2094B3C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2094B80;
            if (this.EnterWormholeObjective == 0) {
                x0 = t2;
                goto L_2094B90;
            }
            if (MEM64(this.EnterWormholeObjective + 0x58) == 0) {
                x0 = MEM64(this.EnterWormholeObjective + 0x58);
                goto L_2094B90;
            }
            if (MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68) == 0) {
                x0 = MEM64(this.EnterWormholeObjective + 0x58);
                goto L_2094B90;
            }
            if (MEM8(MEM64(MEM64(this.EnterWormholeObjective + 0x58) + 0x68) + 0x30) == 0) goto L_2094B80;
            return Pixelfactor.IP.Engine.Wormhole.IsEnterable(MEM64(this.EnterWormholeObjective + 0x58)); // tail call
            L_2094B80:
            return 0;
            L_2094B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094BF4 Offset: 0x2094BF4
        public override void OnFleetEnteredWormhole(Wormhole wormholeBeingEntered)
        {
            if ((*(0x3B0B877) & 1) != 0) {
                x0 = this;
                x1 = wormholeBeingEntered;
                x19 = this;
                x20 = wormholeBeingEntered;
                goto L_2094C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B877) = 1;
            L_2094C24:
            if (this.EnterWormholeObjective == 0) goto L_2094C70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.EnterWormholeObjective + 0x58);
                goto L_2094C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.EnterWormholeObjective + 0x58);
            L_2094C48:
            t1 = UnityEngine.Object.op_Equality(x21, wormholeBeingEntered);
            if ((t1 & 1) == 0) goto L_2094C64;
            this.State = 2;
            L_2094C64:
            return;
            L_2094C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094C78 Offset: 0x2094C78
        public override bool get_IsComplete()
        {
            return (this.State == 2 ? 1 : 0);
        }

        // RVA: 0x2094C88 Offset: 0x2094C88
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
