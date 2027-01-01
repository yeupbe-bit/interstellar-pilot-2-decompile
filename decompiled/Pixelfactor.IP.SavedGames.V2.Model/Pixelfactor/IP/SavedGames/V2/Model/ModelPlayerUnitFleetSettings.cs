// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9908
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerUnitFleetSettings
    {
        // ---- Fields ----
        private ModelUnit <Unit>k__BackingField; // 0x10
        private ModelPlayerFleetSettingsCombined <Settings>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5BDD0 Offset: 0x1E5BDD0
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E5BDD8 Offset: 0x1E5BDD8
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5BDE0 Offset: 0x1E5BDE0
        public ModelPlayerFleetSettingsCombined get_Settings()
        {
            return this.<Settings>k__BackingField;
        }

        // RVA: 0x1E5BDE8 Offset: 0x1E5BDE8
        public void set_Settings(ModelPlayerFleetSettingsCombined value)
        {
            this.<Settings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5BDF0 Offset: 0x1E5BDF0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
