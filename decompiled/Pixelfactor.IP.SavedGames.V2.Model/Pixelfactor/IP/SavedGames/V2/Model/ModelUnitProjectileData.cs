// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9925
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitProjectileData
    {
        // ---- Fields ----
        private ModelUnit <SourceUnit>k__BackingField; // 0x10
        private ModelUnit <TargetUnit>k__BackingField; // 0x18
        private double <FireTime>k__BackingField; // 0x20
        private float <RemainingMovement>k__BackingField; // 0x28
        private ModelDamageType <DamageType>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5C7D0 Offset: 0x1E5C7D0
        public ModelUnit get_SourceUnit()
        {
            return this.<SourceUnit>k__BackingField;
        }

        // RVA: 0x1E5C7D8 Offset: 0x1E5C7D8
        public void set_SourceUnit(ModelUnit value)
        {
            this.<SourceUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5C7E0 Offset: 0x1E5C7E0
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5C7E8 Offset: 0x1E5C7E8
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5C7F0 Offset: 0x1E5C7F0
        public double get_FireTime()
        {
            return this;
        }

        // RVA: 0x1E5C7F8 Offset: 0x1E5C7F8
        public void set_FireTime(double value)
        {
            this.<FireTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C800 Offset: 0x1E5C800
        public float get_RemainingMovement()
        {
            return this;
        }

        // RVA: 0x1E5C808 Offset: 0x1E5C808
        public void set_RemainingMovement(float value)
        {
            this.<RemainingMovement>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C810 Offset: 0x1E5C810
        public ModelDamageType get_DamageType()
        {
            return this.<DamageType>k__BackingField;
        }

        // RVA: 0x1E5C818 Offset: 0x1E5C818
        public void set_DamageType(ModelDamageType value)
        {
            this.<DamageType>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5C820 Offset: 0x1E5C820
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
