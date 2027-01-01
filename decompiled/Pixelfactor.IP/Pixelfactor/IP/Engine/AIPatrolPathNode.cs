// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1286
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AIPatrolPathNode : IPatrolPathNode
    {
        // ---- Fields ----
        private Vector3 sectorPosition; // 0x10
        private Sector sector; // 0x20

        // ---- Methods ----

        // RVA: 0x1F75694 Offset: 0x1F75694
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x1F7569C Offset: 0x1F7569C
        public void set_Sector(Sector value)
        {
            this.sector = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1F756A4 Offset: 0x1F756A4
        public Vector3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x1F756B0 Offset: 0x1F756B0
        public void set_SectorPosition(Vector3 value)
        {
            this.sectorPosition = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1F756BC Offset: 0x1F756BC
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1F756E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F756E8:
            this.sectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x18) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
