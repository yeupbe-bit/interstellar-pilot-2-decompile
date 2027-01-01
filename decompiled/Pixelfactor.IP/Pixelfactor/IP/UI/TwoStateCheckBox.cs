// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 295
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TwoStateCheckBox : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject OffGameObject; // 0x18
        public GameObject OnGameObject; // 0x20
        private bool state; // 0x28

        // ---- Methods ----

        // RVA: 0x20B7AC4 Offset: 0x20B7AC4
        public bool get_State()
        {
            return this.state;
        }

        // RVA: 0x20B7ACC Offset: 0x20B7ACC
        public void set_State(bool value)
        {
            if (this.state != (value & 1)) {
                x0 = this;
                x8 = (value & 1);
                goto L_20B7AE0;
            }
            return;
            L_20B7AE0:
            this.state = x8;
        }

        // RVA: 0x20B7B28 Offset: 0x20B7B28
        private void Start()
        {
            Pixelfactor.IP.UI.TwoStateCheckBox.OnButtonActivatedChanged(this); // tail call
            return;
        }

        // RVA: 0x20B7AE8 Offset: 0x20B7AE8
        private void OnButtonActivatedChanged()
        {
            if (this.OnGameObject == 0) {
                x0 = this.OnGameObject;
                goto L_20B7B24;
            }
            UnityEngine.GameObject.SetActive(this.OnGameObject, this.state);
            if (this.OffGameObject == 0) {
                x0 = this.OffGameObject;
                goto L_20B7B24;
            }
            UnityEngine.GameObject.SetActive(this.OffGameObject, (this.state == 0 ? 1 : 0)); // tail call
            return;
            L_20B7B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B7B2C Offset: 0x20B7B2C
        public void .ctor()
        {
            this.state = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
