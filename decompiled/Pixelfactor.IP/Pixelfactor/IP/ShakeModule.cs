// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 42
// ============================================================================
namespace Pixelfactor.IP
{
    public class ShakeModule : MonoBehaviour
    {
        // ---- Fields ----
        private float currentMagnitude; // 0x18
        public Vector3 CurrentOffset; // 0x1C
        private Vector3 desiredOffset; // 0x28
        public float MaxMagnitude; // 0x34
        public float MaxMoveRate; // 0x38
        public float MaxShakeTime; // 0x3C
        public float MinMoveRate; // 0x40
        public float MinShakeTime; // 0x44
        private float moveRate; // 0x48
        private float nextShakeTime; // 0x4C
        private float shakeEndTime; // 0x50
        private float shakeStartTime; // 0x54

        // ---- Methods ----

        // RVA: 0x1D6CC38 Offset: 0x1D6CC38
        public void Update()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.shakeEndTime) {
                x19 = this;
                goto L_1D6CCC8;
            }
            if (*(0x3B0666F) != 0) goto L_1D6CC84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D6CC84:
            this.CurrentOffset = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x24) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.Behaviour.set_enabled(this, 0); // tail call
            return;
            L_1D6CCC8:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextShakeTime) goto L_1D6CDDC;
            t3 = UnityEngine.Time.get_time();
            t4 = UnityEngine.Time.get_time();
            t5 = UnityEngine.Random.Range(0, x1);
            this.nextShakeTime = (t4 + t5);
            UnityEngine.Random.get_rotation();
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = (this.currentMagnitude * ((t3 - this.shakeEndTime) / (this.shakeEndTime - this.shakeStartTime)));
                f8 = f0;
                f9 = f1;
                goto L_1D6CD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            f12 = (this.currentMagnitude * ((t3 - this.shakeEndTime) / (this.shakeEndTime - this.shakeStartTime)));
            f8 = f0;
            f9 = f1;
            L_1D6CD5C:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            t6 = UnityEngine.Random.get_value();
            this.desiredOffset = (f0 * t6);
            MEM64(this + 0x30) = (f1 * t6);
            MEM32(this + 0x30) = (f2 * t6);
            t7 = UnityEngine.Random.Range(0, x1);
            this.moveRate = t7;
            f8 = t7;
            goto L_1D6CDE0;
            L_1D6CDDC:
            f8 = this.moveRate;
            L_1D6CDE0:
            t8 = UnityEngine.Time.get_deltaTime();
            this.CurrentOffset = (this.CurrentOffset + ((this.desiredOffset - this.CurrentOffset) * ((f8 * t8) >= 0 ? min((f8 * t8), ?) : 0)));
            MEM32(this + 0x24) = (MEM32(this + 0x24) + ((MEM32(this + 0x30) - MEM32(this + 0x24)) * ((f8 * t8) >= 0 ? min((f8 * t8), ?) : 0)));
            return;
        }

        // RVA: 0x1D6CE48 Offset: 0x1D6CE48
        public void StartShake(float duration, float magnitude)
        {
            this.currentMagnitude = (f1 >= 0 ? (this.MaxMagnitude < 0 ? this.MaxMagnitude : f1) : 0);
            UnityEngine.Behaviour.set_enabled(this, 1);
            t1 = UnityEngine.Time.get_time();
            this.shakeEndTime = (t1 + f0);
            MEM64(this + 0x58) = t1;
            return;
        }

        // RVA: 0x1D6CE9C Offset: 0x1D6CE9C
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1D6CEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D6CEC8:
            this.CurrentOffset = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x24) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.MaxMagnitude = *(0x2B417B0);
            this.desiredOffset = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x30) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.MinShakeTime = 0x3f80;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
