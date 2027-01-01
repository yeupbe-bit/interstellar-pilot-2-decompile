// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
// TypeDefIndex: 2253
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
{
    public class CommsTradeCargoItem
    {
        // ---- Fields ----
        private CargoClass <CargoClass>k__BackingField; // 0x10
        private int <Price>k__BackingField; // 0x18
        private int <Quantity>k__BackingField; // 0x1C

        // ---- Methods ----

        // RVA: 0x213F3E4 Offset: 0x213F3E4
        public CargoClass get_CargoClass()
        {
            return this.<CargoClass>k__BackingField;
        }

        // RVA: 0x213F3EC Offset: 0x213F3EC
        public void set_CargoClass(CargoClass value)
        {
            this.<CargoClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x213F3F4 Offset: 0x213F3F4
        public int get_Price()
        {
            return this.<Price>k__BackingField;
        }

        // RVA: 0x213F3FC Offset: 0x213F3FC
        public void set_Price(int value)
        {
            this.<Price>k__BackingField = value;
            return;
        }

        // RVA: 0x213F404 Offset: 0x213F404
        public int get_Quantity()
        {
            return this.<Quantity>k__BackingField;
        }

        // RVA: 0x213F40C Offset: 0x213F40C
        public void set_Quantity(int value)
        {
            this.<Quantity>k__BackingField = value;
            return;
        }

        // RVA: 0x213EC90 Offset: 0x213EC90
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
