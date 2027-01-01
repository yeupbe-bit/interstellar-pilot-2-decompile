// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9895
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFleetSpawnParamsItem
    {
        // ---- Fields ----
        private string <PilotResourceName>k__BackingField; // 0x10
        private string <ShipName>k__BackingField; // 0x18
        private ModelUnitClass <UnitClass>k__BackingField; // 0x20
        private bool <AddCargoLoadout>k__BackingField; // 0x24

        // ---- Methods ----

        // RVA: 0x1E5B440 Offset: 0x1E5B440
        public string get_PilotResourceName()
        {
            return this.<PilotResourceName>k__BackingField;
        }

        // RVA: 0x1E5B448 Offset: 0x1E5B448
        public void set_PilotResourceName(string value)
        {
            this.<PilotResourceName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B450 Offset: 0x1E5B450
        public string get_ShipName()
        {
            return this.<ShipName>k__BackingField;
        }

        // RVA: 0x1E5B458 Offset: 0x1E5B458
        public void set_ShipName(string value)
        {
            this.<ShipName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B460 Offset: 0x1E5B460
        public ModelUnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1E5B468 Offset: 0x1E5B468
        public void set_UnitClass(ModelUnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B470 Offset: 0x1E5B470
        public bool get_AddCargoLoadout()
        {
            return this.<AddCargoLoadout>k__BackingField;
        }

        // RVA: 0x1E5B478 Offset: 0x1E5B478
        public void set_AddCargoLoadout(bool value)
        {
            this.<AddCargoLoadout>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B484 Offset: 0x1E5B484
        public void .ctor()
        {
            this.<AddCargoLoadout>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
