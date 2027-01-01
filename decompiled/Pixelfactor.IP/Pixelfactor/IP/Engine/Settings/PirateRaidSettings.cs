// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1669
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class PirateRaidSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float MinScoreBeforeAttack; // 0x18
        public float RaidOpinionFactor; // 0x1C
        public float RaidCargoValueFactor; // 0x20
        public float MinTimeBeforeRescan; // 0x24
        public float MaxTimeBeforeRescan; // 0x28
        public float MinRaidableCargoValue; // 0x2C
        public float BestRaidableCargoValueReference; // 0x30
        public float BestRaidableCargoValueReferenceStation; // 0x34
        public float ChanceOfConsideringRaid; // 0x38
        public float ScoreFudge; // 0x3C
        public float RandomScoreFudge; // 0x40

        // ---- Methods ----

        // RVA: 0x202624C Offset: 0x202624C
        public void .ctor()
        {
            this.RaidOpinionFactor = *(0x2B43C90);
            this.MinRaidableCargoValue = *(0x2B43CA0);
            this.ScoreFudge = 0xbdcc;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
