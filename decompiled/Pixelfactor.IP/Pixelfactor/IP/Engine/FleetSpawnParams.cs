// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1299
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FleetSpawnParams
    {
        // ---- Fields ----
        public Faction Faction; // 0x10
        public Fleet FleetPrefab; // 0x18
        public Unit HomeBase; // 0x20
        public Sector HomeSector; // 0x28
        public string ShipDesignation; // 0x30
        public List<FleetSpawnShipParams> Ships; // 0x38
        public Unit TargetDock; // 0x40
        public Vector3 TargetSectorPosition; // 0x48
        public Sector TargetSector; // 0x58

        // ---- Methods ----

        // RVA: 0x1FA68F8 Offset: 0x1FA68F8
        public void .ctor()
        {
            if ((*(0x3B0B145) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FleetSpawnShipParams>));
                goto L_1FA6938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetSpawnShipParams>));
            *(0x3B0B145) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FleetSpawnShipParams>));
            L_1FA6938:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA69BC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Ships = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (*(0x3B0666F) != 0) goto L_1FA6988;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FA6988:
            this.TargetSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x50) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            System.Object.ctor(this); // tail call
            return;
            L_1FA69BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
