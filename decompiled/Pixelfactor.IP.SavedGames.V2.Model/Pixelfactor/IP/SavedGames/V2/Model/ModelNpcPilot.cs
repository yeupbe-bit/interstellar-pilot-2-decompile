// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9898
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelNpcPilot
    {
        // ---- Fields ----
        private ModelFleet <Fleet>k__BackingField; // 0x10
        private bool <DestroyWhenNoUnit>k__BackingField; // 0x18
        private bool <DestroyWhenNotPilotting>k__BackingField; // 0x19
        private ModelPerson <Person>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5B638 Offset: 0x1E5B638
        public ModelFleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x1E5B640 Offset: 0x1E5B640
        public void set_Fleet(ModelFleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B648 Offset: 0x1E5B648
        public bool get_DestroyWhenNoUnit()
        {
            return this.<DestroyWhenNoUnit>k__BackingField;
        }

        // RVA: 0x1E5B650 Offset: 0x1E5B650
        public void set_DestroyWhenNoUnit(bool value)
        {
            this.<DestroyWhenNoUnit>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B65C Offset: 0x1E5B65C
        public bool get_DestroyWhenNotPilotting()
        {
            return this.<DestroyWhenNotPilotting>k__BackingField;
        }

        // RVA: 0x1E5B664 Offset: 0x1E5B664
        public void set_DestroyWhenNotPilotting(bool value)
        {
            this.<DestroyWhenNotPilotting>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B670 Offset: 0x1E5B670
        public ModelPerson get_Person()
        {
            return this.<Person>k__BackingField;
        }

        // RVA: 0x1E5B678 Offset: 0x1E5B678
        public void set_Person(ModelPerson value)
        {
            this.<Person>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5B680 Offset: 0x1E5B680
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
