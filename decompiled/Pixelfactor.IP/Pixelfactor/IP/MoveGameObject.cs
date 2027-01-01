// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 30
// ============================================================================
namespace Pixelfactor.IP
{
    public class MoveGameObject : MonoBehaviour
    {
        // ---- Fields ----
        public bool DisableOnReachTarget; // 0x18
        public float MoveSpeed; // 0x1C
        public bool SnapOnDisable; // 0x20
        public GameObject TargetObject; // 0x28
        public Vector3 TargetPosition; // 0x30
        public bool UseRealTime; // 0x3C

        // ---- Methods ----

        // RVA: 0x1D6B2A4 Offset: 0x1D6B2A4
        public void Update()
        {
            Pixelfactor.IP.MoveGameObject.UpdateTargetPosition(this);
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6B4BC;
            }
            UnityEngine.Transform.get_position(t1);
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f11 = this.TargetPosition;
                f12 = MEM32(this + 0x34);
                f14 = MEM32(this + 0x38);
                f8 = f0;
                f9 = f1;
                x19 = this;
                goto L_1D6B310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f11 = this.TargetPosition;
            f12 = MEM32(this + 0x34);
            f14 = MEM32(this + 0x38);
            f8 = f0;
            f9 = f1;
            L_1D6B310:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f14 - f10);
                f12 = (f12 - f9);
                f13 = (f11 - f8);
                x0 = typeof(System.Math);
                x20 = &slot(typeof(System.Math));
                goto L_1D6B334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f14 - f10);
            f12 = (f12 - f9);
            f13 = (f11 - f8);
            x20 = &slot(typeof(System.Math));
            L_1D6B334:
            if (sqrt(((f11 * f11) + ((f13 * f13) + (f12 * f12)))) <= 0) goto L_1D6B42C;
            if (this.UseRealTime == 0) {
                f15 = sqrt(((f11 * f11) + ((f13 * f13) + (f12 * f12))));
                goto L_1D6B364;
            }
            t2 = RealTime.get_deltaTime();
            f0 = t2;
            f15 = sqrt(((f11 * f11) + ((f13 * f13) + (f12 * f12))));
            goto L_1D6B36C;
            L_1D6B364:
            t3 = UnityEngine.Time.get_deltaTime();
            f0 = t3;
            L_1D6B36C:
            if ((f0 * this.MoveSpeed) >= 0) goto L_1D6B3F4;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D6B4BC;
            }
            UnityEngine.Transform.get_position(t4);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f14 = (f0 * this.MoveSpeed);
                f8 = f0;
                f9 = f1;
                x19 = t4;
                goto L_1D6B3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f14 = (f0 * this.MoveSpeed);
            f8 = f0;
            f9 = f1;
            x19 = t4;
            L_1D6B3C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D6B3D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D6B3D4:
            if (f15 <= *(0x2ADDC54)) goto L_1D6B448;
            f0 = (f13 / f15);
            f1 = (f12 / f15);
            f2 = (f11 / f15);
            goto L_1D6B480;
            L_1D6B3F4:
            Pixelfactor.IP.MoveGameObject.SnapToTarget(x19);
            if (MEM8(x19 + 0x18) == 0) goto L_1D6B42C;
            UnityEngine.Behaviour.set_enabled(x19, 0); // tail call
            return;
            L_1D6B42C:
            return;
            L_1D6B448:
            if (*(0x3B0666F) != 0) goto L_1D6B468;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D6B468:
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1D6B480:
            UnityEngine.Transform.set_position(x19, 0); // tail call
            return;
            L_1D6B4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6B57C Offset: 0x1D6B57C
        private void OnDisable()
        {
            if (this.SnapOnDisable == 0) goto L_1D6B59C;
            Pixelfactor.IP.MoveGameObject.UpdateTargetPosition(this);
            Pixelfactor.IP.MoveGameObject.SnapToTarget(this); // tail call
            return;
            L_1D6B59C:
            return;
        }

        // RVA: 0x1D6B550 Offset: 0x1D6B550
        private void SnapToTarget()
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6B578;
            }
            UnityEngine.Transform.set_position(t1, 0); // tail call
            return;
            L_1D6B578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6B4C0 Offset: 0x1D6B4C0
        private void UpdateTargetPosition()
        {
            if ((*(0x3B09CD4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D6B4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CD4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D6B4F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetObject;
                goto L_1D6B508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetObject;
            L_1D6B508:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6B540;
            if (this.TargetObject == 0) {
                x0 = this.TargetObject;
                goto L_1D6B54C;
            }
            t2 = UnityEngine.GameObject.get_transform(this.TargetObject);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6B54C;
            }
            UnityEngine.Transform.get_position(t2);
            this.TargetPosition = f0;
            MEM64(this + 0x38) = f1;
            MEM32(this + 0x38) = f2;
            L_1D6B540:
            return;
            L_1D6B54C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6B5A4 Offset: 0x1D6B5A4
        public void .ctor()
        {
            this.MoveSpeed = 0x41200000;
            this.SnapOnDisable = 1;
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1D6B5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D6B5DC:
            this.TargetPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x38) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
