// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPicker
// TypeDefIndex: 830
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPicker
{
    public class CargoPickerItem
    {
        // ---- Fields ----
        private CargoClass <CargoClass>k__BackingField; // 0x10
        private int <MinQuantiy>k__BackingField; // 0x18
        private int <MaxQuantity>k__BackingField; // 0x1C
        private string <AvailableText>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E9FEC0 Offset: 0x1E9FEC0
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x1E9FEC8 Offset: 0x1E9FEC8
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E9FED0 Offset: 0x1E9FED0
        public int get_MinQuantiy()
        {
            return this.<MinQuantiy>k__BackingField;
        }

        // RVA: 0x1E9FED8 Offset: 0x1E9FED8
        public void set_MinQuantiy(int value)
        {
            this.<MinQuantiy>k__BackingField = value;
            return;
        }

        // RVA: 0x1E9FEE0 Offset: 0x1E9FEE0
        public int get_MaxQuantity()
        {
            return this.<MaxQuantity>k__BackingField;
        }

        // RVA: 0x1E9FEE8 Offset: 0x1E9FEE8
        public void set_MaxQuantity(int value)
        {
            this.<MaxQuantity>k__BackingField = value;
            return;
        }

        // RVA: 0x1E9FEF0 Offset: 0x1E9FEF0
        public string get_AvailableText()
        {
            return this.<AvailableText>k__BackingField;
        }

        // RVA: 0x1E9FEF8 Offset: 0x1E9FEF8
        public void set_AvailableText(string value)
        {
            this.<AvailableText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E9FF00 Offset: 0x1E9FF00
        public void .ctor()
        {
            if ((*(0x3B0A6AC) & 1) != 0) {
                x19 = this;
                x21 = &slot("available" /* string literal */);
                goto L_1E9FF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT("available" /* string literal */);
            *(0x3B0A6AC) = 1;
            x21 = &slot("available" /* string literal */);
            L_1E9FF34:
            this.<AvailableText>k__BackingField = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x21));
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
