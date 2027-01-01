// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1891
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveManualTradeOrder : ActiveTradeOrder
    {
        // ---- Fields ----
        public ManualTradeOrder ManualTradeObjective; // 0x70

        // ---- Methods ----

        // RVA: 0x2097A34 Offset: 0x2097A34
        protected override void onInit()
        {
            if (this.ManualTradeObjective == 0) {
                x0 = this;
                goto L_2097A4C;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, MEM64(this.ManualTradeObjective + 0x60)); // tail call
            return;
            L_2097A4C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2097A50 Offset: 0x2097A50
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B89B) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                goto L_2097A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Trade route is no longer valid" /* string literal */);
            *(0x3B0B89B) = 1;
            L_2097A7C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.tick(this, x1);
            if (MEM64(this + 0x68) == 0) goto L_2097A98;
            return;
            L_2097A98:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveManualTradeOrder.IsCustomTradeRouteValid(this);
            if ((t1 & 1) == 0) goto L_2097AC0;
            if (this.ManualTradeObjective == 0) {
                x0 = t1;
                goto L_2097ADC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute(this, MEM64(this.ManualTradeObjective + 0x60)); // tail call
            return;
            L_2097AC0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, "Trade route is no longer valid" /* string literal */); // tail call
            return;
            L_2097ADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097D44 Offset: 0x2097D44
        private bool IsCustomTradeRouteValid()
        {
            if ((*(0x3B0B89C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2097D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B89C) = 1;
            L_2097D70:
            if (this.ManualTradeObjective == 0) goto L_2097E08;
            if (MEM64(this.ManualTradeObjective + 0x60) == 0) goto L_2097DD0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.ManualTradeObjective + 0x60) + 0x20);
                goto L_2097D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.ManualTradeObjective + 0x60) + 0x20);
            L_2097D9C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_2097DD0;
            if (this.ManualTradeObjective == 0) {
                x0 = t1;
                goto L_2097E08;
            }
            if (MEM64(this.ManualTradeObjective + 0x60) == 0) {
                x0 = t1;
                goto L_2097E08;
            }
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.LocationIsInvalid(this, MEM64(MEM64(this.ManualTradeObjective + 0x60) + 0x10));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2097DE0;
            }
            L_2097DD0:
            x0 = 0;
            L_2097DD4:
            return x0;
            L_2097DE0:
            if (this.ManualTradeObjective == 0) goto L_2097E08;
            if (MEM64(this.ManualTradeObjective + 0x60) == 0) goto L_2097E08;
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.LocationIsInvalid(this, MEM64(MEM64(this.ManualTradeObjective + 0x60) + 0x28));
            x0 = ((-t3) & 1);
            goto L_2097DD4;
            L_2097E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2097F28 Offset: 0x2097F28
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
