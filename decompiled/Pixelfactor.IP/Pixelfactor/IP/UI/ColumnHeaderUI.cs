// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 95
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ColumnHeaderUI : MonoBehaviour
    {
        // ---- Fields ----
        public ColumnHeaderGroupUI HeaderGroup; // 0x18
        private Text label; // 0x20
        public bool StartSelected; // 0x28

        // ---- Methods ----

        // RVA: 0x1E62D14 Offset: 0x1E62D14
        public Text get_Label()
        {
            return this.label;
        }

        // RVA: 0x1E62D1C Offset: 0x1E62D1C
        private void Awake()
        {
            if ((*(0x3B0A3E8) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Text>()));
                goto L_1E62D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Text>()));
            *(0x3B0A3E8) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Text>()));
            L_1E62D50:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.label = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x1E62D74 Offset: 0x1E62D74
        private void Start()
        {
            if (this.StartSelected == 0) goto L_1E62D94;
            if (this.HeaderGroup == 0) {
                x0 = this.HeaderGroup;
                x1 = this;
                goto L_1E62D9C;
            }
            Pixelfactor.IP.UI.ColumnHeaderGroupUI.set_SelectedHeader(this.HeaderGroup, this); // tail call
            return;
            L_1E62D94:
            return;
            L_1E62D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62DA0 Offset: 0x1E62DA0
        private void OnClick()
        {
            if (this.HeaderGroup == 0) {
                x0 = this.HeaderGroup;
                x1 = this;
                goto L_1E62DB8;
            }
            Pixelfactor.IP.UI.ColumnHeaderGroupUI.SelectColumnHeader(this.HeaderGroup, this); // tail call
            return;
            L_1E62DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62DBC Offset: 0x1E62DBC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
