// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 48
// ============================================================================
namespace Pixelfactor.IP
{
    public class SineRotator : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject Target; // 0x18
        public Vector3 MinRotation; // 0x20
        public Vector3 MaxRotation; // 0x2C
        public float Speed; // 0x38
        public bool UseRealTime; // 0x3C

        // ---- Methods ----

        // RVA: 0x1D6E3C8 Offset: 0x1D6E3C8
        private void Update()
        {
            if ((*(0x3B09CEA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D6E408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CEA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D6E408:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_1D6E41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Target;
            L_1D6E41C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6E440;
            if (this.UseRealTime == 0) goto L_1D6E458;
            t2 = RealTime.get_time();
            f0 = t2;
            goto L_1D6E460;
            L_1D6E440:
            return;
            L_1D6E458:
            t3 = UnityEngine.Time.get_time();
            f0 = t3;
            L_1D6E460:
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_1D6E514;
            }
            t4 = UnityEngine.GameObject.get_transform(this.Target);
            t5 = sinf((f0 * this.Speed));
            t6 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t4 == 0) {
                x0 = t6;
                goto L_1D6E514;
            }
            UnityEngine.Transform.set_localRotation(t4, 0); // tail call
            return;
            L_1D6E514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E518 Offset: 0x1D6E518
        public void Reset()
        {
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_1D6E584;
            }
            t1 = UnityEngine.GameObject.get_transform(this.Target);
            if (*(0x3B06670) != 0) {
                x0 = t1;
                x19 = t1;
                goto L_1D6E554;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x19 = t1;
            L_1D6E554:
            if (x19 == 0) goto L_1D6E584;
            UnityEngine.Transform.set_localRotation(x19, 0); // tail call
            return;
            L_1D6E584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E588 Offset: 0x1D6E588
        public void .ctor()
        {
            MEM64(this + 0x30) = 0x41200000;
            this.Speed = 0x3f000000;
            this.MinRotation = *(0x2B417D0);
            this.UseRealTime = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
