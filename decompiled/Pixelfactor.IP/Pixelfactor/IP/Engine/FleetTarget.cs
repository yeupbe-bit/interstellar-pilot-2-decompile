// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1302
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FleetTarget
    {
        // ---- Fields ----
        public Vector3 Position; // 0x10
        public Quaternion TargetRotation; // 0x1C

        // ---- Methods ----

        // RVA: 0x1FA6D08 Offset: 0x1FA6D08
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1FA6D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FA6D34:
            this.Position = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x18) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (*(0x3B06670) != 0) goto L_1FA6D74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1FA6D74:
            this.TargetRotation = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
