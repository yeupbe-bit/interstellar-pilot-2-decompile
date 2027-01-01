// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 908
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ClearableInputFIeld : MonoBehaviour
    {
        // ---- Fields ----
        public Button ClearButton; // 0x18
        private TMP_InputField inputField; // 0x20

        // ---- Methods ----

        // RVA: 0x1EB7798 Offset: 0x1EB7798
        private void Awake()
        {
            if ((*(0x3B0A7AC) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<TMP_InputField>()));
                goto L_1EB7808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ClearableInputFIeld.<Awake>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ClearableInputFIeld.<Awake>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<TMP_InputField>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<string>.AddListener()));
            *(0x3B0A7AC) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<TMP_InputField>()));
            L_1EB7808:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.inputField = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM64((this + 0x20)) == 0) goto L_1EB78E0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<string>));
            if (x0 == 0) goto L_1EB78E0;
            UnityEngine.Events.UnityAction<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ClearableInputFIeld.<Awake>b__2_0()));
            if (MEM64(MEM64((this + 0x20)) + 0x1D8) == 0) goto L_1EB78E0;
            UnityEngine.Events.UnityEvent<object>.AddListener(MEM64(MEM64((this + 0x20)) + 0x1D8), x0);
            Pixelfactor.IP.UI.Controls.ClearableInputFIeld.UpdateClearButton(this);
            if (this.ClearButton == 0) goto L_1EB78E0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EB78E0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ClearableInputFIeld.<Awake>b__2_1()));
            if (MEM64(this.ClearButton + 0xF8) == 0) goto L_1EB78E0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearButton + 0xF8), x0); // tail call
            return;
            L_1EB78E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB78E4 Offset: 0x1EB78E4
        private void UpdateClearButton()
        {
            if (this.ClearButton == 0) {
                x0 = this.ClearButton;
                goto L_1EB7930;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ClearButton);
            if (this.inputField == 0) {
                x0 = t1;
                goto L_1EB7930;
            }
            t2 = System.String.IsNullOrEmpty(MEM64(this.inputField + 0x218));
            if (t1 == 0) {
                x0 = t2;
                goto L_1EB7930;
            }
            UnityEngine.GameObject.SetActive(t1, ((-t2) & 1)); // tail call
            return;
            L_1EB7930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB7934 Offset: 0x1EB7934
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EB793C Offset: 0x1EB793C
        private void <Awake>b__2_0(string _)
        {
            Pixelfactor.IP.UI.Controls.ClearableInputFIeld.UpdateClearButton(this); // tail call
            return;
        }

        // RVA: 0x1EB7940 Offset: 0x1EB7940
        private void <Awake>b__2_1()
        {
            if (this.inputField == 0) {
                x0 = this.inputField;
                goto L_1EB795C;
            }
            TMPro.TMP_InputField.set_text(this.inputField, 0); // tail call
            return;
            L_1EB795C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
