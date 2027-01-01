// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 267
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SimpleListSelectionItem : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        private SimpleListSelection list; // 0x20

        // ---- Methods ----

        // RVA: 0x20AEA04 Offset: 0x20AEA04
        public SimpleListSelection get_List()
        {
            return this.list;
        }

        // RVA: 0x20AEA0C Offset: 0x20AEA0C
        private void set_List(SimpleListSelection value)
        {
            if ((*(0x3B0B988) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20AEA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B988) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20AEA48:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x22 = this.list;
                goto L_20AEA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x20);
            x22 = this.list;
            L_20AEA60:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_20AEB00;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_20AEA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_20AEA98:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_20AEABC;
            if (x22 == 0) {
                x0 = t2;
                goto L_20AEB10;
            }
            Pixelfactor.IP.UI.SimpleListSelection.DeregisterItem(x22, this);
            L_20AEABC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_20AEAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_20AEAD0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20AEB00;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_20AEB10;
            }
            Pixelfactor.IP.UI.SimpleListSelection.RegisterItem(MEM64(x20), this); // tail call
            return;
            L_20AEB00:
            return;
            L_20AEB10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AEB14 Offset: 0x20AEB14
        public Button get_Button()
        {
            return this.button;
        }

        // RVA: 0x20AE5AC Offset: 0x20AE5AC
        public void Awake()
        {
            if ((*(0x3B0B989) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_20AE5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            *(0x3B0B989) = 1;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_20AE5E0:
            Pixelfactor.IP.UI.SimpleListSelectionItem.FindList(this);
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x20AEB1C Offset: 0x20AEB1C
        public void FindList()
        {
            if ((*(0x3B0B98A) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<SimpleListSelection>()));
                goto L_20AEB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<SimpleListSelection>()));
            *(0x3B0B98A) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<SimpleListSelection>()));
            L_20AEB50:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            Pixelfactor.IP.UI.SimpleListSelectionItem.set_List(this, t2); // tail call
            return;
        }

        // RVA: 0x20AEB78 Offset: 0x20AEB78
        private void Start()
        {
            if ((*(0x3B0B98B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20AEBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SimpleListSelectionItem.Button_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B98B) = 1;
            L_20AEBB0:
            if (this.button == 0) goto L_20AEC08;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_20AEC08;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.SimpleListSelectionItem.Button_Activated()));
            if (MEM64(this.button + 0xF8) == 0) goto L_20AEC08;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.button + 0xF8), x0); // tail call
            return;
            L_20AEC08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AEC0C Offset: 0x20AEC0C
        private void Button_Activated()
        {
            if ((*(0x3B0B98C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20AEC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B98C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20AEC40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.list;
                goto L_20AEC54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.list;
            L_20AEC54:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20AEC80;
            if (this.list == 0) {
                x0 = this.list;
                goto L_20AEC8C;
            }
            Pixelfactor.IP.UI.SimpleListSelection.set_SelectedItem(this.list, this); // tail call
            return;
            L_20AEC80:
            return;
            L_20AEC8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AEC90 Offset: 0x20AEC90
        private void OnDestroy()
        {
            Pixelfactor.IP.UI.SimpleListSelectionItem.set_List(this, 0); // tail call
            return;
        }

        // RVA: 0x20AEC98 Offset: 0x20AEC98
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
