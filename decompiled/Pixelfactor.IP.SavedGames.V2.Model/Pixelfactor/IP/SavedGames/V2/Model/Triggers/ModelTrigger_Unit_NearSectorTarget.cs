// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9961
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTrigger_Unit_NearSectorTarget : ModelTrigger
    {
        // ---- Fields ----
        private float <Distance>k__BackingField; // 0x14
        private ModelUnit <TargetUnit>k__BackingField; // 0x18
        private ModelSectorTarget <SectorTarget>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5D614 Offset: 0x1E5D614
        public override TriggerType get_Type()
        {
            return 0x84d0;
        }

        // RVA: 0x1E5D61C Offset: 0x1E5D61C
        public float get_Distance()
        {
            return this;
        }

        // RVA: 0x1E5D624 Offset: 0x1E5D624
        public void set_Distance(float value)
        {
            this.<Distance>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D62C Offset: 0x1E5D62C
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5D634 Offset: 0x1E5D634
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5D63C Offset: 0x1E5D63C
        public ModelSectorTarget get_SectorTarget()
        {
            return this.<SectorTarget>k__BackingField;
        }

        // RVA: 0x1E5D644 Offset: 0x1E5D644
        public void set_SectorTarget(ModelSectorTarget value)
        {
            this.<SectorTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5D64C Offset: 0x1E5D64C
        public void .ctor()
        {
            this.<Distance>k__BackingField = 0x43480000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
