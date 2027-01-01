// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
// TypeDefIndex: 9971
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions
{
    public class ModelBreakdownMission : ModelMission
    {
        // ---- Fields ----
        private ModelUnit <BaseUnit>k__BackingField; // 0x68
        private ModelUnit <BreakdownUnit>k__BackingField; // 0x70

        // ---- Methods ----

        // RVA: 0x1E5E000 Offset: 0x1E5E000
        public override MissionType get_MissionType()
        {
            return 4;
        }

        // RVA: 0x1E5E008 Offset: 0x1E5E008
        public ModelUnit get_BaseUnit()
        {
            return this.<BaseUnit>k__BackingField;
        }

        // RVA: 0x1E5E010 Offset: 0x1E5E010
        public void set_BaseUnit(ModelUnit value)
        {
            this.<BaseUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5E018 Offset: 0x1E5E018
        public ModelUnit get_BreakdownUnit()
        {
            return this.<BreakdownUnit>k__BackingField;
        }

        // RVA: 0x1E5E020 Offset: 0x1E5E020
        public void set_BreakdownUnit(ModelUnit value)
        {
            this.<BreakdownUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1E5E028 Offset: 0x1E5E028
        public void .ctor()
        {
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission.ctor(this); // tail call
            return;
        }
    }
}
