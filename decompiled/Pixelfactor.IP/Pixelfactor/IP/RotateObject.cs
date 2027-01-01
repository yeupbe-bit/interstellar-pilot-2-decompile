// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 38
// ============================================================================
namespace Pixelfactor.IP
{
    public class RotateObject : MonoBehaviour
    {
        // ---- Fields ----
        public Space RelativeSpace; // 0x18
        public Vector3 RotationRate; // 0x1C

        // ---- Methods ----

        // RVA: 0x1D6BB00 Offset: 0x1D6BB00
        public void Update()
        {
            t1 = UnityEngine.Component.get_transform(this);
            t2 = UnityEngine.Time.get_deltaTime();
            if (t1 == 0) goto L_1D6BB64;
            UnityEngine.Transform.Rotate(t1, this.RelativeSpace, 0); // tail call
            return;
            L_1D6BB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6BB68 Offset: 0x1D6BB68
        public void .ctor()
        {
            this.RelativeSpace = 1;
            this.RotationRate = *(0x2B41768);
            MEM32(this + 0x24) = 0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
