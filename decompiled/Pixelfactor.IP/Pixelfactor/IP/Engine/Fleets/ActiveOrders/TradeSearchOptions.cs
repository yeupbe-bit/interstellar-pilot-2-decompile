// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1872
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class TradeSearchOptions
    {
        // ---- Fields ----
        private bool ignoreDistanceCost; // 0x10
        private bool ignoreProfitability; // 0x11

        // ---- Methods ----

        // RVA: 0x208FFF8 Offset: 0x208FFF8
        public bool get_IgnoreProfitability()
        {
            return this.ignoreProfitability;
        }

        // RVA: 0x2090000 Offset: 0x2090000
        public void set_IgnoreProfitability(bool value)
        {
            this.ignoreProfitability = (value & 1);
            return;
        }

        // RVA: 0x209000C Offset: 0x209000C
        public bool get_IgnoreDistanceCost()
        {
            return this.ignoreDistanceCost;
        }

        // RVA: 0x2090014 Offset: 0x2090014
        public void set_IgnoreDistanceCost(bool value)
        {
            this.ignoreDistanceCost = (value & 1);
            return;
        }

        // RVA: 0x2090020 Offset: 0x2090020
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
