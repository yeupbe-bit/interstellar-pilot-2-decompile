// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9892
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFleetSettings
    {
        // ---- Fields ----
        public bool AllowCombatInterception; // 0x10
        public bool AllowAttack; // 0x11
        public float Aggression; // 0x14
        public float TargetInterceptionLowerDistance; // 0x18
        public float TargetInterceptionUpperDistance; // 0x1C
        public bool PreferCloak; // 0x20
        public DockedPreference PreferToDock; // 0x24
        public int MaxJumpDistance; // 0x28
        public bool DestroyWhenNoPilots; // 0x2C
        public float FormationTightness; // 0x30
        public FleetCargoCollectionPreference CargoCollectionPreference; // 0x34
        public ModelPlayerFleetSettings PlayerFleetSettings; // 0x38

        // ---- Methods ----

        // RVA: 0x1E5AE5C Offset: 0x1E5AE5C
        public bool AreSameAs(ModelFleetSettings modelFleetSettings)
        {
            if (modelFleetSettings == 0) {
                x0 = this;
                x1 = modelFleetSettings;
                goto L_1E5AF60;
            }
            if ((((this.PlayerFleetSettings != 0 ? 1 : 0) ^ (MEM64(modelFleetSettings + 0x38) != 0 ? 1 : 0)) & 1) != 0) goto L_1E5AF3C;
            if (this.PlayerFleetSettings == 0) {
                x19 = modelFleetSettings;
                x20 = this;
                goto L_1E5AE9C;
            }
            t1 = Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.AreSameAs(this.PlayerFleetSettings, MEM64(modelFleetSettings + 0x38));
            if ((t1 & 1) == 0) goto L_1E5AF3C;
            L_1E5AE9C:
            if (this.AllowAttack != MEM8(modelFleetSettings + 0x11)) goto L_1E5AF3C;
            if (this.AllowCombatInterception != MEM8(modelFleetSettings + 0x10)) goto L_1E5AF3C;
            if (this.Aggression != MEM32(modelFleetSettings + 0x14)) goto L_1E5AF3C;
            if (this.TargetInterceptionLowerDistance != MEM32(modelFleetSettings + 0x18)) goto L_1E5AF3C;
            if (this.TargetInterceptionUpperDistance != MEM32(modelFleetSettings + 0x1C)) goto L_1E5AF3C;
            if (this.PreferCloak != MEM8(modelFleetSettings + 0x20)) goto L_1E5AF3C;
            if (this.PreferToDock != MEM32(modelFleetSettings + 0x24)) goto L_1E5AF3C;
            if (this.MaxJumpDistance != MEM32(modelFleetSettings + 0x28)) goto L_1E5AF3C;
            if (this.DestroyWhenNoPilots != MEM8(modelFleetSettings + 0x2C)) goto L_1E5AF3C;
            if (this.FormationTightness == MEM32(modelFleetSettings + 0x30)) goto L_1E5AF4C;
            L_1E5AF3C:
            x0 = 0;
            L_1E5AF40:
            return x0;
            L_1E5AF4C:
            x0 = (this.CargoCollectionPreference == MEM32(modelFleetSettings + 0x34) ? 1 : 0);
            goto L_1E5AF40;
            L_1E5AF60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E5AFFC Offset: 0x1E5AFFC
        public void .ctor()
        {
            this.AllowCombatInterception = 0x101;
            this.TargetInterceptionUpperDistance = 0x44bb;
            this.MaxJumpDistance = 0x63;
            this.Aggression = *(0x2B41EF8);
            this.FormationTightness = 0x1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
