// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 198
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class QuitGameConfirmPanel : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject ButtonsRoot; // 0x18
        public Button CancelButton; // 0x20
        public Button ConfirmButton; // 0x28
        public GameObject ConfirmPanelRoot; // 0x30
        private float expireTime; // 0x38
        public Button SourceButton; // 0x40

        // ---- Methods ----

        // RVA: 0x1F97C0C Offset: 0x1F97C0C
        private void Awake()
        {
            if ((*(0x3B0B081) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F97C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.QuitGameConfirmPanel.Cancel()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.QuitGameConfirmPanel.Show()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B081) = 1;
            L_1F97C60:
            if (this.ConfirmButton == 0) goto L_1F97D84;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F97D84;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.QuitGameConfirmPanel.Cancel()));
            if (MEM64(this.ConfirmButton + 0xF8) == 0) goto L_1F97D84;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_1F97D84;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F97D84;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.QuitGameConfirmPanel.Cancel()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_1F97D84;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.SourceButton;
                x22 = &slot(typeof(UnityEngine.Events.UnityAction));
                goto L_1F97D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.SourceButton;
            x22 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_1F97D0C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F97D74;
            if (this.SourceButton == 0) {
                x0 = t1;
                goto L_1F97D84;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F97D84;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.QuitGameConfirmPanel.Show()));
            if (MEM64(this.SourceButton + 0xF8) == 0) goto L_1F97D84;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SourceButton + 0xF8), x0); // tail call
            return;
            L_1F97D74:
            return;
            L_1F97D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97D88 Offset: 0x1F97D88
        private void Update()
        {
            if (this.ConfirmPanelRoot == 0) {
                x0 = this.ConfirmPanelRoot;
                goto L_1F97DD8;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.ConfirmPanelRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F97DD8;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_1F97DD0;
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t3 <= this.expireTime) goto L_1F97DD0;
            Pixelfactor.IP.UI.QuitGameConfirmPanel.Cancel(this); // tail call
            return;
            L_1F97DD0:
            return;
            L_1F97DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97E2C Offset: 0x1F97E2C
        private void Show()
        {
            if (this.ButtonsRoot == 0) {
                x0 = this.ButtonsRoot;
                goto L_1F97E90;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.ButtonsRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F97E90;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.ConfirmPanelRoot == 0) {
                x0 = this.ConfirmPanelRoot;
                goto L_1F97E90;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.ConfirmPanelRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F97E90;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            this.expireTime = (t3 + ?);
            return;
            L_1F97E90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97E94 Offset: 0x1F97E94
        private void OnDisable()
        {
            Pixelfactor.IP.UI.QuitGameConfirmPanel.Cancel(this); // tail call
            return;
        }

        // RVA: 0x1F97DDC Offset: 0x1F97DDC
        private void Cancel()
        {
            if (this.ButtonsRoot == 0) {
                x0 = this.ButtonsRoot;
                goto L_1F97E28;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.ButtonsRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F97E28;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            if (this.ConfirmPanelRoot == 0) {
                x0 = this.ConfirmPanelRoot;
                goto L_1F97E28;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.ConfirmPanelRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F97E28;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_1F97E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97E98 Offset: 0x1F97E98
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
