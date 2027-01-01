// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 7
// ============================================================================
namespace Pixelfactor.IP
{
    public class AnimToggleGameObject : MonoBehaviour
    {
        // ---- Fields ----
        public bool SetActiveOnDisable; // 0x18
        public float Speed; // 0x1C
        public List<GameObject> TargetGameObjects; // 0x20
        public float VisibleThreshold; // 0x28

        // ---- Methods ----

        // RVA: 0x1D68388 Offset: 0x1D68388
        private void Update()
        {
            if ((*(0x3B09CB4) & 1) != 0) {
                x19 = this;
                goto L_1D683D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CB4) = 1;
            L_1D683D4:
            if (this.TargetGameObjects == 0) {
                x0 = this.TargetGameObjects;
                goto L_1D68470;
            }
            x0 = this.TargetGameObjects;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D683F0:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1D68474;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1D68420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1D68420:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D68464;
            t3 = UnityEngine.Time.get_time();
            if (x21 == 0) goto L_1D68470;
            t4 = sinf((t3 * this.Speed));
            UnityEngine.GameObject.SetActive(x21, (t4 > this.VisibleThreshold ? 1 : 0));
            L_1D68464:
            if (this.TargetGameObjects != 0) {
                x0 = this.TargetGameObjects;
                x20 = (x20 + 1);
                goto L_1D683F0;
            }
            x0 = this.TargetGameObjects;
            L_1D68470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D68474:
            return;
        }

        // RVA: 0x1D68488 Offset: 0x1D68488
        private void OnDisable()
        {
            if ((*(0x3B09CB5) & 1) != 0) {
                x19 = this;
                goto L_1D684D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CB5) = 1;
            L_1D684D0:
            if (this.SetActiveOnDisable == 0) goto L_1D6855C;
            if (this.TargetGameObjects == 0) {
                x0 = this.TargetGameObjects;
                goto L_1D68558;
            }
            x0 = this.TargetGameObjects;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D684F4:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1D6855C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1D68524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1D68524:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D6854C;
            if (x21 == 0) {
                x0 = t2;
                goto L_1D68558;
            }
            UnityEngine.GameObject.SetActive(x21, 1);
            L_1D6854C:
            if (this.TargetGameObjects != 0) {
                x0 = this.TargetGameObjects;
                x20 = (x20 + 1);
                goto L_1D684F4;
            }
            x0 = this.TargetGameObjects;
            L_1D68558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6855C:
            return;
        }

        // RVA: 0x1D6856C Offset: 0x1D6856C
        public void .ctor()
        {
            if ((*(0x3B09CB6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<GameObject>));
                goto L_1D685AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GameObject>));
            *(0x3B09CB6) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<GameObject>));
            L_1D685AC:
            this.SetActiveOnDisable = 1;
            this.Speed = 0x41000000;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D68608;
            System.Collections.Generic.List<object>.ctor(x0);
            this.TargetGameObjects = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.VisibleThreshold = -0x41000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1D68608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
