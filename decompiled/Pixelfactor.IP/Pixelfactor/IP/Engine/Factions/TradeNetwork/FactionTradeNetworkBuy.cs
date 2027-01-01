// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.TradeNetwork
// TypeDefIndex: 2025
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.TradeNetwork
{
    public struct FactionTradeNetworkBuy
    {
        // ---- Fields ----
        private CargoClass <CargoClass>k__BackingField; // 0x0
        private int <BuyingQuantity>k__BackingField; // 0x8
        private Fleet <Fleet>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x2109728 Offset: 0x2109728
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x2109730 Offset: 0x2109730
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x2109738 Offset: 0x2109738
        public int get_BuyingQuantity()
        {
            return this.<BuyingQuantity>k__BackingField;
        }

        // RVA: 0x2109740 Offset: 0x2109740
        public void set_BuyingQuantity(int value)
        {
            this.<BuyingQuantity>k__BackingField = value;
            return;
        }

        // RVA: 0x2109748 Offset: 0x2109748
        public Fleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x2109750 Offset: 0x2109750
        public void set_Fleet(Fleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }
    }
}
