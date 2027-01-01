// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 43
// ============================================================================
namespace Pixelfactor.IP
{
    public class ShieldHitInfo : MonoBehaviour
    {
        // ---- Fields ----
        public Quaternion LocalRotation; // 0x18
        public Vector3 LocalTranslation; // 0x28
        public float StartExpiryTime; // 0x34
        public float StartTime; // 0x38
        public Unit TargetUnit; // 0x40
        public MeshRenderer Renderer; // 0x48
        public float MaxScale; // 0x50

        // ---- Methods ----

        // RVA: 0x1D6CF2C Offset: 0x1D6CF2C
        public void SetShieldHitOrientation(Vector3 damageSourceWorldPosition)
        {
            if ((*(0x3B09CDA) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = damageSourceWorldPosition;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D6CF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CDA) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D6CF74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_1D6CF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetUnit;
            L_1D6CF88:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6CFDC;
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_1D6CFF0;
            }
            t2 = UnityEngine.Component.get_transform(this.TargetUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6CFF0;
            }
            UnityEngine.Transform.InverseTransformPoint(t2, 0);
            this.LocalTranslation = f0;
            MEM64(this + 0x30) = f1;
            MEM32(this + 0x30) = f2;
            UnityEngine.Quaternion.LookRotation(0);
            this.LocalRotation = f0;
            MEM64(this + 0x20) = f1;
            MEM64(this + 0x20) = f2;
            this.LocalTranslation = f3;
            L_1D6CFDC:
            return;
            L_1D6CFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6CFF4 Offset: 0x1D6CFF4
        public void .ctor()
        {
            if (*(0x3B06670) != 0) {
                x19 = this;
                goto L_1D6D020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1D6D020:
            this.LocalRotation = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            if (*(0x3B0666F) != 0) goto L_1D6D058;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D6D058:
            this.LocalTranslation = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x30) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
