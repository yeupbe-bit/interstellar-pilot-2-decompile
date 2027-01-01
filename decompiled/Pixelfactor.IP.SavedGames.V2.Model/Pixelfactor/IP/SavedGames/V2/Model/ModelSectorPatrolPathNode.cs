// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9914
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelSectorPatrolPathNode
    {
        // ---- Fields ----
        private Vec3 <SectorPosition>k__BackingField; // 0x10
        private int <Order>k__BackingField; // 0x1C

        // ---- Methods ----

        // RVA: 0x1E5C190 Offset: 0x1E5C190
        public Vec3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5C19C Offset: 0x1E5C19C
        public void set_SectorPosition(Vec3 value)
        {
            this.<SectorPosition>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1E5C1A8 Offset: 0x1E5C1A8
        public int get_Order()
        {
            return this.<Order>k__BackingField;
        }

        // RVA: 0x1E5C1B0 Offset: 0x1E5C1B0
        public void set_Order(int value)
        {
            this.<Order>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5C1B8 Offset: 0x1E5C1B8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
