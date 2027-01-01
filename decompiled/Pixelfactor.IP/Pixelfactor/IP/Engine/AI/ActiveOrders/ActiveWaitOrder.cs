// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1906
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveWaitOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public double WaitExpiryTime; // 0x50
        public WaitOrder WaitObjective; // 0x58

        // ---- Methods ----

        // RVA: 0x20BBD04 Offset: 0x20BBD04
        protected override void onInit()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onInit(this);
            if (MEM64(this + 0x30) == 0) goto L_20BBD40;
            if (this.WaitObjective == 0) goto L_20BBD40;
            this.WaitExpiryTime = (MEM64(MEM64(this + 0x30) + 0x600) + ((int)(MEM32(this.WaitObjective + 0x54))));
            return;
            L_20BBD40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BBD44 Offset: 0x20BBD44
        public override bool get_IsComplete()
        {
            if (MEM64(this + 0x30) == 0) {
                x0 = this;
                goto L_20BBD68;
            }
            return (MEM64(MEM64(this + 0x30) + 0x600) > this.WaitExpiryTime ? 1 : 0);
            L_20BBD68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BBD6C Offset: 0x20BBD6C
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            return 0;
        }

        // RVA: 0x20BBD74 Offset: 0x20BBD74
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
