// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1910
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public struct TradeSearchOperationItem
    {
        // ---- Fields ----
        private CargoTrader <BuyLocation>k__BackingField; // 0x0
        private CargoClass <CargoClass>k__BackingField; // 0x8
        private float <BaseScore>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x20BF51C Offset: 0x20BF51C
        public CargoTrader get_BuyLocation()
        {
            return this.<BuyLocation>k__BackingField;
        }

        // RVA: 0x20BF524 Offset: 0x20BF524
        public void set_BuyLocation(CargoTrader value)
        {
            this.<BuyLocation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x20BF52C Offset: 0x20BF52C
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x20BF534 Offset: 0x20BF534
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }

        // RVA: 0x20BF53C Offset: 0x20BF53C
        public float get_BaseScore()
        {
            return this;
        }

        // RVA: 0x20BF544 Offset: 0x20BF544
        public void set_BaseScore(float value)
        {
            this.<BaseScore>k__BackingField = f0;
            return;
        }
    }
}
