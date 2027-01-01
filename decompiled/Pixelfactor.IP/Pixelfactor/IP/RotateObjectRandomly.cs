// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 39
// ============================================================================
namespace Pixelfactor.IP
{
    public class RotateObjectRandomly : RotateObject
    {
        // ---- Fields ----
        public Vector3 AxisMultipliers; // 0x28
        public float MaxRotationRate; // 0x34
        public float MinRotationRate; // 0x38

        // ---- Methods ----

        // RVA: 0x1D6BB88 Offset: 0x1D6BB88
        private void Start()
        {
            t1 = UnityEngine.Random.Range(0, x1);
            t2 = UnityEngine.Random.Range(0, x1);
            t3 = UnityEngine.Random.Range(0, x1);
            MEM64(this + 0x1C) = (t1 * this.AxisMultipliers);
            MEM64(this + 0x24) = (t2 * MEM32(this + 0x2C));
            MEM32(this + 0x24) = (t3 * MEM32(this + 0x30));
            return;
        }

        // RVA: 0x1D6BBFC Offset: 0x1D6BBFC
        public void .ctor()
        {
            if (*(0x3B07B17) != 0) {
                x19 = this;
                goto L_1D6BC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            L_1D6BC28:
            MEM32(this + 0x18) = 1;
            MEM64(this + 0x1C) = *(0x2B41768);
            this.AxisMultipliers = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC);
            MEM32(this + 0x30) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14);
            this.MaxRotationRate = 0x41200000;
            MEM32(this + 0x24) = 0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
