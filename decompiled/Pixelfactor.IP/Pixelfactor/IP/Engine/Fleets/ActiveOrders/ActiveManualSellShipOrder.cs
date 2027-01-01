// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1855
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveManualSellShipOrder : ActiveSellShipOrder
    {
        // ---- Fields ----
        public ManualSellShipOrder ManualSellShipOrder; // 0x60

        // ---- Methods ----

        // RVA: 0x2088F6C Offset: 0x2088F6C
        protected override void onInit()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onInit(this);
            if (this.ManualSellShipOrder == 0) goto L_2088F98;
            MEM64(this + 0x50) = MEM64(this.ManualSellShipOrder + 0x58);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(this.ManualSellShipOrder + 0x58)); // tail call
            return;
            L_2088F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2088F9C Offset: 0x2088F9C
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B80D) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2088FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Target ship trader is no longer valid" /* string literal */);
            *(0x3B0B80D) = 1;
            f8 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2088FE8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = MEM64(this + 0x50);
                goto L_2089000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x50);
            x21 = MEM64(this + 0x50);
            L_2089000:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_2089050;
            if (this.ManualSellShipOrder == 0) {
                x0 = t1;
                goto L_2089094;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                x1 = MEM64(this + 0x38);
                goto L_2089094;
            }
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.IsShipTraderValid(MEM64(this.ManualSellShipOrder + 0x58), MEM64(this + 0x38), MEM64(MEM64(this + 0x38) + 0xB0), MEM64(MEM64(this + 0x38) + 0x148));
            if ((t2 & 1) == 0) goto L_208906C;
            if (this.ManualSellShipOrder == 0) {
                x0 = t2;
                goto L_2089094;
            }
            MEM64(x20) = MEM64(this.ManualSellShipOrder + 0x58);
            IL2CPP_WRITE_BARRIER(x20, MEM64(this.ManualSellShipOrder + 0x58));
            L_2089050:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.tick(this, x1); // tail call
            return;
            L_208906C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, "Target ship trader is no longer valid" /* string literal */); // tail call
            return;
            L_2089094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089608 Offset: 0x2089608
        public void .ctor()
        {
            MEM32(this + 0x58) = 0x3f800000;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
