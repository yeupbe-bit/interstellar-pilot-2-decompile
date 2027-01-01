// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9950
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_InSector : ModelTrigger
    {
        // ---- Fields ----
        private ModelSector <Sector>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5D3B4 Offset: 0x1E5D3B4
        public override TriggerType get_Type()
        {
            return 0x2710;
        }

        // RVA: 0x1E5D3BC Offset: 0x1E5D3BC
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5D3C4 Offset: 0x1E5D3C4
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D3CC Offset: 0x1E5D3CC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
