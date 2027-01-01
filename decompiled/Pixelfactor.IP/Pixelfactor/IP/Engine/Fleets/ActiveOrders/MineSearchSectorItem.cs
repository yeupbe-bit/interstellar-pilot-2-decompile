// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1867
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public struct MineSearchSectorItem
    {
        // ---- Fields ----
        private Sector <Sector>k__BackingField; // 0x0
        private float <DistanceToThisSector>k__BackingField; // 0x8
        private int <JumpDistanceToThisSector>k__BackingField; // 0xC
        private Vector3 <EntrySectorPosition>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x208EE00 Offset: 0x208EE00
        public Sector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x208EE08 Offset: 0x208EE08
        public void set_Sector(Sector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x208EE10 Offset: 0x208EE10
        public float get_DistanceToThisSector()
        {
            return this;
        }

        // RVA: 0x208EE18 Offset: 0x208EE18
        public void set_DistanceToThisSector(float value)
        {
            this.<DistanceToThisSector>k__BackingField = f0;
            return;
        }

        // RVA: 0x208EE20 Offset: 0x208EE20
        public int get_JumpDistanceToThisSector()
        {
            return this.<JumpDistanceToThisSector>k__BackingField;
        }

        // RVA: 0x208EE28 Offset: 0x208EE28
        public void set_JumpDistanceToThisSector(int value)
        {
            this.<JumpDistanceToThisSector>k__BackingField = value;
            return;
        }

        // RVA: 0x208EE30 Offset: 0x208EE30
        public Vector3 get_EntrySectorPosition()
        {
            return this;
        }

        // RVA: 0x208EE3C Offset: 0x208EE3C
        public void set_EntrySectorPosition(Vector3 value)
        {
            this.<EntrySectorPosition>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x208EE48 Offset: 0x208EE48
        public void .ctor(Sector sector, float distanceToThisSector, Vector3 entrySectorPosition, int jumpDistanceToThisSector)
        {
            this.<Sector>k__BackingField = sector;
            this.<DistanceToThisSector>k__BackingField = 0;
            this.<EntrySectorPosition>k__BackingField = 0;
            MEM64(this + 0x18) = 0;
            IL2CPP_WRITE_BARRIER(this, sector);
            this.<DistanceToThisSector>k__BackingField = f0;
            this.<EntrySectorPosition>k__BackingField = f1;
            MEM64(this + 0x18) = f2;
            MEM32(this + 0x18) = f3;
            return;
        }
    }
}
