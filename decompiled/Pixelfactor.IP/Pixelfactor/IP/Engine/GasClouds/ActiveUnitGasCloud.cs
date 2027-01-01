// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.GasClouds
// TypeDefIndex: 1786
// ============================================================================
namespace Pixelfactor.IP.Engine.GasClouds
{
    public class ActiveUnitGasCloud : MonoBehaviour
    {
        // ---- Fields ----
        public ActiveGasCloud ActiveGasCloudPrefab; // 0x18
        public Transform Bilboard; // 0x20
        private Unit unit; // 0x28

        // ---- Methods ----

        // RVA: 0x207C810 Offset: 0x207C810
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x207C818 Offset: 0x207C818
        private void Awake()
        {
            if ((*(0x3B0B767) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<ActiveUnitFadeOutMeshController>()));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_207C8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<ActiveUnitFadeOutMeshController>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<GasCloudBilboardController>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<OffsetLocalPositionTowardsCamera>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0B767) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentInParent<Unit>()));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<ActiveUnitFadeOutMeshController>()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_207C8B0:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            t2 = UnityEngine.Component.GetComponentInChildren<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = t1;
                x22 = t2;
                goto L_207C8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x28);
            x21 = t1;
            x22 = t2;
            L_207C8F8:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_207C928;
            if (x21 == 0) {
                x0 = t3;
                goto L_207CB9C;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_207CB9C;
            }
            MEM64(x22 + 0x20) = (MEM32(x21 + 0x60) + 0x42480000);
            MEM64(x22 + 0x28) = MEM32(x21 + 0x60);
            L_207C928:
            t4 = UnityEngine.Component.GetComponentInChildren<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t4;
                goto L_207C954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t4;
            L_207C954:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x24 = 0x2b41000;
                goto L_207C984;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_207CB9C;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_207CB9C;
            }
            MEM32(x22 + 0x18) = (MEM32(x21 + 0x60) * *(0x2B417A0));
            x24 = 0x2b41000;
            L_207C984:
            t6 = UnityEngine.Component.GetComponentInChildren<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t6;
                goto L_207C9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t6;
            L_207C9B0:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_207C9DC;
            if (x21 == 0) {
                x0 = t7;
                goto L_207CB9C;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_207CB9C;
            }
            MEM32(x22 + 0x18) = (MEM32(x21 + 0x60) * MEM32(x24 + 0x7A0));
            L_207C9DC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.Bilboard;
                goto L_207C9F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.Bilboard;
            L_207C9F0:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_207CB84;
            if (MEM64(x20) == 0) {
                x0 = t8;
                goto L_207CB9C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (x0 == 0) goto L_207CB9C;
            System.Random.ctor(x0, (MEM32(MEM64(x20) + 0x48) + 0x3e8));
            if (this.Bilboard == 0) {
                x0 = this.Bilboard;
                goto L_207CB9C;
            }
            t9 = UnityEngine.Component.get_transform(this.Bilboard);
            t10 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(x0, 0, x2);
            t11 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t9 == 0) {
                x0 = t11;
                goto L_207CB9C;
            }
            UnityEngine.Transform.set_localRotation(t9, 0);
            if (MEM64(x20) == 0) goto L_207CB9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(x20) + 0x60);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207CAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(x20) + 0x60);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207CAB0:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_207CAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_207CAD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207CAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207CAE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207CB9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207CB9C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xB0) == 0) goto L_207CB9C;
            if (MEM8(x21 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xB0) + 0x20);
                goto L_207CB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xB0) + 0x20);
            x0 = MEM64(x20);
            L_207CB20:
            if (MEM32(x0 + 0xE0) != 0) goto L_207CB30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_207CB30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207CB9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207CB9C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xB0) == 0) goto L_207CB9C;
            if (this.Bilboard == 0) {
                x0 = this.Bilboard;
                goto L_207CB9C;
            }
            UnityEngine.Transform.set_localScale(this.Bilboard, 0); // tail call
            return;
            L_207CB84:
            return;
            L_207CB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207CBA0 Offset: 0x207CBA0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
