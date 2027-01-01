// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
// TypeDefIndex: 9978
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes
{
    public class ModelDestroyFleetJob : ModelJob
    {
        // ---- Fields ----
        private ModelFleetSpawnParams <FleetSpawnParams>k__BackingField; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5E240 Offset: 0x1E5E240
        public override JobType get_JobType()
        {
            return 3;
        }

        // RVA: 0x1E5E248 Offset: 0x1E5E248
        public ModelFleetSpawnParams get_FleetSpawnParams()
        {
            return this.<FleetSpawnParams>k__BackingField;
        }

        // RVA: 0x1E5E250 Offset: 0x1E5E250
        public void set_FleetSpawnParams(ModelFleetSpawnParams value)
        {
            this.<FleetSpawnParams>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5E258 Offset: 0x1E5E258
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
