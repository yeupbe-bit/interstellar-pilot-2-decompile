// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9928
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitWormholeData
    {
        // ---- Fields ----
        private ModelUnit <TargetWormholeUnit>k__BackingField; // 0x10
        private bool <IsUnstable>k__BackingField; // 0x18
        private double <UnstableNextChangeTargetTime>k__BackingField; // 0x20
        private Vec3 <UnstableTargetPosition>k__BackingField; // 0x28
        private Vec3 <UnstableTargetRotation>k__BackingField; // 0x34
        private ModelSector <UnstableTargetSector>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5C8E8 Offset: 0x1E5C8E8
        public ModelUnit get_TargetWormholeUnit()
        {
            return this.<TargetWormholeUnit>k__BackingField;
        }

        // RVA: 0x1E5C8F0 Offset: 0x1E5C8F0
        public void set_TargetWormholeUnit(ModelUnit value)
        {
            this.<TargetWormholeUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5C8F8 Offset: 0x1E5C8F8
        public bool get_IsUnstable()
        {
            return this.<IsUnstable>k__BackingField;
        }

        // RVA: 0x1E5C900 Offset: 0x1E5C900
        public void set_IsUnstable(bool value)
        {
            this.<IsUnstable>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5C90C Offset: 0x1E5C90C
        public double get_UnstableNextChangeTargetTime()
        {
            return this;
        }

        // RVA: 0x1E5C914 Offset: 0x1E5C914
        public void set_UnstableNextChangeTargetTime(double value)
        {
            this.<UnstableNextChangeTargetTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C91C Offset: 0x1E5C91C
        public Vec3 get_UnstableTargetPosition()
        {
            return this;
        }

        // RVA: 0x1E5C928 Offset: 0x1E5C928
        public void set_UnstableTargetPosition(Vec3 value)
        {
            this.<UnstableTargetPosition>k__BackingField = f0;
            MEM64(this + 0x30) = f1;
            MEM32(this + 0x30) = f2;
            return;
        }

        // RVA: 0x1E5C934 Offset: 0x1E5C934
        public Vec3 get_UnstableTargetRotation()
        {
            return this;
        }

        // RVA: 0x1E5C940 Offset: 0x1E5C940
        public void set_UnstableTargetRotation(Vec3 value)
        {
            this.<UnstableTargetRotation>k__BackingField = f0;
            MEM64(this + 0x3C) = f1;
            MEM32(this + 0x3C) = f2;
            return;
        }

        // RVA: 0x1E5C94C Offset: 0x1E5C94C
        public ModelSector get_UnstableTargetSector()
        {
            return this.<UnstableTargetSector>k__BackingField;
        }

        // RVA: 0x1E5C954 Offset: 0x1E5C954
        public void set_UnstableTargetSector(ModelSector value)
        {
            this.<UnstableTargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5C95C Offset: 0x1E5C95C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
