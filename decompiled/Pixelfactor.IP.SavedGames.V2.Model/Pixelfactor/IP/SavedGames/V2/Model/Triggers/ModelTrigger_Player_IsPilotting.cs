// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9951
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Player_IsPilotting : ModelTrigger
    {
        // ---- Fields ----
        private bool <WaitForHud>k__BackingField; // 0x11

        // ---- Methods ----

        // RVA: 0x1E5D3D4 Offset: 0x1E5D3D4
        public override TriggerType get_Type()
        {
            return 0x32c8;
        }

        // RVA: 0x1E5D3DC Offset: 0x1E5D3DC
        public bool get_WaitForHud()
        {
            return this.<WaitForHud>k__BackingField;
        }

        // RVA: 0x1E5D3E4 Offset: 0x1E5D3E4
        public void set_WaitForHud(bool value)
        {
            this.<WaitForHud>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5D3F0 Offset: 0x1E5D3F0
        public void .ctor()
        {
            this.<WaitForHud>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
