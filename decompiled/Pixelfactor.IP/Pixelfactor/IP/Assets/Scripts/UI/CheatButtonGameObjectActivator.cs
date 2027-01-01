// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Assets.Scripts.UI
// TypeDefIndex: 1046
// ============================================================================
namespace Pixelfactor.IP.Assets.Scripts.UI
{
    public class CheatButtonGameObjectActivator : MonoBehaviour
    {
        // ---- Fields ----
        private int clickCount; // 0x18
        public List<GameObject> TargetGameObjects; // 0x20
        private Button button; // 0x28
        private float lastClickTime; // 0x30
        public int RequiredClicks; // 0x34
        public float ResetSeconds; // 0x38
        public bool FireAndDisable; // 0x3C

        // ---- Methods ----

        // RVA: 0x1F05E90 Offset: 0x1F05E90
        private void Awake()
        {
            if ((*(0x3B0AABE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1F05F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Assets.Scripts.UI.CheatButtonGameObjectActivator.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("Missing button component" /* string literal */);
            *(0x3B0AABE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1F05F0C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = MEM64((this + 0x28));
                goto L_1F05F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x28);
            x21 = MEM64((this + 0x28));
            L_1F05F40:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F05FB0;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1F05FEC;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F05FEC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.Assets.Scripts.UI.CheatButtonGameObjectActivator.OnClick()));
            if (MEM64(MEM64(x20) + 0xF8) == 0) goto L_1F05FEC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(x20) + 0xF8), x0); // tail call
            return;
            L_1F05FB0:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing button component" /* string literal */);
                goto L_1F05FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing button component" /* string literal */);
            L_1F05FD0:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F05FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F05FF0 Offset: 0x1F05FF0
        private void Update()
        {
            if (this.clickCount < 1) goto L_1F06028;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t1 <= (this.lastClickTime + this.ResetSeconds)) goto L_1F06028;
            this.clickCount = 0;
            this.lastClickTime = 0;
            L_1F06028:
            return;
        }

        // RVA: 0x1F06030 Offset: 0x1F06030
        private void ResetClicks()
        {
            this.clickCount = 0;
            this.lastClickTime = 0;
            return;
        }

        // RVA: 0x1F0603C Offset: 0x1F0603C
        private void OnClick()
        {
            t1 = UnityEngine.Behaviour.get_enabled(this);
            if ((t1 & 1) == 0) goto L_1F06098;
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastClickTime = t2;
            this.clickCount = (this.clickCount + 1);
            if ((this.clickCount + 1) < this.RequiredClicks) goto L_1F06098;
            Pixelfactor.IP.Assets.Scripts.UI.CheatButtonGameObjectActivator.Fire(this);
            if (this.FireAndDisable == 0) goto L_1F06098;
            UnityEngine.Behaviour.set_enabled(this, 0); // tail call
            return;
            L_1F06098:
            return;
        }

        // RVA: 0x1F060A0 Offset: 0x1F060A0
        private void Fire()
        {
            if ((*(0x3B0AABF) & 1) != 0) {
                x19 = this;
                goto L_1F06104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<GameObject>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<GameObject>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<GameObject>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AABF) = 1;
            L_1F06104:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.TargetGameObjects == 0) goto L_1F0619C;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.TargetGameObjects);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<GameObject>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<GameObject>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F06140:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F06190;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F06164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F06164:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F06140;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F061B8;
            }
            UnityEngine.GameObject.SetActive(x20, 1);
            goto L_1F06140;
            L_1F06190:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F0619C:
            this.clickCount = 0;
            this.lastClickTime = 0;
            return;
            L_1F061B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F061CC;
            L_1F061CC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F06208;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F0619C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F06208:
            x21 = 0;
            goto L_1F06214;
            L_1F06214:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F06234;
            _Unwind_Resume(x20);
            L_1F06234:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F06240 Offset: 0x1F06240
        public void .ctor()
        {
            this.RequiredClicks = 0x4040;
            this.FireAndDisable = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
