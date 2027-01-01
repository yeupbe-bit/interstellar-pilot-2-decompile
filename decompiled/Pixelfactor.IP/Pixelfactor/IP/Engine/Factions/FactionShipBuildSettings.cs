// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2002
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionShipBuildSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float RandomScore; // 0x18
        public float HomeSceneScore; // 0x1C
        public float SameFactionShipyardScore; // 0x20
        public float CloakShipScore; // 0x24
        public float SizeScore; // 0x28
        public float CorrectPurposeScore; // 0x2C

        // ---- Methods ----

        // RVA: 0x2102BFC Offset: 0x2102BFC
        public void .ctor()
        {
            this.RandomScore = f0;
            this.SizeScore = 0x424842c8;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
