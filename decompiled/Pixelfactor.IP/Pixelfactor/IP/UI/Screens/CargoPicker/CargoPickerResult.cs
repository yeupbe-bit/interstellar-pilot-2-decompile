// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPicker
// TypeDefIndex: 833
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPicker
{
    public class CargoPickerResult
    {
        // ---- Fields ----
        private CargoClass <CargoClass>k__BackingField; // 0x10
        private int <Quantity>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1EA03A4 Offset: 0x1EA03A4
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1EA03AC Offset: 0x1EA03AC
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1EA03B4 Offset: 0x1EA03B4
        public int get_Quantity()
        {
            return this.<Quantity>k__BackingField;
        }

        // RVA: 0x1EA03BC Offset: 0x1EA03BC
        public void set_Quantity(int value)
        {
            this.<Quantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1EA03C4 Offset: 0x1EA03C4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
