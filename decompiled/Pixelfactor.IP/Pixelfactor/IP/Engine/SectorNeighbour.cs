// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1135
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public struct SectorNeighbour
    {
        // ---- Fields ----
        public Sector Sector; // 0x0
        public Wormhole ConnectingGate; // 0x8

        // ---- Methods ----

        // RVA: 0x1F1FFB8 Offset: 0x1F1FFB8
        public bool get_IsStableConnection()
        {
            if (this.ConnectingGate == 0) {
                x0 = this;
                goto L_1F1FFD8;
            }
            return (MEM8(this.ConnectingGate + 0x30) == 0 ? 1 : 0);
            L_1F1FFD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F24E20 Offset: 0x1F24E20
        public void .ctor(Sector scene, Wormhole gate)
        {
            this.Sector = scene;
            IL2CPP_WRITE_BARRIER(this, scene);
            this.ConnectingGate = gate;
            IL2CPP_WRITE_BARRIER((this + 0x8), gate); // tail call
            return;
        }
    }
}
