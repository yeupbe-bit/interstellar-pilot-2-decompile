// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9899
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelNpcPilotSettings
    {
        // ---- Fields ----
        private float <RestrictedWeaponPreference>k__BackingField; // 0x10
        private float <CombatEfficiency>k__BackingField; // 0x14
        private bool <CheatAmmo>k__BackingField; // 0x18
        private bool <AllowDitchShip>k__BackingField; // 0x19

        // ---- Methods ----

        // RVA: 0x1E5B688 Offset: 0x1E5B688
        public float get_RestrictedWeaponPreference()
        {
            return this;
        }

        // RVA: 0x1E5B690 Offset: 0x1E5B690
        public void set_RestrictedWeaponPreference(float value)
        {
            this.<RestrictedWeaponPreference>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B698 Offset: 0x1E5B698
        public float get_CombatEfficiency()
        {
            return this;
        }

        // RVA: 0x1E5B6A0 Offset: 0x1E5B6A0
        public void set_CombatEfficiency(float value)
        {
            this.<CombatEfficiency>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B6A8 Offset: 0x1E5B6A8
        public bool get_CheatAmmo()
        {
            return this.<CheatAmmo>k__BackingField;
        }

        // RVA: 0x1E5B6B0 Offset: 0x1E5B6B0
        public void set_CheatAmmo(bool value)
        {
            this.<CheatAmmo>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B6BC Offset: 0x1E5B6BC
        public bool get_AllowDitchShip()
        {
            return this.<AllowDitchShip>k__BackingField;
        }

        // RVA: 0x1E5B6C4 Offset: 0x1E5B6C4
        public void set_AllowDitchShip(bool value)
        {
            this.<AllowDitchShip>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B6D0 Offset: 0x1E5B6D0
        public void .ctor()
        {
            this.<AllowDitchShip>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
