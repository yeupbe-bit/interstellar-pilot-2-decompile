// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1335
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class NpcPilotSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float CombatEfficiency; // 0x18
        public float RestrictedWeaponPreference; // 0x1C
        public float UseCloakPreference; // 0x20
        public bool UsesCloak; // 0x24
        public bool AICheatAmmo; // 0x25
        public bool AllowDitchShip; // 0x26

        // ---- Methods ----

        // RVA: 0x1FBAFC4 Offset: 0x1FBAFC4
        public void .ctor()
        {
            this.CombatEfficiency = f0;
            this.UseCloakPreference = 0x3e4c;
            this.UsesCloak = 1;
            this.AllowDitchShip = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
