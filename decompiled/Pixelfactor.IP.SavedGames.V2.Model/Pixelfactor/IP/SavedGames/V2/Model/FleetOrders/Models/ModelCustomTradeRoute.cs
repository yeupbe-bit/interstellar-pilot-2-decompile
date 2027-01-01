// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models
// TypeDefIndex: 10022
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models
{
    public class ModelCustomTradeRoute
    {
        // ---- Fields ----
        private ModelCargoClass <CargoClass>k__BackingField; // 0x10
        private ModelUnit <BuyLocation>k__BackingField; // 0x18
        private ModelUnit <SellLocation>k__BackingField; // 0x20
        private float <BuyPriceMultiplier>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x1E5F9B8 Offset: 0x1E5F9B8
        public ModelCargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1E5F9C0 Offset: 0x1E5F9C0
        public void set_CargoClass(ModelCargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5F9C8 Offset: 0x1E5F9C8
        public ModelUnit get_BuyLocation()
        {
            return this.<BuyLocation>k__BackingField;
        }

        // RVA: 0x1E5F9D0 Offset: 0x1E5F9D0
        public void set_BuyLocation(ModelUnit value)
        {
            this.<BuyLocation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5F9D8 Offset: 0x1E5F9D8
        public ModelUnit get_SellLocation()
        {
            return this.<SellLocation>k__BackingField;
        }

        // RVA: 0x1E5F9E0 Offset: 0x1E5F9E0
        public void set_SellLocation(ModelUnit value)
        {
            this.<SellLocation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5F9E8 Offset: 0x1E5F9E8
        public float get_BuyPriceMultiplier()
        {
            return this;
        }

        // RVA: 0x1E5F9F0 Offset: 0x1E5F9F0
        public void set_BuyPriceMultiplier(float value)
        {
            this.<BuyPriceMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F9F8 Offset: 0x1E5F9F8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
