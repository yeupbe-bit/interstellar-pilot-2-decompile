// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 935
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ToggleSpriteSwap : MonoBehaviour
    {
        // ---- Fields ----
        public Sprite IsOnSprite; // 0x18
        public Sprite IsOffSprite; // 0x20
        public Image Image; // 0x28

        // ---- Methods ----

        // RVA: 0x1EBC98C Offset: 0x1EBC98C
        private void Awake()
        {
            if ((*(0x3B0A7F3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.<>c__DisplayClass3_0));
                goto L_1EBC9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.<>c__DisplayClass3_0.<Awake>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.<>c__DisplayClass3_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A7F3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.<>c__DisplayClass3_0));
            L_1EBC9F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EBCABC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            t1 = UnityEngine.Component.GetComponent<object>(this);
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            if (MEM64((x0 + 0x18)) == 0) goto L_1EBCABC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EBCABC;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.<>c__DisplayClass3_0.<Awake>b__0()));
            if (MEM64(MEM64((x0 + 0x18)) + 0x110) == 0) goto L_1EBCABC;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64((x0 + 0x18)) + 0x110), x0);
            if (MEM64((x0 + 0x18)) == 0) goto L_1EBCABC;
            Pixelfactor.IP.UI.Controls.ToggleSpriteSwap.Refresh(this, MEM8(MEM64((x0 + 0x18)) + 0x118)); // tail call
            return;
            L_1EBCABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBCAC8 Offset: 0x1EBCAC8
        public void Refresh(bool isOn)
        {
            if (this.Image == 0) {
                x0 = this.Image;
                x1 = isOn;
                goto L_1EBCAF8;
            }
            UnityEngine.UI.Image.set_sprite(this.Image, MEM64(this[((isOn & 1) != 0 ? 0x18 : 0x20)])); // tail call
            return;
            L_1EBCAF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBCAFC Offset: 0x1EBCAFC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
