// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty
// TypeDefIndex: 10078
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty
{
    public class ModelFactionBountyBoardItem
    {
        // ---- Fields ----
        private ModelPerson <TargetPerson>k__BackingField; // 0x10
        private int <Reward>k__BackingField; // 0x18
        private ModelUnit <LastKnownTargetUnit>k__BackingField; // 0x20
        private ModelSector <LastKnownTargetSector>k__BackingField; // 0x28
        private Nullable<Vec3> <LastKnownTargetPosition>k__BackingField; // 0x30
        private Nullable<double> <TimeOfLastSighting>k__BackingField; // 0x40
        private ModelFaction <SourceFaction>k__BackingField; // 0x50

        // ---- Methods ----

        // RVA: 0x1E60110 Offset: 0x1E60110
        public ModelPerson get_TargetPerson()
        {
            return this.<TargetPerson>k__BackingField;
        }

        // RVA: 0x1E60118 Offset: 0x1E60118
        public void set_TargetPerson(ModelPerson value)
        {
            this.<TargetPerson>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E60120 Offset: 0x1E60120
        public int get_Reward()
        {
            return this.<Reward>k__BackingField;
        }

        // RVA: 0x1E60128 Offset: 0x1E60128
        public void set_Reward(int value)
        {
            this.<Reward>k__BackingField = value;
            return;
        }

        // RVA: 0x1E60130 Offset: 0x1E60130
        public ModelUnit get_LastKnownTargetUnit()
        {
            return this.<LastKnownTargetUnit>k__BackingField;
        }

        // RVA: 0x1E60138 Offset: 0x1E60138
        public void set_LastKnownTargetUnit(ModelUnit value)
        {
            this.<LastKnownTargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E60140 Offset: 0x1E60140
        public ModelSector get_LastKnownTargetSector()
        {
            return this.<LastKnownTargetSector>k__BackingField;
        }

        // RVA: 0x1E60148 Offset: 0x1E60148
        public void set_LastKnownTargetSector(ModelSector value)
        {
            this.<LastKnownTargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E60150 Offset: 0x1E60150
        public Nullable<Vec3> get_LastKnownTargetPosition()
        {
            return this.<LastKnownTargetPosition>k__BackingField;
        }

        // RVA: 0x1E6015C Offset: 0x1E6015C
        public void set_LastKnownTargetPosition(Nullable<Vec3> value)
        {
            this.<LastKnownTargetPosition>k__BackingField = value;
            MEM64(this + 0x38) = x2;
            return;
        }

        // RVA: 0x1E60164 Offset: 0x1E60164
        public Nullable<double> get_TimeOfLastSighting()
        {
            return this.<TimeOfLastSighting>k__BackingField;
        }

        // RVA: 0x1E60170 Offset: 0x1E60170
        public void set_TimeOfLastSighting(Nullable<double> value)
        {
            this.<TimeOfLastSighting>k__BackingField = value;
            MEM64(this + 0x48) = x2;
            return;
        }

        // RVA: 0x1E60178 Offset: 0x1E60178
        public ModelFaction get_SourceFaction()
        {
            return this.<SourceFaction>k__BackingField;
        }

        // RVA: 0x1E60180 Offset: 0x1E60180
        public void set_SourceFaction(ModelFaction value)
        {
            this.<SourceFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E60188 Offset: 0x1E60188
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
