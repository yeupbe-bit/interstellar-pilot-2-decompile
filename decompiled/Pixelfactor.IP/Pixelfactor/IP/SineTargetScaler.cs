// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 49
// ============================================================================
namespace Pixelfactor.IP
{
    public class SineTargetScaler : MonoBehaviour
    {
        // ---- Fields ----
        public Vector2 MinScaleMultiplier; // 0x18
        public Vector2 MaxScaleMultiplier; // 0x20
        public float TimeMultiplier; // 0x28
        private Transform targetTransform; // 0x30
        private Nullable<Vector3> defaultScale; // 0x38
        public bool UseRealTime; // 0x48

        // ---- Methods ----

        // RVA: 0x1D6E5B4 Offset: 0x1D6E5B4
        private void Update()
        {
            if ((*(0x3B09CEB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D6E614;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CEB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D6E614:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetTransform;
                goto L_1D6E628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetTransform;
            L_1D6E628:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6E748;
            if (this.defaultScale != 0) {
                x0 = t1;
                x20 = (this + 0x38);
                goto L_1D6E684;
            }
            if (this.targetTransform == 0) {
                x0 = this.targetTransform;
                goto L_1D6E75C;
            }
            t2 = UnityEngine.Component.get_transform(this.targetTransform);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6E75C;
            }
            t3 = UnityEngine.Transform.get_localScale(t2);
            local_30 = 0;
            local_38 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x30), methodof(System.Nullable<Vector3>..ctor()));
            MEM64((this + 0x38)) = 0;
            x20 = (this + 0x38);
            L_1D6E684:
            if (this.UseRealTime == 0) goto L_1D6E694;
            t4 = RealTime.get_time();
            f0 = t4;
            goto L_1D6E69C;
            L_1D6E694:
            t5 = UnityEngine.Time.get_time();
            f0 = t5;
            L_1D6E69C:
            t6 = sinf((f0 * this.TimeMultiplier));
            local_20 = (((t6 + ?) * ?) >= 0 ? min(((t6 + ?) * ?), ?) : 0);
            if (this.targetTransform == 0) {
                x0 = this.targetTransform;
                goto L_1D6E75C;
            }
            t7 = UnityEngine.Component.get_transform(this.targetTransform);
            System.Nullable<Vector3>.get_Value(x20);
            local_10 = f0;
            System.Nullable<Vector3>.get_Value(x20);
            local_0 = f1;
            t8 = System.Nullable<Vector3>.get_Value(x20);
            if (t7 == 0) {
                x0 = t8;
                goto L_1D6E75C;
            }
            UnityEngine.Transform.set_localScale(t7, 0);
            L_1D6E748:
            return;
            L_1D6E75C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E760 Offset: 0x1D6E760
        public void ResetScale()
        {
            if ((*(0x3B09CEC) & 1) != 0) {
                x19 = this;
                goto L_1D6E798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B09CEC) = 1;
            L_1D6E798:
            if (this.defaultScale == 0) goto L_1D6E7E4;
            if (this.targetTransform == 0) {
                x0 = this.targetTransform;
                goto L_1D6E7F0;
            }
            t1 = UnityEngine.Component.get_transform(this.targetTransform);
            t2 = System.Nullable<Vector3>.get_Value((this + 0x38));
            if (t1 == 0) {
                x0 = t2;
                goto L_1D6E7F0;
            }
            UnityEngine.Transform.set_localScale(t1, 0); // tail call
            return;
            L_1D6E7E4:
            return;
            L_1D6E7F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E7F4 Offset: 0x1D6E7F4
        public Transform get_Graphic()
        {
            return this.targetTransform;
        }

        // RVA: 0x1D6E7FC Offset: 0x1D6E7FC
        public void set_Graphic(Transform value)
        {
            if ((*(0x3B09CED) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D6E848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CED) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D6E848:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x30);
                x22 = this.targetTransform;
                goto L_1D6E860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x30);
            x22 = this.targetTransform;
            L_1D6E860:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1D6E8E8;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1D6E898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1D6E898:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D6E8E8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1D6E8FC;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_1D6E8FC;
            }
            UnityEngine.Transform.get_localScale(t3);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            this.defaultScale = 0;
            L_1D6E8E8:
            return;
            L_1D6E8FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E900 Offset: 0x1D6E900
        public void .ctor()
        {
            if (*(0x3B09D96) != 0) {
                x19 = this;
                goto L_1D6E92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B09D96) = 1;
            L_1D6E92C:
            this.MaxScaleMultiplier = ?;
            this.TimeMultiplier = 0x40000000;
            this.MinScaleMultiplier = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
