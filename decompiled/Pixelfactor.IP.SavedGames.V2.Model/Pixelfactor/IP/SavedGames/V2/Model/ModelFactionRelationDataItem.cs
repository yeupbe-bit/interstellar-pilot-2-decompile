// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9886
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionRelationDataItem
    {
        // ---- Fields ----
        private ModelFaction <OtherFaction>k__BackingField; // 0x10
        private bool <PermanentPeace>k__BackingField; // 0x18
        private bool <RestrictHostilityTimeout>k__BackingField; // 0x19
        private Neutrality <Neutrality>k__BackingField; // 0x1C
        private double <HostilityEndTime>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5A944 Offset: 0x1E5A944
        public ModelFaction get_OtherFaction()
        {
            return this.<OtherFaction>k__BackingField;
        }

        // RVA: 0x1E5A94C Offset: 0x1E5A94C
        public void set_OtherFaction(ModelFaction value)
        {
            this.<OtherFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5A954 Offset: 0x1E5A954
        public bool get_PermanentPeace()
        {
            return this.<PermanentPeace>k__BackingField;
        }

        // RVA: 0x1E5A95C Offset: 0x1E5A95C
        public void set_PermanentPeace(bool value)
        {
            this.<PermanentPeace>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A968 Offset: 0x1E5A968
        public bool get_RestrictHostilityTimeout()
        {
            return this.<RestrictHostilityTimeout>k__BackingField;
        }

        // RVA: 0x1E5A970 Offset: 0x1E5A970
        public void set_RestrictHostilityTimeout(bool value)
        {
            this.<RestrictHostilityTimeout>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5A97C Offset: 0x1E5A97C
        public Neutrality get_Neutrality()
        {
            return this.<Neutrality>k__BackingField;
        }

        // RVA: 0x1E5A984 Offset: 0x1E5A984
        public void set_Neutrality(Neutrality value)
        {
            this.<Neutrality>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5A98C Offset: 0x1E5A98C
        public double get_HostilityEndTime()
        {
            return this;
        }

        // RVA: 0x1E5A994 Offset: 0x1E5A994
        public void set_HostilityEndTime(double value)
        {
            this.<HostilityEndTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A99C Offset: 0x1E5A99C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
