// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 180
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissileLockButton : MonoBehaviour
    {
        // ---- Fields ----
        public Image ProjectileTypeImage; // 0x18
        private Missile missile; // 0x20
        private Button button; // 0x28

        // ---- Methods ----

        // RVA: 0x1F8E63C Offset: 0x1F8E63C
        private void Awake()
        {
            if ((*(0x3B0B026) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1F8E688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MissileLockButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B026) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1F8E688:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            if (MEM64((this + 0x28)) == 0) goto L_1F8E700;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8E700;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MissileLockButton.ButtonClick()));
            if (MEM64(MEM64((this + 0x28)) + 0xF8) == 0) goto L_1F8E700;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x28)) + 0xF8), x0); // tail call
            return;
            L_1F8E700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8E704 Offset: 0x1F8E704
        private void ButtonClick()
        {
            if ((*(0x3B0B027) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8E748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B027) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8E748:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.missile;
                goto L_1F8E75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.missile;
            L_1F8E75C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8E8A4;
            if (this.missile == 0) {
                x0 = t1;
                goto L_1F8E8B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.missile + 0x40);
                goto L_1F8E78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.missile + 0x40);
            L_1F8E78C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8E8A4;
            if (this.missile == 0) {
                x0 = t2;
                goto L_1F8E8B4;
            }
            if (MEM64(this.missile + 0x40) == 0) {
                x0 = t2;
                goto L_1F8E8B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.missile + 0x40) + 0x70);
                goto L_1F8E7C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.missile + 0x40) + 0x70);
            L_1F8E7C4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F8E8A4;
            if (this.missile == 0) {
                x0 = t3;
                goto L_1F8E8B4;
            }
            if (MEM64(this.missile + 0x40) == 0) {
                x0 = t3;
                goto L_1F8E8B4;
            }
            if (MEM64(MEM64(this.missile + 0x40) + 0x70) == 0) {
                x0 = t3;
                goto L_1F8E8B4;
            }
            if (MEM8(MEM64(MEM64(this.missile + 0x40) + 0x70) + 0x30) == 0) goto L_1F8E8A4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_1F8E810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_1F8E810:
            if (*(0x3B09D97) != 0) goto L_1F8E830;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B09D97) = 1;
            L_1F8E830:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8E844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8E844:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F8E860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_1F8E860:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F8E8A4;
            if (this.missile == 0) {
                x0 = t4;
                goto L_1F8E8B4;
            }
            if (MEM64(this.missile + 0x40) == 0) {
                x0 = t4;
                goto L_1F8E8B4;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F8E8B4;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(x20, MEM64(MEM64(this.missile + 0x40) + 0x70)); // tail call
            return;
            L_1F8E8A4:
            return;
            L_1F8E8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8E8B8 Offset: 0x1F8E8B8
        public Missile get_Missile()
        {
            return this.missile;
        }

        // RVA: 0x1F8E8C0 Offset: 0x1F8E8C0
        public void set_Missile(Missile value)
        {
            if ((*(0x3B0B028) & 1) != 0) {
                x1 = value;
                x20 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F8E908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B028) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F8E908:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = (this + 0x20);
                x22 = this.missile;
                goto L_1F8E920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = (this + 0x20);
            x22 = this.missile;
            L_1F8E920:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F8EA7C;
            MEM64(x19) = value;
            IL2CPP_WRITE_BARRIER(x19, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x19);
                goto L_1F8E958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x19);
            L_1F8E958:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F8EA7C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.ProjectileTypeImage;
                goto L_1F8E980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.ProjectileTypeImage;
            L_1F8E980:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F8EA7C;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1F8EA8C;
            }
            t4 = Pixelfactor.IP.Engine.Missile.get_ProjectileClass(MEM64(x19));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F8EA8C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(t4 + 0x38);
                goto L_1F8E9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(t4 + 0x38);
            L_1F8E9C0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1F8EA7C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.ProjectileTypeImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8E9F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.ProjectileTypeImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8E9F0:
            if (*(0x3B067FB) != 0) goto L_1F8EA10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8EA10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8EA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8EA24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8EA8C;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1F8EA8C;
            }
            t6 = Pixelfactor.IP.Engine.Missile.get_ProjectileClass(MEM64(x19));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8EA8C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = t6;
                goto L_1F8EA8C;
            }
            t7 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(t6 + 0x38));
            if (x20 == 0) {
                x0 = t7;
                goto L_1F8EA8C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t7); // tail call
            return;
            L_1F8EA7C:
            return;
            L_1F8EA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8EA90 Offset: 0x1F8EA90
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
