// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1490
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool SeedNonBanditFactions; // 0x18
        public bool SeedBanditFactions; // 0x19
        public bool SeedFreelancers; // 0x1A
        public float BanditPower01; // 0x1C
        public float NonBanditPower01; // 0x20
        public bool SuperchargedBanditsEnabled; // 0x24

        // ---- Methods ----

        // RVA: 0x1FFB3B4 Offset: 0x1FFB3B4
        public float GetBanditCreditsPower(float defaultPower)
        {
            return this;
        }

        // RVA: 0x1FFB380 Offset: 0x1FFB380
        public float GetNonBanditCreditsPower(float defaultPower)
        {
            return this;
        }

        // RVA: 0x1FFB6F8 Offset: 0x1FFB6F8
        public void .ctor()
        {
            this.SeedNonBanditFactions = 0x101;
            this.SeedFreelancers = 1;
            this.BanditPower01 = f0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
