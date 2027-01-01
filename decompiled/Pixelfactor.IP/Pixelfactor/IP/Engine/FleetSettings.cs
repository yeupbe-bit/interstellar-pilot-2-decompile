// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1294
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FleetSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool NotifyWhenOrderComplete; // 0x18
        public bool NotifyWhenScannedHostile; // 0x19
        public bool NotifyWhenAbandonedUnitFound; // 0x1A
        public bool NotifyWhenAbandonedCargoFound; // 0x1B
        public bool AllowCombatInterception; // 0x1C
        public bool AllowAttack; // 0x1D
        public bool AllowCombatCloak; // 0x1E
        public float Aggression; // 0x20
        public const float DefaultTargetInterceptionLowerDistance = 2000;
        public const float DefaultTargetInterceptionUpperDistance = 3500;
        public float TargetInterceptionLowerDistance; // 0x24
        public float TargetInterceptionUpperDistance; // 0x28
        public bool PreferCloak; // 0x2C
        public DockedPreference PreferToDock; // 0x30
        public int MaxJumpDistance; // 0x34
        public bool DestroyWhenNoPilots; // 0x38
        public float FormationTightness; // 0x3C
        public FleetCargoCollectionPreference CargoCollectionPreference; // 0x40

        // ---- Methods ----

        // RVA: 0x1FA4AA8 Offset: 0x1FA4AA8
        public void .ctor()
        {
            this.AllowCombatInterception = 0x101;
            this.TargetInterceptionUpperDistance = 0x455a;
            this.MaxJumpDistance = 0x63;
            this.AllowCombatCloak = 1;
            this.DestroyWhenNoPilots = 1;
            this.Aggression = *(0x2B42DA0);
            this.FormationTightness = 0x1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
