// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.WorldBuilding.PersonUtils
// TypeDefIndex: 70
// ============================================================================
namespace Pixelfactor.IP.WorldBuilding.PersonUtils
{
    public class PersonBountySeedItem
    {
        // ---- Fields ----
        public Faction FactionPlacingBounty; // 0x10
        public int Bounty; // 0x18
        public Faction BountyBoardFaction; // 0x20
        public float ProbabilityOfUpdatingLastKnownPosition; // 0x28

        // ---- Methods ----

        // RVA: 0x1D7551C Offset: 0x1D7551C
        public void .ctor()
        {
            this.ProbabilityOfUpdatingLastKnownPosition = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
