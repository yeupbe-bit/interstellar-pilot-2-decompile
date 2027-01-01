// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 933
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class SortOrderButton : MonoBehaviour
    {
        // ---- Fields ----
        public Image Image; // 0x18
        public Sprite SortAZSprite; // 0x20
        public Sprite SortZASprite; // 0x28
        private Toggle toggle; // 0x30

        // ---- Methods ----

        // RVA: 0x1EBC858 Offset: 0x1EBC858
        private void Awake()
        {
            if ((*(0x3B0A7F0) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
                goto L_1EBC8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SortOrderButton.<Awake>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A7F0) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            L_1EBC8B0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.toggle = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1);
            if (MEM64((this + 0x30)) == 0) goto L_1EBC938;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EBC938;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.SortOrderButton.<Awake>b__4_0()));
            if (MEM64(MEM64((this + 0x30)) + 0x110) == 0) goto L_1EBC938;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64((this + 0x30)) + 0x110), x0);
            Pixelfactor.IP.UI.Controls.SortOrderButton.RefreshImage(this); // tail call
            return;
            L_1EBC938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC93C Offset: 0x1EBC93C
        private void RefreshImage()
        {
            t1 = Pixelfactor.IP.UI.Controls.SortOrderButton.get_SortMode(this);
            if (this.Image == 0) {
                x0 = t1;
                goto L_1EBC97C;
            }
            UnityEngine.UI.Image.set_sprite(this.Image, MEM64(this[(t1 == 1 ? 0x20 : 0x28)])); // tail call
            return;
            L_1EBC97C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA724 Offset: 0x1EBA724
        public Sort get_SortMode()
        {
            if ((*(0x3B0A7F1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBA758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7F1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBA758:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.toggle;
                goto L_1EBA76C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.toggle;
            L_1EBA76C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EBA788;
            }
            Pixelfactor.IP.UI.Controls.SortOrderButton.Awake(this);
            L_1EBA788:
            if (this.toggle == 0) goto L_1EBA7AC;
            return (MEM8(this.toggle + 0x118) != 0 ? --1 : -1);
            L_1EBA7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA938 Offset: 0x1EBA938
        public void set_SortMode(Sort value)
        {
            if (this.toggle == 0) {
                x0 = this.toggle;
                x1 = value;
                goto L_1EBA958;
            }
            UnityEngine.UI.Toggle.set_isOn(this.toggle, (value == 1 ? 1 : 0)); // tail call
            return;
            L_1EBA958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA610 Offset: 0x1EBA610
        public Toggle get_Toggle()
        {
            if ((*(0x3B0A7F2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBA644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7F2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBA644:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.toggle;
                goto L_1EBA658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.toggle;
            L_1EBA658:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBA674;
            Pixelfactor.IP.UI.Controls.SortOrderButton.Awake(this);
            L_1EBA674:
            return this.toggle;
        }

        // RVA: 0x1EBC980 Offset: 0x1EBC980
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EBC988 Offset: 0x1EBC988
        private void <Awake>b__4_0(bool value)
        {
            Pixelfactor.IP.UI.Controls.SortOrderButton.RefreshImage(this); // tail call
            return;
        }
    }
}
