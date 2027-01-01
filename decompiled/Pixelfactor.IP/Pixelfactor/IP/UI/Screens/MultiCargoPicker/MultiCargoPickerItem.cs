// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.MultiCargoPicker
// TypeDefIndex: 665
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.MultiCargoPicker
{
    public class MultiCargoPickerItem
    {
        // ---- Fields ----
        private Nullable<int> <QuantityAvailable>k__BackingField; // 0x10
        private CargoClass <CargoClass>k__BackingField; // 0x18
        private string <AvailableText>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x21E8D90 Offset: 0x21E8D90
        public Nullable<int> get_QuantityAvailable()
        {
            return this.<QuantityAvailable>k__BackingField;
        }

        // RVA: 0x21E8D98 Offset: 0x21E8D98
        public void set_QuantityAvailable(Nullable<int> value)
        {
            this.<QuantityAvailable>k__BackingField = value;
            return;
        }

        // RVA: 0x21E8DA0 Offset: 0x21E8DA0
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x21E8DA8 Offset: 0x21E8DA8
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21E8DB0 Offset: 0x21E8DB0
        public string get_AvailableText()
        {
            return this.<AvailableText>k__BackingField;
        }

        // RVA: 0x21E8DB8 Offset: 0x21E8DB8
        public void set_AvailableText(string value)
        {
            this.<AvailableText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x21E4A38 Offset: 0x21E4A38
        public void .ctor()
        {
            if ((*(0x3B0C57D) & 1) != 0) {
                x19 = this;
                x21 = &slot("available" /* string literal */);
                goto L_21E4A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("available" /* string literal */);
            *(0x3B0C57D) = 1;
            x21 = &slot("available" /* string literal */);
            L_21E4A6C:
            this.<AvailableText>k__BackingField = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x21));
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
