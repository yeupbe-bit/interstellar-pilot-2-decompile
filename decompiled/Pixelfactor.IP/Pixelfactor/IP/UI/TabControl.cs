// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 276
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TabControl : MonoBehaviour
    {
        // ---- Fields ----
        public Transform Toggles; // 0x18
        public Transform Panels; // 0x20

        // ---- Methods ----

        // RVA: 0x20AF7E8 Offset: 0x20AF7E8
        private void Awake()
        {
            if ((*(0x3B0B996) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<Toggle>()));
                goto L_20AF858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ToggleGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Toggle>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Toggle>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<Toggle>()));
            *(0x3B0B996) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<Toggle>()));
            L_20AF858:
            t1 = Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<object>(this.Toggles, 1);
            if (this.Toggles == 0) {
                x0 = t1;
                goto L_20AF9C0;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.Toggles);
            if (t1 == 0) {
                x0 = t2;
                goto L_20AF9C0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_20AF9A8;
            t3 = System.Collections.Generic.List<object>.get_Item(t1, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_20AF9C0;
            }
            UnityEngine.UI.Toggle.set_isOn(t3, 1);
            if (MEM32(t1 + 0x18) < 1) goto L_20AF9A8;
            x20 = t1;
            x21 = t2;
            x22 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<Toggle>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20AF8DC:
            t4 = System.Collections.Generic.List<object>.get_Item(x20, x22);
            if (t4 == 0) {
                x0 = t4;
                goto L_20AF9C0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t4;
                x24 = MEM64(t4 + 0x108);
                goto L_20AF908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t4;
            x24 = MEM64(t4 + 0x108);
            L_20AF908:
            t5 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t5 & 1) == 0) goto L_20AF92C;
            UnityEngine.UI.Toggle.set_group(x23, x21);
            L_20AF92C:
            if (this.Panels == 0) {
                x0 = this.Panels;
                goto L_20AF9C0;
            }
            t6 = UnityEngine.Transform.GetChild(this.Panels, x22);
            Pixelfactor.IP.UI.TabControl.WireUpToggle(t6, x23, t6);
            if (this.Panels == 0) {
                x0 = this.Panels;
                goto L_20AF9C0;
            }
            t7 = UnityEngine.Transform.GetChild(this.Panels, x22);
            if (t7 == 0) {
                x0 = t7;
                goto L_20AF9C0;
            }
            t8 = UnityEngine.Component.get_gameObject(t7);
            t9 = System.Collections.Generic.List<object>.get_Item(x20, x22);
            if (t9 == 0) {
                x0 = t9;
                goto L_20AF9C0;
            }
            if (t8 == 0) {
                x0 = t9;
                goto L_20AF9C0;
            }
            UnityEngine.GameObject.SetActive(t8, MEM8(t9 + 0x118));
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                goto L_20AF8DC;
            }
            L_20AF9A8:
            return;
            L_20AF9C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AF9C4 Offset: 0x20AF9C4
        private void WireUpToggle(Toggle toggle, Transform target)
        {
            if ((*(0x3B0B997) & 1) != 0) {
                x1 = toggle;
                x19 = toggle;
                x2 = target;
                x20 = target;
                x22 = &slot(typeof(Pixelfactor.IP.UI.TabControl.<>c__DisplayClass3_0));
                goto L_20AFA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TabControl.<>c__DisplayClass3_0.<WireUpToggle>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TabControl.<>c__DisplayClass3_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0B997) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.TabControl.<>c__DisplayClass3_0));
            L_20AFA24:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20AFAAC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = target;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), target);
            if (toggle == 0) goto L_20AFAAC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_20AFAAC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.TabControl.<>c__DisplayClass3_0.<WireUpToggle>b__0()));
            if (MEM64(toggle + 0x110) == 0) goto L_20AFAAC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(toggle + 0x110), x0); // tail call
            return;
            L_20AFAAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AFAB8 Offset: 0x20AFAB8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
