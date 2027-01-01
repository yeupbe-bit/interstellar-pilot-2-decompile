// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 825
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class CargoPriceTypeData
    {
        // ---- Fields ----
        private CargoClass <CargoClass>k__BackingField; // 0x10
        private bool <HasPrices>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E9F988 Offset: 0x1E9F988
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1E9F990 Offset: 0x1E9F990
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E9F998 Offset: 0x1E9F998
        public bool get_HasPrices()
        {
            return this.<HasPrices>k__BackingField;
        }

        // RVA: 0x1E9F9A0 Offset: 0x1E9F9A0
        public void set_HasPrices(bool value)
        {
            this.<HasPrices>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E9F980 Offset: 0x1E9F980
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
