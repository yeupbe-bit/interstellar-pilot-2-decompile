// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9905
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerFleetSettingsCombined
    {
        // ---- Fields ----
        private ModelSectorTarget <HomeBase>k__BackingField; // 0x10
        private ModelFleetSettings <FleetSettings>k__BackingField; // 0x18
        private int <FormationId>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5BC40 Offset: 0x1E5BC40
        public ModelSectorTarget get_HomeBase()
        {
            return this.<HomeBase>k__BackingField;
        }

        // RVA: 0x1E5BC48 Offset: 0x1E5BC48
        public void set_HomeBase(ModelSectorTarget value)
        {
            this.<HomeBase>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5BC50 Offset: 0x1E5BC50
        public ModelFleetSettings get_FleetSettings()
        {
            return this.<FleetSettings>k__BackingField;
        }

        // RVA: 0x1E5BC58 Offset: 0x1E5BC58
        public void set_FleetSettings(ModelFleetSettings value)
        {
            this.<FleetSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5BC60 Offset: 0x1E5BC60
        public int get_FormationId()
        {
            return this.<FormationId>k__BackingField;
        }

        // RVA: 0x1E5BC68 Offset: 0x1E5BC68
        public void set_FormationId(int value)
        {
            this.<FormationId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BC70 Offset: 0x1E5BC70
        public void .ctor()
        {
            this.<FormationId>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
