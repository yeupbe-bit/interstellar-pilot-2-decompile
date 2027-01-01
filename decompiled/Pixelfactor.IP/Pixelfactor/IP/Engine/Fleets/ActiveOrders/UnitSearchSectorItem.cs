// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1876
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public struct UnitSearchSectorItem
    {
        // ---- Fields ----
        private Sector <Sector>k__BackingField; // 0x0
        private float <DistanceToThisSector>k__BackingField; // 0x8
        private Vector3 <EntrySectorPosition>k__BackingField; // 0xC
        private int <JumpDistanceToThisSector>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x2090E88 Offset: 0x2090E88
        public Sector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x2090E90 Offset: 0x2090E90
        public void set_Sector(Sector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
        }

        // RVA: 0x2090E98 Offset: 0x2090E98
        public float get_DistanceToThisSector()
        {
            return this;
        }

        // RVA: 0x2090EA0 Offset: 0x2090EA0
        public void set_DistanceToThisSector(float value)
        {
            this.<DistanceToThisSector>k__BackingField = f0;
            return;
        }

        // RVA: 0x2090EA8 Offset: 0x2090EA8
        public Vector3 get_EntrySectorPosition()
        {
            return this;
        }

        // RVA: 0x2090EB4 Offset: 0x2090EB4
        public void set_EntrySectorPosition(Vector3 value)
        {
            this.<EntrySectorPosition>k__BackingField = f0;
            MEM64(this + 0x14) = f1;
            MEM32(this + 0x14) = f2;
            return;
        }

        // RVA: 0x2090EC0 Offset: 0x2090EC0
        public int get_JumpDistanceToThisSector()
        {
            return this.<JumpDistanceToThisSector>k__BackingField;
        }

        // RVA: 0x2090EC8 Offset: 0x2090EC8
        public void set_JumpDistanceToThisSector(int value)
        {
            this.<JumpDistanceToThisSector>k__BackingField = value;
            return;
        }

        // RVA: 0x20903F8 Offset: 0x20903F8
        public void .ctor(Sector sector, float distanceToThisSector, Vector3 entrySectorPosition, int jumpDistanceToThisSector)
        {
            this.<Sector>k__BackingField = sector;
            this.<DistanceToThisSector>k__BackingField = 0;
            MEM64(this + 0x10) = 0;
            this.<JumpDistanceToThisSector>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER(this, sector);
            this.<DistanceToThisSector>k__BackingField = f0;
            MEM64(this + 0x10) = f1;
            MEM64(this + 0x10) = f2;
            this.<JumpDistanceToThisSector>k__BackingField = f3;
            this.<JumpDistanceToThisSector>k__BackingField = distanceToThisSector;
            return;
        }
    }
}
