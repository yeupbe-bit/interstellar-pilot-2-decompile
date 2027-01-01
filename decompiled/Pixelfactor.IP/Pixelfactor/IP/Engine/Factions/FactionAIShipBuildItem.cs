// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1947
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public struct FactionAIShipBuildItem : IWeighted
    {
        // ---- Fields ----
        private UnitShipTrader <ShipTrader>k__BackingField; // 0x0
        private Unit <BuildLocation>k__BackingField; // 0x8
        private UnitClass <UnitClass>k__BackingField; // 0x10
        private float <Weight>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x20EBA78 Offset: 0x20EBA78
        public UnitShipTrader get_ShipTrader()
        {
            return this.<ShipTrader>k__BackingField;
        }

        // RVA: 0x20EBA80 Offset: 0x20EBA80
        public void set_ShipTrader(UnitShipTrader value)
        {
            this.<ShipTrader>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x20EBA88 Offset: 0x20EBA88
        public Unit get_BuildLocation()
        {
            return this.<BuildLocation>k__BackingField;
        }

        // RVA: 0x20EBA90 Offset: 0x20EBA90
        public void set_BuildLocation(Unit value)
        {
            this.<BuildLocation>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }

        // RVA: 0x20EBA98 Offset: 0x20EBA98
        public UnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x20EBAA0 Offset: 0x20EBAA0
        public void set_UnitClass(UnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x20EBAA8 Offset: 0x20EBAA8
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x20EBAB0 Offset: 0x20EBAB0
        public void set_Weight(float value)
        {
            this.<Weight>k__BackingField = f0;
            return;
        }
    }
}
