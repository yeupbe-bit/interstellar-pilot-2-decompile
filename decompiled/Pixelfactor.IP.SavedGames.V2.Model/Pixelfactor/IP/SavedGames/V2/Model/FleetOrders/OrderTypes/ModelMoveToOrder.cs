// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
// TypeDefIndex: 10002
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes
{
    public class ModelMoveToOrder : ModelFleetOrder
    {
        // ---- Fields ----
        private bool <CompleteOnReachTarget>k__BackingField; // 0x39
        private float <ArrivalThreshold>k__BackingField; // 0x3C
        private bool <MatchTargetOrientation>k__BackingField; // 0x40
        private ModelSectorTarget <Target>k__BackingField; // 0x48
        private Nullable<Vec3> <PreferredRelativeVectorFromTarget>k__BackingField; // 0x50

        // ---- Methods ----

        // RVA: 0x1E5F664 Offset: 0x1E5F664
        public bool get_CompleteOnReachTarget()
        {
            return this.<CompleteOnReachTarget>k__BackingField;
        }

        // RVA: 0x1E5F66C Offset: 0x1E5F66C
        public void set_CompleteOnReachTarget(bool value)
        {
            this.<CompleteOnReachTarget>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F678 Offset: 0x1E5F678
        public float get_ArrivalThreshold()
        {
            return this;
        }

        // RVA: 0x1E5F680 Offset: 0x1E5F680
        public void set_ArrivalThreshold(float value)
        {
            this.<ArrivalThreshold>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5F688 Offset: 0x1E5F688
        public bool get_MatchTargetOrientation()
        {
            return this.<MatchTargetOrientation>k__BackingField;
        }

        // RVA: 0x1E5F690 Offset: 0x1E5F690
        public void set_MatchTargetOrientation(bool value)
        {
            this.<MatchTargetOrientation>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5F69C Offset: 0x1E5F69C
        public ModelSectorTarget get_Target()
        {
            return this.<Target>k__BackingField;
        }

        // RVA: 0x1E5F6A4 Offset: 0x1E5F6A4
        public void set_Target(ModelSectorTarget value)
        {
            this.<Target>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5F6AC Offset: 0x1E5F6AC
        public Nullable<Vec3> get_PreferredRelativeVectorFromTarget()
        {
            return this.<PreferredRelativeVectorFromTarget>k__BackingField;
        }

        // RVA: 0x1E5F6B8 Offset: 0x1E5F6B8
        public void set_PreferredRelativeVectorFromTarget(Nullable<Vec3> value)
        {
            this.<PreferredRelativeVectorFromTarget>k__BackingField = value;
            MEM64(this + 0x58) = x2;
            return;
        }

        // RVA: 0x1E5F6C0 Offset: 0x1E5F6C0
        public override FleetOrderType get_OrderType()
        {
            return 13;
        }

        // RVA: 0x1E5EEEC Offset: 0x1E5EEEC
        public void .ctor()
        {
            MEM32(this + 0x10) = -1;
            MEM8(this + 0x38) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
