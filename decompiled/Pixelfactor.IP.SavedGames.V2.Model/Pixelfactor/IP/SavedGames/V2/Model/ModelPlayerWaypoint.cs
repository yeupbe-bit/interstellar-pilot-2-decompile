// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9909
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerWaypoint
    {
        // ---- Fields ----
        private Vec3 <SectorPosition>k__BackingField; // 0x10
        private ModelSector <Sector>k__BackingField; // 0x20
        private ModelUnit <TargetUnit>k__BackingField; // 0x28
        private bool <HadTargetObject>k__BackingField; // 0x30

        // ---- Methods ----

        // RVA: 0x1E5BDF8 Offset: 0x1E5BDF8
        public Vec3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5BE04 Offset: 0x1E5BE04
        public void set_SectorPosition(Vec3 value)
        {
            this.<SectorPosition>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1E5BE10 Offset: 0x1E5BE10
        public ModelSector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1E5BE18 Offset: 0x1E5BE18
        public void set_Sector(ModelSector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5BE20 Offset: 0x1E5BE20
        public ModelUnit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1E5BE28 Offset: 0x1E5BE28
        public void set_TargetUnit(ModelUnit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5BE30 Offset: 0x1E5BE30
        public bool get_HadTargetObject()
        {
            return this.<HadTargetObject>k__BackingField;
        }

        // RVA: 0x1E5BE38 Offset: 0x1E5BE38
        public void set_HadTargetObject(bool value)
        {
            this.<HadTargetObject>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BE44 Offset: 0x1E5BE44
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
