// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1673
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class TeamColourSettings : MonoBehaviour
    {
        // ---- Fields ----
        public Color DefaultTeamColour; // 0x18
        public Color[] EmpireColors; // 0x28
        public Color[] BanditColors; // 0x30
        public Color[] GenericColors; // 0x38

        // ---- Methods ----

        // RVA: 0x202633C Offset: 0x202633C
        public void .ctor()
        {
            this.DefaultTeamColour = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
